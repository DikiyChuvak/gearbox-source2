using GoldSrc;

namespace HalfLife;

// Schedules shared by CRecruit and CDrillSergeant. The SDK class-specific
// schedule tables are identical apart from their symbol names.
[SkipHotload]
public static class TrainingAllyAi
{
	public static readonly Schedule Follow = new( "Follow",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Danger,
		new( TaskId.MoveToTargetRange, 128f ),
		new( TaskId.SetSchedule, ScheduleType.TargetFace ) );

	public static readonly Schedule EnemyDraw = new( "Barney Enemy Draw",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Arm ) );

	public static readonly Schedule FaceTarget = new( "FaceTarget",
		TalkMonster.ConditionClientPush | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Danger,
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceTarget ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.SetSchedule, ScheduleType.TargetChase ) );

	public static readonly Schedule IdleStand = new( "IdleStand",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionSmell | BaseMonster.ConditionProvoked,
		WorldSound.Combat | WorldSound.Danger | WorldSound.Meat | WorldSound.Carcass | WorldSound.Garbage,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TalkTask.HeadReset ) );

	public static readonly Schedule[] List =
	[
		Follow,
		EnemyDraw,
		FaceTarget,
		IdleStand
	];
}

// Shared implementation of CRecruit and CDrillSergeant from the Opposing Force SDK.
// Both classes are copies of Barney/CTalkMonster and differ only in model and
// sentence prefix ("RC" vs "DR").
public abstract class TrainingAllyBase : TalkMonster
{
	private const int AnimEventDraw = 2;
	private const int AnimEventShoot = 3;
	private const int AnimEventHolster = 4;

	protected const int BodyGunHolstered = 0;
	protected const int BodyGunDrawn = 1;
	protected const int BodyGunGone = 2;

	protected abstract string AllyModel { get; }
	protected abstract string TalkPrefix { get; }
	protected virtual float SpawnHealth => HalfLifeDll.SkillData.BarneyHealth;

	protected string Sentence( string suffix ) => $"{TalkPrefix}_{suffix}";

	[Save( FieldType.Boolean )]
	protected bool _gunDrawn;
	[Save( FieldType.Time )]
	protected float _painTime;
	[Save( FieldType.Time )]
	protected float _checkAttackTime;
	[Save( FieldType.Boolean )]
	protected bool _lastAttackCheck;
	[Save( FieldType.Float )]
	protected float _playerDamage;
	[Save( FieldType.Boolean )]
	private bool _startSuspicious;

	public override ObjectCaps ObjectCaps => base.ObjectCaps | ObjectCaps.ImpulseUse;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, TrainingAllyAi.List ) ?? base.ScheduleFromName( name );

	public override bool KeyValue( string key, string value )
	{
		// Inherited from CTalkMonster::KeyValue in the SDK. UseSentence/UnUseSentence
		// are handled by TalkMonster.KeyValue.
		if ( key == "suspicious" )
		{
			_startSuspicious = Util.Atoi( value ) != 0;
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void PrescheduleThink()
	{
		base.PrescheduleThink();

		if ( _startSuspicious && !HasMemory( MemoryProvoked ) )
		{
			Util.Alert( AlertType.Console, "Talk Monster Pre-Provoked\n" );
			Remember( MemoryProvoked );
		}
	}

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

	public override int Classify() => ClassHumanMilitaryFriendly;

	// CRecruit/CDrillSergeant return CBaseMonster::GetIdealState() directly.
	public override MonsterState GetIdealState() => base.GetIdealState();

	public override bool CanBecomeRagdoll() => Cvar.GetFloat( "violence_hgibs" ) != 0f;

	public override void AlertSound()
	{
		if ( EnemyEntity is not null && OkToSpeak() )
			PlaySentence( Sentence( "ATTACK" ), Server.RandomFloat( 2.8f, 3.2f ), Server.VolumeNormal, Server.AttenuationIdle );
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

	public virtual void BarneyFirePistol()
	{
		Server.Globals.MakeVectors( Angles );

		var shootOrigin = Origin + new Vector3( 0f, 0f, 55f );
		var shootDirection = ShootAtEnemy( shootOrigin );

		SetBlending( 0, MathLib.VectorAngles( shootDirection ).x );
		Effects = Effects.MuzzleFlash;

		FireBullets( 1, shootOrigin, shootDirection, BasePlayerWeapon.Cone2Degrees, 1024f, Bullet.Monster9mm );

		var pitchShift = Server.RandomLong( 0, 20 );

		// Only shift about half the time
		if ( pitchShift > 10 )
			pitchShift = 0;
		else
			pitchShift -= 5;

		Sound.EmitDyn( this, SoundChannel.Weapon, "barney/ba_attack2.wav", 1f, Server.AttenuationNormal, 0, 100 + pitchShift );

		SoundEnt.InsertSound( WorldSound.Combat, Origin, 384, 0.3f );

		// UNDONE: Reload?
		AmmoLoaded--; // take away a bullet!
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case AnimEventShoot:
				BarneyFirePistol();
				break;

			case AnimEventDraw:
				// Bodygroup switches here so the ally can pull the gun from its holster.
				Body = BodyGunDrawn;
				_gunDrawn = true;
				break;

			case AnimEventHolster:
				// Change bodygroup to replace the gun in the holster.
				Body = BodyGunHolstered;
				_gunDrawn = false;
				break;

			default:
				base.HandleAnimEvent( monsterEvent );
				break;
		}
	}

	public override void Spawn()
	{
		Precache();

		SetModel( AllyModel );
		SetSize( HumanHullMin, HumanHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorRed;
		Health = SpawnHealth;
		ViewOffset = new Vector3( 0f, 0f, 50f ); // position of the eyes relative to monster's origin.
		FieldOfView = ViewFieldWide; // note: we need a wide field of view so NPC will notice player and say hello
		MonsterState = MonsterState.None;

		Body = BodyGunHolstered; // gun in holster
		_gunDrawn = false;

		Capability = CapabilityHear | CapabilityTurnHead | CapabilityDoorsGroup;

		MonsterInit();
		SetUse( FollowerUse );
	}

	public override void Precache()
	{
		Server.PrecacheModel( AllyModel );

		Server.PrecacheSound( "barney/ba_attack1.wav" );
		Server.PrecacheSound( "barney/ba_attack2.wav" );

		Server.PrecacheSound( "barney/ba_pain1.wav" );
		Server.PrecacheSound( "barney/ba_pain2.wav" );
		Server.PrecacheSound( "barney/ba_pain3.wav" );

		Server.PrecacheSound( "barney/ba_die1.wav" );
		Server.PrecacheSound( "barney/ba_die2.wav" );
		Server.PrecacheSound( "barney/ba_die3.wav" );

		// Every new ally must call this, otherwise
		// when a level is loaded, nobody will talk (time is reset to 0)
		TalkInit();
		base.Precache();
	}

	public new void TalkInit()
	{
		base.TalkInit();

		// Training ally speech group names (group names are in sentences.txt)
		Groups[TalkGroup.Answer] = $"{TalkPrefix}_ANSWER";
		Groups[TalkGroup.Question] = $"{TalkPrefix}_QUESTION";
		Groups[TalkGroup.Idle] = $"{TalkPrefix}_IDLE";
		Groups[TalkGroup.Stare] = $"{TalkPrefix}_STARE";
		Groups[TalkGroup.Use] = $"{TalkPrefix}_OK";
		Groups[TalkGroup.UnUse] = $"{TalkPrefix}_WAIT";
		Groups[TalkGroup.Stop] = $"{TalkPrefix}_STOP";

		Groups[TalkGroup.NoShoot] = $"{TalkPrefix}_SCARED";
		Groups[TalkGroup.Hello] = $"{TalkPrefix}_HELLO";

		Groups[TalkGroup.PlayerHurt1] = $"!{TalkPrefix}_CUREA";
		Groups[TalkGroup.PlayerHurt2] = $"!{TalkPrefix}_CUREB";
		Groups[TalkGroup.PlayerHurt3] = $"!{TalkPrefix}_CUREC";

		Groups[TalkGroup.PreHello] = null; // "{TalkPrefix}_PHELLO"; // UNDONE
		Groups[TalkGroup.PreIdle] = null; // "{TalkPrefix}_PIDLE"; // UNDONE
		Groups[TalkGroup.PreQuestion] = $"{TalkPrefix}_PQUEST"; // UNDONE

		Groups[TalkGroup.Smell] = $"{TalkPrefix}_SMELL";

		Groups[TalkGroup.Wound] = $"{TalkPrefix}_WOUND";
		Groups[TalkGroup.Mortal] = $"{TalkPrefix}_MORTAL";

		// Get voice for head - just one voice for now
		VoicePitch = 100;
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		// Make sure friends talk about it if player hurts talkmonsters...
		var result = base.TakeDamage( inflictor, attacker, damage, damageType );

		if ( !IsAlive || DeadFlag == DeadDying )
			return result;

		if ( MonsterState == MonsterState.Prone || attacker is null || (attacker.EntityFlags & EntityFlags.Client) != EntityFlags.Client )
			return result;

		_playerDamage += damage;

		// This is a heuristic to determine if the player intended to harm me.
		// If I have an enemy, we can't establish intent (may just be crossfire).
		if ( EnemyEntity is not { } enemy )
		{
			// If the player was facing directly at me, or I'm already suspicious, get mad
			if ( HasMemory( MemorySuspicious ) || IsFacing( attacker, Origin ) )
			{
				// Alright, now I'm pissed!
				PlaySentence( Sentence( "MAD" ), 4f, Server.VolumeNormal, Server.AttenuationNormal );

				Remember( MemoryProvoked );
				StopFollowing( true );
			}
			else
			{
				// Hey, be careful with that
				PlaySentence( Sentence( "SHOT" ), 4f, Server.VolumeNormal, Server.AttenuationNormal );
				Remember( MemorySuspicious );
			}
		}
		else if ( !enemy.IsPlayer && DeadFlag == DeadNo )
		{
			PlaySentence( Sentence( "SHOT" ), 4f, Server.VolumeNormal, Server.AttenuationNormal );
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
					return TrainingAllyAi.EnemyDraw;
				}

				break;

			// Hook these to make a looping schedule
			case ScheduleType.TargetFace:
				// Call base class default so the ally will talk when 'used'
				schedule = base.GetScheduleOfType( type );

				return schedule == DefaultAi.IdleStand ? TrainingAllyAi.FaceTarget : schedule;

			case ScheduleType.TargetChase:
				return TrainingAllyAi.Follow;

			case ScheduleType.IdleStand:
				// Call base class default so the ally will talk when standing during idle
				schedule = base.GetScheduleOfType( type );

				return schedule == DefaultAi.IdleStand ? TrainingAllyAi.IdleStand : schedule;
		}

		return base.GetScheduleOfType( type );
	}

	public override Schedule GetSchedule()
	{
		if ( HasConditions( ConditionHearSound ) && BestSound() is { } sound && (sound.Type & WorldSound.Danger) != 0 )
			return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );

		if ( HasConditions( ConditionEnemyDead ) && OkToSpeak() )
			PlaySentence( Sentence( "KILL" ), 4f, Server.VolumeNormal, Server.AttenuationNormal );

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

	public override void DeclineFollowing()
	{
		PlaySentence( Sentence( "POK" ), 2f, Server.VolumeNormal, Server.AttenuationNormal );
	}

	private static bool IsFacing( BaseEntity test, Vector3 reference )
	{
		var direction = Util.Normalize( (reference - test.Origin) with { z = 0f } );

		MathLib.AngleVectors( test.ViewAngle with { x = 0f }, out var forward, out _, out _ );

		return Vector3.Dot( forward, direction ) > 0.96;
	}
}

[LinkEntityToClass( "monster_recruit" )]
public class Recruit : TrainingAllyBase
{
	protected override string AllyModel => "models/recruit.mdl";
	protected override string TalkPrefix => "RC";
}

[LinkEntityToClass( "monster_drillsergeant" )]
public class DrillSergeant : TrainingAllyBase
{
	protected override string AllyModel => "models/drill.mdl";
	protected override string TalkPrefix => "DR";
}
