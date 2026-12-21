using System;
using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "env_genewormcloud" )]
public class COFGeneWormCloud : BaseEntity
{
	[Save( FieldType.Float )]
	private float _lastTime;
	[Save( FieldType.Float )]
	private float _maxFrame;
	[Save( FieldType.Boolean )]
	private bool _launched;
	[Save( FieldType.Float )]
	private float _fadeScale;
	[Save( FieldType.Float )]
	private float _fadeRender;
	[Save( FieldType.Float )]
	private float _damageTimer;
	[Save( FieldType.Boolean )]
	private bool _sinking;

	public override int Classify() => ClassNone;

	public override void Precache()
	{
		Server.PrecacheModel( "sprites/ballsmoke.spr" );
	}

	public override void Spawn()
	{
		Precache();

		Solid = Solid.BBox;
		MoveType = MoveType.Fly;
		Effects = 0;
		Frame = 0f;

		SetModel( "sprites/ballsmoke.spr" );
		SetOrigin( Origin );
		SetSize( Vector3.Zero, Vector3.Zero );

		_maxFrame = Server.ModelFrames( ModelIndex ) - 1;

		if ( Angles.y != 0f && Angles.z == 0f )
			Angles = Angles with { z = Angles.y, y = 0f };

		Scale = 0.01f;
		_fadeScale = 0f;
		_launched = false;
		_damageTimer = Server.Globals.Time;
		_sinking = false;
	}

	public void GeneWormCloudThink()
	{
		RunGeneWormCloud( (Server.Globals.Time - _lastTime) * FrameRate );

		NextThink = Server.Globals.Time + 0.1f;
		_lastTime = Server.Globals.Time;
	}

	public void GeneWormCloudTouch( BaseEntity other )
	{
		if ( (Owner is null || other.ModelIndex != Owner.ModelIndex) && ModelIndex != other.ModelIndex )
		{
			if ( other.DamageMode != DamageNo )
				other.TakeDamage( this, this, HalfLifeDll.SkillData.GeneWormDmgSpit, DamageAcid );

			NextThink = Server.Globals.Time;
			SetThink( null );
			Remove();
		}
	}

	public void RunGeneWormCloud( float frames )
	{
		if ( _launched )
		{
			Scale += _fadeScale;
			RenderAmt -= _fadeRender;

			if ( Scale >= 4.5f )
			{
				Scale = 0f;
				Remove();
				return;
			}
		}
		else if ( Scale < 2.0f )
		{
			Scale += 0.05f;
		}

		Frame += frames;

		if ( Frame > _maxFrame && _maxFrame > 0f )
			Frame %= _maxFrame;
	}

	public void TurnOn()
	{
		Effects = 0;

		if ( (FrameRate != 0f && _maxFrame > 1.0f) || (SpawnFlags & 2) != 0 )
		{
			SetThink( GeneWormCloudThink );
			NextThink = Server.Globals.Time;
			_lastTime = Server.Globals.Time;
		}

		Frame = 0f;
	}

	public static COFGeneWormCloud GeneWormCloudCreate( Vector3 origin )
	{
		var cloud = Server.Current.CreateEntity<COFGeneWormCloud>();

		cloud.Spawn();

		cloud.SetOrigin( origin );
		cloud.ClassName = "env_genewormcloud";
		cloud.Solid = Solid.BBox;
		cloud.MoveType = MoveType.Fly;
		cloud.Effects = 0;

		cloud.TurnOn();

		cloud.SetTouch( cloud.GeneWormCloudTouch );

		return cloud;
	}

	public void LaunchCloud( Vector3 origin, Vector3 aim, int nSpeed, BaseEntity owner, float fadeTime )
	{
		Angles = owner.Angles;
		Owner = owner;
		Velocity = aim * (float)nSpeed;

		_fadeScale = 2.5f / fadeTime;
		_fadeRender = (RenderAmt - 7.0f) / fadeTime;

		Skin = 0;
		Body = 0;
		AimEntity = null;
		MoveType = MoveType.Fly;

		SetOrigin( origin );

		SetTouch( GeneWormCloudTouch );
		_launched = true;
	}
}

[LinkEntityToClass( "env_genewormspawn" )]
public class COFGeneWormSpawn : BaseEntity
{
	private const int GeneWormSpawnBeamCount = 8;

	[Save( FieldType.Float )]
	private float _lastTime;
	[Save( FieldType.Float )]
	private float _maxFrame;
	[Save( FieldType.Float )]
	private float _birthTime;
	[Save( FieldType.Float )]
	private float _warpTime;
	[Save( FieldType.Boolean )]
	private bool _launched;
	[Save( FieldType.Boolean )]
	private bool _warping;
	[Save( FieldType.Boolean )]
	private bool _trooperDropped;
	[Save( FieldType.ClassPtr )]
	private readonly Beam[] _beams = new Beam[GeneWormSpawnBeamCount];
	[Save( FieldType.Integer )]
	private int _iBeams;

	public override void Precache()
	{
		Server.PrecacheModel( "sprites/tele1.spr" );
		Server.PrecacheModel( "sprites/lgtning.spr" );
		Server.PrecacheModel( "sprites/boss_glow.spr" );
	}

	public override void Spawn()
	{
		Solid = Solid.Not;
		MoveType = MoveType.None;
		Effects = 0;
		Frame = 0f;

		Precache();

		SetModel( "sprites/boss_glow.spr" );
		SetOrigin( Origin );
		SetSize( Vector3.Zero, Vector3.Zero );

		_maxFrame = Server.ModelFrames( ModelIndex ) - 1;

		if ( Angles.y != 0f && Angles.z == 0f )
			Angles = Angles with { z = Angles.y, y = 0f };

		_launched = false;
		_warping = false;
		_trooperDropped = false;

		_birthTime = Server.Globals.Time;
		_warpTime = Server.Globals.Time;

		for ( var i = 0; i < _beams.Length; i++ )
			_beams[i] = null;

		_iBeams = 0;
	}

	public void GeneWormSpawnThink()
	{
		RunGeneWormSpawn( (Server.Globals.Time - _lastTime) * FrameRate );

		NextThink = Server.Globals.Time + 0.1f;
		_lastTime = Server.Globals.Time;
	}

	public void GeneWormSpawnTouch( BaseEntity other )
	{
		// Nothing
	}

	public void RunGeneWormSpawn( float frames )
	{
		if ( _launched )
		{
			if ( Server.Globals.Time > _birthTime )
			{
				if ( _warping )
				{
					if ( _trooperDropped )
					{
						if ( Scale < 0.1f )
						{
							_launched = false;
							_warping = false;
							_trooperDropped = false;
							Remove();
							return;
						}

						Scale -= 0.075f;
					}
					else
					{
						if ( _warpTime - 1.0f < Server.Globals.Time )
						{
							Server.Globals.MakeVectors( Angles );

							var vecStart = Origin + new Vector3( 0f, 0f, 1000f );
							var vecEnd = Origin + new Vector3( 0f, 0f, -1000f );

							var trace = Util.TraceLine( vecStart, vecEnd, IgnoreMonsters, this );

							_trooperDropped = true;

							Create( "monster_shocktrooper", trace.EndPos + new Vector3( 0f, 0f, 48f ), Angles, null );
						}
						else
						{
							Combat.RadiusDamage( Origin, this, this, 1000f, 128f, ClassNone, DamageAlwaysGib | DamageShock );
							CreateWarpBeams( 1 );
							CreateWarpBeams( -1 );
						}
					}
				}
				else
				{
					Velocity = Vector3.Zero;

					_warping = true;
					_warpTime = Server.Globals.Time + 3.0f;

					Sound.Emit( this, SoundChannel.Weapon, "debris/beamstart2.wav", 1f, Server.AttenuationNormal );
				}
			}
			else
			{
				Scale += 0.1f;
			}

			Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
			Server.WriteByte( TempEntity.ELight );
			Server.WriteShort( Index );
			Server.WriteCoord( Origin.x );
			Server.WriteCoord( Origin.y );
			Server.WriteCoord( Origin.z );
			Server.WriteCoord( 96.0f );
			Server.WriteByte( 207 );
			Server.WriteByte( 214 );
			Server.WriteByte( 0 );
			Server.WriteByte( 1 );
			Server.WriteCoord( 1.0f );
			Server.MessageEnd();
		}
		else
		{
			Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
			Server.WriteByte( TempEntity.ELight );
			Server.WriteShort( Index );
			Server.WriteCoord( Origin.x );
			Server.WriteCoord( Origin.y );
			Server.WriteCoord( Origin.z );
			Server.WriteCoord( 96.0f );
			Server.WriteByte( 207 );
			Server.WriteByte( 0 );
			Server.WriteByte( 214 );
			Server.WriteByte( 1 );
			Server.WriteCoord( 1.0f );
			Server.MessageEnd();
		}

		Frame += frames;

		if ( Frame > _maxFrame && _maxFrame > 0f )
			Frame %= _maxFrame;
	}

	public void TurnOn()
	{
		Effects = 0;

		if ( (FrameRate != 0f && _maxFrame > 1.0f) || (SpawnFlags & 2) != 0 )
		{
			SetThink( GeneWormSpawnThink );
			NextThink = Server.Globals.Time;
			_lastTime = Server.Globals.Time;
		}

		Frame = 0f;
	}

	public static COFGeneWormSpawn GeneWormSpawnCreate( Vector3 origin )
	{
		var spawn = Server.Current.CreateEntity<COFGeneWormSpawn>();

		spawn.Spawn();

		spawn.SetOrigin( origin );
		spawn.ClassName = "env_genewormspawn";
		spawn.Solid = Solid.Not;
		spawn.MoveType = MoveType.None;
		spawn.Effects = 0;

		spawn.TurnOn();

		return spawn;
	}

	public void LaunchSpawn( Vector3 origin, Vector3 aim, int nSpeed, BaseEntity owner, float birthTime )
	{
		MoveType = MoveType.Fly;

		Angles = owner.Angles;
		Owner = owner;
		Velocity = aim * (float)nSpeed;

		Speed = nSpeed;
		Skin = 0;
		Body = 0;
		AimEntity = null;
		MoveType = MoveType.Fly;

		SetModel( "sprites/tele1.spr" );

		_maxFrame = Server.ModelFrames( ModelIndex ) - 1;

		Frame = 0f;

		SetOrigin( origin );

		SetTouch( GeneWormSpawnTouch );
		_launched = true;
		_birthTime = birthTime + Server.Globals.Time;
	}

	public void CreateWarpBeams( int side )
	{
		var flDist = 1.0f;

		if ( _iBeams >= GeneWormSpawnBeamCount )
			return;

		Util.MakeAimVectors( Angles, Server.Globals );

		var globals = Server.Globals;
		var vecSrc = Origin + (globals.Up * 36f) + (globals.Right * (side * 16f)) + (globals.Forward * 32f);

		Trace trace = default;

		for ( var i = 0; i < 3; i++ )
		{
			var vecAim = (globals.Right * (side * Server.RandomFloat( 0f, 1f ))) + (globals.Up * Server.RandomFloat( -1f, 1f ));
			var trace1 = Util.TraceLine( vecSrc, vecSrc + (vecAim * 512f), DontIgnoreMonsters, this );

			if ( flDist > trace1.Fraction )
			{
				trace = trace1;
				flDist = trace.Fraction;
			}
		}

		// Couldn't find anything close enough
		if ( flDist == 1.0f )
			return;

		var beam = Beam.BeamCreate( Server, "sprites/lgtning.spr", 30 );
		_beams[_iBeams] = beam;

		if ( beam is null )
			return;

		if ( trace.Ent is BaseEntity hit && hit.DamageMode != DamageNo )
		{
			beam.EntsInit( hit.Index, Index );
			beam.SetColor( 255, 255, 0 );
			beam.SetBrightness( 255 );
			beam.SetNoise( 20 );
		}
		else
		{
			beam.PointEntInit( trace.EndPos, Index );
			beam.SetColor( 255, 255, 0 );
			beam.SetBrightness( 192 );
			beam.SetNoise( 80 );
		}

		beam.SetThink( beam.SubRemove );
		beam.NextThink = Server.Globals.Time + 1f;

		++_iBeams;
	}
}

[LinkEntityToClass( "monster_geneworm" )]
public class COFGeneWorm : BaseMonster
{
	private const int AeSpitStart = 0;
	private const int AeLaunchSpawn = 2;
	private const int AeSlashLeftOn = 3;
	private const int AeSlashLeftOff = 4;
	private const int AeSlashRightOn = 5;
	private const int AeSlashRightOff = 6;
	private const int AeSlashCenterOn = 7;
	private const int AeSlashCenterOff = 8;
	private const int AeHitWall = 9;

	private const int WaterLevelHead = 3;

	private const string SpitSoundStart = "geneworm/geneworm_shot_in_eye.wav";
	private const string PainSound3 = "geneworm/geneworm_final_pain3.wav";
	private const string PainSound1 = "geneworm/geneworm_final_pain1.wav";
	private const string PainSound2 = "geneworm/geneworm_final_pain2.wav";
	private const string PainSound4 = "geneworm/geneworm_final_pain4.wav";
	private const string DeathSoundName = "geneworm/geneworm_death.wav";
	private const string EntrySoundName = "geneworm/geneworm_entry.wav";
	private const string BeamAttackSound = "geneworm/geneworm_beam_attack.wav";
	private const string AttackMountedGunSound = "geneworm/geneworm_attack_mounted_gun.wav";
	private const string AttackMountedRocketSound = "geneworm/geneworm_attack_mounted_rocket.wav";
	private const string BigAttackForwardSound = "geneworm/geneworm_big_attack_forward.wav";

	private static readonly string[] IdleSounds =
	[
		"geneworm/geneworm_idle1.wav",
		"geneworm/geneworm_idle2.wav",
		"geneworm/geneworm_idle3.wav",
		"geneworm/geneworm_idle4.wav"
	];

	private static readonly string[] SpawnSounds =
	[
		"debris/beamstart7.wav"
	];

	[Save( FieldType.Time )]
	private float _nextPainSound;
	[Save( FieldType.PositionVector )]
	private Vector3 _posTarget;
	[Save( FieldType.Time )]
	private float _lastSeen;
	[Save( FieldType.Time )]
	private float _prevSeen;

	[Save( FieldType.ClassPtr )]
	private COFGeneWormCloud _pCloud;

	[Save( FieldType.Integer )]
	private int _iWasHit;
	[Save( FieldType.Float )]
	private float _takeHitTime;
	[Save( FieldType.Float )]
	private float _hitTime;
	[Save( FieldType.Float )]
	private float _nextMeleeTime;
	[Save( FieldType.Float )]
	private float _nextRangeTime;

	[Save( FieldType.Boolean )]
	private bool _fRightEyeHit;
	[Save( FieldType.Boolean )]
	private bool _fLeftEyeHit;
	[Save( FieldType.Boolean )]
	private bool _fGetMad;

	[Save( FieldType.Boolean )]
	private bool _fOrificeHit;
	[Save( FieldType.Float )]
	private float _orificeOpenTime;
	[Save( FieldType.ClassPtr )]
	private COFGeneWormSpawn _orificeGlow;

	[Save( FieldType.Boolean )]
	private bool _fSpawningTrooper;
	[Save( FieldType.Float )]
	private float _spawnTrooperTime;

	[Save( FieldType.Integer )]
	private int _iHitTimes;
	[Save( FieldType.Integer )]
	private int _iMaxHitTimes;

	[Save( FieldType.Boolean )]
	private bool _fSpitting;
	[Save( FieldType.Time )]
	private float _spitStartTime;

	[Save( FieldType.Boolean )]
	private bool _fActivated;
	[Save( FieldType.Time )]
	private float _deathStart;
	[Save( FieldType.Boolean )]
	private bool _fHasEntered;

	[Save( FieldType.Float )]
	private float _madDelayTime;

	public static int GeneWormSpitSprite { get; private set; }

	public override int Classify() => ClassAlienMonster;

	public override int BloodColor => BloodColorGreen;

	// Don't gib ever
	public override void GibMonster()
	{
	}

	public override void SetObjectCollisionBox()
	{
		AbsMin = Origin + new Vector3( -436.67f, -720.49f, -331.74f );
		AbsMax = Origin + new Vector3( 425.29f, 164.85f, 355.68f );
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/geneworm.mdl" );
		Server.PrecacheModel( "sprites/lgtning.spr" );
		Server.PrecacheModel( "sprites/tele1.spr" );
		Server.PrecacheModel( "sprites/bigspit.spr" );
		Server.PrecacheModel( "sprites/boss_glow.spr" );

		GeneWormSpitSprite = Server.PrecacheModel( "sprites/tinyspit.spr" );

		Server.PrecacheModel( "sprites/xbeam3.spr" );

		Util.PrecacheOther( "monster_shocktrooper" );

		Server.PrecacheSound( "bullchicken/bc_acid1.wav" );
		Server.PrecacheSound( "bullchicken/bc_spithit1.wav" );
		Server.PrecacheSound( "bullchicken/bc_spithit2.wav" );

		PrecacheSounds( IdleSounds );
		PrecacheSounds( SpawnSounds );

		Server.PrecacheSound( "debris/beamstart7.wav" );
		Server.PrecacheSound( "debris/beamstart2.wav" );

		Server.PrecacheModel( "sprites/xspark4.spr" );
		Server.PrecacheModel( "sprites/ballsmoke.spr" );

		Server.PrecacheSound( "geneworm/geneworm_attack_mounted_gun.wav" );
		Server.PrecacheSound( "geneworm/geneworm_attack_mounted_rocket.wav" );

		Server.PrecacheSound( "geneworm/geneworm_beam_attack.wav" );
		Server.PrecacheSound( "geneworm/geneworm_big_attack_forward.wav" );

		Server.PrecacheSound( "geneworm/geneworm_death.wav" );

		Server.PrecacheSound( "geneworm/geneworm_final_pain1.wav" );
		Server.PrecacheSound( "geneworm/geneworm_final_pain2.wav" );
		Server.PrecacheSound( "geneworm/geneworm_final_pain3.wav" );
		Server.PrecacheSound( "geneworm/geneworm_final_pain4.wav" );
		Server.PrecacheSound( "geneworm/geneworm_shot_in_eye.wav" );

		Server.PrecacheSound( "geneworm/geneworm_entry.wav" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Fly;
		Solid = Solid.Not;

		SetModel( "models/geneworm.mdl" );

		SetSize( new Vector3( -436.67f, -720.49f, -331.74f ), new Vector3( 425.29f, 164.85f, 355.68f ) );

		SetOrigin( Origin );

		EntityFlags |= EntityFlags.Monster;
		DamageMode = DamageAim;

		Effects = 0;

		MaxHealth = Health = HalfLifeDll.SkillData.GeneWormHealth;

		ViewOffset = new Vector3( 0f, 0f, 300f );

		MonsterBloodColor = BloodColorGreen;
		FieldOfView = 0.5f;

		SetThink( StartupThink );
		NextThink = Server.Globals.Time + 0.1f;

		_iWasHit = 0;
		_fRightEyeHit = false;
		_fLeftEyeHit = false;

		_takeHitTime = 0f;
		_hitTime = 0f;

		_fGetMad = false;
		_fOrificeHit = false;

		_orificeOpenTime = _spawnTrooperTime = Server.Globals.Time;

		_iHitTimes = 0;

		MonsterState = MonsterState.Idle;

		_pCloud = null;

		_iMaxHitTimes = 4;

		DeadFlag = DeadNo;

		_fSpitting = false;
		_fActivated = false;

		_spitStartTime = Server.Globals.Time;

		SetOrigin( Origin );

		RenderMode = RenderMode.TransTexture;

		_fHasEntered = false;

		_madDelayTime = Server.Globals.Time;
	}

	public void StartupThink()
	{
		var vecEyePos = Server.GetAttachment( this, 0 );

		ViewOffset = vecEyePos - Origin;

		_nextMeleeTime = Server.Globals.Time;
		_nextRangeTime = Server.Globals.Time;

		Sequence = LookupSequence( "entry" );

		Frame = 0f;

		SetThink( HuntThink );
		SetUse( CommandUse );

		NextThink = Server.Globals.Time + 0.1f;

		SetTouch( HitTouch );
	}

	public void HuntThink()
	{
		var globals = Server.Globals;

		NextThink = globals.Time + 0.1f;

		if ( !_fActivated )
			return;

		DispatchAnimEvents();
		StudioFrameAdvance();

		UpdateShockEffect();

		if ( RenderMode == RenderMode.TransTexture )
		{
			if ( RenderAmt < 248.0f )
			{
				RenderAmt += 3.0f;
			}
			else
			{
				RenderAmt = 255f;
				RenderMode = RenderMode.Normal;
				RenderFx = RenderFx.None;
			}
		}

		if ( _iWasHit == 2 )
		{
			ClearShockEffect();

			SetThink( DyingThink );
			SequenceFinished = true;
			return;
		}

		if ( _iWasHit != 1 )
		{
			if ( SequenceFinished )
			{
				var oldSequence = Sequence;

				if ( !_fHasEntered )
					_fHasEntered = true;

				NextActivity();

				if ( !SequenceLoops || oldSequence != Sequence )
				{
					Frame = 0f;
					ResetSequenceInfo();
				}
			}
		}
		else
		{
			var dir = 1;

			if ( _pCloud is not null )
			{
				_pCloud.Remove();
				_pCloud = null;
			}

			if ( _fSpitting )
				_fSpitting = false;

			if ( !_fRightEyeHit )
			{
				Sequence = FindTransition( Sequence, LookupSequence( "eyepain1" ), ref dir );
				Sound.Emit( this, SoundChannel.Voice, SpitSoundStart, 1f, 0.1f );
			}
			else if ( !_fLeftEyeHit )
			{
				Sequence = FindTransition( Sequence, LookupSequence( "eyepain2" ), ref dir );
				Sound.Emit( this, SoundChannel.Voice, SpitSoundStart, 1f, 0.1f );
			}
			else if ( _fOrificeHit )
			{
				Sequence = FindTransition( Sequence, LookupSequence( "bigpain3" ), ref dir );
				Sound.Emit( this, SoundChannel.Voice, PainSound3, 1f, 0.1f );
			}
			else
			{
				Sequence = FindTransition( Sequence, LookupSequence( "bigpain1" ), ref dir );
				Sound.Emit( this, SoundChannel.Voice, PainSound1, 1f, 0.1f );

				var vecOrigin = Server.GetAttachment( this, 1 );

				_orificeGlow = COFGeneWormSpawn.GeneWormSpawnCreate( vecOrigin );

				_orificeGlow.RenderMode = RenderMode.TransAdd;
				_orificeGlow.RenderColor = new Vector3( 255f, 255f, 255f );
				_orificeGlow.RenderAmt = 255f;
				_orificeGlow.RenderFx = RenderFx.NoDissipation;

				_orificeGlow.Scale = 0.95f;
				_orificeGlow.FrameRate = 10f;

				_orificeGlow.TurnOn();
			}

			if ( dir <= 0 )
				Frame = 255f;
			else
				Frame = 0f;

			ResetSequenceInfo();

			_iWasHit = 0;
		}

		if ( !_fRightEyeHit )
		{
			var vecOrigin = Server.GetAttachment( this, 2 );

			Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
			Server.WriteByte( TempEntity.ELight );
			Server.WriteShort( Index | (3 << 12) );
			Server.WriteCoord( vecOrigin.x );
			Server.WriteCoord( vecOrigin.y );
			Server.WriteCoord( vecOrigin.z );
			Server.WriteCoord( 48.0f );
			Server.WriteByte( 128 );
			Server.WriteByte( 255 );
			Server.WriteByte( 128 );
			Server.WriteByte( 1 );
			Server.WriteCoord( 2f );
			Server.MessageEnd();
		}

		if ( !_fLeftEyeHit )
		{
			var vecOrigin = Server.GetAttachment( this, 3 );

			Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
			Server.WriteByte( TempEntity.ELight );
			Server.WriteShort( Index | (4 << 12) );
			Server.WriteCoord( vecOrigin.x );
			Server.WriteCoord( vecOrigin.y );
			Server.WriteCoord( vecOrigin.z );
			Server.WriteCoord( 48.0f );
			Server.WriteByte( 128 );
			Server.WriteByte( 255 );
			Server.WriteByte( 128 );
			Server.WriteByte( 1 );
			Server.WriteCoord( 1f );
			Server.MessageEnd();
		}

		if ( _orificeGlow is not null )
		{
			// Keep the glow in place relative to the orifice
			Server.SetOrigin( _orificeGlow, Server.GetAttachment( this, 1 ) );
		}

		if ( EnemyEntity is not null )
		{
			if ( IsVisible( EnemyEntity ) )
			{
				if ( globals.Time - 5.0f > _lastSeen )
					_prevSeen = globals.Time;

				_lastSeen = globals.Time;

				_posTarget = EnemyEntity.Origin;
				_posTarget.z += 24.0f;
			}

			TrackHead();
		}
		else
		{
			// Look forward
			SetBoneController( 0, 0f );
		}

		if ( _fSpitting )
		{
			if ( globals.Time - _spitStartTime <= 2.0f )
			{
				var vecOrigin = Server.GetAttachment( this, 0 );

				_pCloud = COFGeneWormCloud.GeneWormCloudCreate( vecOrigin );

				if ( EnemyEntity is not null )
				{
					// This all looks like sprite code, but the cloud class doesn't inherit from it
					// Could be it originally cast to sprite to use the helper methods
					_pCloud.RenderMode = RenderMode.Glow;
					_pCloud.RenderColor = new Vector3( 255f, 255f, 255f );
					_pCloud.RenderAmt = 255f;
					_pCloud.RenderFx = RenderFx.NoDissipation;

					_pCloud.RenderColor = new Vector3( 0f, 255f, 0f );

					_pCloud.Skin = Index;
					_pCloud.Body = 1;
					_pCloud.AimEntity = this;
					_pCloud.MoveType = MoveType.Follow;

					_pCloud.Scale = 0.5f;
					_pCloud.FrameRate = 10f;

					_pCloud.TurnOn();

					_pCloud.LaunchCloud(
						vecOrigin,
						Util.Normalize( EnemyEntity.Origin + EnemyEntity.ViewOffset - vecOrigin ) + new Vector3( 0f, 0f, Server.RandomFloat( -0.01f, 0.01f ) ),
						1000,
						this,
						35f );

					_pCloud = null;
				}
			}
			else
			{
				_fSpitting = false;
			}
		}
	}

	public void DyingThink()
	{
		var globals = Server.Globals;

		NextThink = globals.Time + 0.1f;

		DispatchAnimEvents();
		StudioFrameAdvance();

		if ( SequenceFinished && DeadFlag == DeadDying )
		{
			Remove();
			return;
		}

		if ( DeadFlag == DeadNo )
		{
			DeadFlag = DeadDying;

			Frame = 0f;

			// Note: bugged in vanilla, variable is not initialized and causes the ending sequence to break
			var dir = 0;

			Sequence = FindTransition( Sequence, LookupSequence( "death" ), ref dir );

			if ( dir > 0 )
				Frame = 255f;
			else
				Frame = 0f;

			RenderFx = RenderFx.None;
			RenderMode = RenderMode.TransTexture;

			RenderAmt = 255f;

			ResetSequenceInfo();

			Sound.Emit( this, SoundChannel.Voice, DeathSoundName, 1f, 0.1f );

			_deathStart = globals.Time;

			FireTargets( "GeneWormDead", this, this, UseType.Toggle, 0f );

			BaseEntity trooper = null;

			while ( (trooper = Util.FindEntityByClassname( trooper, "monster_shocktrooper" )) is not null )
			{
				trooper.SetThink( trooper.SubFadeOut );
				trooper.NextThink = globals.Time + 0.1f;
			}

			BaseEntity roach = null;

			while ( (roach = Util.FindEntityByClassname( roach, "monster_shockroach" )) is not null )
			{
				roach.SetThink( roach.SubFadeOut );
				roach.NextThink = globals.Time + 0.1f;
			}
		}

		if ( globals.Time - _deathStart >= 15f )
		{
			if ( Util.FindEntityByClassname( null, "player" ) is { } player )
			{
				// Teleport the player to the end script
				// TODO: this really shouldn't be hardcoded
				BaseEntity teleport = null;

				while ( (teleport = Util.FindEntityByTargetname( teleport, "GeneWormTeleport" )) is not null )
				{
					teleport.Touch( player );
					Util.Alert( AlertType.Console, "Touching Target GeneWormTeleport\n" );
				}

				FireTargets( "GeneWormTeleport", player, player, UseType.On, 1f );
			}

			_deathStart = globals.Time + 999f;
		}

		if ( DeadFlag == DeadDying )
			RenderAmt -= 1f;

		if ( _pCloud is not null )
		{
			_pCloud.Remove();
			_pCloud = null;
		}

		if ( _orificeGlow is not null )
		{
			_orificeGlow.Remove();
			_orificeGlow = null;
		}
	}

	public void NullThink()
	{
		StudioFrameAdvance();
		NextThink = Server.Globals.Time + 0.5f;
	}

	public void HitTouch( BaseEntity other )
	{
		var trace = Server.Globals.Trace;

		if ( other.ModelIndex != ModelIndex && _hitTime <= Server.Globals.Time && trace.Ent is not null && ModelIndex == trace.Ent.ModelIndex )
		{
			_hitTime = Server.Globals.Time + 0.5f;

			// Apply damage to the toucher based on what was hit
			switch ( trace.HitGroup )
			{
				case 1:
					other.TakeDamage( this, this, 10f, DamageCrush | DamageSlash );
					break;

				case 2:
					other.TakeDamage( this, this, 15f, DamageCrush | DamageSlash );
					break;

				case 3:
					other.TakeDamage( this, this, 20f, DamageCrush | DamageSlash );
					break;

				default:
					other.TakeDamage( this, this, other.Health, DamageCrush | DamageSlash );
					break;
			}

			other.PunchAngle = other.PunchAngle with { z = 15f };

			// TODO: maybe determine direction of velocity to apply?
			other.Velocity += new Vector3( 0f, 0f, 200f );

			other.EntityFlags &= ~EntityFlags.OnGround;
		}
	}

	public void CommandUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		if ( useType == UseType.Toggle && !_fActivated )
		{
			Sequence = LookupSequence( "entry" );

			Frame = 0f;

			ResetSequenceInfo();

			RenderAmt = 0f;

			RenderMode = RenderMode.TransTexture;
			RenderFx = RenderFx.None;

			_fActivated = true;

			Solid = Solid.BBox;

			SetOrigin( Origin );
			Sound.Emit( this, SoundChannel.Voice, EntrySoundName, 1f, 0.1f );
		}
	}

	private void NextActivity()
	{
		var globals = Server.Globals;

		Util.MakeAimVectors( Angles, globals );

		if ( EnemyEntity is not null )
		{
			if ( !EnemyEntity.IsAlive )
				EnemyEntity = null;
		}

		if ( globals.Time > _lastSeen + 15.0f && EnemyEntity is not null && MathLib.Length2D( Origin - EnemyEntity.Origin ) > 700.0f )
			EnemyEntity = null;

		if ( EnemyEntity is null )
		{
			Look( 4096 );
			EnemyEntity = BestVisibleEnemy();
		}

		if ( _fGetMad )
		{
			Sequence = LookupSequence( "mad" );
			_fGetMad = false;
			return;
		}

		if ( _fRightEyeHit && _fLeftEyeHit )
		{
			if ( globals.Time <= _orificeOpenTime && !_fOrificeHit )
			{
				Sequence = LookupSequence( "bigpain2" );
				Sound.Emit( this, SoundChannel.Voice, PainSound2, 1f, 0.1f );
				return;
			}

			_orificeOpenTime = globals.Time;

			if ( !_fSpawningTrooper )
			{
				Sequence = LookupSequence( "bigpain4" );
				Sound.Emit( this, SoundChannel.Voice, PainSound4, 1f, 0.1f );
				_fSpawningTrooper = true;
				return;
			}

			_fLeftEyeHit = false;
			_fRightEyeHit = false;
			_fOrificeHit = false;
			Skin = 0;
			_fSpawningTrooper = false;
		}

		if ( EnemyEntity is not null )
		{
			if ( ClawAttack() )
				return;

			if ( _iHitTimes > 1 && globals.Time > _madDelayTime && Server.RandomLong( 0, _iMaxHitTimes - _iHitTimes ) == 0 && EnemyEntity is not null && IsVisible( EnemyEntity ) )
			{
				Sequence = LookupSequence( "mad" );
				_madDelayTime = globals.Time + 15.0f;
				return;
			}
		}

		switch ( _iHitTimes )
		{
			case 0:
				Sequence = LookupSequence( "idlepain" );
				break;

			case 1:
				Sequence = LookupSequence( "idlepain2" );
				break;

			case 2:
				Sequence = LookupSequence( "idlepain3" );
				break;

			default:
				break;
		}

		Sound.EmitDyn( this, SoundChannel.Body, RandomSound( IdleSounds ), 1f, 0.1f, 0, Server.RandomLong( -5, 5 ) + 100 );
	}

	private bool ClawAttack()
	{
		if ( EnemyEntity is not { } enemy )
			return false;

		if ( _nextMeleeTime <= Server.Globals.Time )
		{
			_posTarget = enemy.Origin;

			if ( IsVisible( _posTarget ) )
			{
				var targetAngle = MathLib.VectorAngles( Util.Normalize( _posTarget - Origin ) );

				var yawDelta = Util.AngleDiff( targetAngle.y, Angles.y );

				if ( Server.Globals.Time > _nextRangeTime )
				{
					// TODO: never used?
					_ = Server.GetAttachment( this, 0 );

					if ( yawDelta >= 10.0f )
						Sequence = LookupSequence( "dattack2" );
					else if ( yawDelta > -10.0f )
						Sequence = LookupSequence( "dattack1" );
					else
						Sequence = LookupSequence( "dattack3" );

					Sound.Emit( this, SoundChannel.Voice, BeamAttackSound, 1f, 0.1f );

					_nextRangeTime = Server.RandomFloat( 10f, 15f ) + Server.Globals.Time;

					_nextMeleeTime = Server.RandomFloat( 3f, 5f ) + Server.Globals.Time;
					return true;
				}

				if ( MathLib.Length2D( Origin - enemy.Origin ) < 1280f )
				{
					if ( _posTarget.z <= Origin.z )
					{
						Sequence = LookupSequence( "melee3" );
					}
					else if ( yawDelta >= 10.0f )
					{
						Sequence = LookupSequence( "melee1" );
						Sound.Emit( this, SoundChannel.Voice, AttackMountedRocketSound, 1f, 0.1f );
					}
					else if ( yawDelta > -2.0f )
					{
						Sequence = LookupSequence( "melee3" );
						Sound.Emit( this, SoundChannel.Voice, BigAttackForwardSound, 1f, 0.1f );
					}
					else
					{
						Sequence = LookupSequence( "melee2" );
						Sound.Emit( this, SoundChannel.Voice, AttackMountedGunSound, 1f, 0.1f );
					}

					_nextMeleeTime = Server.RandomFloat( 3f, 5f ) + Server.Globals.Time;
					return true;
				}
			}
		}

		return false;
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		// Never actually die
		if ( damage >= Health )
			Health = 1f;
		else
			Health -= damage;

		return true;
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		var isLaser = attacker is not null && attacker.ClassName == "env_laser";

		if ( trace.HitGroup != 4 && trace.HitGroup != 5 && trace.HitGroup != 6 )
		{
			if ( DamageTime != Server.Globals.Time || Server.RandomLong( 0, 10 ) <= 0 )
			{
				if ( isLaser )
					Util.Sparks( trace.EndPos );
				else if ( (damageType & DamageBullet) != 0 )
					Util.Ricochet( trace.EndPos, Server.RandomFloat( 1f, 2f ) );

				DamageTime = Server.Globals.Time;
			}

			return;
		}

		if ( Server.Globals.Time <= _takeHitTime )
			return;

		var skipChecks = false;

		if ( !isLaser )
		{
			if ( trace.HitGroup != 6 )
			{
				if ( Server.Globals.Time != DamageTime || Server.RandomLong( 0, 10 ) <= 0 )
				{
					if ( (damageType & DamageBullet) != 0 )
						Util.Ricochet( trace.EndPos, Server.RandomFloat( 1f, 2f ) );

					DamageTime = Server.Globals.Time;
				}

				return;
			}

			skipChecks = true;
		}

		if ( !skipChecks )
		{
			if ( !_fHasEntered )
			{
				Util.Sparks( trace.EndPos );
				return;
			}

			if ( (_fLeftEyeHit && _fRightEyeHit) || _fGetMad )
				return;
		}

		switch ( trace.HitGroup )
		{
			case 4:
				if ( !_fLeftEyeHit && attacker is not null && attacker.TargetName == "left_eye_laser" )
				{
					_fLeftEyeHit = true;

					if ( _fRightEyeHit )
					{
						Skin = 3;
						_orificeOpenTime = Server.Globals.Time + 20.0f;
					}
					else
					{
						Skin = 1;
						_fGetMad = true;
					}

					_iWasHit = 1;

					if ( BloodColor != DontBleed )
					{
						Combat.SpawnBlood( trace.EndPos - (direction * 4f), BloodColor, 300f );
						TraceBleed( damage, direction, trace, damageType );
					}

					return;
				}

				Util.Sparks( trace.EndPos );
				break;

			case 5:
				if ( !_fRightEyeHit && attacker is not null && attacker.TargetName == "right_eye_laser" )
				{
					_fRightEyeHit = true;

					if ( _fLeftEyeHit )
					{
						Skin = 3;
						_orificeOpenTime = Server.Globals.Time + 20.0f;
					}
					else
					{
						_fGetMad = true;
						Skin = 2;
					}

					_iWasHit = 1;

					if ( BloodColor != DontBleed )
					{
						Combat.SpawnBlood( trace.EndPos - (direction * 4f), BloodColor, 300f );
						TraceBleed( damage, direction, trace, damageType );
					}

					return;
				}

				Util.Sparks( trace.EndPos );
				break;

			case 6:
				if ( _orificeOpenTime > Server.Globals.Time && !_fOrificeHit )
				{
					Health -= damage;

					if ( Health <= 0f )
					{
						_fOrificeHit = true;

						Util.BloodDecalTrace( trace, BloodColor );

						++_iHitTimes;

						if ( _iHitTimes >= _iMaxHitTimes )
							_iWasHit = 2;
						else
							_iWasHit = 1;

						Health = HalfLifeDll.SkillData.GeneWormHealth;
					}
				}
				break;

			default:
				break;
		}
	}

	public override bool IsVisible( BaseEntity entity )
	{
		if ( (entity.EntityFlags & EntityFlags.NoTarget) == 0 )
		{
			if ( (WaterLevel != WaterLevelHead && entity.WaterLevel != WaterLevelHead) || entity.WaterLevel != 0 )
				return IsVisible( entity.EyePosition );
		}

		return false;
	}

	public override bool IsVisible( Vector3 vecOrigin )
	{
		var vecLookerOrigin = Server.GetAttachment( this, 0 );

		var trace = Util.TraceLine( vecLookerOrigin, vecOrigin, IgnoreMonsters | IgnoreGlass, this );

		return trace.Fraction == 1.0f;
	}

	private void FireHurtTargets( string targetName, BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		if ( targetName is null )
			return;

		Util.Alert( AlertType.AiConsole, $"Firing: ({targetName})\n" );

		BaseEntity target = null;

		while ( (target = Util.FindEntityByTargetname( target, targetName )) is not null )
		{
			// Fire only those targets that were toggled by the last hurt event
			if ( useType == UseType.Off && target.Solid == Solid.Not )
				continue;

			if ( useType == UseType.On && target.Solid == Solid.Trigger )
				continue;

			if ( (target.EntityFlags & EntityFlags.KillMe) != 0 ) // Don't use dying ents
				continue;

			Util.Alert( AlertType.AiConsole, $"Found: {target.ClassName}, firing ({targetName})\n" );
			target.Use( activator, caller, useType, value );
		}
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case AeSpitStart:
				_fSpitting = true;
				_spitStartTime = Server.Globals.Time;
				break;

			case AeLaunchSpawn:
				if ( _orificeGlow is not null )
				{
					var vecPos = Server.GetAttachment( this, 1 );
					Server.Globals.MakeVectors( Angles );

					Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( SpawnSounds ), 1f, 0.1f, 0, Server.RandomLong( -5, 5 ) + 100 );

					_orificeGlow.LaunchSpawn( vecPos, Server.Globals.Forward, Server.RandomLong( 0, 50 ) + 300, this, 2f );

					_orificeGlow = null;
				}
				break;

			case AeSlashLeftOn:
				FireHurtTargets( "GeneWormLeftSlash", this, this, UseType.On, 0f );
				break;

			case AeSlashLeftOff:
				FireHurtTargets( "GeneWormLeftSlash", this, this, UseType.Off, 0f );
				break;

			case AeSlashRightOn:
				FireHurtTargets( "GeneWormRightSlash", this, this, UseType.On, 0f );
				break;

			case AeSlashRightOff:
				FireHurtTargets( "GeneWormRightSlash", this, this, UseType.Off, 0f );
				break;

			case AeSlashCenterOn:
				FireHurtTargets( "GeneWormCenterSlash", this, this, UseType.On, 0f );
				break;

			case AeSlashCenterOff:
				FireHurtTargets( "GeneWormCenterSlash", this, this, UseType.Off, 0f );
				break;

			case AeHitWall:
				FireTargets( "GeneWormWallHit", this, this, UseType.Toggle, 0f );
				Util.ScreenShake( Origin, 24f, 3f, 5f, 2048f );
				break;

			default:
				break;
		}
	}

	private void TrackHead()
	{
		var vecMouthPos = Server.GetAttachment( this, 0 );

		var angles = MathLib.VectorAngles( Util.Normalize( _posTarget - vecMouthPos ) );

		var yawDelta = Util.AngleDiff( angles.y, Angles.y );

		var yawAngle = Math.Clamp( yawDelta, -30f, 30f );

		SetBoneController( 0, yawAngle );
	}

	private void SpewCloud()
	{
		// Not much to do here, probably never finished
		Server.Globals.MakeVectors( Angles );
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		base.Killed( attacker, gib );
	}

	// CBaseMonster::UpdateShockEffect/ClearShockEffect are not present in the C# BaseMonster.
	// The gene worm never receives AddShockEffect in the SDK, so a no-op matches its behavior.
	private void UpdateShockEffect()
	{
	}

	private void ClearShockEffect()
	{
	}
}
