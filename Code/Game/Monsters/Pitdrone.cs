using System;
using GoldSrc;

namespace HalfLife;

public static class PitdroneSchedule
{
	public const int HurtHop = ScheduleType.LastCommon + 1;
	public const int SmellFood = HurtHop + 1;
	public const int Eat = SmellFood + 1;
	public const int SniffAndEat = Eat + 1;
	public const int Wallow = SniffAndEat + 1;
	public const int CoverAndReload = Wallow + 1;
	public const int WaitFaceEnemy = CoverAndReload + 1;
	public const int TakeCoverFailed = WaitFaceEnemy + 1;
}

public static class PitdroneTask
{
	public const int HopTurn = TaskId.LastCommon + 1;
}

[LinkEntityToClass( "pitdronespike" )]
public class CPitdroneSpike : BaseEntity
{
	private static int _spikeTrail;

	[Save( FieldType.Integer )]
	private int _maxFrame;

	public override int Classify() => ClassNone;

	public override void Precache()
	{
		Server.PrecacheModel( "models/pit_drone_spike.mdl" );
		Server.PrecacheSound( "weapons/xbow_hitbod1.wav" );
		Server.PrecacheSound( "weapons/xbow_hit1.wav" );

		_spikeTrail = Server.PrecacheModel( "sprites/spike_trail.spr" );
	}

	public override void Spawn()
	{
		MoveType = MoveType.Fly;
		ClassName = "pitdronespike";

		Solid = Solid.BBox;
		DamageMode = DamageYes;
		EntityFlags |= EntityFlags.Monster;
		Health = 1f;

		SetModel( "models/pit_drone_spike.mdl" );
		Frame = 0f;
		Scale = 0.5f;

		SetSize( new Vector3( -4f, -4f, -4f ), new Vector3( 4f, 4f, 4f ) );

		_maxFrame = Server.ModelFrames( ModelIndex ) - 1;
	}

	public static void Shoot( BaseEntity owner, Vector3 start, Vector3 velocity, Vector3 angles )
	{
		var spike = owner.Server.CreateEntity<CPitdroneSpike>();

		spike.Angles = angles;
		spike.SetOrigin( start );

		spike.Spawn();

		spike.Velocity = velocity;
		spike.Owner = owner;

		spike.SetThink( spike.StartTrail );
		spike.NextThink = (float)(spike.Server.Globals.Time + 0.1);
	}

	public void SpikeTouch( BaseEntity other )
	{
		var pitch = (int)Server.RandomFloat( 120f, 140f );

		if ( other.DamageMode == DamageNo )
		{
			Sound.EmitDyn( this, SoundChannel.Voice, "weapons/xbow_hit1.wav", 1f, Server.AttenuationNormal, 0, pitch );
		}
		else
		{
			other.TakeDamage( this, this, HalfLifeDll.SkillData.PitdroneDmgSpit, DamageGeneric );
			Sound.EmitDyn( this, SoundChannel.Voice, "weapons/xbow_hitbod1.wav", 1f, Server.AttenuationNormal, 0, pitch );
		}

		SetTouch( null );

		if ( other.ClassName == "worldspawn" )
		{
			var direction = Util.Normalize( Velocity );
			var stuckOrigin = Origin - (direction * 6f);

			SetOrigin( stuckOrigin );

			Angles = MathLib.VectorAngles( direction );
			Solid = Solid.Not;
			MoveType = MoveType.Fly;

			Angles = Angles with { z = (float)Server.RandomLong( 0, 360 ) };

			Velocity = Vector3.Zero;
			AVelocity = Vector3.Zero;

			SetThink( SubFadeOut );
			NextThink = (float)(Server.Globals.Time + 90.0);
		}
		else
		{
			SetThink( SubRemove );
			NextThink = (float)(Server.Globals.Time + 0.1);
		}
	}

	public void StartTrail()
	{
		Server.MessageBegin( MessageDest.Broadcast, Server.TempEntityMessage );
		Server.WriteByte( TempEntity.BeamFollow );
		Server.WriteShort( Index );
		Server.WriteShort( _spikeTrail );
		Server.WriteByte( 2 );
		Server.WriteByte( 1 );
		Server.WriteByte( 197 );
		Server.WriteByte( 194 );
		Server.WriteByte( 11 );
		Server.WriteByte( 192 );
		Server.MessageEnd();

		SetTouch( SpikeTouch );
		SetThink( null );
	}
}

[SkipHotload]
public static class PitdroneAi
{
	public static readonly Schedule PitdroneRangeAttack1 = new( "Squid Range Attack1",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.SetActivity, (float)Activity.Idle ) );

	public static readonly Schedule PitdroneChaseEnemy = new( "Squid Chase Enemy",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionSmellFood | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanMeleeAttack2 | BaseMonster.ConditionTaskFailed | BaseMonster.ConditionHearSound,
		WorldSound.Danger | WorldSound.Meat,
		new( TaskId.SetFailSchedule, ScheduleType.RangeAttack1 ),
		new( TaskId.GetPathToEnemy ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ) );

	public static readonly Schedule PitdroneHurtHop = new( "SquidHurtHop",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SoundWake ),
		new( PitdroneTask.HopTurn ),
		new( TaskId.FaceEnemy ) );

	public static readonly Schedule PitdroneEat = new( "SquidEat",
		BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionNewEnemy,
		WorldSound.Meat | WorldSound.Carcass,
		new( TaskId.StopMoving ),
		new( TaskId.Eat, 10f ),
		new( TaskId.StoreLastPosition ),
		new( TaskId.GetPathToBestScent ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.PlaySequence, (float)Activity.Eat ),
		new( TaskId.PlaySequence, (float)Activity.Eat ),
		new( TaskId.PlaySequence, (float)Activity.Eat ),
		new( TaskId.Eat, 50f ),
		new( TaskId.GetPathToLastPosition ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.ClearLastPosition ) );

	public static readonly Schedule PitdroneSniffAndEat = new( "SquidSniffAndEat",
		BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionNewEnemy,
		WorldSound.Meat | WorldSound.Carcass,
		new( TaskId.StopMoving ),
		new( TaskId.Eat, 10f ),
		new( TaskId.PlaySequence, (float)Activity.DetectScent ),
		new( TaskId.StoreLastPosition ),
		new( TaskId.GetPathToBestScent ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.PlaySequence, (float)Activity.Eat ),
		new( TaskId.PlaySequence, (float)Activity.Eat ),
		new( TaskId.PlaySequence, (float)Activity.Eat ),
		new( TaskId.Eat, 50f ),
		new( TaskId.GetPathToLastPosition ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.ClearLastPosition ) );

	public static readonly Schedule PitdroneWallow = new( "SquidWallow",
		BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionNewEnemy,
		WorldSound.Garbage,
		new( TaskId.StopMoving ),
		new( TaskId.Eat, 10f ),
		new( TaskId.StoreLastPosition ),
		new( TaskId.GetPathToBestScent ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.PlaySequence, (float)Activity.InspectFloor ),
		new( TaskId.Eat, 50f ),
		new( TaskId.GetPathToLastPosition ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.ClearLastPosition ) );

	public static readonly Schedule PitdroneHideReload = new( "PitdroneHideReload",
		BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, (float)Activity.MeleeAttack1 ),
		new( TaskId.FindCoverFromEnemy ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.Reload ) );

	public static readonly Schedule PitdroneWaitInCover = new( "PitdroneWaitInCover",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack2 | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 1f ) );

	public static readonly Schedule[] List =
	[
		PitdroneRangeAttack1,
		PitdroneChaseEnemy,
		PitdroneHurtHop,
		PitdroneEat,
		PitdroneSniffAndEat,
		PitdroneWallow,
		PitdroneHideReload,
		PitdroneWaitInCover
	];
}

[LinkEntityToClass( "monster_pitdrone" )]
public class CPitdrone : BaseMonster
{
	private const float SprintDistance = 256f;

	private const int BodygroupWeapons = 1;
	private const int WeaponEmpty = 0;
	private const int WeaponFull = 1;
	private const int WeaponOne = 6;

	private const int AnimEventSpit = 1;
	private const int AnimEventBite = 2;
	private const int AnimEventTailWhip = 4;
	private const int AnimEventHop = 5;
	private const int AnimEventThrow = 6;
	private const int AnimEventReload = 7;

	private const int GermanGibCount = 4;
	private const int PitdroneGibCount = 6;
	private const int PitdroneGibSubModelCount = 7;

	private static readonly short[] PitdroneHints = [Hint.WorldHumanBlood];

	private static readonly string[] AlertSounds =
	[
		"pitdrone/pit_drone_alert1.wav",
		"pitdrone/pit_drone_alert2.wav",
		"pitdrone/pit_drone_alert3.wav"
	];

	private static readonly string[] AttackSpikeSounds =
	[
		"pitdrone/pit_drone_attack_spike1.wav",
		"pitdrone/pit_drone_attack_spike2.wav"
	];

	private static readonly string[] CommunicateSounds =
	[
		"pitdrone/pit_drone_communicate1.wav",
		"pitdrone/pit_drone_communicate2.wav",
		"pitdrone/pit_drone_communicate3.wav",
		"pitdrone/pit_drone_communicate4.wav"
	];

	private static readonly string[] DeathSounds =
	[
		"pitdrone/pit_drone_die1.wav",
		"pitdrone/pit_drone_die2.wav",
		"pitdrone/pit_drone_die3.wav"
	];

	private static readonly string[] HuntSounds =
	[
		"pitdrone/pit_drone_hunt1.wav",
		"pitdrone/pit_drone_hunt2.wav",
		"pitdrone/pit_drone_hunt3.wav"
	];

	private static readonly string[] IdleSounds =
	[
		"pitdrone/pit_drone_idle1.wav",
		"pitdrone/pit_drone_idle2.wav",
		"pitdrone/pit_drone_idle3.wav"
	];

	private static readonly string[] MeleeSounds =
	[
		"pitdrone/pit_drone_melee_attack1.wav",
		"pitdrone/pit_drone_melee_attack2.wav"
	];

	private static readonly string[] PainSounds =
	[
		"pitdrone/pit_drone_pain1.wav",
		"pitdrone/pit_drone_pain2.wav",
		"pitdrone/pit_drone_pain3.wav",
		"pitdrone/pit_drone_pain4.wav"
	];

	private static readonly string[] BiteSounds =
	[
		"bullchicken/bc_bite2.wav",
		"bullchicken/bc_bite3.wav"
	];

	private static int _spitSprite;

	[Save( FieldType.Time )]
	private float _lastHurtTime;
	[Save( FieldType.Time )]
	private float _nextSpikeTime;
	[Save( FieldType.Integer )]
	private int _initialAmmo;
	[Save( FieldType.Time )]
	private float _nextEatTime;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, PitdroneAi.List ) ?? base.ScheduleFromName( name );

	public override int IgnoreConditions()
	{
		var ignore = base.IgnoreConditions();

		if ( Server.Globals.Time - _lastHurtTime <= 20f )
			ignore = ConditionSmell | ConditionSmellFood;

		return ignore;
	}

	public override int Relationship( BaseEntity target )
	{
		// Always mark pit drones as allies
		if ( target is not null && target.ClassName == "monster_pitdrone" )
			return RelationshipAlly;

		return base.Relationship( target );
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( _initialAmmo == -1 || GetBodygroup( BodygroupWeapons ) == WeaponEmpty || (IsMoving && distance >= 512f) )
			return false;

		if ( distance > 128f && distance <= 784f && dot >= 0.5f && Server.Globals.Time >= _nextSpikeTime )
		{
			if ( EnemyEntity is { } enemy && Math.Abs( Origin.z - enemy.Origin.z ) > 256f )
				return false;

			_nextSpikeTime = IsMoving ? (float)(Server.Globals.Time + 5.0) : (float)(Server.Globals.Time + 0.5);

			return true;
		}

		return false;
	}

	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		if ( distance <= 64f && dot >= 0.7f )
			return Server.RandomLong( 0, 3 ) == 0;

		return false;
	}

	public override bool CheckMeleeAttack2( float dot, float distance )
	{
		if ( distance <= 64f && dot >= 0.7f && !HasConditions( ConditionCanMeleeAttack1 ) )
			return true;

		return false;
	}

	public override bool ValidateHintType( short hint )
	{
		for ( var i = 0; i < PitdroneHints.Length; i++ )
		{
			if ( PitdroneHints[i] == hint )
				return true;
		}

		Util.Alert( AlertType.AiConsole, "Couldn't validate hint type" );
		return false;
	}

	public override int SoundMask()
	{
		return WorldSound.World | WorldSound.Combat | WorldSound.Carcass | WorldSound.Meat | WorldSound.Garbage | WorldSound.Player;
	}

	public override int Classify() => ClassAlienPredator;

	public override void IdleSound()
	{
		// Intentionally empty in the Opposing Force SDK.
	}

	public override void PainSound()
	{
		var pitch = Server.RandomLong( 85, 120 );

		Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( PainSounds ), 1f, Server.AttenuationNormal, 0, pitch );
	}

	public override void AlertSound()
	{
		var pitch = Server.RandomLong( 140, 160 );

		Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( AlertSounds ), 1f, Server.AttenuationNormal, 0, pitch );
	}

	public override void SetYawSpeed()
	{
		YawSpeed = 90f;
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		var skill = HalfLifeDll.SkillData;

		switch ( monsterEvent.Event )
		{
			case AnimEventSpit:
				{
					if ( _initialAmmo != -1 && GetBodygroup( BodygroupWeapons ) != WeaponEmpty )
					{
						if ( EnemyEntity is not { } enemy )
							break;

						var globals = Server.Globals;

						globals.MakeVectors( Angles );

						// !!!HACKHACK - the spot at which the spit originates (in front of the mouth) was measured in 3ds and hardcoded here.
						var spitOffset = (globals.Forward * 15f) + (globals.Up * 36f);
						spitOffset = Origin + spitOffset;
						var spitDirection = Util.Normalize( (enemy.Origin + enemy.ViewOffset) - spitOffset );

						spitDirection.x += Server.RandomFloat( -0.05f, 0.05f );
						spitDirection.y += Server.RandomFloat( -0.05f, 0.05f );
						spitDirection.z += Server.RandomFloat( -0.05f, 0f );

						// spew the spittle temporary ents.
						Server.MessageBegin( MessageDest.Pvs, Server.TempEntityMessage, spitOffset );
						Server.WriteByte( TempEntity.SpriteSpray );
						Server.WriteCoord( spitOffset.x );
						Server.WriteCoord( spitOffset.y );
						Server.WriteCoord( spitOffset.z );
						Server.WriteCoord( spitDirection.x );
						Server.WriteCoord( spitDirection.y );
						Server.WriteCoord( spitDirection.z );
						Server.WriteShort( _spitSprite );
						Server.WriteByte( 10 );
						Server.WriteByte( 110 );
						Server.WriteByte( 25 );
						Server.MessageEnd();

						CPitdroneSpike.Shoot( this, spitOffset, spitDirection * 900f, MathLib.VectorAngles( spitDirection ) );

						var ammoSubModel = GetBodygroup( BodygroupWeapons );

						if ( ammoSubModel == WeaponOne )
						{
							ammoSubModel = WeaponEmpty;
						}
						else
						{
							++ammoSubModel;
						}

						SetBodygroup( BodygroupWeapons, ammoSubModel );
						AmmoLoaded--;
					}

					break;
				}

			case AnimEventBite:
				{
					if ( CheckTraceHullAttack( 70f, (int)skill.PitdroneDmgBite, DamageSlash ) is { } bitten )
					{
						bitten.Velocity -= Server.Globals.Forward * 100f;
						bitten.Velocity += Server.Globals.Up * 100f;
					}

					break;
				}

			case AnimEventTailWhip:
				{
					if ( CheckTraceHullAttack( 70f, (int)skill.PitdroneDmgWhip, DamageClub | DamageAlwaysGib ) is { } whipped )
					{
						whipped.PunchAngle = whipped.PunchAngle with { z = -20f, x = 20f };
						whipped.Velocity += Server.Globals.Right * 200f;
						whipped.Velocity += Server.Globals.Up * 100f;
					}

					break;
				}

			case AnimEventHop:
				{
					var gravity = Cvar.GetFloat( "sv_gravity" );

					// throw the pit drone up into the air on this frame.
					EntityFlags &= ~EntityFlags.OnGround;

					// jump into air for 0.8 (24/30) seconds
					Velocity = Velocity with { z = (float)(Velocity.z + (0.625 * gravity * 0.5)) };
					break;
				}

			case AnimEventThrow:
				{
					// pit drone throws its prey IF the prey is a client.
					if ( CheckTraceHullAttack( 70f, 0, 0 ) is { } thrown )
					{
						var pitch = (int)Server.RandomFloat( 90f, 110f );

						switch ( Server.RandomLong( 0, 1 ) )
						{
							case 0:
								Sound.EmitDyn( this, SoundChannel.Weapon, BiteSounds[0], 1f, Server.AttenuationNormal, 0, pitch );
								break;
							case 1:
								Sound.EmitDyn( this, SoundChannel.Weapon, BiteSounds[1], 1f, Server.AttenuationNormal, 0, pitch );
								break;
						}

						// screeshake transforms the viewmodel as well as the viewangle. No problems with seeing the ends of the viewmodels.
						Util.ScreenShake( thrown.Origin, 25f, 1.5f, 0.7f, 2f );

						if ( thrown.IsPlayer )
						{
							var globals = Server.Globals;

							globals.MakeVectors( Angles );
							thrown.Velocity = thrown.Velocity + (globals.Forward * 300f) + (globals.Up * 300f);
						}
					}

					break;
				}

			case AnimEventReload:
				{
					if ( _initialAmmo == -1 )
					{
						AmmoLoaded = 0;
					}
					else
					{
						SetBodygroup( BodygroupWeapons, WeaponFull );
						AmmoLoaded = 6;
					}

					ClearConditions( ConditionNoAmmoLoaded );
					break;
				}

			default:
				base.HandleAnimEvent( monsterEvent );
				break;
		}
	}

	public override void Spawn()
	{
		Precache();

		SetModel( "models/pit_drone.mdl" );
		SetSize( new Vector3( -16f, -16f, 0f ), new Vector3( 16f, 16f, 48f ) );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorGreen;
		Effects = 0;
		Health = HalfLifeDll.SkillData.PitdroneHealth;
		FieldOfView = ViewFieldWide;
		MonsterState = MonsterState.None;

		_nextSpikeTime = (float)Server.Globals.Time;

		if ( _initialAmmo == -1 )
		{
			SetBodygroup( BodygroupWeapons, WeaponFull );
		}
		else if ( _initialAmmo <= 0 )
		{
			_initialAmmo = -1;
			SetBodygroup( BodygroupWeapons, WeaponEmpty );
		}
		else
		{
			// TODO: constrain value to valid range (as in SDK)
			SetBodygroup( BodygroupWeapons, (WeaponOne + 1) - _initialAmmo );
		}

		if ( _initialAmmo == -1 )
			_initialAmmo = 0;

		AmmoLoaded = _initialAmmo;

		_nextEatTime = (float)Server.Globals.Time;

		MonsterInit();
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/pit_drone.mdl" );
		Server.PrecacheModel( "models/pit_drone_gibs.mdl" );

		Util.PrecacheOther( "pitdronespike" );

		_spitSprite = Server.PrecacheModel( "sprites/tinyspit.spr" ); // client side spittle.

		Server.PrecacheSound( "zombie/claw_miss2.wav" ); // because we use the basemonster SWIPE animation event

		PrecacheSounds( AlertSounds );
		PrecacheSounds( AttackSpikeSounds );
		PrecacheSounds( CommunicateSounds );
		PrecacheSounds( DeathSounds );
		PrecacheSounds( HuntSounds );
		PrecacheSounds( IdleSounds );
		PrecacheSounds( MeleeSounds );
		PrecacheSounds( PainSounds );

		Server.PrecacheSound( "pitdrone/pit_drone_run_on_grate.wav" );
		PrecacheSounds( BiteSounds );
	}

	public override void RunAi()
	{
		// first, do base class stuff
		base.RunAi();

		if ( EnemyEntity is { } enemy && Activity == Activity.Run )
		{
			// chasing enemy. Sprint for last bit
			if ( MathLib.Length2D( Origin - enemy.Origin ) < SprintDistance )
				FrameRate = 1.25f;
		}
	}

	public override Schedule GetSchedule()
	{
		switch ( MonsterState )
		{
			case MonsterState.Alert:
				{
					if ( HasConditions( ConditionLightDamage | ConditionHeavyDamage ) )
						return GetScheduleOfType( PitdroneSchedule.HurtHop );

					if ( _nextEatTime <= Server.Globals.Time )
					{
						if ( HasConditions( ConditionSmellFood ) )
						{
							var sound = BestScent();

							if ( sound is not null && (!IsInViewCone( sound.Origin ) || !IsVisible( sound.Origin )) )
							{
								_nextEatTime = (float)(Server.Globals.Time + 90);

								// scent is behind or occluded
								return GetScheduleOfType( PitdroneSchedule.SniffAndEat );
							}

							_nextEatTime = (float)(Server.Globals.Time + 90);

							// food is right out in the open. Just go get it.
							return GetScheduleOfType( PitdroneSchedule.Eat );
						}

						if ( HasConditions( ConditionSmell ) )
						{
							// there's something stinky.
							var sound = BestScent();

							if ( sound is not null )
							{
								_nextEatTime = (float)(Server.Globals.Time + 90);
								return GetScheduleOfType( PitdroneSchedule.Wallow );
							}
						}
					}

					break;
				}

			case MonsterState.Combat:
				{
					// dead enemy
					if ( HasConditions( ConditionEnemyDead ) )
					{
						// call base class, all code to handle dead enemies is centralized there.
						return base.GetSchedule();
					}

					if ( HasConditions( ConditionNewEnemy ) )
						return GetScheduleOfType( ScheduleType.WakeAngry );

					if ( HasConditions( ConditionNoAmmoLoaded ) && _initialAmmo != -1 )
						return GetScheduleOfType( PitdroneSchedule.CoverAndReload );

					if ( HasConditions( ConditionCanRangeAttack1 ) )
						return GetScheduleOfType( ScheduleType.RangeAttack1 );

					if ( HasConditions( ConditionCanMeleeAttack1 ) )
						return GetScheduleOfType( ScheduleType.MeleeAttack1 );

					if ( HasConditions( ConditionCanMeleeAttack2 ) )
						return GetScheduleOfType( ScheduleType.MeleeAttack2 );

					return GetScheduleOfType( ScheduleType.ChaseEnemy );
				}
		}

		return base.GetSchedule();
	}

	public override Schedule GetScheduleOfType( int type )
	{
		return type switch
		{
			ScheduleType.RangeAttack1 => PitdroneAi.PitdroneRangeAttack1,
			PitdroneSchedule.HurtHop => PitdroneAi.PitdroneHurtHop,
			PitdroneSchedule.Eat => PitdroneAi.PitdroneEat,
			PitdroneSchedule.SniffAndEat => PitdroneAi.PitdroneSniffAndEat,
			PitdroneSchedule.Wallow => PitdroneAi.PitdroneWallow,
			ScheduleType.ChaseEnemy => PitdroneAi.PitdroneChaseEnemy,
			PitdroneSchedule.CoverAndReload => PitdroneAi.PitdroneHideReload,
			PitdroneSchedule.WaitFaceEnemy => PitdroneAi.PitdroneWaitInCover,
			_ => base.GetScheduleOfType( type )
		};
	}

	public override void StartTask( Task task )
	{
		TaskStatus = TaskState.Running;

		switch ( task.Id )
		{
			case PitdroneTask.HopTurn:
				{
					SetActivity( Activity.Hop );
					MakeIdealYaw( EnemyLastKnownPosition );
					break;
				}

			case TaskId.GetPathToEnemy:
				{
					if ( EnemyEntity is { } enemy && BuildRoute( enemy.Origin, MoveFlag.ToEnemy, enemy ) )
					{
						TaskStatus = TaskState.Complete;
					}
					else
					{
						Util.Alert( AlertType.AiConsole, "GetPathToEnemy failed!!\n" );
						TaskFail();
					}

					break;
				}

			default:
				base.StartTask( task );
				break;
		}
	}

	public override void RunTask( Task task )
	{
		if ( task.Id != PitdroneTask.HopTurn )
		{
			base.RunTask( task );
			return;
		}

		MakeIdealYaw( EnemyLastKnownPosition );
		ChangeYaw( (int)YawSpeed );

		if ( SequenceFinished )
			TaskStatus = TaskState.Complete;
	}

	public override void CheckAmmo()
	{
		if ( _initialAmmo != -1 && AmmoLoaded <= 0 )
			SetConditions( ConditionNoAmmoLoaded );
	}

	public override void GibMonster()
	{
		Sound.Emit( this, SoundChannel.Weapon, "common/bodysplat.wav", 1f, Server.AttenuationNormal );

		if ( Cvar.GetFloat( "violence_agibs" ) != 0f ) // Should never get here, but someone might call it directly
		{
			// Note: the original doesn't check for German censorship
			SpawnPitdroneGibs( PitdroneGibCount );
		}

		// don't remove players!
		SetThink( SubRemove );
		NextThink = (float)Server.Globals.Time;
	}

	public override bool KeyValue( string key, string value )
	{
		if ( key == "initammo" )
		{
			_initialAmmo = Util.Atoi( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	private void SpawnPitdroneGibs( int count )
	{
		for ( var i = 0; i < count; i++ )
		{
			var gib = Server.CreateEntity<Gib>();

			if ( HalfLifeDll.Language == HalfLifeDll.LanguageGerman )
			{
				gib.Spawn( "models/germangibs.mdl" );
				gib.Body = Server.RandomLong( 0, GermanGibCount - 1 );
			}
			else
			{
				gib.Spawn( "models/pit_drone_gibs.mdl" );
				gib.Body = Server.RandomLong( 0, PitdroneGibSubModelCount - 1 );
			}

			// spawn the gib somewhere in the monster's bounding volume
			var x = AbsMin.x + (Size.x * Server.RandomFloat( 0f, 1f ));
			var y = AbsMin.y + (Size.y * Server.RandomFloat( 0f, 1f ));
			var z = AbsMin.z + (Size.z * Server.RandomFloat( 0f, 1f )) + 1f;

			gib.Origin = new Vector3( x, y, z );

			// make the gib fly away from the attack vector
			var velocity = AttackDir * -1f;

			// mix in some noise
			velocity.x += Server.RandomFloat( -0.25f, 0.25f );
			velocity.y += Server.RandomFloat( -0.25f, 0.25f );
			velocity.z += Server.RandomFloat( -0.25f, 0.25f );

			gib.Velocity = velocity * Server.RandomFloat( 300f, 400f );

			var pitch = Server.RandomFloat( 100f, 200f );
			var yaw = Server.RandomFloat( 100f, 300f );

			gib.AVelocity = new Vector3( pitch, yaw, gib.AVelocity.z );

			// copy owner's blood color
			gib.GibBloodColor = BloodColor;

			if ( Health > -50f )
			{
				gib.Velocity *= 0.7f;
			}
			else if ( Health > -200f )
			{
				gib.Velocity *= 2f;
			}
			else
			{
				gib.Velocity *= 4f;
			}

			gib.Solid = Solid.BBox;
			Server.SetSize( gib, Vector3.Zero, Vector3.Zero );

			gib.LimitVelocity();
		}
	}
}
