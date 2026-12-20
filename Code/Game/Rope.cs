using System;
using GoldSrc;

namespace HalfLife;

public struct RopeSampleData
{
	public Vector3 Position;
	public Vector3 Velocity;
	public Vector3 Force;
	public Vector3 ExternalForce;
	public bool ApplyExternalForce;
	public float MassReciprocal;
}

public sealed class RopeSample
{
	public RopeSampleData Data;
	public EnvRope MasterRope;
}

[LinkEntityToClass( "rope_segment" )]
public class RopeSegment : BaseEntity
{
	private RopeSample _sample;
	private string _modelName = "models/rope16.mdl";
	private float _defaultMass;
	private bool _causeDamage;
	private bool _canBeGrabbed = true;
	[Save( FieldType.Time )]
	private float _lastDamageTime;

	public override ObjectCaps ObjectCaps => ObjectCaps.DontSave;

	public RopeSample Sample => _sample;

	public static RopeSegment Create( GoldSrc.Server server, RopeSample sample, string modelName, Vector3 origin )
	{
		if ( server.CreateNamedEntity( "rope_segment" ) is not RopeSegment segment )
			return null;

		segment._modelName = modelName;
		segment._sample = sample;
		segment._causeDamage = false;
		segment._canBeGrabbed = true;
		segment._defaultMass = sample.Data.MassReciprocal;
		segment.Origin = origin;

		segment.DispatchSpawn();

		return segment;
	}

	public override void Precache()
	{
		PrecacheModel( _modelName );
		PrecacheSound( "items/grab_rope.wav" );
	}

	public override void Spawn()
	{
		Precache();

		SetModel( _modelName );

		MoveType = MoveType.None;
		Solid = Solid.Trigger;
		EntityFlags |= EntityFlags.AlwaysThink;
		Effects = Effects.NoDraw;

		SetOrigin( Origin );
		SetSize( new Vector3( -30f, -30f, -30f ), new Vector3( 30f, 30f, 30f ) );

		NextThink = (float)(Globals.Time + 0.5);
	}

	public override void Think()
	{
	}

	public override void Touch( BaseEntity other )
	{
		if ( other is not Player player )
			return;

		var rope = _sample?.MasterRope;

		if ( rope is null )
			return;

		if ( _causeDamage && _lastDamageTime < Globals.Time )
		{
			const float damagePerHalfSecond = 30f / 2f;

			player.TakeDamage( this, this, damagePerHalfSecond, DamageShock );
			_lastDamageTime = (float)(Globals.Time + 0.5);
		}

		if ( !rope.IsAcceptingAttachment() || player.IsOnRope )
			return;

		if ( _canBeGrabbed )
		{
			Server.SetOrigin( player, _sample.Data.Position );

			player.SetOnRopeState( true );
			player.SetRope( rope );
			rope.AttachObjectToSegment( this );

			var velocity = player.Velocity;

			if ( MathLib.Length( velocity ) > 0.5f )
			{
				_sample.Data.ApplyExternalForce = true;
				_sample.Data.ExternalForce += velocity * 750f;
			}

			if ( rope.IsSoundAllowed() )
				Sound.Emit( this, SoundChannel.Body, "items/grab_rope.wav", 1f, Server.AttenuationNormal );
		}
		else
		{
			RopeSegment segment;
			var numSegments = rope.GetNumSegments();

			if ( numSegments <= 4 )
			{
				segment = rope.GetSegments()[numSegments - 1];
				segment.SetCanBeGrabbed( true );
			}
			else
			{
				segment = rope.GetSegments()[4];
			}

			segment?.Touch( other );
		}
	}

	public void ApplyExternalForce( Vector3 force )
	{
		_sample.Data.ApplyExternalForce = true;
		_sample.Data.ExternalForce += force;
	}

	public void SetMassToDefault() => _sample.Data.MassReciprocal = _defaultMass;

	public void SetDefaultMass( float mass ) => _defaultMass = mass;

	public void SetMass( float mass ) => _sample.Data.MassReciprocal = mass;

	public void SetCauseDamageOnTouch( bool causeDamage ) => _causeDamage = causeDamage;

	public void SetCanBeGrabbed( bool canBeGrabbed ) => _canBeGrabbed = canBeGrabbed;
}

[LinkEntityToClass( "env_rope" )]
public class EnvRope : BaseEntity
{
	public const int MaxSegments = 63;
	public const int MaxSamples = 64;
	public const int MaxTempSamples = 5;

	public const float RopeFrameRate = 60f;
	public const float RopeForceMultiplier = 30f;

	private static readonly string[] CreakSounds =
	[
		"items/rope1.wav",
		"items/rope2.wav",
		"items/rope3.wav"
	];

	public struct Spring
	{
		public int P1;
		public int P2;
		public float RestLength;
		public float HookConstant;
		public float SpringDamping;
	}

	[Save( FieldType.Integer )]
	protected int _segments = 16;
	[Save( FieldType.String )]
	protected string _bodyModel = "models/rope16.mdl";
	[Save( FieldType.String )]
	protected string _endingModel = "models/rope16.mdl";
	[Save( FieldType.Boolean )]
	protected bool _disallowPlayerAttachment;
	[Save( FieldType.Boolean )]
	protected bool _makeSound = true;

	protected RopeSegment[] _seg = new RopeSegment[MaxSegments];
	protected RopeSegment[] _altSeg = new RopeSegment[MaxSegments];
	protected bool _toggle;
	protected bool _initialDeltaTime;
	protected float _lastTime;
	protected Vector3 _lastEndPos;
	protected Vector3 _gravity;
	protected float _hookConstant = 2500f;
	protected float _springDamping = 0.1f;

	protected RopeSample[] _currentSys = new RopeSample[MaxSamples];
	protected RopeSample[] _targetSys = new RopeSample[MaxSamples];
	protected RopeSampleData[][] _tempSys = new RopeSampleData[MaxTempSamples][];
	protected int _numSamples;
	protected Spring[] _springs;
	protected int _springCount;
	protected bool _springsInitialized;

	protected bool _objectAttached;
	protected int _attachedSegment;
	protected float _attachedOffset;
	protected float _detachTime;

	public override ObjectCaps ObjectCaps => base.ObjectCaps | ObjectCaps.MustSpawn;

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "segments":
				_segments = Util.Atoi( value );
				if ( _segments >= MaxSegments )
					_segments = MaxSegments - 1;
				if ( _segments < 2 )
					_segments = 2;
				return true;
			case "bodymodel":
				_bodyModel = value;
				return true;
			case "endingmodel":
				_endingModel = value;
				return true;
			case "disable":
				_disallowPlayerAttachment = Util.Atoi( value ) != 0;
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Precache()
	{
		PrecacheModel( _bodyModel );
		PrecacheModel( _endingModel );
		PrecacheSound( "items/grab_rope.wav" );
		PrecacheSounds( CreakSounds );
		Util.PrecacheOther( "rope_segment" );
	}

	public override void Spawn()
	{
		_makeSound = true;
		_springsInitialized = false;
		_gravity = new Vector3( 0f, 0f, -50f );
		_objectAttached = false;
		EntityFlags |= EntityFlags.AlwaysThink;

		Precache();

		_numSamples = _segments + 1;

		for ( var i = 0; i < _numSamples; i++ )
			_currentSys[i] = new RopeSample { MasterRope = this };

		_seg[0] = CreateSegment( _currentSys[0], _bodyModel, Origin );
		_altSeg[0] = CreateSegment( _currentSys[0], _bodyModel, Origin );

		var origin = Vector3.Zero;
		var vecGravity = SafeNormalize( _gravity );

		if ( _segments > 2 )
		{
			for ( var uiSeg = 1; uiSeg < _segments - 1; uiSeg++ )
			{
				var pSample = _currentSys[uiSeg];

				_seg[uiSeg] = CreateSegment( pSample, _bodyModel, Vector3.Zero );
				_altSeg[uiSeg] = CreateSegment( pSample, _bodyModel, Vector3.Zero );

				var pCurrent = _seg[uiSeg - 1];
				var attachment = GetAttachment0( pCurrent );
				var length = MathLib.Length( attachment - pCurrent.Origin );
				origin = (length * vecGravity) + pCurrent.Origin;

				Server.SetOrigin( _seg[uiSeg], origin );
				Server.SetOrigin( _altSeg[uiSeg], origin );
			}
		}

		var lastSample = _currentSys[_segments - 1];
		_seg[_segments - 1] = CreateSegment( lastSample, _endingModel, Vector3.Zero );
		_altSeg[_segments - 1] = CreateSegment( lastSample, _endingModel, Vector3.Zero );

		var lastCurrent = _seg[_segments - 2];
		var lastAttachment = GetAttachment0( lastCurrent );
		var lastLength = MathLib.Length( lastAttachment - lastCurrent.Origin );
		origin = (lastLength * vecGravity) + lastCurrent.Origin;

		Server.SetOrigin( _seg[_segments - 1], origin );
		Server.SetOrigin( _altSeg[_segments - 1], origin );

		Array.Clear( _seg, _segments, MaxSegments - _segments );
		Array.Clear( _altSeg, _segments, MaxSegments - _segments );
		Array.Clear( _tempSys );

		_springCount = 0;
		_springs = null;

		_initialDeltaTime = true;
		_hookConstant = 2500f;
		_springDamping = 0.1f;

		InitializeRopeSim();

		NextThink = (float)(Globals.Time + 0.01);
	}

	protected RopeSegment CreateSegment( RopeSample sample, string modelName, Vector3 origin )
	{
		return RopeSegment.Create( Server, sample, modelName, origin );
	}

	protected static Vector3 GetAttachment0( RopeSegment segment )
	{
		if ( segment is null )
			return Vector3.Zero;

		return segment.Server.GetAttachment( segment, 0 );
	}

	protected static Vector3 SafeNormalize( Vector3 value )
	{
		var length = MathLib.Length( value );

		if ( length == 0f )
			return Vector3.Zero;

		return value * (1f / length);
	}

	public override void Think()
	{
		if ( !_springsInitialized )
			InitializeSprings( _segments );

		_toggle = !_toggle;

		RunSimOnSamples();

		RopeSegment[] primarySegs;
		RopeSegment[] hiddenSegs;

		if ( _toggle )
		{
			primarySegs = _altSeg;
			hiddenSegs = _seg;
		}
		else
		{
			primarySegs = _seg;
			hiddenSegs = _altSeg;
		}

		SetRopeSegments( _segments, primarySegs, hiddenSegs );

		if ( ShouldCreak() )
			Creak();

		NextThink = (float)(Globals.Time + (1f / RopeFrameRate));
	}

	protected void InitializeRopeSim()
	{
		for ( var i = 0; i < MaxTempSamples; i++ )
			_tempSys[i] = new RopeSampleData[_numSamples];

		for ( var i = 0; i < _numSamples; i++ )
			_targetSys[i] = new RopeSample { MasterRope = this };

		for ( var uiSeg = 0; uiSeg < _segments; uiSeg++ )
		{
			var segment = _seg[uiSeg];
			var sample = segment.Sample;
			ref var data = ref sample.Data;

			data.Position = segment.Origin;
			data.Velocity = Vector3.Zero;
			data.Force = Vector3.Zero;
			data.MassReciprocal = 1f;
			data.ApplyExternalForce = false;
			data.ExternalForce = Vector3.Zero;

			segment.SetDefaultMass( data.MassReciprocal );
		}

		_currentSys[0].Data.MassReciprocal = 0f;

		var lastSegment = _seg[_segments - 1];
		var attach = GetAttachment0( lastSegment );
		var length = MathLib.Length( attach - lastSegment.Origin );
		var vecGravity = SafeNormalize( _gravity );
		var endPos = (length * vecGravity) + lastSegment.Origin;
		var lastSample = _currentSys[_numSamples - 1];
		ref var lastData = ref lastSample.Data;

		lastData.Position = endPos;
		_lastEndPos = endPos;
		lastData.Velocity = Vector3.Zero;
		lastData.Force = Vector3.Zero;
		lastData.MassReciprocal = 0.2f;
		lastData.ApplyExternalForce = false;

		var numSegs = Math.Min( 4, _segments );

		for ( var i = 0; i < numSegs; i++ )
		{
			_seg[i].SetCanBeGrabbed( false );
			_altSeg[i].SetCanBeGrabbed( false );
		}
	}

	protected void InitializeSprings( int springCount )
	{
		_springCount = springCount;
		_springs = new Spring[springCount];

		for ( var i = 0; i < _springCount; i++ )
		{
			ref var spring = ref _springs[i];

			spring.P1 = i;
			spring.P2 = i + 1;

			if ( i < _segments )
			{
				var segment = _seg[i];
				var attach = GetAttachment0( segment );

				spring.RestLength = MathLib.Length( segment.Origin - attach );
			}
			else
			{
				spring.RestLength = 0f;
			}

			spring.HookConstant = _hookConstant;
			spring.SpringDamping = _springDamping;
		}

		_springsInitialized = true;
	}

	protected void RunSimOnSamples()
	{
		var deltaTime = 0.025f;

		if ( _initialDeltaTime )
		{
			_initialDeltaTime = false;
			_lastTime = Globals.Time;
			deltaTime = 0f;
		}

		var uiIndex = 0;
		var source = _currentSys;
		var target = _targetSys;

		while ( true )
		{
			++uiIndex;

			ComputeForces( source );
			RK4Integrate( deltaTime, source, target );

			_lastTime += 0.007f;

			if ( Globals.Time <= _lastTime )
			{
				if ( (uiIndex % 2) != 0 )
					break;
			}

			(source, target) = (target, source);
		}

		_lastTime = Globals.Time;
	}

	protected void ComputeForces( RopeSample[] system )
	{
		for ( var i = 0; i < _numSamples; i++ )
			ComputeSampleForce( ref system[i].Data );

		for ( var i = 0; i < _springCount; i++ )
		{
			ref var spring = ref _springs[i];

			ComputeSpringForce( ref system[spring.P1].Data, ref system[spring.P2].Data, spring );
		}
	}

	protected void ComputeForces( RopeSampleData[] system )
	{
		for ( var i = 0; i < _numSamples; i++ )
			ComputeSampleForce( ref system[i] );

		for ( var i = 0; i < _springCount; i++ )
		{
			ref var spring = ref _springs[i];

			ComputeSpringForce( ref system[spring.P1], ref system[spring.P2], spring );
		}
	}

	protected void ComputeSampleForce( ref RopeSampleData data )
	{
		data.Force = Vector3.Zero;

		if ( data.MassReciprocal != 0f )
			data.Force += _gravity / data.MassReciprocal;

		if ( data.ApplyExternalForce )
		{
			data.Force += data.ExternalForce;
			data.ExternalForce = Vector3.Zero;
			data.ApplyExternalForce = false;
		}

		if ( Vector3.Dot( _gravity, data.Velocity ) >= 0f )
			data.Force += data.Velocity * -0.04f;
		else
			data.Force -= data.Velocity;
	}

	protected void ComputeSpringForce( ref RopeSampleData first, ref RopeSampleData second, Spring spring )
	{
		var vecDist = first.Position - second.Position;
		var distance = (double)MathLib.Length( vecDist );

		if ( distance == 0.0 )
			return;

		var force = (distance - spring.RestLength) * spring.HookConstant;
		var newRelativeDist = Vector3.Dot( first.Velocity - second.Velocity, vecDist ) * spring.SpringDamping;
		vecDist = SafeNormalize( vecDist );

		var springFactor = -(newRelativeDist / distance + force);
		var vecForce = (float)springFactor * vecDist;

		first.Force += vecForce;
		second.Force -= vecForce;
	}

	protected void RK4Integrate( float deltaTime, RopeSample[] source, RopeSample[] target )
	{
		var deltas = new[]
		{
			deltaTime * 0.5f,
			deltaTime * 0.5f,
			deltaTime * 0.5f,
			deltaTime
		};

		{
			var temp1 = _tempSys[0];
			var temp2 = _tempSys[1];

			for ( var i = 0; i < _numSamples; i++ )
			{
				ref readonly var data = ref source[i].Data;

				temp2[i].Force = data.MassReciprocal * data.Force * deltas[0];
				temp2[i].Velocity = data.Velocity * deltas[0];

				temp1[i].MassReciprocal = data.MassReciprocal;
				temp1[i].Velocity = data.Velocity + temp2[i].Force;
				temp1[i].Position = data.Position + temp2[i].Velocity;
			}

			ComputeForces( temp1 );
		}

		for ( var uiStep = 2; uiStep < MaxTempSamples - 1; uiStep++ )
		{
			var temp1 = _tempSys[0];
			var temp2 = _tempSys[uiStep];

			for ( var i = 0; i < _numSamples; i++ )
			{
				ref readonly var data = ref source[i].Data;

				temp2[i].Force = data.MassReciprocal * temp1[i].Force * deltas[uiStep - 1];
				temp2[i].Velocity = temp1[i].Velocity * deltas[uiStep - 1];

				temp1[i].MassReciprocal = data.MassReciprocal;
				temp1[i].Velocity = data.Velocity + temp2[i].Force;
				temp1[i].Position = data.Position + temp2[i].Velocity;
			}

			ComputeForces( temp1 );
		}

		{
			var temp1 = _tempSys[0];
			var temp2 = _tempSys[4];

			for ( var i = 0; i < _numSamples; i++ )
			{
				ref readonly var data = ref source[i].Data;

				temp2[i].Force = data.MassReciprocal * temp1[i].Force * deltas[3];
				temp2[i].Velocity = temp1[i].Velocity * deltas[3];
			}
		}

		var t1 = _tempSys[1];
		var t2 = _tempSys[2];
		var t3 = _tempSys[3];
		var t4 = _tempSys[4];

		for ( var i = 0; i < _numSamples; i++ )
		{
			ref readonly var src = ref source[i].Data;

			var posChange = 1f / 6f * (t1[i].Velocity + ((t2[i].Velocity + t3[i].Velocity) * 2f) + t4[i].Velocity);
			var velChange = 1f / 6f * (t1[i].Force + ((t2[i].Force + t3[i].Force) * 2f) + t4[i].Force);

			target[i].Data.Position = src.Position + posChange;
			target[i].Data.Velocity = src.Velocity + velChange;
		}
	}

	protected static readonly Vector3 Down = new( 0f, 0f, -1f );
	protected static readonly Vector3 Right = new( 0f, 1f, 0f );

	protected static void GetAlignmentAngles( Vector3 top, Vector3 bottom, out Vector3 angles )
	{
		var vecDist = bottom - top;
		var vecResult = SafeNormalize( vecDist );
		var roll = MathF.Acos( Math.Clamp( Vector3.Dot( vecResult, Right ), -1f, 1f ) ) * (180f / MathF.PI);

		angles = new Vector3( 0f, 0f, -roll );

		vecDist.y = 0f;
		vecResult = SafeNormalize( vecDist );

		var pitch = MathF.Acos( Math.Clamp( Vector3.Dot( vecResult, Down ), -1f, 1f ) ) * (180f / MathF.PI);

		angles.x = vecResult.x >= 0f ? pitch : -pitch;
		angles.y = 0f;
	}

	protected static void TruncateEpsilon( ref Vector3 vec )
	{
		vec = ((vec * 10f) + new Vector3( 0.5f, 0.5f, 0.5f )) / 10f;
	}

	protected void TraceModels( RopeSegment[] primary, RopeSegment[] hidden )
	{
		if ( _segments > 1 )
		{
			GetAlignmentAngles( _currentSys[0].Data.Position, _currentSys[1].Data.Position, out var angles );
			primary[0].Angles = angles;
		}

		if ( _objectAttached )
		{
			for ( var uiSeg = 1; uiSeg < _segments; uiSeg++ )
			{
				var sample = _currentSys[uiSeg];
				var vecDist = SafeNormalize( sample.Data.Position - hidden[uiSeg].Origin );
				var relative = uiSeg - _attachedSegment + 2;
				var traceDist = relative >= 0 && relative < 5 ? 50f : 10f;
				var vecTraceDist = vecDist * traceDist;
				var vecEnd = sample.Data.Position + vecTraceDist;
				var tr = Util.TraceLine( hidden[uiSeg].Origin, vecEnd, IgnoreMonsters, this );

				if ( tr.Fraction == 1f && tr.AllSolid )
					break;

				if ( tr.Fraction != 1f || tr.StartSolid || !tr.InOpen )
				{
					var vecOrigin = tr.EndPos - vecTraceDist;

					TruncateEpsilon( ref vecOrigin );
					Server.SetOrigin( primary[uiSeg], vecOrigin );

					var vecNormal = SafeNormalize( tr.PlaneNormal ) * 20000f;
					ref var data = ref primary[uiSeg].Sample.Data;

					data.ApplyExternalForce = true;
					data.ExternalForce = vecNormal;
					data.Velocity = Vector3.Zero;
				}
				else
				{
					var vecOrigin = sample.Data.Position;

					TruncateEpsilon( ref vecOrigin );
					Server.SetOrigin( primary[uiSeg], vecOrigin );
				}
			}
		}
		else
		{
			for ( var uiSeg = 1; uiSeg < _segments; uiSeg++ )
			{
				var tr = Util.TraceLine( hidden[uiSeg].Origin, _currentSys[uiSeg].Data.Position, IgnoreMonsters, this );

				if ( tr.Fraction == 1f )
				{
					var vecOrigin = _currentSys[uiSeg].Data.Position;

					TruncateEpsilon( ref vecOrigin );
					Server.SetOrigin( primary[uiSeg], vecOrigin );
				}
				else
				{
					var vecNormal = SafeNormalize( tr.PlaneNormal );
					var vecOrigin = tr.EndPos + (vecNormal * 10f);

					TruncateEpsilon( ref vecOrigin );
					Server.SetOrigin( primary[uiSeg], vecOrigin );

					ref var data = ref primary[uiSeg].Sample.Data;

					data.ApplyExternalForce = true;
					data.ExternalForce = vecNormal * 40000f;
				}
			}
		}

		for ( var uiSeg = 1; uiSeg < _segments; uiSeg++ )
		{
			GetAlignmentAngles( primary[uiSeg - 1].Origin, primary[uiSeg].Origin, out var angles );
			primary[uiSeg - 1].Angles = angles;
		}

		if ( _segments > 1 )
		{
			var sample = _currentSys[_numSamples - 1];
			var tr = Util.TraceLine( _lastEndPos, sample.Data.Position, IgnoreMonsters, this );

			if ( tr.Fraction == 1f )
			{
				_lastEndPos = sample.Data.Position;
			}
			else
			{
				_lastEndPos = tr.EndPos;
				sample.Data.ApplyExternalForce = true;
				sample.Data.ExternalForce = SafeNormalize( tr.PlaneNormal ) * 40000f;
			}

			var segment = primary[_numSamples - 2];

			GetAlignmentAngles( segment.Origin, _lastEndPos, out var angles );
			segment.Angles = angles;
		}
	}

	protected void SetRopeSegments( int count, RopeSegment[] primary, RopeSegment[] hidden )
	{
		if ( count <= 0 )
			return;

		TraceModels( primary, hidden );

		var visible = primary;
		var actualHidden = hidden;

		if ( _toggle )
			(visible, actualHidden) = (actualHidden, visible);

		visible[0].Solid = Solid.Trigger;
		visible[0].Effects = 0;

		actualHidden[0].Solid = Solid.Not;
		actualHidden[0].Effects = Effects.NoDraw;

		for ( var i = 1; i < count; i++ )
		{
			var prim = visible[i];
			var hid = actualHidden[i];

			prim.Solid = Solid.Trigger;
			prim.Effects = 0;

			hid.Solid = Solid.Not;
			hid.Effects = Effects.NoDraw;

			Server.SetOrigin( hid, prim.Origin );
		}
	}

	public bool MoveUp( float deltaTime )
	{
		if ( _attachedSegment > 4 )
		{
			var distance = deltaTime * 128f;

			while ( true )
			{
				var oldDist = distance;

				distance = 0f;

				if ( oldDist <= 0f )
					break;

				if ( _attachedSegment <= 3 )
					break;

				if ( oldDist > _attachedOffset )
				{
					distance = oldDist - _attachedOffset;

					--_attachedSegment;

					var newOffset = 0f;

					if ( _attachedSegment < _segments )
					{
						var segment = _seg[_attachedSegment];
						var attach = GetAttachment0( segment );

						newOffset = MathLib.Length( segment.Origin - attach );
					}

					_attachedOffset = newOffset;
				}
				else
				{
					_attachedOffset -= oldDist;
				}
			}
		}

		return true;
	}

	public bool MoveDown( float deltaTime )
	{
		if ( !_objectAttached )
			return false;

		var distance = deltaTime * 128f;
		var onRope = true;
		var doIteration = true;

		while ( doIteration )
		{
			doIteration = false;

			if ( distance > 0f )
			{
				var newDist = distance;
				var segLength = 0f;

				while ( onRope )
				{
					if ( _attachedSegment < _segments )
					{
						var segment = _seg[_attachedSegment];
						var attach = GetAttachment0( segment );

						segLength = MathLib.Length( segment.Origin - attach );
					}

					var offset = segLength - _attachedOffset;

					if ( newDist <= offset )
					{
						_attachedOffset += newDist;
						distance = 0f;
						doIteration = true;
						break;
					}

					if ( _attachedSegment + 1 == _segments )
						onRope = false;
					else
						++_attachedSegment;

					newDist -= offset;
					segLength = 0f;
					_attachedOffset = 0f;

					if ( newDist <= 0f )
						break;
				}
			}
		}

		return onRope;
	}

	public Vector3 GetAttachedObjectsVelocity()
	{
		if ( !_objectAttached )
			return Vector3.Zero;

		return _seg[_attachedSegment].Sample.Data.Velocity;
	}

	public void ApplyForceFromPlayer( Vector3 force )
	{
		if ( !_objectAttached )
			return;

		var scaled = 20000f * RopeForceMultiplier * Globals.FrameTime;

		if ( _segments < 26 )
			scaled *= _segments / 26f;

		ApplyForceToSegment( force * scaled, _attachedSegment );
	}

	public void ApplyForceToSegment( Vector3 force, int segment )
	{
		if ( segment < _segments )
		{
			_seg[segment].ApplyExternalForce( force );
		}
		else if ( segment == _segments )
		{
			ref var data = ref _currentSys[segment - 1].Data;

			data.ExternalForce += force;
			data.ApplyExternalForce = true;
		}
	}

	public void AttachObjectToSegment( RopeSegment segment )
	{
		_objectAttached = true;
		_detachTime = 0f;

		SetAttachedObjectsSegment( segment );

		_attachedOffset = 0f;
	}

	public void DetachObject()
	{
		_objectAttached = false;
		_detachTime = Globals.Time;
	}

	public bool IsObjectAttached() => _objectAttached;

	public bool IsAcceptingAttachment()
	{
		if ( Globals.Time - _detachTime > 2.0f && !_objectAttached )
			return !_disallowPlayerAttachment;

		return false;
	}

	protected bool ShouldCreak()
	{
		if ( _objectAttached && _makeSound )
		{
			var sample = _seg[_attachedSegment].Sample;

			if ( MathLib.Length( sample.Data.Velocity ) > 20f )
				return Server.RandomLong( 1, 5 ) == 1;
		}

		return false;
	}

	protected void Creak()
	{
		Sound.Emit( this, SoundChannel.Body, RandomSound( CreakSounds ), 1f, Server.AttenuationNormal );
	}

	public float GetSegmentLength( int segmentIndex )
	{
		if ( segmentIndex < _segments )
		{
			var segment = _seg[segmentIndex];
			var attach = GetAttachment0( segment );

			return MathLib.Length( segment.Origin - attach );
		}

		return 0f;
	}

	public float GetRopeLength()
	{
		var length = 0f;

		for ( var i = 0; i < _segments; i++ )
		{
			var segment = _seg[i];
			var attach = GetAttachment0( segment );

			length += MathLib.Length( segment.Origin - attach );
		}

		return length;
	}

	public Vector3 GetRopeOrigin() => _currentSys[0].Data.Position;

	public bool IsValidSegmentIndex( int segment ) => segment >= 0 && segment < _segments;

	public Vector3 GetSegmentOrigin( int segment )
	{
		if ( !IsValidSegmentIndex( segment ) )
			return Vector3.Zero;

		return _currentSys[segment].Data.Position;
	}

	public Vector3 GetSegmentAttachmentPoint( int segment )
	{
		if ( !IsValidSegmentIndex( segment ) )
			return Vector3.Zero;

		var ropeSegment = _toggle ? _altSeg[segment] : _seg[segment];

		return GetAttachment0( ropeSegment );
	}

	public void SetAttachedObjectsSegment( RopeSegment segment )
	{
		for ( var i = 0; i < _segments; i++ )
		{
			if ( ReferenceEquals( _seg[i], segment ) || ReferenceEquals( _altSeg[i], segment ) )
			{
				_attachedSegment = i;
				break;
			}
		}
	}

	public Vector3 GetSegmentDirFromOrigin( int segmentIndex )
	{
		if ( segmentIndex >= _segments || segmentIndex < 0 )
			return Vector3.Zero;

		var result = _currentSys[segmentIndex + 1].Data.Position - _currentSys[segmentIndex].Data.Position;

		return SafeNormalize( result );
	}

	public Vector3 GetAttachedObjectsPosition()
	{
		if ( !_objectAttached )
			return Vector3.Zero;

		var result = Vector3.Zero;

		if ( _attachedSegment < _segments )
			result = _currentSys[_attachedSegment].Data.Position;

		result += _attachedOffset * GetSegmentDirFromOrigin( _attachedSegment );

		return result;
	}

	public int GetNumSegments() => _segments;

	public RopeSegment[] GetSegments() => _seg;

	public RopeSegment[] GetAltSegments() => _altSeg;

	public bool GetToggleValue() => _toggle;

	public bool IsSoundAllowed() => _makeSound;

	public void SetSoundAllowed( bool allowed ) => _makeSound = allowed;
}

[LinkEntityToClass( "env_electrified_wire" )]
public class ElectrifiedWire : EnvRope
{
	[Save( FieldType.Boolean )]
	private bool _active = true;
	[Save( FieldType.Integer )]
	private int _tipSparkFrequency = 3;
	[Save( FieldType.Integer )]
	private int _bodySparkFrequency = 100;
	[Save( FieldType.Integer )]
	private int _lightningFrequency = 150;
	[Save( FieldType.Integer )]
	private int _xJoltForce;
	[Save( FieldType.Integer )]
	private int _yJoltForce;
	[Save( FieldType.Integer )]
	private int _zJoltForce;
	[Save( FieldType.Integer )]
	private int _numUninsulatedSegments;
	[Save( FieldType.Integer )]
	private int[] _uninsulatedSegments = new int[MaxSegments];
	[Save( FieldType.Time )]
	private float _lastSparkTime;
	private int _lightningSprite;

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "sparkfrequency":
				_tipSparkFrequency = Util.Atoi( value );
				return true;
			case "bodysparkfrequency":
				_bodySparkFrequency = Util.Atoi( value );
				return true;
			case "lightningfrequency":
				_lightningFrequency = Util.Atoi( value );
				return true;
			case "xforce":
				_xJoltForce = Util.Atoi( value );
				return true;
			case "yforce":
				_yJoltForce = Util.Atoi( value );
				return true;
			case "zforce":
				_zJoltForce = Util.Atoi( value );
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Precache()
	{
		base.Precache();

		_lightningSprite = PrecacheModel( "sprites/lgtning.spr" );
	}

	public override void Spawn()
	{
		base.Spawn();

		_numUninsulatedSegments = 0;
		_active = true;

		if ( _bodySparkFrequency > 0 )
		{
			for ( var i = 0; i < GetNumSegments(); i++ )
			{
				if ( IsValidSegmentIndex( i ) && _numUninsulatedSegments < MaxSegments )
					_uninsulatedSegments[_numUninsulatedSegments++] = i;
			}
		}

		if ( _numUninsulatedSegments > 0 )
		{
			for ( var i = 0; i < _numUninsulatedSegments; i++ )
			{
				var segmentIndex = _uninsulatedSegments[i];

				GetSegments()[segmentIndex].SetCauseDamageOnTouch( IsActive );
				GetAltSegments()[segmentIndex].SetCauseDamageOnTouch( IsActive );
			}
		}

		if ( _tipSparkFrequency > 0 )
		{
			GetSegments()[GetNumSegments() - 1].SetCauseDamageOnTouch( IsActive );
			GetAltSegments()[GetNumSegments() - 1].SetCauseDamageOnTouch( IsActive );
		}

		_lastSparkTime = Globals.Time;

		SetSoundAllowed( false );
	}

	public override void Think()
	{
		if ( Globals.Time - _lastSparkTime > 0.1f )
		{
			_lastSparkTime = Globals.Time;

			if ( _numUninsulatedSegments > 0 )
			{
				for ( var i = 0; i < _numUninsulatedSegments; i++ )
				{
					if ( ShouldDoEffect( _bodySparkFrequency ) )
						DoSpark( _uninsulatedSegments[i], false );
				}
			}

			if ( ShouldDoEffect( _tipSparkFrequency ) )
				DoSpark( GetNumSegments() - 1, true );

			if ( ShouldDoEffect( _lightningFrequency ) )
				DoLightning();
		}

		base.Think();
	}

	public override void Use( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		_active = !_active;

		if ( _numUninsulatedSegments > 0 )
		{
			for ( var i = 0; i < _numUninsulatedSegments; i++ )
			{
				var segmentIndex = _uninsulatedSegments[i];

				GetSegments()[segmentIndex].SetCauseDamageOnTouch( IsActive );
				GetAltSegments()[segmentIndex].SetCauseDamageOnTouch( IsActive );
			}
		}

		if ( _tipSparkFrequency > 0 )
		{
			GetSegments()[GetNumSegments() - 1].SetCauseDamageOnTouch( IsActive );
			GetAltSegments()[GetNumSegments() - 1].SetCauseDamageOnTouch( IsActive );
		}
	}

	public bool IsActive => _active;

	protected bool ShouldDoEffect( int frequency )
	{
		if ( frequency <= 0 || !IsActive )
			return false;

		return Server.RandomLong( 1, frequency ) == 1;
	}

	protected void DoSpark( int segment, bool exertForce )
	{
		var origin = GetSegmentAttachmentPoint( segment );

		Util.Sparks( origin );

		if ( exertForce )
		{
			var force = new Vector3(
				Server.RandomFloat( -_xJoltForce, _xJoltForce ),
				Server.RandomFloat( -_yJoltForce, _yJoltForce ),
				Server.RandomFloat( -_zJoltForce, _zJoltForce ) );

			ApplyForceToSegment( force, segment );
		}
	}

	protected void DoLightning()
	{
		var segment1 = Server.RandomLong( 0, GetNumSegments() - 1 );
		var segment2 = 0;
		var index = 0;

		for ( ; index < 10; index++ )
		{
			segment2 = Server.RandomLong( 0, GetNumSegments() - 1 );

			if ( segment2 != segment1 )
				break;
		}

		if ( index >= 10 )
			return;

		RopeSegment pSegment1;
		RopeSegment pSegment2;

		if ( GetToggleValue() )
		{
			pSegment1 = GetAltSegments()[segment1];
			pSegment2 = GetAltSegments()[segment2];
		}
		else
		{
			pSegment1 = GetSegments()[segment1];
			pSegment2 = GetSegments()[segment2];
		}

		Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
		Server.WriteByte( TempEntity.BeamEnts );
		Server.WriteShort( pSegment1.Index );
		Server.WriteShort( pSegment2.Index );
		Server.WriteShort( _lightningSprite );
		Server.WriteByte( 0 );
		Server.WriteByte( 0 );
		Server.WriteByte( 1 );
		Server.WriteByte( 10 );
		Server.WriteByte( 80 );
		Server.WriteByte( 255 );
		Server.WriteByte( 255 );
		Server.WriteByte( 255 );
		Server.WriteByte( 255 );
		Server.WriteByte( 255 );
		Server.MessageEnd();
	}
}
