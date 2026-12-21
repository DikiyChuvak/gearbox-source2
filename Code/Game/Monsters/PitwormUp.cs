using System;
using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "monster_pitworm_up" )]
public class COFPitWormUp : BaseMonster
{
	private const int PitwormUpAeHitGround = 1;
	private const int PitwormUpAeShootBeam = 2;
	private const int PitwormUpAeLockYaw = 4;

	private const int NumLevels = 4;
	private const float EyeHeight = 300f;

	private static readonly float[] LevelHeights = [EyeHeight, EyeHeight, EyeHeight, EyeHeight + 50f];
	private static readonly string[] LevelNames = ["pw_tleveldead", "pw_tlevel1", "pw_tlevel2", "pw_tlevel3"];

	private const int AnimIdleLong = 0;
	private const int AnimIdleShort = 1;
	private const int AnimLevel2AttackCenter = 2;
	private const int AnimScream = 3;
	private const int AnimLevel1AttackCenter = 4;
	private const int AnimLevel2AttackLeft = 5;
	private const int AnimLevel1AttackRight = 6;
	private const int AnimLevel1AttackLeft = 7;
	private const int AnimRangeAttack = 8;
	private const int AnimLevel3Attack1 = 9;
	private const int AnimLevel3Attack2 = 10;
	private const int AnimFlinch1 = 11;
	private const int AnimFlinch2 = 12;
	private const int AnimDeath = 13;

	private static readonly string[] AttackSounds =
	[
		"zombie/claw_strike1.wav",
		"zombie/claw_strike2.wav",
		"zombie/claw_strike3.wav"
	];

	private static readonly string[] AttackVoiceSounds =
	[
		"pitworm/pit_worm_attack_swipe1.wav",
		"pitworm/pit_worm_attack_swipe2.wav",
		"pitworm/pit_worm_attack_swipe3.wav"
	];

	private static readonly string[] ShootSounds =
	[
		"debris/beamstart3.wav",
		"debris/beamstart8.wav"
	];

	private static readonly string[] PainSounds =
	[
		"pitworm/pit_worm_flinch1.wav",
		"pitworm/pit_worm_flinch2.wav"
	];

	private static readonly string[] HitGroundSounds =
	[
		"tentacle/te_strike1.wav",
		"tentacle/te_strike2.wav"
	];

	private static readonly string[] IdleSounds =
	[
		"pitworm/pit_worm_idle1.wav",
		"pitworm/pit_worm_idle2.wav",
		"pitworm/pit_worm_idle3.wav"
	];

	[Save( FieldType.Time )]
	private float _nextPainSound;
	[Save( FieldType.Vector )]
	private Vector3 _vecTarget;
	[Save( FieldType.PositionVector )]
	private Vector3 _posTarget;
	[Save( FieldType.Vector )]
	private Vector3 _vecDesired;
	[Save( FieldType.PositionVector )]
	private Vector3 _posDesired;

	[Save( FieldType.Float )]
	private float _offsetBeam;
	[Save( FieldType.PositionVector )]
	private Vector3 _posBeam;
	[Save( FieldType.Vector )]
	private Vector3 _vecBeam;
	[Save( FieldType.Vector )]
	private Vector3 _angleBeam;

	[Save( FieldType.Float )]
	private float _beamExpireTime;
	[Save( FieldType.Float )]
	private float _beamDir;

	[Save( FieldType.Float )]
	private float _torsoYaw;
	[Save( FieldType.Float )]
	private float _headYaw;
	[Save( FieldType.Float )]
	private float _headPitch;
	[Save( FieldType.Float )]
	private float _idealTorsoYaw;
	[Save( FieldType.Float )]
	private float _idealHeadYaw;
	[Save( FieldType.Float )]
	private float _idealHeadPitch;

	[Save( FieldType.Float )]
	private readonly float[] _levels = new float[NumLevels];
	[Save( FieldType.Float )]
	private readonly float[] _targetLevels = new float[NumLevels];

	[Save( FieldType.Time )]
	private float _lastSeen;
	[Save( FieldType.Time )]
	private float _prevSeen;

	[Save( FieldType.Integer )]
	private int _level;
	[Save( FieldType.Float )]
	private float _levelSpeed;

	[Save( FieldType.ClassPtr )]
	private Beam _beam;
	[Save( FieldType.ClassPtr )]
	private Sprite _sprite;

	[Save( FieldType.Boolean )]
	private bool _attacking;
	[Save( FieldType.Boolean )]
	private bool _lockHeight;
	[Save( FieldType.Boolean )]
	private bool _lockYaw;

	[Save( FieldType.Integer )]
	private int _wasHit;
	[Save( FieldType.Time )]
	private float _takeHitTime;
	[Save( FieldType.Time )]
	private float _hitTime;

	[Save( FieldType.Time )]
	private float _nextMeleeTime;
	[Save( FieldType.Time )]
	private float _nextRangeTime;
	[Save( FieldType.Time )]
	private float _deathStartTime;

	[Save( FieldType.Boolean )]
	private bool _firstSighting;
	[Save( FieldType.Boolean )]
	private bool _topLevelLocked;

	[Save( FieldType.Float )]
	private float _lastBlinkTime;
	[Save( FieldType.Float )]
	private float _lastBlinkInterval;
	[Save( FieldType.Float )]
	private float _lastEventTime;

	public override ObjectCaps ObjectCaps => default;

	public override int BloodColor => BloodColorGreen;

	public override int Classify() => ClassAlienMilitary;

	// Don't gib ever.
	public override void GibMonster()
	{
	}

	public override void SetObjectCollisionBox()
	{
		AbsMin = Origin + new Vector3( -400f, -400f, 0f );
		AbsMax = Origin + new Vector3( 400f, 400f, 850f );
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/pit_worm_up.mdl" );
		Server.PrecacheModel( "sprites/tele1.spr" );

		PrecacheSounds( AttackSounds );
		PrecacheSounds( AttackVoiceSounds );
		PrecacheSounds( ShootSounds );
		PrecacheSounds( PainSounds );
		PrecacheSounds( HitGroundSounds );
		PrecacheSounds( IdleSounds );

		Server.PrecacheSound( "debris/beamstart7.wav" );

		Server.PrecacheSound( "pitworm/clang1.wav" );
		Server.PrecacheSound( "pitworm/clang2.wav" );
		Server.PrecacheSound( "pitworm/clang3.wav" );

		Server.PrecacheSound( "pitworm/pit_worm_alert.wav" );

		Server.PrecacheSound( "pitworm/pit_worm_attack_eyeblast.wav" );
		Server.PrecacheSound( "pitworm/pit_worm_attack_eyeblast_impact.wav" );

		Server.PrecacheSound( "pitworm/pit_worm_attack_swipe1.wav" );
		Server.PrecacheSound( "pitworm/pit_worm_attack_swipe2.wav" );
		Server.PrecacheSound( "pitworm/pit_worm_attack_swipe3.wav" );

		Server.PrecacheSound( "pitworm/pit_worm_death.wav" );

		Server.PrecacheSound( "pitworm/pit_worm_flinch1.wav" );
		Server.PrecacheSound( "pitworm/pit_worm_flinch2.wav" );

		Server.PrecacheModel( "models/pit_worm_gibs.mdl" );

		Util.PrecacheOther( "pitworm_gib" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Fly;
		Solid = Solid.BBox;

		SetModel( "models/pit_worm_up.mdl" );

		SetSize( new Vector3( -32f, -32f, 0f ), new Vector3( 32f, 32f, 64f ) );

		SetOrigin( Origin );

		EntityFlags |= EntityFlags.Monster;
		DamageMode = DamageAim;

		Health = HalfLifeDll.SkillData.PitWormHealth;
		MaxHealth = Health;

		ViewOffset = new Vector3( 0f, 0f, EyeHeight );

		MonsterBloodColor = BloodColorGreen;
		FieldOfView = 0.5f;

		Sequence = 0;

		// Force interpolation on (m_EFlags |= EFLAG_SLERP): the full-pack builder
		// automatically sets EFlagSlerp for stationary animated entities.
		ResetSequenceInfo();

		_torsoYaw = 0f;
		_headYaw = 0f;
		_headPitch = 0f;
		_idealTorsoYaw = 0f;
		_idealHeadYaw = 0f;
		_idealHeadPitch = 0f;

		InitBoneControllers();

		SetThink( StartupThink );
		SetTouch( HitTouch );

		NextThink = Server.Globals.Time + 0.1f;

		_vecDesired = new Vector3( 1f, 0f, 0f );

		_posDesired = Origin;

		_attacking = false;
		_lockHeight = false;
		_firstSighting = false;

		_beamExpireTime = Server.Globals.Time;

		_level = 0;
		_lockYaw = false;
		_wasHit = 0;

		_takeHitTime = 0f;
		_hitTime = 0f;
		_levelSpeed = 10f;

		_topLevelLocked = false;
		_lastBlinkTime = Server.Globals.Time;
		_lastBlinkInterval = Server.Globals.Time;
		_lastEventTime = Server.Globals.Time;

		for ( var i = 0; i < NumLevels; ++i )
			_levels[i] = Origin.z - LevelHeights[i];

		for ( var i = 0; i < NumLevels; ++i )
			_targetLevels[i] = Origin.z;

		_beam = null;
	}

	public void StartupThink()
	{
		for ( var i = 0; i < NumLevels; ++i )
		{
			var target = Util.FindEntityByTargetname( null, LevelNames[i] );

			if ( target is not null )
			{
				Util.Alert( AlertType.Console, $"level {i} node set\n" );
				_targetLevels[i] = target.Origin.z;
				_levels[i] = target.Origin.z - LevelHeights[i];
			}
		}

		if ( !string.IsNullOrEmpty( Target ) )
		{
			var targetName = Target;

			if ( !_topLevelLocked && string.Equals( "pw_level3", targetName, StringComparison.OrdinalIgnoreCase ) )
				_level = 3;
			else if ( string.Equals( "pw_level2", targetName, StringComparison.OrdinalIgnoreCase ) )
				_level = 2;
			else if ( string.Equals( "pw_level1", targetName, StringComparison.OrdinalIgnoreCase ) )
				_level = 1;
			else if ( string.Equals( "pw_leveldead", targetName, StringComparison.OrdinalIgnoreCase ) )
				_level = 0;

			_posDesired.z = _levels[_level];
		}

		var eyePos = Server.GetAttachment( this, 0 );

		ViewOffset = eyePos - Origin;

		_nextMeleeTime = Server.Globals.Time;

		SetThink( HuntThink );
		SetUse( CommandUse );

		_nextRangeTime = Server.Globals.Time;

		NextThink = Server.Globals.Time + 0.1f;
	}

	public void HuntThink()
	{
		var globals = Server.Globals;

		NextThink = globals.Time + 0.1f;
		DispatchAnimEvents();
		StudioFrameAdvance();

		UpdateShockEffect();

		if ( _beam is not null )
		{
			if ( EnemyEntity is not null && _beamExpireTime > globals.Time )
			{
				StrafeBeam();
			}
			else
			{
				_beam.Remove();
				_sprite?.Remove();
				_beam = null;
				_sprite = null;
			}
		}

		if ( Health <= 0f )
		{
			SetThink( DyingThink );
			SequenceFinished = true;
		}
		else
		{
			var blinkInterval = globals.Time - _lastBlinkTime;

			if ( blinkInterval >= 6f && _beam is null && blinkInterval >= Server.RandomFloat( 6f, 9f ) )
			{
				Skin = 1;
				_lastBlinkInterval = globals.Time;
				_lastBlinkTime = globals.Time;
			}

			if ( Skin > 0 && globals.Time - _lastBlinkInterval >= 0f )
			{
				if ( Skin == 5 )
					Skin = 0;
				else
					Skin = Skin + 1;

				_lastBlinkInterval = globals.Time;
			}

			if ( _wasHit == 1 )
			{
				var dir = 1;
				Sequence = FindTransition( Sequence, AnimFlinch1 + Server.RandomLong( 0, 1 ), ref dir );

				if ( dir <= 0 )
					Frame = 255f;
				else
					Frame = 0f;

				ResetSequenceInfo();

				_wasHit = 0;

				PainSound();
			}
			else if ( SequenceFinished )
			{
				var oldSequence = Sequence;

				if ( _attacking )
				{
					_lockHeight = false;
					_lockYaw = false;
					_attacking = false;
					_nextMeleeTime = globals.Time + 0.25f;
				}

				NextActivity();

				if ( !SequenceLoops || Sequence != oldSequence )
				{
					Frame = 0f;
					ResetSequenceInfo();
				}
			}

			if ( EnemyEntity is { } enemy )
			{
				if ( IsVisible( enemy ) )
				{
					if ( globals.Time - 5f > _lastSeen )
						_prevSeen = globals.Time;

					_lastSeen = globals.Time;

					_posTarget = enemy.Origin;
					_posTarget.z += 24f;

					var eyePos = Server.GetAttachment( this, 0 );

					_vecTarget = Util.Normalize( _posTarget - eyePos );

					_vecDesired = _vecTarget;
				}
			}

			if ( _posDesired.z > _levels[3] )
				_posDesired.z = _levels[3];

			if ( _levels[0] > _posDesired.z )
				_posDesired.z = _levels[0];

			ChangeLevel();

			if ( EnemyEntity is not null && _beam is null )
				TrackEnemy();
		}
	}

	public void DyingThink()
	{
		var globals = Server.Globals;

		NextThink = globals.Time + 0.1f;

		DispatchAnimEvents();
		StudioFrameAdvance();

		if ( DeadFlag != DeadNo )
		{
			if ( DeadFlag == DeadDying )
			{
				if ( globals.Time - _deathStartTime > 3f )
					ChangeLevel();

				if ( MathF.Abs( Origin.z - _levels[0] ) < 16f )
				{
					Velocity = Vector3.Zero;
					DeadFlag = DeadDead;

					SetThink( SubRemove );
					NextThink = globals.Time + 0.1f;
				}
			}
		}
		else
		{
			DeadFlag = DeadDying;

			_posDesired.z = _levels[0];

			var dir = 1;
			Sequence = FindTransition( Sequence, AnimDeath, ref dir );

			if ( dir <= 0 )
				Frame = 255f;
			else
				Frame = 0f;

			ResetSequenceInfo();

			_levelSpeed = 5f;

			ClearShockEffect();

			Sound.Emit( this, SoundChannel.Voice, "pitworm/pit_worm_death.wav", 1f, 0.1f );

			_deathStartTime = globals.Time;

			if ( _beam is not null )
			{
				_beam.Remove();
				_beam = null;
			}

			if ( _sprite is not null )
			{
				_sprite.Remove();
				_sprite = null;
			}

			SetTouch( null );
			SetUse( null );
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

		if ( other.ModelIndex != ModelIndex && _hitTime <= Server.Globals.Time && trace.Ent is not null && ModelIndex == trace.Ent.ModelIndex && other.DamageMode != DamageNo )
		{
			other.TakeDamage( this, this, 20f, DamageCrush | DamageSlash );

			other.PunchAngle = other.PunchAngle with { z = 15f };

			// TODO: maybe determine direction of velocity to apply?
			other.Velocity += new Vector3( 0f, 0f, 200f );

			other.EntityFlags &= ~EntityFlags.OnGround;

			Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackSounds ), 1f, Server.AttenuationNormal, 0, Server.RandomLong( -5, 5 ) + 100 );

			if ( trace.HitGroup == 2 )
				other.TakeDamage( this, this, 10f, DamageCrush | DamageSlash );

			_hitTime = Server.Globals.Time + 1f;
		}
	}

	public void CommandUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		switch ( useType )
		{
			case UseType.On:
				if ( activator is not null )
					SoundEnt.InsertSound( WorldSound.World, activator.Origin, 1024, 1f );
				break;

			case UseType.Toggle:
				DamageMode = DamageNo;
				SetThink( DyingThink );
				break;

			case UseType.Off:
				DamageMode = DamageNo;
				SetThink( DyingThink );
				break;
		}
	}

	public void StartupUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		SetThink( HuntThink );
		NextThink = Server.Globals.Time + 0.1f;
		SetUse( CommandUse );
	}

	public void ChangeLevel()
	{
		if ( Origin.z != _posDesired.z )
		{
			if ( _posDesired.z <= Origin.z )
			{
				Origin = Origin with { z = Origin.z - MathF.Min( _levelSpeed, Origin.z - _posDesired.z ) };
			}
			else
			{
				Origin = Origin with { z = Origin.z + MathF.Min( _levelSpeed, _posDesired.z - Origin.z ) };
			}
		}

		if ( _torsoYaw != _idealTorsoYaw )
		{
			if ( _idealTorsoYaw <= _torsoYaw )
			{
				_torsoYaw -= MathF.Min( 5f, _torsoYaw - _idealTorsoYaw );
			}
			else
			{
				_torsoYaw += MathF.Min( 5f, _idealTorsoYaw - _torsoYaw );
			}

			SetBoneController( 2, _torsoYaw );
		}

		if ( _headYaw != _idealHeadYaw )
		{
			if ( _idealHeadYaw <= _headYaw )
			{
				_headYaw -= MathF.Min( 5f, _headYaw - _idealHeadYaw );
			}
			else
			{
				_headYaw += MathF.Min( 5f, _idealHeadYaw - _headYaw );
			}

			SetBoneController( 0, -_headYaw );
		}

		if ( _headPitch != _idealHeadPitch )
		{
			if ( _idealHeadPitch <= _headPitch )
			{
				_headPitch -= MathF.Min( 5f, _headPitch - _idealHeadPitch );
			}
			else
			{
				_headPitch += MathF.Min( 5f, _idealHeadPitch - _headPitch );
			}

			SetBoneController( 1, _headPitch );
		}
	}

	public void ShootBeam()
	{
		if ( EnemyEntity is null )
			return;

		if ( _headYaw > 0f )
			_beamDir = -1f;
		else
			_beamDir = 1f;

		_offsetBeam = -_beamDir * 80f;

		var globals = Server.Globals;
		var eyePos = Server.GetAttachment( this, 0 );

		_vecBeam = Util.Normalize( _posBeam - eyePos );

		_angleBeam = MathLib.VectorAngles( _vecBeam );

		globals.MakeVectors( _angleBeam );

		_vecBeam = globals.Forward;

		_vecBeam.z = -_vecBeam.z;

		var trace = Util.TraceLine( eyePos, eyePos + (_offsetBeam * globals.Right) + (1280f * _vecBeam), DontIgnoreMonsters, this );

		_beam = Beam.BeamCreate( Server, "sprites/laserbeam.spr", 80 );

		if ( _beam is not null )
		{
			_beam.PointEntInit( trace.EndPos, Index );
			_beam.SetEndAttachment( 1 );
			_beam.SetColor( 0, 255, 32 );
			_beam.SetBrightness( 128 );
			_beam.SetWidth( 32 );
			_beam.SpawnFlags |= Beam.SpawnFlagSparkStart;

			if ( trace.Ent is BaseEntity hit && hit.DamageMode != DamageNo )
			{
				Combat.ClearMultiDamage();
				hit.TraceAttack( this, HalfLifeDll.SkillData.PitWormDmgBeam, _vecBeam, trace, DamageEnergyBeam );
				hit.TakeDamage( this, this, HalfLifeDll.SkillData.PitWormDmgBeam, DamageEnergyBeam );
			}
			else if ( trace.Fraction != 1f )
			{
				Util.DecalTrace( trace, Decals.Gunshot1 + Server.RandomLong( 0, 4 ) );
				Util.Sparks( trace.EndPos );
			}

			Util.Sparks( eyePos );

			_beamExpireTime = globals.Time + 0.9f;

			var yaw = _headYaw - (_beamDir * 25f);

			if ( -45f <= yaw && yaw <= 45f )
				_headYaw = yaw;

			_idealHeadYaw += _beamDir * 50f;

			Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( ShootSounds ), 1f, Server.AttenuationNormal, 0, Server.RandomLong( -5, 5 ) + 100 );

			Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
			Server.WriteByte( TempEntity.ELight );
			Server.WriteShort( Index | (1 << 12) );
			Server.WriteCoord( eyePos.x );
			Server.WriteCoord( eyePos.y );
			Server.WriteCoord( eyePos.z );
			Server.WriteCoord( 128f );
			Server.WriteByte( 128 );
			Server.WriteByte( 255 );
			Server.WriteByte( 128 );
			Server.WriteByte( 1 );
			Server.WriteCoord( 2f );
			Server.MessageEnd();

			_sprite = Sprite.SpriteCreate( Server, "sprites/tele1.spr", eyePos, true );

			if ( _sprite is not null )
			{
				_sprite.SetTransparency( RenderMode.Glow, 255, 255, 255, 255, RenderFx.NoDissipation );
				_sprite.RenderColor = new Vector3( 0f, 255f, 0f );
				_sprite.SetAttachment( this, 1 );
				_sprite.SetScale( 0.75f );
				_sprite.FrameRate = 10f;

				_sprite.TurnOn();
			}
		}
	}

	public void StrafeBeam()
	{
		var globals = Server.Globals;

		_offsetBeam += 20f * _beamDir;

		var eyePos = Server.GetAttachment( this, 0 );

		_vecBeam = Util.Normalize( _posBeam - eyePos );

		_angleBeam = MathLib.VectorAngles( _vecBeam );

		globals.MakeVectors( _angleBeam );

		_vecBeam = globals.Forward;

		_vecBeam.z = -_vecBeam.z;

		var trace = Util.TraceLine( eyePos, eyePos + (globals.Right * _offsetBeam) + (_vecBeam * 1280f), DontIgnoreMonsters, this );

		Util.Sparks( eyePos );

		if ( _beam is not null )
			_beam.SetStartPos( trace.EndPos );

		if ( trace.Ent is BaseEntity hit && hit.DamageMode != DamageNo )
		{
			Combat.ClearMultiDamage();

			hit.TraceAttack( this, HalfLifeDll.SkillData.PitWormDmgBeam, _vecBeam, trace, DamageEnergyBeam );
			hit.TakeDamage( this, this, HalfLifeDll.SkillData.PitWormDmgBeam, DamageEnergyBeam );

			// TODO: missing an ApplyMultiDamage call here
			// Should probably replace the TakeDamage call
			// ApplyMultiDamage( pev, pev );
		}
		else if ( trace.Fraction != 1f )
		{
			Util.DecalTrace( trace, Decals.Gunshot1 + Server.RandomLong( 0, 4 ) );
			Util.Sparks( trace.EndPos );
		}

		Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
		Server.WriteByte( TempEntity.ELight );
		Server.WriteShort( Index | (1 << 12) );
		Server.WriteCoord( eyePos.x );
		Server.WriteCoord( eyePos.y );
		Server.WriteCoord( eyePos.z );
		Server.WriteCoord( 128f );
		Server.WriteByte( 128 );
		Server.WriteByte( 255 );
		Server.WriteByte( 128 );
		Server.WriteByte( 1 );
		Server.WriteCoord( 2f );
		Server.MessageEnd();
	}

	public void TrackEnemy()
	{
		if ( EnemyEntity is not { } enemy )
			return;

		var eyePos = Server.GetAttachment( this, 0 );

		eyePos.x = Origin.x;
		eyePos.y = Origin.y;

		var vecDir = MathLib.VectorAngles( enemy.Origin + enemy.ViewOffset - eyePos );

		_idealHeadPitch = MathF.Min( 45f, MathF.Max( -45f, Util.AngleDiff( vecDir.x, Angles.x ) ) );

		var yaw = Util.AngleDiff( VecToYaw( enemy.Origin + enemy.ViewOffset - eyePos ), Angles.y );

		if ( !_lockYaw )
		{
			if ( yaw < 0f )
				_idealTorsoYaw = MathF.Max( yaw, _level == 1 ? -30f : -50f );

			if ( yaw > 0f )
				_idealTorsoYaw = MathF.Min( yaw, _level == 2 ? 30f : 50f );
		}

		var headYaw = MathF.Max( -45f, MathF.Min( 45f, _torsoYaw - yaw ) );

		if ( !_attacking || _beam is not null )
			_idealHeadYaw = headYaw;

		if ( !_lockHeight )
		{
			_level = 0;

			for ( var i = _topLevelLocked ? 2 : 3; i > 0; --i )
			{
				if ( enemy.Origin.z > _targetLevels[i] )
				{
					_level = i;
					break;
				}
			}

			_posDesired.z = _levels[_level];
		}
	}

	public void NextActivity()
	{
		Util.MakeAimVectors( Angles, Server.Globals );

		// TODO: never used?
		_ = _posDesired - Origin;

		var globals = Server.Globals;

		if ( EnemyEntity is { } currentEnemy && !currentEnemy.IsAlive )
		{
			EnemyEntity = null;
			_idealHeadYaw = 0f;
		}

		if ( globals.Time > _lastSeen + 15f )
		{
			if ( EnemyEntity is { } enemy && MathLib.Length2D( Origin - enemy.Origin ) > 700f )
				EnemyEntity = null;
		}

		if ( EnemyEntity is null )
		{
			Look( 4096 );
			EnemyEntity = BestVisibleEnemy();

			if ( EnemyEntity is not null )
				Sound.Emit( this, SoundChannel.Voice, "pitworm/pit_worm_alert.wav", 1f, 0.1f );
		}

		if ( EnemyEntity is null || _firstSighting )
		{
			if ( _wasHit == 1 )
			{
				Sequence = AnimFlinch1 + Server.RandomLong( 0, 1 );
				_wasHit = 0;

				PainSound();

				_lockHeight = false;
				_lockYaw = false;
				_attacking = false;
			}
			else if ( Origin.z == _posDesired.z )
			{
				if ( Math.Abs( (int)(_idealTorsoYaw - _torsoYaw) ) > 10 || !ClawAttack() )
				{
					if ( Server.RandomLong( 0, 2 ) == 0 )
						IdleSound();

					Sequence = AnimIdleShort;

					_lockHeight = false;
					_lockYaw = false;
					_attacking = false;
				}
			}
			else
			{
				if ( Server.RandomLong( 0, 2 ) == 0 )
					IdleSound();

				Sequence = AnimIdleLong;

				_lockHeight = false;
				_lockYaw = false;
				_attacking = false;
			}
		}
		else
		{
			Sequence = AnimScream;
			_firstSighting = true;
		}
	}

	public bool ClawAttack()
	{
		var globals = Server.Globals;

		if ( EnemyEntity is not { } enemy || Origin.z != _posDesired.z || _nextMeleeTime > globals.Time )
			return false;

		var distance = MathLib.Length2D( Origin - enemy.Origin );

		if ( !IsVisible( _posTarget ) )
		{
			if ( distance >= 600f )
				return false;

			var direction = MathLib.VectorAngles( Util.Normalize( _posTarget - Origin ) );

			var yaw = Util.AngleDiff( direction.y, Angles.y );

			if ( _level == 2 )
			{
				if ( yaw < 30f )
					return false;

				Sequence = AnimLevel2AttackLeft;
				_idealHeadYaw = 0f;
			}
			else if ( _level == 1 )
			{
				if ( yaw <= -30f )
				{
					Sequence = AnimLevel1AttackRight;
					_idealHeadYaw = 0f;
				}
				else if ( yaw >= 30f )
				{
					Sequence = AnimLevel1AttackLeft;
					_idealHeadYaw = 0f;
				}
				else
				{
					return false;
				}
			}

			Sound.Emit( this, SoundChannel.Voice, RandomSound( AttackVoiceSounds ), 1f, 0.1f );

			_lockHeight = true;
			_lockYaw = true;
			_attacking = true;
			return true;
		}

		_lockYaw = false;

		if ( _level == 2 )
		{
			var direction = MathLib.VectorAngles( Util.Normalize( _posTarget - Origin ) );

			var yaw = Util.AngleDiff( direction.y, Angles.y );

			if ( yaw < 30f )
			{
				if ( distance > 425f || yaw <= -50f )
				{
					Sequence = AnimRangeAttack;
					_posBeam = _posTarget;
					_vecBeam = _vecTarget;
					_angleBeam = MathLib.VectorAngles( _vecBeam );
				}
				else
				{
					Sequence = AnimLevel2AttackCenter;
				}
			}
			else
			{
				Sequence = AnimLevel2AttackLeft;
				_idealHeadYaw = 0f;
				_lockYaw = true;
			}
		}
		else if ( _level == 3 )
		{
			if ( distance <= 425f )
			{
				Sequence = AnimLevel3Attack1 + Server.RandomLong( 0, 1 );
			}
			else
			{
				Sequence = AnimRangeAttack;
				_posBeam = _posTarget;
				_vecBeam = _vecTarget;
				_angleBeam = MathLib.VectorAngles( _vecBeam );
			}
		}
		else
		{
			if ( _level != 1 )
				return false;

			var direction = MathLib.VectorAngles( Util.Normalize( _posTarget - Origin ) );

			var yaw = Util.AngleDiff( direction.y, Angles.y );

			if ( yaw < 50f )
			{
				if ( yaw > -30f )
				{
					if ( distance > 425f )
					{
						Sequence = AnimRangeAttack;
						_posBeam = _posTarget;
						_vecBeam = _vecTarget;
						_angleBeam = MathLib.VectorAngles( _vecBeam );
					}
					else
					{
						Sequence = AnimLevel1AttackCenter;
					}
				}
				else
				{
					Sequence = AnimLevel1AttackRight;
				}
			}
			else
			{
				Sequence = AnimLevel1AttackLeft;
				_idealHeadYaw = 0f;
				_lockYaw = true;
			}
		}

		if ( Sequence == AnimRangeAttack )
			Sound.Emit( this, SoundChannel.Voice, "pitworm/pit_worm_attack_eyeblast.wav", 1f, 0.1f );
		else
			Sound.Emit( this, SoundChannel.Voice, RandomSound( AttackVoiceSounds ), 1f, 0.1f );

		_attacking = true;
		_lockHeight = true;

		return true;
	}

	public void LockTopLevel()
	{
		if ( _level == 3 )
		{
			Health = MaxHealth;
			_wasHit = 1;
			_level = 2;
			_takeHitTime = Server.RandomLong( 2, 4 ) + Server.Globals.Time;
			_posDesired.z = _levels[2];
		}

		_topLevelLocked = true;
	}

	public override void IdleSound()
	{
		Sound.Emit( this, SoundChannel.Voice, RandomSound( PainSounds ), 1f, 0.1f );
	}

	public override void PainSound()
	{
		if ( _nextPainSound <= Server.Globals.Time )
		{
			_nextPainSound = Server.RandomFloat( 2f, 5f ) + Server.Globals.Time;

			Sound.Emit( this, SoundChannel.Voice, RandomSound( PainSounds ), 1f, 0.1f );
		}
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		PainSound();
		return false;
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		var globals = Server.Globals;

		if ( trace.HitGroup == 1 )
		{
			if ( globals.Time > _takeHitTime )
			{
				Health -= damage;

				if ( Health <= 0f )
				{
					Health = MaxHealth;
					_wasHit = 1;
					_takeHitTime = Server.RandomLong( 2, 4 ) + globals.Time;
				}

				if ( BloodColor != DontBleed )
				{
					Combat.SpawnBlood( trace.EndPos - (direction * 4f), BloodColor, damage * 10f );
					TraceBleed( damage, direction, trace, damageType );

					if ( attacker is not null && EnemyEntity is null )
					{
						if ( attacker is BaseMonster )
						{
							EnemyEntity = attacker;
							Sound.Emit( this, SoundChannel.Voice, "pitworm/pit_worm_alert.wav", 1f, 0.1f );

							if ( !_firstSighting )
							{
								Sequence = AnimScream;
								_firstSighting = true;
								return;
							}
						}
					}
				}

				if ( Skin == 0 )
				{
					Skin = 1;
					_lastBlinkInterval = globals.Time;
					_lastBlinkTime = globals.Time;
				}
			}
		}
		else if ( DamageTime != globals.Time || Server.RandomLong( 0, 10 ) <= 0 )
		{
			Util.Ricochet( trace.EndPos, Server.RandomFloat( 1f, 2f ) );
			DamageTime = globals.Time;
		}
	}

	public override bool IsVisible( BaseEntity entity )
	{
		if ( (entity.EntityFlags & EntityFlags.NoTarget) == 0 )
		{
			if ( (WaterLevel != 3 && entity.WaterLevel != 3) || 0 != entity.WaterLevel )
				return IsVisible( entity.EyePosition );
		}

		return false;
	}

	public override bool IsVisible( Vector3 origin )
	{
		var lookerOrigin = Server.GetAttachment( this, 0 );

		var trace = Util.TraceLine( lookerOrigin, origin, IgnoreMonsters | IgnoreGlass, this );

		return trace.Fraction == 1f;
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		var globals = Server.Globals;

		switch ( monsterEvent.Event )
		{
			case PitwormUpAeHitGround:
				Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( HitGroundSounds ), 1f, Server.AttenuationNormal, 0, Server.RandomLong( -5, 5 ) + 100 );

				if ( Sequence == AnimLevel2AttackCenter )
					Util.ScreenShake( Origin, 12f, 100f, 2f, 1000f );
				else
					Util.ScreenShake( Origin, 4f, 3f, 1f, 750f );
				break;

			case PitwormUpAeShootBeam:
				if ( globals.Time - _lastEventTime >= 1.1f )
				{
					if ( EnemyEntity is not { } enemy )
						break;

					_posBeam = enemy.Origin;
					_posBeam.z += 24f;

					var eyePos = Server.GetAttachment( this, 0 );

					_vecBeam = Util.Normalize( _posBeam - eyePos );

					_angleBeam = MathLib.VectorAngles( _vecBeam );

					ShootBeam();

					_lockYaw = true;
				}
				break;

			case PitwormUpAeLockYaw:
				_lockYaw = true;
				break;

			default:
				break;
		}
	}

	// Local minimal handling: shock effect hooks are not present in this codebase.
	private void UpdateShockEffect()
	{
	}

	private void ClearShockEffect()
	{
	}
}

[LinkEntityToClass( "info_pitworm_steam_lock" )]
public class COFPitWormSteamTrigger : PointEntity
{
	public override void Spawn()
	{
		Solid = Solid.Not;
		MoveType = MoveType.None;
		Effects = Effects.NoDraw;
		SetOrigin( Origin );
	}

	public override void Use( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		var pitworm = Util.FindEntityByClassname( null, "monster_pitworm_up" ) as COFPitWormUp;

		if ( pitworm is not null )
		{
			// Identical to COFPitWormUp::LockTopLevel (the SDK duplicates the same
			// body here): if level 3, reset health, flinch, drop to level 2 and lock it.
			pitworm.LockTopLevel();
		}
	}
}

[LinkEntityToClass( "info_pitworm" )]
public class COFInfoPW : PointEntity
{
	[Save( FieldType.String )]
	private string _preSequence;

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "radius":
				Scale = Util.Atof( value );
				return true;
			case "reachdelay":
				Speed = Util.Atof( value );
				return true;
			case "reachtarget":
				Message = Server.AllocString( value );
				return true;
			case "reachsequence":
				NetName = Server.AllocString( value );
				return true;
			case "presequence":
				_preSequence = Server.AllocString( value );
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Spawn()
	{
		SetThink( StartNode );
		NextThink = Server.Globals.Time + 0.1f;
	}

	public void StartNode()
	{
		Origin = Origin with { z = Origin.z + 1f };
		Server.DropToFloor( this );
	}
}

[LinkEntityToClass( "pitworm_gib" )]
public class COFPitWormGib : BaseEntity
{
	public override void Precache()
	{
		Server.PrecacheModel( "models/pit_worm_gibs.mdl" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Bounce;

		Friction = 0.55f;
		RenderAmt = 255f;

		RenderMode = RenderMode.Normal;
		RenderFx = RenderFx.None;
		Solid = Solid.Not;

		ClassName = "pitworm_gib";

		SetModel( "models/pit_worm_gibs.mdl" );

		SetSize( new Vector3( -8f, -8f, -4f ), new Vector3( 8f, 8f, 16f ) );

		NextThink = Server.Globals.Time + 0.1f;
		SetThink( GibFloat );
	}

	public void GibFloat()
	{
		if ( WaterLevel == 3 )
		{
			MoveType = MoveType.Fly;

			Velocity *= 0.8f;
			AVelocity *= 0.9f;
			Velocity = Velocity with { z = Velocity.z + 8f };
		}
		else if ( WaterLevel != 0 )
		{
			Velocity = Velocity with { z = Velocity.z - 8f };
		}
		else
		{
			MoveType = MoveType.Bounce;
			Velocity = Velocity with { z = Velocity.z - 8f };
		}

		NextThink = Server.Globals.Time + 0.1f;
	}
}

[LinkEntityToClass( "pitworm_gibshooter" )]
public class COFPitWormGibShooter : BaseEntity
{
	[Save( FieldType.Float )]
	private float _delay;
	[Save( FieldType.Integer )]
	private int _gibs;
	[Save( FieldType.Integer )]
	private int _gibCapacity;
	[Save( FieldType.Integer )]
	private int _gibMaterial;
	private int _gibModelIndex;
	[Save( FieldType.Float )]
	private float _gibVelocity;
	[Save( FieldType.Float )]
	private float _variance;

	public override void Precache()
	{
		_gibModelIndex = Server.PrecacheModel( "models/pit_worm_gibs.mdl" );
	}

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "m_iGibs":
				_gibs = _gibCapacity = Util.Atoi( value );
				return true;
			case "m_flVelocity":
				_gibVelocity = Util.Atof( value );
				return true;
			case "m_flVariance":
				_variance = Util.Atof( value );
				return true;
			case "m_flDelay":
				_delay = Util.Atof( value );
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Use( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		SetThink( ShootThink );
		NextThink = Server.Globals.Time;
	}

	public override void Spawn()
	{
		Precache();

		Solid = Solid.Not;
		Effects = Effects.NoDraw;

		if ( _delay == 0f )
			_delay = 0.1f;

		SetMoveDir();
		Body = Server.ModelFrames( _gibModelIndex );
	}

	public virtual COFPitWormGib CreateGib()
	{
		if ( Cvar.GetFloat( "violence_hgibs" ) == 0f )
			return null;

		var gib = Server.CreateEntity<COFPitWormGib>();
		gib.Spawn();

		if ( Body <= 1 )
			Util.Alert( AlertType.AiConsole, "GibShooter Body is <= 1!\n" );

		gib.Body = Server.RandomLong( 1, Body - 1 ); // avoid throwing random amounts of the 0th gib. (skull).

		return gib;
	}

	public void ShootThink()
	{
		var globals = Server.Globals;

		NextThink = globals.Time + _delay;

		var shootDir = MoveDir;

		shootDir += globals.Right * Server.RandomFloat( -1f, 1f ) * _variance;
		shootDir += globals.Forward * Server.RandomFloat( -1f, 1f ) * _variance;
		shootDir += globals.Up * Server.RandomFloat( -1f, 1f ) * _variance;

		shootDir = Util.Normalize( shootDir );

		var gib = CreateGib();

		if ( gib is not null )
		{
			gib.Origin = Origin;
			gib.Velocity = shootDir * _gibVelocity;
		}

		SetUse( null );
		SetThink( SubRemove );
		NextThink = globals.Time + 0.1f;
	}
}

[LinkEntityToClass( "monster_pitworm" )]
public class COFPitWorm : BaseMonster
{
	private const int MemoryAdvanceNode = MemoryCustom2;
	private const int MemoryCompletedNode = MemoryCustom3;

	private const int EventSwipe = 1;
	private const int EventShootBeam = 2;
	private const int EventJump = 3;

	public static int SpikeSprite { get; private set; }
	public static int SpikeDebrisSprite { get; private set; }

	private static readonly string[] ChildDieSounds = ["gonarch/gon_childdie1.wav", "gonarch/gon_childdie2.wav", "gonarch/gon_childdie3.wav"];
	private static readonly string[] SackSounds = ["gonarch/gon_sack1.wav", "gonarch/gon_sack2.wav", "gonarch/gon_sack3.wav"];
	private static readonly string[] DeathSounds = ["gonarch/gon_die1.wav"];
	private static readonly string[] AttackSounds = ["gonarch/gon_attack1.wav", "gonarch/gon_attack2.wav", "gonarch/gon_attack3.wav"];
	private static readonly string[] AttackHitSounds = ["zombie/claw_strike1.wav", "zombie/claw_strike2.wav", "zombie/claw_strike3.wav"];
	private static readonly string[] BirthSounds = ["gonarch/gon_birth1.wav", "gonarch/gon_birth2.wav", "gonarch/gon_birth3.wav"];
	private static readonly string[] AlertSounds = ["gonarch/gon_alert1.wav", "gonarch/gon_alert2.wav", "gonarch/gon_alert3.wav"];
	private static readonly string[] PainSounds = ["gonarch/gon_pain2.wav", "gonarch/gon_pain4.wav", "gonarch/gon_pain5.wav"];
	private static readonly string[] FootSounds = ["gonarch/gon_step1.wav", "gonarch/gon_step2.wav", "gonarch/gon_step3.wav"];

	[Save( FieldType.Time )]
	private float _nodeTime;
	[Save( FieldType.Time )]
	private float _spikeTime;
	[Save( FieldType.Time )]
	private float _painSoundTime;
	[Save( FieldType.Integer )]
	private Activity _slowMode;
	[Save( FieldType.Time )]
	private float _slowTime;
	[Save( FieldType.Float )]
	private float _headYaw;
	[Save( FieldType.Float )]
	private float _headPitch;
	[Save( FieldType.Float )]
	private float _idealHeadYaw;
	[Save( FieldType.Float )]
	private float _idealHeadPitch;
	[Save( FieldType.Vector )]
	private Vector3 _posTarget;
	[Save( FieldType.Vector )]
	private Vector3 _vecTarget;
	[Save( FieldType.ClassPtr )]
	private Beam _beam;
	[Save( FieldType.Vector )]
	private Vector3 _posBeam;
	[Save( FieldType.Vector )]
	private Vector3 _vecBeam;
	[Save( FieldType.Vector )]
	private Vector3 _angleBeam;
	[Save( FieldType.Float )]
	private float _offsetBeam;
	[Save( FieldType.Float )]
	private float _beamExpireTime;
	[Save( FieldType.Float )]
	private float _beamDir;
	[Save( FieldType.Integer )]
	private Activity _nextActivity;

	public override int Classify() => ClassAlienMonster;

	public override void SetYawSpeed()
	{
		var yawSpeed = 100f;

		if ( Activity != Activity.Idle )
			yawSpeed = 90f;

		YawSpeed = yawSpeed;
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		// Don't take any acid damage -- BigMomma's mortar is acid
		if ( (damageType & DamageAcid) != 0 )
			damage = 0f;

		if ( !HasMemory( MemoryPathFinished ) )
		{
			if ( Health <= damage )
			{
				Health = damage + 1f;
				Remember( MemoryAdvanceNode | MemoryCompletedNode );
				Util.Alert( AlertType.AiConsole, "BM: Finished node health!!!\n" );
			}
		}

		return false;
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/pit_worm.mdl" );

		PrecacheSounds( ChildDieSounds );
		PrecacheSounds( SackSounds );
		PrecacheSounds( DeathSounds );
		PrecacheSounds( AttackSounds );
		PrecacheSounds( AttackHitSounds );
		PrecacheSounds( BirthSounds );
		PrecacheSounds( AlertSounds );
		PrecacheSounds( PainSounds );
		PrecacheSounds( FootSounds );

		Server.PrecacheModel( "sprites/xspark1.spr" );
		SpikeSprite = Server.PrecacheModel( "sprites/mommaspout.spr" );
		SpikeDebrisSprite = Server.PrecacheModel( "sprites/mommablob.spr" );
		Server.PrecacheSound( "bullchicken/bc_acid1.wav" );
		Server.PrecacheSound( "bullchicken/bc_spithit1.wav" );
		Server.PrecacheSound( "bullchicken/bc_spithit2.wav" );
	}

	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		return dot >= 0.7f && distance <= 192f;
	}

	public override void Activate()
	{
		if ( TargetEntity is null )
			Remember( MemoryAdvanceNode ); // Start 'er up
	}

	public override void StartMonster()
	{
		// update capabilities
		if ( LookupActivity( (int)Activity.RangeAttack1 ) != Animation.ActivityNotAvailable )
			Capability |= CapabilityRangeAttack1;

		if ( LookupActivity( (int)Activity.RangeAttack2 ) != Animation.ActivityNotAvailable )
			Capability |= CapabilityRangeAttack2;

		if ( LookupActivity( (int)Activity.MeleeAttack1 ) != Animation.ActivityNotAvailable )
			Capability |= CapabilityMeleeAttack1;

		if ( LookupActivity( (int)Activity.MeleeAttack2 ) != Animation.ActivityNotAvailable )
			Capability |= CapabilityMeleeAttack2;

		// Raise monster off the floor one unit, then drop to floor
		if ( MoveType != MoveType.Fly && (SpawnFlags & SpawnFlagFallToGround) == 0 )
		{
			Origin = Origin with { z = Origin.z + 1f };
			Server.DropToFloor( this );

			// Try to move the monster to make sure it's not stuck in a brush.
			if ( !Server.WalkMove( this, 0f, 0f, WalkMoveMode.Normal ) )
			{
				Util.Alert( AlertType.Error, $"Monster {ClassName} stuck in wall--level design error" );
				Effects = Effects.BrightField;
			}
		}
		else
		{
			EntityFlags &= ~EntityFlags.OnGround;
		}

		if ( !string.IsNullOrEmpty( Target ) ) // this monster has a target
		{
			// Find the monster's initial target entity, stash it
			GoalEntity = Util.FindEntityByTargetname( null, Target );

			if ( GoalEntity is null )
			{
				Util.Alert( AlertType.Error, $"ReadyMonster()--{ClassName} couldn't find target {Target}" );
			}
			else
			{
				// Monster will start turning towards his destination
				MakeIdealYaw( GoalEntity.Origin );

				// set the monster up to walk a path corner path.
				MovementGoal = MoveGoalType.PathCorner;
				MovementActivity = _slowMode;

				if ( !RefreshRoute() )
					Util.Alert( AlertType.AiConsole, "Can't Create Route!\n" );

				SetState( MonsterState.Idle );
				// ChangeSchedule(GetScheduleOfType(SCHED_IDLE_WALK));
			}
		}

		var eyePos = Server.GetAttachment( this, 0 );

		ViewOffset = eyePos - Origin;

		// Delay drop to floor to make sure each door in the level has had its chance to spawn
		// Spread think times so that they don't all happen at the same time (Carmack)
		SetThink( CallMonsterThink );
		NextThink += Server.RandomFloat( 0.1f, 0.4f ); // spread think times.
	}

	public override void Spawn()
	{
		Precache();

		SetModel( "models/pit_worm.mdl" );
		SetSize( new Vector3( -32f, -32f, 0f ), new Vector3( 32f, 32f, 64f ) );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorGreen;
		Health = 150f * HalfLifeDll.SkillData.BigmommaHealthFactor;
		ViewOffset = new Vector3( 0f, 0f, 128f ); // position of the eyes relative to monster's origin.
		FieldOfView = 0.3f; // indicates the width of this monster's forward view cone ( as a dotproduct result )
		MonsterState = MonsterState.None;
		Capability = CapabilityRangeAttack1 | CapabilityMeleeAttack1 | CapabilityTurnHead;
		_slowMode = Activity.Run;

		MonsterInit();

		DistLook = 1024f;
		_slowTime = 0f;
		_beam = null;
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		var globals = Server.Globals;

		if ( trace.HitGroup != 1 )
		{
			// didn't hit the sack?
			if ( DamageTime != globals.Time || Server.RandomLong( 0, 10 ) < 1 )
			{
				Util.Ricochet( trace.EndPos, Server.RandomFloat( 1f, 2f ) );
				DamageTime = globals.Time;
			}
		}
		else if ( globals.Time > _painSoundTime )
		{
			_painSoundTime = globals.Time + Server.RandomLong( 1, 3 );
			Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( PainSounds ), 1f, Server.AttenuationNormal, 0, Server.RandomLong( 95, 105 ) );

			if ( globals.Time > _slowTime )
			{
				if ( damage >= 50f )
				{
					_slowMode = Activity.WalkHurt;
					IdealActivity = Activity.WalkHurt;
					MovementActivity = Activity.WalkHurt;
					_slowTime = globals.Time + 3f;
				}
				else
				{
					_slowMode = Activity.Walk;
					IdealActivity = Activity.Walk;
					MovementActivity = Activity.Walk;
					_slowTime = globals.Time + 3f;
				}

				SetConditions( ConditionSpecial2 );
			}

			Util.BloodStream( trace.EndPos, direction, BloodColor, 128 );
			Util.BloodDecalTrace( trace, BloodColor );
		}

		base.TraceAttack( attacker, damage, direction, trace, damageType );
	}

	public override void Move( float interval = 0.1f )
	{
		const float distToCheck = 200f;

		var globals = Server.Globals;

		// Don't move if no valid route
		if ( RouteIsClear() )
		{
			// If we still have a movement goal, then this is probably a route truncated by SimplifyRoute()
			// so refresh it.
			if ( MovementGoal == MoveGoalType.None || !RefreshRoute() )
			{
				Util.Alert( AlertType.AiConsole, "Tried to move with no route!\n" );
				TaskFail();
				return;
			}
		}

		if ( MoveWaitFinished > globals.Time )
			return;

		// if the monster is moving directly towards an entity (enemy for instance), we'll set this pointer
		// to that entity for the CheckLocalMove and Triangulate functions.
		BaseEntity targetEnt = null;

		// local move to waypoint.
		var dir = Util.Normalize( Route[RouteIndex].Location - Origin );
		var waypointDist = MathLib.Length2D( Route[RouteIndex].Location - Origin );

		if ( waypointDist > 32f )
		{
			MakeIdealYaw( Route[RouteIndex].Location );
			ChangeYaw( (int)YawSpeed );
		}

		// if the waypoint is closer than CheckDist, CheckDist is the dist to waypoint
		var checkDist = waypointDist < distToCheck ? waypointDist : distToCheck;

		if ( (Route[RouteIndex].Type & (~MoveFlag.NotToMask)) == MoveFlag.ToEnemy )
		{
			// only on a PURE move to enemy ( i.e., ONLY MF_TO_ENEMY set, not MF_TO_ENEMY and DETOUR )
			targetEnt = EnemyEntity;
		}
		else if ( (Route[RouteIndex].Type & ~MoveFlag.NotToMask) == MoveFlag.ToTargetEntity )
		{
			targetEnt = TargetEntity;
		}

		// !!!BUGBUG - CheckDist should be derived from ground speed.
		// If this fails, it should be because of some dynamic entity blocking this guy.
		// We've already checked this path, so we should wait and time out if the entity doesn't move
		if ( CheckLocalMove( Origin, Origin + (dir * checkDist), targetEnt, out var dist ) != LocalMove.Valid )
		{
			// Can't move, stop
			Stop();
			// Blocking entity is in global trace_ent
			var blocker = (globals.TraceEnt ?? Server.GetEdict( 0 )) as BaseEntity;

			if ( blocker is not null )
			{
				DispatchBlocked( blocker );

				IdealActivity = MovementActivity = Activity.MeleeAttack1;
			}
			else if ( Activity == Activity.MeleeAttack1 )
			{
				IdealActivity = MovementActivity = Activity.MeleeAttack1;
			}
			else
			{
				IdealActivity = MovementActivity = Activity.Idle;
			}

			if ( blocker is not null && MoveWaitTime > 0f && blocker.IsMoving && !blocker.IsPlayer && (globals.Time - MoveWaitFinished) > 3f )
			{
				// Can we still move toward our target?
				if ( dist < GroundSpeed )
				{
					// No, Wait for a second
					MoveWaitFinished = globals.Time + MoveWaitTime;
					return;
				}

				// Ok, still enough room to take a step
				IdealActivity = MovementActivity = _slowMode;
			}
		}

		// close enough to the target, now advance to the next target. This is done before actually reaching
		// the target so that we get a nice natural turn while moving.
		if ( ShouldAdvanceRoute( waypointDist ) ) // !!!BUGBUG- magic number
			AdvanceRoute( waypointDist );

		// Might be waiting for a door
		if ( MoveWaitFinished > globals.Time )
		{
			Stop();
			return;
		}

		// UNDONE: this is a hack to quit moving farther than it has looked ahead.
		if ( checkDist < GroundSpeed * interval )
			interval = checkDist / GroundSpeed;

		MoveExecute( targetEnt, dir, interval );

		if ( MovementIsComplete )
		{
			Stop();
			RouteClear();
		}
	}

	public void ShootBeam()
	{
		if ( EnemyEntity is null )
			return;

		var globals = Server.Globals;

		var beamDirection = Server.RandomLong( 0, 1 ) != 0 ? 1f : -1f;

		_beamDir = -beamDirection;
		_offsetBeam = beamDirection * 40f;

		var eyePos = Server.GetAttachment( this, 0 );

		_vecBeam = Util.Normalize( _posTarget - eyePos );

		_angleBeam = MathLib.VectorAngles( _vecBeam );
		globals.MakeVectors( _angleBeam );

		_vecBeam = globals.Forward;
		_vecBeam.z = -_vecBeam.z;

		var end = (_offsetBeam * globals.Right) + (2048f * _vecBeam);

		var trace = Util.TraceLine( eyePos, end, DontIgnoreMonsters, this );

		_beam = Beam.BeamCreate( Server, "sprites/laserbeam.spr", 80 );

		if ( _beam is not null )
		{
			_beam.PointEntInit( trace.EndPos, Index );

			_beam.SetEndAttachment( 1 );

			_beam.SetColor( 0, 255, 32 );
			_beam.SetBrightness( 192 );
			_beam.Scale = 32f;
			_beam.SpawnFlags |= Beam.SpawnFlagSparkStart;

			if ( trace.Ent is BaseEntity target && target.DamageMode != DamageNo )
			{
				Combat.ClearMultiDamage();
				target.TraceAttack( this, 10f, _vecBeam, trace, DamageEnergyBeam );
				target.TakeDamage( this, this, 10f, DamageEnergyBeam );
			}
			else if ( trace.Fraction != 1f )
			{
				Util.DecalTrace( trace, Decals.Gunshot1 + Server.RandomLong( 0, 4 ) );
				Util.Sparks( trace.EndPos );
			}

			_beamExpireTime = globals.Time + 0.5f;
			_idealHeadYaw = (50f * _beamDir) + _idealHeadYaw;
		}
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		var globals = Server.Globals;

		switch ( monsterEvent.Event )
		{
			case EventSwipe:
				{
					Util.ScreenShake( Origin, 4f, 3f, 1f, 750f );

					MathLib.AngleVectors( Angles, out var forward, out _, out _ );

					var center = Origin + (forward * 128f);
					var mins = center - new Vector3( 96f, 96f, 0f );
					var maxs = center + new Vector3( 96f, 96f, 128f );

					var list = new BaseEntity[8];
					var count = Util.EntitiesInBox( list, mins, maxs, EntityFlags.Monster | EntityFlags.Client );
					BaseEntity hurt = null;

					for ( var i = 0; i < count && hurt is null; i++ )
					{
						if ( list[i] != this )
						{
							if ( list[i].Owner != this )
								hurt = list[i];
						}
					}

					if ( hurt is not null )
					{
						hurt.TakeDamage( this, this, HalfLifeDll.SkillData.BigmommaDmgSlash, DamageCrush | DamageSlash );
						hurt.PunchAngle = hurt.PunchAngle with { x = 15f };

						hurt.Velocity = hurt.Velocity + (forward * 220f) + new Vector3( 0f, 0f, 200f );

						hurt.EntityFlags &= ~EntityFlags.OnGround;
						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackHitSounds ), 1f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );
					}

					break;
				}

			case EventShootBeam:
				{
					if ( EnemyEntity is not { } enemy )
						break;

					_posTarget = enemy.Origin;
					_posTarget.z += 24f;

					var eyePos = Server.GetAttachment( this, 0 );

					_vecTarget = Util.Normalize( _posTarget - eyePos );
					_posBeam = _posTarget;
					_vecBeam = _vecTarget;
					_angleBeam = MathLib.VectorAngles( _vecBeam );

					ShootBeam();
					break;
				}

			case EventJump:
				{
					EntityFlags &= ~EntityFlags.OnGround;

					SetOrigin( Origin + new Vector3( 0f, 0f, 1f ) );
					globals.MakeVectors( Angles );
					Velocity = (globals.Forward * 200f) + (globals.Up * 500f);
					break;
				}

			default:
				base.HandleAnimEvent( monsterEvent );
				break;
		}
	}

	public void StrafeBeam()
	{
		var globals = Server.Globals;

		_offsetBeam += 20f * _beamDir;

		var eyePos = Server.GetAttachment( this, 0 );

		_vecBeam = Util.Normalize( _posTarget - eyePos );

		_angleBeam = MathLib.VectorAngles( _vecBeam );
		globals.MakeVectors( _angleBeam );
		_vecBeam = globals.Forward;
		_vecBeam.z = -_vecBeam.z;

		var end = eyePos + (globals.Right * _offsetBeam) + (_vecBeam * 2048f);

		var trace = Util.TraceLine( eyePos, end, DontIgnoreMonsters, this );

		if ( _beam is not null )
			_beam.SetStartPos( trace.EndPos );

		if ( trace.Ent is BaseEntity hit && hit.DamageMode != DamageNo )
		{
			Combat.ClearMultiDamage();
			hit.TraceAttack( this, 10f, _vecBeam, trace, DamageEnergyBeam );
			hit.TakeDamage( this, this, 10f, DamageEnergyBeam );
		}
		else if ( trace.Fraction != 1f )
		{
			Util.DecalTrace( trace, Decals.Gunshot1 + Server.RandomLong( 0, 4 ) );
			Util.Sparks( trace.EndPos );
		}
	}

	public void StartupUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		SetThink( CallMonsterThink );
		NextThink = Server.Globals.Time + 0.1f;
		SetUse( null );
	}

	public void UpdateEye()
	{
		if ( _headYaw != _idealHeadYaw )
		{
			if ( _idealHeadYaw <= _headYaw )
			{
				_headYaw -= MathF.Min( 5f, _headYaw - _idealHeadYaw );
			}
			else
			{
				_headYaw += MathF.Min( 5f, _idealHeadYaw - _headYaw );
			}

			SetBoneController( 1, _headYaw );
		}

		if ( _headPitch != _idealHeadPitch )
		{
			if ( _idealHeadPitch <= _headPitch )
			{
				_headPitch -= MathF.Min( 5f, _headPitch - _idealHeadPitch );
			}
			else
			{
				_headPitch += MathF.Min( 5f, _idealHeadPitch - _headPitch );
			}

			SetBoneController( 0, _headPitch );
		}
	}

	public void TrackEnemy()
	{
		if ( EnemyEntity is not { } enemy )
			return;

		var eyePos = Server.GetAttachment( this, 0 );

		eyePos.x = Origin.x;
		eyePos.y = Origin.y;

		var vec = enemy.Origin + enemy.ViewOffset - eyePos;

		var vecDir = MathLib.VectorAngles( vec );

		_headPitch = vecDir.x - Angles.x;

		if ( _headPitch < 0f )
			_headPitch += 360f;

		_headPitch = -_headPitch;

		if ( _headPitch > 180f )
			_headPitch -= 360f;

		if ( _headPitch < -180f )
			_headPitch += _headPitch;

		if ( _headPitch < 0f )
		{
			_headPitch = MathF.Max( -45f, _headPitch );
		}
		else if ( _headPitch > 0f )
		{
			_headPitch = MathF.Min( 45f, _headPitch );
		}

		_headYaw = -VecToYaw( vec ) - Angles.y;

		if ( _headYaw < 0f )
			_headYaw += 360f;

		if ( _headYaw > 180f )
			_headYaw -= 360f;

		if ( _headYaw < -180f )
			_headYaw += 360f;

		if ( _headYaw < 0f )
		{
			_headYaw = MathF.Max( -45f, _headYaw );
		}
		else if ( _headYaw > 0f )
		{
			_headYaw = MathF.Min( 45f, _headYaw );
		}
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( distance <= 1024f && Server.Globals.Time > _spikeTime )
		{
			if ( EnemyEntity is { } enemy && IsVisible( enemy ) )
			{
				var start = Server.GetAttachment( this, 0 );

				var end = BodyTarget( start );

				var trace = Util.TraceLine( start, end, DontIgnoreMonsters, this );

				return true;
			}
		}

		return false;
	}

	public override void RunAi()
	{
		var globals = Server.Globals;

		if ( EnemyEntity is null )
		{
			Look( 1024 );

			if ( HasConditions( ConditionSeeDislike | ConditionSeeHate | ConditionSeeNemesis ) )
			{
				var enemy = BestVisibleEnemy();

				if ( EnemyEntity != enemy )
				{
					if ( enemy is not null )
					{
						PushEnemy( EnemyEntity, EnemyLastKnownPosition );
						SetConditions( ConditionNewEnemy );
						EnemyEntity = enemy;
						EnemyLastKnownPosition = EnemyEntity.Origin;
					}
				}
			}

			if ( EnemyEntity is null && PopEnemy() )
				SetConditions( ConditionNewEnemy );
		}

		if ( GoalEntity is null )
		{
			if ( !string.IsNullOrEmpty( Target ) )
			{
				MovementGoal = MoveGoalType.PathCorner;
				GoalEntity = Util.FindEntityByTargetname( null, Target );
				MovementActivity = _slowMode;

				if ( !RefreshRoute() )
					Util.Alert( AlertType.AiConsole, "Can't Create Route!\n" );
			}
		}

		if ( EnemyEntity is { } currentEnemy )
		{
			SetConditions( ConditionSeeDislike | ConditionSeeHate );

			CheckEnemy( currentEnemy );

			if ( EnemyEntity is { } checkedEnemy && checkedEnemy.IsAlive )
			{
				if ( EnemyEntity is not null && _beam is null )
					TrackEnemy();
			}
			else
			{
				EnemyEntity = null;
			}
		}

		UpdateEye();

		if ( _beam is not null )
		{
			if ( EnemyEntity is null || _beamExpireTime <= globals.Time )
			{
				_beam.Remove();
				_beam = null;
			}
			else
			{
				StrafeBeam();
			}
		}

		if ( !SequenceFinished )
		{
			if ( Activity != IdealActivity )
			{
				MovementActivity = IdealActivity;
				SetActivity( IdealActivity );
			}

			return;
		}

		if ( EnemyEntity is not null && HasConditions( ConditionCanRangeAttack1 ) )
		{
			IdealActivity = Activity.RangeAttack1;
			_spikeTime = globals.Time + Server.RandomFloat( 7f, 10f );
		}
		else if ( EnemyEntity is not null && HasConditions( ConditionCanMeleeAttack1 ) )
		{
			IdealActivity = Activity.MeleeAttack1;
		}
		else if ( Activity == Activity.MeleeAttack1 || Activity == Activity.RangeAttack1 )
		{
			if ( 0 == MovementGoal )
				IdealActivity = Activity.Idle;
			else
				IdealActivity = _slowMode;
		}
		else
		{
			if ( Activity == Activity.Idle )
			{
				if ( 0 == MovementGoal )
				{
					IdealActivity = Activity.Idle;
					return;
				}
			}
			else if ( 0 == MovementGoal )
			{
				IdealActivity = Activity.Idle;
				MovementActivity = IdealActivity;
				SetActivity( IdealActivity );
				return;
			}

			if ( HasConditions( ConditionSpecial2 ) && globals.Time > _slowTime )
			{
				ClearConditions( ConditionSpecial2 );
				IdealActivity = _slowMode = Activity.Run;
			}
			else
			{
				IdealActivity = _slowMode;
			}
		}

		if ( Activity != IdealActivity )
		{
			MovementActivity = IdealActivity;
			SetActivity( IdealActivity );
		}
		else
		{
			if ( Activity == Activity.MeleeAttack1 || Activity == Activity.RangeAttack1 )
			{
				IdealActivity = Activity.Idle;

				if ( Activity != IdealActivity )
				{
					MovementActivity = IdealActivity;
					SetActivity( IdealActivity );
				}
			}
		}
	}

	public override void SetObjectCollisionBox()
	{
		AbsMin = Origin + new Vector3( -64f, -64f, 0f );
		AbsMax = Origin + new Vector3( 64f, 96f, 128f );
	}
}
