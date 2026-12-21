using GoldSrc;

namespace HalfLife;

[SkipHotload]
public static class OtisAi
{
	public static readonly Schedule OtFollow = new( "Follow",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Danger,
		new( TaskId.MoveToTargetRange, 128f ),
		new( TaskId.SetSchedule, ScheduleType.TargetFace ) );

	public static readonly Schedule OtisEnemyDraw = new( "Otis Enemy Draw",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Arm ) );

	public static readonly Schedule OtFaceTarget = new( "FaceTarget",
		TalkMonster.ConditionClientPush | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Danger,
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceTarget ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.SetSchedule, ScheduleType.TargetChase ) );

	public static readonly Schedule IdleOtStand = new( "IdleStand",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionSmell | BaseMonster.ConditionProvoked,
		WorldSound.Combat | WorldSound.Danger | WorldSound.Meat | WorldSound.Carcass | WorldSound.Garbage,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TalkTask.HeadReset ) );

	public static readonly Schedule[] List =
	[
		OtFollow,
		OtisEnemyDraw,
		OtFaceTarget,
		IdleOtStand
	];
}

[LinkEntityToClass( "monster_otis" )]
public class Otis : TalkMonster
{
	private const int AnimEventDraw = 2;
	private const int AnimEventShoot = 3;
	private const int AnimEventHolster = 4;

	// OtisBodyGroup: Weapons = 1 (0 = none/holstered, 1 = Desert Eagle, 2 = donut), Heads = 2 (0 = hair, 1 = balding)
	private const int BodygroupWeapons = 1;
	private const int BodygroupHeads = 2;

	private const int WeaponRandom = -1;
	private const int WeaponNone = 0;
	private const int WeaponDesertEagle = 1;

	private const int HeadRandom = -1;

	[Save( FieldType.Boolean )]
	private bool _gunDrawn;
	[Save( FieldType.Time )]
	private float _painTime;
	[Save( FieldType.Time )]
	private float _checkAttackTime;
	[Save( FieldType.Boolean )]
	private bool _lastAttackCheck;
	// Not used by the SDK AI, kept because it is part of COtis::m_SaveData
	[Save( FieldType.Float )]
	protected float _playerDamage;
	[Save( FieldType.Integer )]
	private int _head;
	[Save( FieldType.Integer )]
	private int _bodyState;

	public override ObjectCaps ObjectCaps => base.ObjectCaps | ObjectCaps.ImpulseUse;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, OtisAi.List ) ?? base.ScheduleFromName( name );

	public override void StartTask( Task task ) => base.StartTask( task );

	public override void RunTask( Task task )
	{
		if ( task.Id == TaskId.RangeAttack1 && EnemyEntity is { IsPlayer: true } )
			FrameRate = 1.5f;

		base.RunTask( task );
	}

	public override int SoundMask()
	{
		return WorldSound.World | WorldSound.Combat | WorldSound.Carcass | WorldSound.Meat | WorldSound.Garbage | WorldSound.Danger | WorldSound.Player;
	}

	public override int Classify() => ClassPlayerAlly;

	public override bool CanBecomeRagdoll() => Cvar.GetFloat( "violence_hgibs" ) != 0f;

	public override void AlertSound()
	{
		if ( EnemyEntity is not null && OkToSpeak() )
			PlaySentence( "OT_ATTACK", Server.RandomFloat( 2.8f, 3.2f ), Server.VolumeNormal, Server.AttenuationIdle );
	}

	public override void SetYawSpeed() => YawSpeed = Activity == Activity.Run ? 90f : 70f;

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( distance > 1024f || dot < 0.5 )
			return false;

		if ( Server.Globals.Time > _checkAttackTime )
		{
			var shootOrigin = Origin + new Vector3( 0f, 0f, 55f );
			var enemy = EnemyEntity;
			var shootTarget = enemy.BodyTarget( shootOrigin ) - enemy.Origin + EnemyLastKnownPosition;
			var trace = Util.TraceLine( shootOrigin, shootTarget, DontIgnoreMonsters, this );

			_lastAttackCheck = trace.Fraction == 1f || (trace.Ent is not null && trace.Ent == enemy);
			_checkAttackTime = (float)(Server.Globals.Time + 1.5);
		}

		return _lastAttackCheck;
	}

	public virtual void OtisFirePistol()
	{
		Server.Globals.MakeVectors( Angles );

		var shootOrigin = Origin + new Vector3( 0f, 0f, 55f );
		var shootDirection = ShootAtEnemy( shootOrigin );

		SetBlending( 0, MathLib.VectorAngles( shootDirection ).x );
		Effects = Effects.MuzzleFlash;

		FireBullets( 1, shootOrigin, shootDirection, BasePlayerWeapon.Cone2Degrees, 1024f, Bullet.Player357 );

		var pitchShift = Server.RandomLong( 0, 20 );

		// Only shift about half the time
		if ( pitchShift > 10 )
			pitchShift = 0;
		else
			pitchShift -= 5;

		Sound.EmitDyn( this, SoundChannel.Weapon, "weapons/de_shot1.wav", 1f, Server.AttenuationNormal, 0, 100 + pitchShift );

		SoundEnt.InsertSound( WorldSound.Combat, Origin, 384, 0.3f );

		// UNDONE: Reload?
		AmmoLoaded--;
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case AnimEventShoot:
				OtisFirePistol();
				break;

			case AnimEventDraw:
				// Otis's bodygroup switches here so he can pull gun from holster
				if ( GetBodygroup( BodygroupWeapons ) == WeaponNone )
				{
					SetBodygroup( BodygroupWeapons, WeaponDesertEagle );
					_bodyState = WeaponDesertEagle;
					_gunDrawn = true;
				}

				break;

			case AnimEventHolster:
				// Change bodygroup to replace gun in holster
				if ( GetBodygroup( BodygroupWeapons ) == WeaponDesertEagle )
				{
					SetBodygroup( BodygroupWeapons, WeaponNone );
					_bodyState = WeaponNone;
					_gunDrawn = false;
				}

				break;

			default:
				base.HandleAnimEvent( monsterEvent );
				break;
		}
	}

	public override void Spawn()
	{
		Precache();

		SetModel( "models/otis.mdl" );
		SetSize( HumanHullMin, HumanHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorRed;
		Health = HalfLifeDll.SkillData.OtisHealth;
		ViewOffset = new Vector3( 0f, 0f, 50f );
		FieldOfView = ViewFieldWide;
		MonsterState = MonsterState.None;

		Capability = CapabilityHear | CapabilityTurnHead | CapabilityDoorsGroup;

		// Note: This originally didn't use SetBodygroup
		if ( _head == HeadRandom )
			_head = Server.RandomLong( 0, 1 );

		if ( _bodyState == WeaponRandom )
			_bodyState = WeaponNone;

		SetBodygroup( BodygroupWeapons, _bodyState );
		SetBodygroup( BodygroupHeads, _head );

		_gunDrawn = _bodyState == WeaponDesertEagle;

		MonsterInit();
		SetUse( FollowerUse );
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/otis.mdl" );

		Server.PrecacheSound( "barney/ba_attack1.wav" );
		Server.PrecacheSound( "barney/ba_attack2.wav" );

		Server.PrecacheSound( "weapons/de_shot1.wav" );

		Server.PrecacheSound( "barney/ba_pain1.wav" );
		Server.PrecacheSound( "barney/ba_pain2.wav" );
		Server.PrecacheSound( "barney/ba_pain3.wav" );

		Server.PrecacheSound( "barney/ba_die1.wav" );
		Server.PrecacheSound( "barney/ba_die2.wav" );
		Server.PrecacheSound( "barney/ba_die3.wav" );

		// Every new otis must call this, otherwise
		// when a level is loaded, nobody will talk (time is reset to 0)
		TalkInit();
		base.Precache();
	}

	// Init talk data
	public new void TalkInit()
	{
		base.TalkInit();

		// Otis speech group names (group names are in sentences.txt)
		Groups[TalkGroup.Answer] = "OT_ANSWER";
		Groups[TalkGroup.Question] = "OT_QUESTION";
		Groups[TalkGroup.Idle] = "OT_IDLE";
		Groups[TalkGroup.Stare] = "OT_STARE";
		Groups[TalkGroup.Use] = "OT_OK";
		Groups[TalkGroup.UnUse] = "OT_WAIT";
		Groups[TalkGroup.Stop] = "OT_STOP";

		Groups[TalkGroup.NoShoot] = "OT_SCARED";
		Groups[TalkGroup.Hello] = "OT_HELLO";

		Groups[TalkGroup.PlayerHurt1] = "!OT_CUREA";
		Groups[TalkGroup.PlayerHurt2] = "!OT_CUREB";
		Groups[TalkGroup.PlayerHurt3] = "!OT_CUREC";

		Groups[TalkGroup.PreHello] = null;      // "OT_PHELLO"; // UNDONE
		Groups[TalkGroup.PreIdle] = null;       // "OT_PIDLE"; // UNDONE
		Groups[TalkGroup.PreQuestion] = "OT_PQUEST"; // UNDONE

		Groups[TalkGroup.Smell] = "OT_SMELL";

		Groups[TalkGroup.Wound] = "OT_WOUND";
		Groups[TalkGroup.Mortal] = "OT_MORTAL";

		// Get voice for head - just one otis voice for now
		VoicePitch = 100;
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		// Make sure friends talk about it if player hurts talkmonsters...
		var result = base.TakeDamage( inflictor, attacker, damage, damageType );

		if ( !IsAlive || DeadFlag == DeadDying )
			return result;

		if ( MonsterState == MonsterState.Prone || (attacker.EntityFlags & EntityFlags.Client) != EntityFlags.Client )
			return result;

		_playerDamage += damage;

		// This is a heuristic to determine if the player intended to harm me
		// If I have an enemy, we can't establish intent (may just be crossfire)
		if ( EnemyEntity is not { } enemy )
		{
			// If the player was facing directly at me, or I'm already suspicious, get mad
			if ( HasMemory( MemorySuspicious ) || IsFacing( attacker, Origin ) )
			{
				// Alright, now I'm pissed!
				PlaySentence( "OT_MAD", 4f, Server.VolumeNormal, Server.AttenuationNormal );

				Remember( MemoryProvoked );
				StopFollowing( true );
			}
			else
			{
				// Hey, be careful with that
				PlaySentence( "OT_SHOT", 4f, Server.VolumeNormal, Server.AttenuationNormal );
				Remember( MemorySuspicious );
			}
		}
		else if ( !enemy.IsPlayer && DeadFlag == DeadNo )
		{
			PlaySentence( "OT_SHOT", 4f, Server.VolumeNormal, Server.AttenuationNormal );
		}

		return result;
	}

	public override void PainSound()
	{
		if ( Server.Globals.Time < _painTime )
			return;

		_painTime = Server.Globals.Time + Server.RandomFloat( 0.5f, 0.75f );

		Sound.EmitDyn( this, SoundChannel.Voice, $"barney/ba_pain{Server.RandomLong( 0, 2 ) + 1}.wav", 1f, Server.AttenuationNormal, 0, GetVoicePitch() );
	}

	public override void DeathSound()
	{
		Sound.EmitDyn( this, SoundChannel.Voice, $"barney/ba_die{Server.RandomLong( 0, 2 ) + 1}.wav", 1f, Server.AttenuationNormal, 0, GetVoicePitch() );
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		var hit = trace;

		switch ( hit.HitGroup )
		{
			case HitGroupChest:
			case HitGroupStomach:
				if ( (damageType & (DamageBullet | DamageSlash | DamageBlast)) != 0 )
					damage /= 2f;

				break;

			// TODO: Otis doesn't have a helmet, probably don't want his dome being bulletproof
			case 10:
				if ( (damageType & (DamageBullet | DamageSlash | DamageClub)) != 0 )
				{
					damage -= 20f;

					if ( damage <= 0f )
					{
						Util.Ricochet( hit.EndPos, 1f );
						damage = 0.01f;
					}
				}

				// Always a head shot
				hit.HitGroup = HitGroupHead;
				break;
		}

		base.TraceAttack( attacker, damage, direction, hit, damageType );
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		if ( GetBodygroup( BodygroupWeapons ) == WeaponDesertEagle )
		{
			// Drop the gun!
			SetBodygroup( BodygroupWeapons, WeaponNone );
			_bodyState = WeaponNone;

			var gunPosition = Server.GetAttachment( this, 0 );

			DropItem( "weapon_eagle", gunPosition, Vector3.Zero );
		}

		SetUse( null );
		base.Killed( attacker, gib );
	}

	public override Schedule GetScheduleOfType( int type )
	{
		Schedule schedule;

		switch ( type )
		{
			case ScheduleType.ArmWeapon:
				if ( EnemyEntity is not null )
				{
					// Face enemy, then draw.
					return OtisAi.OtisEnemyDraw;
				}

				break;

			// Hook these to make a looping schedule
			case ScheduleType.TargetFace:
				// Call base class default so that otis will talk when 'used'
				schedule = base.GetScheduleOfType( type );

				return schedule == DefaultAi.IdleStand ? OtisAi.OtFaceTarget : schedule;

			case ScheduleType.TargetChase:
				return OtisAi.OtFollow;

			case ScheduleType.IdleStand:
				// Call base class default so that otis will talk when standing during idle
				schedule = base.GetScheduleOfType( type );

				return schedule == DefaultAi.IdleStand ? OtisAi.IdleOtStand : schedule;
		}

		return base.GetScheduleOfType( type );
	}

	public override Schedule GetSchedule()
	{
		if ( HasConditions( ConditionHearSound ) && BestSound() is { } sound && (sound.Type & WorldSound.Danger) != 0 )
			return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );

		if ( HasConditions( ConditionEnemyDead ) && OkToSpeak() )
			PlaySentence( "OT_KILL", 4f, Server.VolumeNormal, Server.AttenuationNormal );

		switch ( MonsterState )
		{
			case MonsterState.Combat:
				// Dead enemy
				if ( HasConditions( ConditionEnemyDead ) )
				{
					// Call base class, all code to handle dead enemies is centralized there.
					return GetBaseSchedule();
				}

				// Always act surprised with a new enemy
				if ( HasConditions( ConditionNewEnemy ) && HasConditions( ConditionLightDamage ) )
					return GetScheduleOfType( ScheduleType.SmallFlinch );

				// Wait for one schedule to draw gun
				if ( !_gunDrawn )
					return GetScheduleOfType( ScheduleType.ArmWeapon );

				if ( HasConditions( ConditionHeavyDamage ) )
					return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );

				break;

			case MonsterState.Alert:
			case MonsterState.Idle:
				if ( HasConditions( ConditionLightDamage | ConditionHeavyDamage ) )
				{
					// Flinch if hurt
					return GetScheduleOfType( ScheduleType.SmallFlinch );
				}

				if ( EnemyEntity is null && IsFollowing )
				{
					if ( !TargetEntity.IsAlive )
					{
						// UNDONE: Comment about the recently dead player here?
						StopFollowing( false );
						break;
					}

					if ( HasConditions( ConditionClientPush ) )
						return GetScheduleOfType( TalkSchedule.MoveAwayFollow );

					return GetScheduleOfType( ScheduleType.TargetFace );
				}

				if ( HasConditions( ConditionClientPush ) )
					return GetScheduleOfType( TalkSchedule.MoveAway );

				// Try to say something about smells
				TrySmellTalk();
				break;
		}

		return base.GetSchedule();
	}

	public override MonsterState GetIdealState() => base.GetIdealState();

	public override void DeclineFollowing()
	{
		PlaySentence( "OT_POK", 2f, Server.VolumeNormal, Server.AttenuationNormal );
	}

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "head":
				_head = Util.Atoi( value );
				return true;
			case "bodystate":
				_bodyState = Util.Atoi( value );
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	private static bool IsFacing( BaseEntity test, Vector3 reference )
	{
		var direction = Util.Normalize( (reference - test.Origin) with { z = 0f } );

		MathLib.AngleVectors( test.ViewAngle with { x = 0f }, out var forward, out _, out _ );

		return Vector3.Dot( forward, direction ) > 0.96;
	}
}
