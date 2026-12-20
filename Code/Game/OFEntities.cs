using System;
using GoldSrc.Bsp;
using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "env_rope" )]
public class EnvRope : BaseEntity
{
	private int _segments = 16;
	private Beam _beam;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "segments" )
		{
			_segments = Util.Atoi( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Precache() => Server.PrecacheModel( "sprites/rope.spr" );

	public override void Spawn()
	{
		Precache();
		Solid = Solid.Not;
		MoveType = MoveType.None;
		SetOrigin( Origin );

		var end = Origin - new Vector3( 0f, 0f, Math.Max( 1, _segments ) * 16f );
		_beam = Beam.BeamCreate( Server, "sprites/rope.spr", 10 );
		_beam.PointsInit( Origin, end );
		_beam.SetColor( 255, 255, 255 );
		_beam.SetBrightness( 128 );
	}
}

[LinkEntityToClass( "env_electrified_wire" )]
public class ElectrifiedWire : BaseEntity
{
	[Save( FieldType.Boolean )]
	private bool _active = true;
	[Save( FieldType.Integer )]
	private int _segments = 16;
	private int _tipSparkFrequency = 3;
	private int _lightningFrequency = 150;
	private int _xForce, _yForce, _zForce;
	private int _bodyModel, _endModel;
	private Beam _beam;

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "segments":
				_segments = Util.Atoi( value );
				return true;
			case "sparkfrequency":
				_tipSparkFrequency = Util.Atoi( value );
				return true;
			case "lightningfrequency":
				_lightningFrequency = Util.Atoi( value );
				return true;
			case "bodysparkfrequency":
				return true;
			case "xforce":
				_xForce = Util.Atoi( value );
				return true;
			case "yforce":
				_yForce = Util.Atoi( value );
				return true;
			case "zforce":
				_zForce = Util.Atoi( value );
				return true;
			case "bodymodel":
				_bodyModel = Server.PrecacheModel( value );
				return true;
			case "endingmodel":
				_endModel = Server.PrecacheModel( value );
				return true;
			case "disable":
				_active = Util.Atoi( value ) == 0;
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Precache()
	{
		Server.PrecacheModel( "sprites/rope.spr" );
		Server.PrecacheModel( "sprites/lgtning.spr" );
	}

	public override void Spawn()
	{
		Precache();

		Solid = Solid.Trigger;
		MoveType = MoveType.None;

		var height = Math.Max( 1, _segments ) * 16f;
		SetSize( new Vector3( -12f, -12f, -height ), new Vector3( 12f, 12f, 12f ) );
		SetOrigin( Origin );

		SetTouch( WireTouch );
		SetUse( ToggleUse );

		_beam = Beam.BeamCreate( Server, "sprites/lgtning.spr", 16 );
		_beam.PointsInit( Origin, Origin - new Vector3( 0f, 0f, height ) );
		_beam.SetColor( 255, 255, 160 );
		_beam.SetBrightness( 160 );
		_beam.SetNoise( 20 );
		_beam.RenderMode = RenderMode.TransAdd;
		_beam.RenderAmt = _active ? 120f : 0f;
	}

	private void ToggleUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		if ( !ShouldToggle( useType, _active ) )
			return;

		_active = !_active;

		if ( _beam is not null )
			_beam.RenderAmt = _active ? 120f : 0f;
	}

	private void WireTouch( BaseEntity other )
	{
		if ( !_active || other.DamageMode == DamageNo )
			return;

		other.TakeDamage( this, this, 10f, DamageShock | DamageAlwaysGib );
		other.Velocity += new Vector3( Server.RandomFloat( -_xForce, _xForce ), Server.RandomFloat( -_yForce, _yForce ), Server.RandomFloat( -_zForce, _zForce ) );
		Util.Sparks( other.Origin );
	}
}

[LinkEntityToClass( "env_blowercannon" )]
public class BlowerCannon : BaseEntity
{
	public const int WeaponSporeRocket = 1;
	public const int WeaponSporeGrenade = 2;
	public const int WeaponShockBeam = 3;
	public const int WeaponDisplacerBall = 4;

	private const int FireTypeToggle = 1;
	private const int FireTypeFireOnTrigger = 2;

	private float _delay = 0.1f;
	private int _zOffset;
	private int _weaponType = WeaponSporeRocket;
	private int _fireType = FireTypeFireOnTrigger;

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "delay":
				_delay = Util.Atof( value );
				return true;
			case "weaptype":
				_weaponType = Util.Atoi( value );
				return true;
			case "firetype":
				_fireType = Util.Atoi( value );
				return true;
			case "zoffset":
				_zOffset = Util.Atoi( value );
				return true;
			case "type":
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Precache()
	{
		Util.PrecacheOther( "spore" );
		Util.PrecacheOther( "shock_beam" );
		Util.PrecacheOther( "displacer_ball" );
	}

	public override void Spawn()
	{
		Precache();
		SetThink( null );
		SetUse( BlowerStart );
		if ( _delay < 0f )
			_delay = 1f;
	}

	private void BlowerStart( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		SetUse( BlowerStop );
		SetThink( BlowerThink );
		NextThink = (float)(Server.Globals.Time + _delay);
	}

	private void BlowerStop( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		SetUse( BlowerStart );
		SetThink( null );
	}

	private void BlowerThink()
	{
		var target = GetNextTarget();

		if ( target is not null )
		{
			var distance = target.Origin - Origin;
			distance.z += _zOffset;
			var angles = MathLib.VectorAngles( distance );
			angles.z = -angles.z;

			switch ( _weaponType )
			{
				case WeaponSporeRocket:
					Spore.Create( Origin, angles, this, Spore.TypeRocket );
					break;
				case WeaponSporeGrenade:
					Spore.Create( Origin, angles, this, Spore.TypeGrenade );
					break;
				case WeaponShockBeam:
					ShockBeam.Create( Origin, angles, this );
					break;
				case WeaponDisplacerBall:
					DisplacerBall.Create( Origin, angles, this );
					break;
			}
		}

		if ( _fireType == FireTypeFireOnTrigger )
		{
			SetUse( BlowerStart );
			SetThink( null );
			return;
		}

		NextThink = (float)(Server.Globals.Time + _delay);
	}
}

[LinkEntityToClass( "mortar_shell" )]
public class MortarShell : BaseEntity
{
	public static MortarShell Create( Vector3 origin, Vector3 velocity, BaseEntity owner )
	{
		var shell = owner.Server.CreateEntity<MortarShell>();

		shell.ClassName = "mortar_shell";
		shell.SetOrigin( origin );
		shell.Owner = owner;
		shell.Velocity = velocity;
		shell.Spawn();

		return shell;
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/mortarshell.mdl" );
		Server.PrecacheModel( "sprites/wep_smoke_01.spr" );
		Server.PrecacheSound( "weapons/gauss2.wav" );
		Server.PrecacheSound( "weapons/ofmortar.wav" );
		Server.PrecacheSound( "weapons/debris1.wav" );
		Server.PrecacheSound( "weapons/debris2.wav" );
		Server.PrecacheSound( "weapons/debris3.wav" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Bounce;
		Solid = Solid.BBox;
		SetModel( "models/mortarshell.mdl" );
		SetSize( Vector3.Zero, Vector3.Zero );
		SetOrigin( Origin );

		Gravity = 1f;
		Damage = 2f * HalfLifeDll.SkillData.PlrDmgRPG;

		SetTouch( ExplodeTouch );
		SetThink( FlyThink );
		NextThink = (float)(Server.Globals.Time + 0.1);
	}

	private void FlyThink()
	{
		Angles = MathLib.VectorAngles( Velocity ) with { x = MathLib.VectorAngles( Velocity ).x - 90f };

		if ( Velocity.z < 20f )
			Sound.Emit( this, SoundChannel.Voice, "weapons/ofmortar.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNone );

		NextThink = (float)(Server.Globals.Time + 0.1);
	}

	private void ExplodeTouch( BaseEntity other )
	{
		if ( other == Owner && Globals.Time < LTime + 0.2f )
			return;

		var owner = Owner as BaseEntity;
		Owner = null;

		MoveType = MoveType.None;
		Solid = Solid.Not;
		SetTouch( null );
		SetThink( null );
		Effects |= Effects.NoDraw;

		Server.MessageBegin( MessageDest.Pas, Server.TempEntityMessage, Origin );
		Server.WriteByte( TempEntity.Explosion );
		Server.WriteCoord( Origin.x );
		Server.WriteCoord( Origin.y );
		Server.WriteCoord( Origin.z );
		Server.WriteShort( Util.PointContents( Origin ) != (int)Contents.Water ? GameModels.Fireball : GameModels.WaterExplosion );
		Server.WriteByte( (int)((Damage - 50f) * 5f) );
		Server.WriteByte( 10 );
		Server.WriteByte( TempEntity.ExplosionNone );
		Server.MessageEnd();

		SoundEnt.InsertSound( WorldSound.Combat, Origin, 1024, 3f );
		Combat.RadiusDamage( Origin, this, owner, Damage, 128f, ClassNone, DamageBlast | DamageAlwaysGib );
		Sound.Emit( this, SoundChannel.Voice, RandomSound( ["weapons/debris1.wav", "weapons/debris2.wav", "weapons/debris3.wav"] ), 0.55f, Server.AttenuationNormal );

		Remove();
	}
}

[LinkEntityToClass( "op4mortar" )]
public class Op4Mortar : BaseAnimating
{
	public const int SpawnFlagActive = 1 << 0;
	public const int SpawnFlagLineOfSight = 1 << 4;
	public const int SpawnFlagControllable = 1 << 5;

	private int _hMax = 90;
	private int _hMin = -90;
	private int _velocity = 1400;
	private float _minRange = 256f;
	private float _maxRange = 4096f;
	private int _enemyType;
	private float _fireDelay = 4f;
	[Save( FieldType.Time )]
	private float _fireLast;
	[Save( FieldType.Time )]
	private float _trackDelay;
	[Save( FieldType.Vector )]
	private Vector3 _gunAngles;
	[Save( FieldType.ClassPtr )]
	private BaseEntity _enemy;
	[Save( FieldType.Vector )]
	private Vector3 _idealGunVector;
	private float _lastUpdate;
	private float _zeroYaw;

	public override ObjectCaps ObjectCaps => 0;

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "h_max":
				_hMax = Util.Atoi( value );
				return true;
			case "h_min":
				_hMin = Util.Atoi( value );
				return true;
			case "mortar_velocity":
				_velocity = Util.Atoi( value );
				return true;
			case "mindist":
				_minRange = Util.Atof( value );
				return true;
			case "maxdist":
				_maxRange = Util.Atof( value );
				return true;
			case "enemytype":
				_enemyType = Util.Atoi( value );
				return true;
			case "firedelay":
				_fireDelay = Util.Atoi( value );
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/mortar.mdl" );
		Util.PrecacheOther( "mortar_shell" );
		Server.PrecacheSound( "weapons/mortarhit.wav" );
		Server.PrecacheSound( "player/pl_grate1.wav" );
	}

	public override void Spawn()
	{
		Precache();

		SetOrigin( Origin );
		SetModel( "models/mortar.mdl" );
		Health = 1f;

		Sequence = LookupSequence( "idle" );
		ResetSequenceInfo();
		Frame = 0f;
		FrameRate = 1f;

		if ( _fireDelay < 0.5f )
			_fireDelay = 5f;
		if ( _minRange == 0f )
			_minRange = 128f;
		if ( _maxRange == 0f )
			_maxRange = 2048f;

		_gunAngles = new Vector3( 45f, 0f, 0f );
		_fireLast = Globals.Time;
		_trackDelay = Globals.Time;
		_lastUpdate = Globals.Time;
		_zeroYaw = MathLib.AngleMod( Angles.y + 180f );

		SetThink( MortarThink );
		NextThink = (float)(Globals.Time + 0.01);
		SetUse( MortarUse );
	}

	public void UpdatePosition( int direction, int controller )
	{
		if ( Globals.Time - _lastUpdate < 0.09f )
			return;

		if ( controller == 0 )
			_gunAngles.x = Math.Clamp( _gunAngles.x + (3 * direction), 10f, 90f );
		else
			_gunAngles.y = Math.Clamp( _gunAngles.y + (3 * direction), _hMin, _hMax );

		Sound.Emit( this, SoundChannel.Voice, "player/pl_grate1.wav", 1f, Server.AttenuationNormal );
		_lastUpdate = Globals.Time;
	}

	private void FireShell( Vector3 velocity, BaseEntity owner )
	{
		var pos = Origin + new Vector3( 0f, 0f, 32f );
		var shell = MortarShell.Create( pos, velocity, owner ?? this );

		Sequence = LookupSequence( "fire" );
		Frame = 0f;
		ResetSequenceInfo();

		Sound.Emit( this, SoundChannel.Voice, "weapons/mortarhit.wav", 1f, Server.AttenuationNormal );
		Util.ScreenShake( Origin, 12f, 100f, 2f, 1000f );
	}

	private BaseEntity FindTarget()
	{
		var player = Util.FindEntityByClassname( null, "player" ) as Player;

		if ( player is null || !player.IsAlive )
			return null;

		var dist = MathLib.Length( player.Origin - Origin );

		if ( dist < _minRange || dist > _maxRange )
			return null;

		if ( _enemyType == 0 )
			return player;

		if ( (SpawnFlags & SpawnFlagLineOfSight) != 0 )
		{
			var trace = Util.TraceLine( Origin + new Vector3( 0f, 0f, 32f ), player.Origin + player.ViewOffset, DontIgnoreMonsters, this );

			if ( trace.Ent != player )
				return null;
		}

		return player;
	}

	private void MortarThink()
	{
		StudioFrameAdvance();

		if ( SequenceFinished && Sequence != LookupSequence( "idle" ) )
		{
			Frame = 0f;
			Sequence = LookupSequence( "idle" );
			ResetSequenceInfo();
		}

		NextThink = (float)(Globals.Time + 0.1);

		if ( (SpawnFlags & SpawnFlagActive) == 0 )
			return;

		if ( _enemy is null || !_enemy.IsAlive )
		{
			_enemy = FindTarget();

			if ( _enemy is null )
				return;
		}

		var distance = MathLib.Length( _enemy.Origin - Origin );

		if ( distance < _minRange || distance > _maxRange )
		{
			_enemy = null;
			return;
		}

		if ( Globals.Time - _trackDelay > 0.5f )
		{
			var pos = Origin + new Vector3( 0f, 0f, 32f );
			_idealGunVector = Ai.VecCheckThrow( this, pos, _enemy.Origin, _velocity / 2f );
			_trackDelay = Globals.Time;
		}

		if ( MathLib.Length( _idealGunVector ) > 1f && Globals.Time - _fireLast > _fireDelay )
		{
			FireShell( _idealGunVector, this );
			_fireLast = Globals.Time;
			_idealGunVector = Vector3.Zero;
		}
	}

	private void MortarUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		if ( useType == UseType.Toggle && (activator is null || activator.Classify() == ClassPlayer) && (SpawnFlags & SpawnFlagActive) == 0 && (SpawnFlags & SpawnFlagControllable) != 0 )
		{
			var angles = new Vector3( _gunAngles.x, MathLib.AngleMod( Angles.y + _gunAngles.y ), 0f );
			Globals.MakeVectors( angles );
			FireShell( Globals.Forward * _velocity, activator ?? this );
			return;
		}

		if ( ShouldToggle( useType, (SpawnFlags & SpawnFlagActive) != 0 ) )
		{
			SpawnFlags ^= SpawnFlagActive;
			_fireLast = 0f;
			_enemy = null;
		}
	}
}

[LinkEntityToClass( "func_op4mortarcontroller" )]
public class Op4MortarController : BaseToggle
{
	private const int SpawnFlagAxis = 1;

	private int _section = 1;
	private int _direction = 1;
	private float _lastPush;

	public override ObjectCaps ObjectCaps => base.ObjectCaps | ObjectCaps.ContinuousUse;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "mortar_axis" )
		{
			_section = Util.Atoi( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Spawn()
	{
		Solid = Solid.Not;
		MoveType = MoveType.Push;
		SetOrigin( Origin );
		SetModel( ModelName );
		_direction = 1;
		_lastPush = Server.Globals.Time;
	}

	public override void Use( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		if ( Server.Globals.Time - _lastPush > 0.5f )
			_direction = -_direction;

		BaseEntity next = null;

		while ( (next = Util.FindEntityByTargetname( next, Target )) is not null )
		{
			if ( next is Op4Mortar mortar )
				mortar.UpdatePosition( _direction, _section );
		}

		_lastPush = Server.Globals.Time;
	}
}

[LinkEntityToClass( "trigger_geneworm_hit" )]
public class TriggerGeneWormHit : BaseTrigger
{
	private const int GeneSpawnFlagTargetOnce = 1;
	private const int GeneSpawnFlagStartOff = 2;
	private const int GeneSpawnFlagNoClients = 8;
	private const int GeneSpawnFlagFireClientOnly = 16;
	private const int GeneSpawnFlagTouchClientOnly = 32;

	private static readonly string[] AttackSounds = ["zombie/claw_strike1.wav", "zombie/claw_strike2.wav", "zombie/claw_strike3.wav"];

	[Save( FieldType.Time )]
	private float _lastDamageTime;

	public override void Precache()
	{
		foreach ( var sound in AttackSounds )
			Server.PrecacheSound( sound );
	}

	public override void Spawn()
	{
		Precache();
		InitTrigger();
		SetTouch( HitTouch );

		if ( !string.IsNullOrEmpty( TargetName ) )
			SetUse( ToggleUse );
		else
			SetUse( null );

		if ( (SpawnFlags & GeneSpawnFlagStartOff) != 0 )
			Solid = Solid.Not;

		SetOrigin( Origin );
		Damage = HalfLifeDll.SkillData.GeneWormDmgHit;
		_lastDamageTime = Server.Globals.Time;
	}

	private void HitTouch( BaseEntity other )
	{
		if ( Server.Globals.Time - _lastDamageTime < 2f || other.DamageMode == DamageNo )
			return;

		if ( (SpawnFlags & GeneSpawnFlagTouchClientOnly) != 0 && !other.IsPlayer )
			return;

		if ( (SpawnFlags & GeneSpawnFlagNoClients) != 0 && other.IsPlayer )
			return;

		other.TakeDamage( this, this, Damage, DamageCrush );
		Sound.EmitDyn( other, SoundChannel.Body, RandomSound( AttackSounds ), 1f, 0.1f, 0, 100 + Server.RandomLong( -5, 5 ) );

		_lastDamageTime = Server.Globals.Time;

		if ( !string.IsNullOrEmpty( Target ) && ((SpawnFlags & GeneSpawnFlagFireClientOnly) == 0 || other.IsPlayer) )
		{
			UseTargets( other, UseType.Toggle, 0f );

			if ( (SpawnFlags & GeneSpawnFlagTargetOnce) != 0 )
				Target = null;
		}
	}
}

[LinkEntityToClass( "info_pitworm_steam_lock" )]
public class InfoPitwormSteamLock : PointEntity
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
		if ( Util.FindEntityByClassname( null, "monster_pitworm_up" ) is PitwormUp pitworm )
			pitworm.LockTopLevel();
	}
}

[LinkEntityToClass( "pitworm_gibshooter" )]
public class PitwormGibShooter : GibShooter
{
	public override void Precache()
	{
		GibModelIndex = Server.PrecacheModel( "models/pit_worm_gibs.mdl" );
	}

	public override Gib CreateGib()
	{
		if ( Cvar.GetFloat( "violence_hgibs" ) == 0f )
			return null;

		var gib = Server.CreateEntity<Gib>();
		gib.Spawn( "models/pit_worm_gibs.mdl" );
		gib.GibBloodColor = BloodColorGreen;
		gib.Body = Body > 1 ? Server.RandomLong( 0, Body - 1 ) : 0;
		return gib;
	}
}

[LinkEntityToClass( "monster_blkop_apache" )]
public class BlackOpsApache : Apache
{
	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( "models/blkop_apache.mdl" );
	}

	public override void Spawn()
	{
		base.Spawn();
		SetModel( "models/blkop_apache.mdl" );
		Sequence = 0;
		ResetSequenceInfo();
		Frame = Server.RandomLong( 0, 0xFF );
	}
}

[LinkEntityToClass( "monster_op4loader" )]
public class Op4Loader : GenericMonster
{
	public override void Precache()
	{
		Server.PrecacheModel( "models/loader.mdl" );
		Server.PrecacheSound( "ambience/loader_step1.wav" );
		Server.PrecacheSound( "ambience/loader_hydra1.wav" );
	}

	public override void Spawn()
	{
		Precache();
		SetModel( "models/loader.mdl" );
		SetSize( HumanHullMin, HumanHullMax );
		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = DontBleed;
		Health = 8f;
		MonsterState = MonsterState.None;
		FieldOfView = 0.5f;
		DamageMode = DamageNo;
		MonsterInit();
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType ) => true;

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		Util.Ricochet( trace.EndPos, Server.RandomFloat( 1f, 2f ) );
	}
}

[LinkEntityToClass( "monster_pitworm_up" )]
public class PitwormUp : BaseMonster
{
	public override int Classify() => ClassAlienMilitary;

	public override void Precache()
	{
		Server.PrecacheModel( "models/pit_worm_up.mdl" );
		Server.PrecacheModel( "models/pit_worm_gibs.mdl" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Fly;
		Solid = Solid.BBox;
		SetModel( "models/pit_worm_up.mdl" );
		SetSize( new Vector3( -32f, -32f, 0f ), new Vector3( 32f, 32f, 64f ) );
		Health = HalfLifeDll.SkillData.PitWormHealth;
		MaxHealth = Health;
		DeadFlag = DeadNo;
		FieldOfView = 0.5f;
		MonsterState = MonsterState.None;

		MonsterInit();
	}

	public void LockTopLevel()
	{
		if ( Health < MaxHealth )
			Health = MaxHealth;
	}
}

[LinkEntityToClass( "monster_geneworm" )]
public class GeneWorm : BaseMonster
{
	public override int Classify() => ClassAlienMonster;

	public override void Precache()
	{
		Server.PrecacheModel( "models/geneworm.mdl" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Fly;
		Solid = Solid.Not;
		SetModel( "models/geneworm.mdl" );
		SetSize( new Vector3( -436.67f, -720.49f, -331.74f ), new Vector3( 425.29f, 164.85f, 355.68f ) );
		Health = HalfLifeDll.SkillData.GeneWormHealth;
		MaxHealth = Health;
		DeadFlag = DeadNo;
		FieldOfView = 0.5f;
		MonsterState = MonsterState.None;

		MonsterInit();
	}
}
