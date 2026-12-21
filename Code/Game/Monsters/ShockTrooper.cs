using System;
using GoldSrc;

namespace HalfLife;

public static class ShockTrooperBodyGroup
{
	public const int Weapons = 1;
}

public static class ShockTrooperWeapon
{
	public const int Roach = 0;
	public const int None = 1;
}

public static class ShockTrooperSchedule
{
	public const int Suppress = ScheduleType.LastCommon + 1;
	public const int EstablishLineOfFire = Suppress + 1;
	public const int CoverAndReload = Suppress + 2;
	public const int Sweep = Suppress + 3;
	public const int FoundEnemy = Suppress + 4;
	public const int Repel = Suppress + 5;
	public const int RepelAttack = Suppress + 6;
	public const int RepelLand = Suppress + 7;
	public const int WaitFaceEnemy = Suppress + 8;
	public const int TakeCoverFailed = Suppress + 9;
	public const int ElofFail = Suppress + 10;
}

public static class ShockTrooperTask
{
	public const int FaceTossDir = TaskId.LastCommon + 1;
	public const int SpeakSentence = FaceTossDir + 1;
	public const int CheckFire = FaceTossDir + 2;
}

[SkipHotload]
public static class ShockTrooperAi
{
	public static readonly Schedule Fail = new( "Grunt Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanMeleeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule CombatFail = new( "Grunt Combat Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule VictoryDance = new( "GruntVictoryDance",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceEnemy ),
		new( TaskId.Wait, 1.5f ),
		new( TaskId.GetPathToEnemyCorpse ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ) );

	public static readonly Schedule EstablishLineOfFire = new( "GruntEstablishLineOfFire",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack2 | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.SetFailSchedule, ShockTrooperSchedule.ElofFail ),
		new( TaskId.GetPathToEnemy ),
		new( ShockTrooperTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ) );

	public static readonly Schedule FoundEnemy = new( "GruntFoundEnemy",
		BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal1 ) );

	public static readonly Schedule CombatFace = new( "Combat Face",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceEnemy ),
		new( TaskId.Wait, 1.5f ),
		new( TaskId.SetSchedule, ShockTrooperSchedule.Sweep ) );

	public static readonly Schedule SignalSuppress = new( "SignalSuppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | ShockTrooper.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal2 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule Suppress = new( "Suppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | ShockTrooper.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule WaitInCover = new( "GruntWaitInCover",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionHearSound | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanMeleeAttack2,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 1f ) );

	public static readonly Schedule TakeCover = new( "TakeCover",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, ShockTrooperSchedule.TakeCoverFailed ),
		new( TaskId.Wait, 0.2f ),
		new( TaskId.FindCoverFromEnemy ),
		new( ShockTrooperTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.SetSchedule, ShockTrooperSchedule.WaitFaceEnemy ) );

	public static readonly Schedule GrenadeCover = new( "GrenadeCover",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FindCoverFromEnemy, 99f ),
		new( TaskId.FindFarNodeCoverFromEnemy, 384f ),
		new( TaskId.PlaySequence, (float)Activity.SpecialAttack1 ),
		new( TaskId.ClearMoveWait ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.SetSchedule, ShockTrooperSchedule.WaitFaceEnemy ) );

	public static readonly Schedule TossGrenadeCover = new( "TossGrenadeCover",
		0,
		0,
		new( TaskId.FaceEnemy ),
		new( TaskId.RangeAttack2 ),
		new( TaskId.SetSchedule, ScheduleType.TakeCoverFromEnemy ) );

	public static readonly Schedule TakeCoverFromBestSound = new( "GruntTakeCoverFromBestSound",
		0,
		0,
		new( TaskId.SetFailSchedule, ScheduleType.Cower ),
		new( TaskId.StopMoving ),
		new( TaskId.FindCoverFromBestSound ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.TurnLeft, 179f ) );

	public static readonly Schedule HideReload = new( "GruntHideReload",
		BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, ScheduleType.Reload ),
		new( TaskId.FindCoverFromEnemy ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.Reload ) );

	public static readonly Schedule Sweep = new( "Grunt Sweep",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionHearSound,
		WorldSound.World | WorldSound.Danger | WorldSound.Player,
		new( TaskId.TurnLeft, 179f ),
		new( TaskId.Wait, 1f ),
		new( TaskId.TurnLeft, 179f ),
		new( TaskId.Wait, 1f ) );

	public static readonly Schedule RangeAttack1A = new( "Range Attack1A",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionHearSound | ShockTrooper.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Crouch ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule RangeAttack1B = new( "Range Attack1B",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded | ShockTrooper.ConditionNoFire | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.IdleAngry ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( ShockTrooperTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule RangeAttack2 = new( "RangeAttack2",
		0,
		0,
		new( TaskId.StopMoving ),
		new( ShockTrooperTask.FaceTossDir ),
		new( TaskId.PlaySequence, (float)Activity.RangeAttack2 ),
		new( TaskId.SetSchedule, ShockTrooperSchedule.WaitFaceEnemy ) );

	public static readonly Schedule Repel = new( "Repel",
		BaseMonster.ConditionSeeEnemy | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		WorldSound.Danger | WorldSound.Combat | WorldSound.Player,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequence, (float)Activity.Glide ) );

	public static readonly Schedule RepelAttack = new( "Repel Attack",
		BaseMonster.ConditionEnemyOccluded,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.Fly ) );

	public static readonly Schedule RepelLand = new( "Repel Land",
		BaseMonster.ConditionSeeEnemy | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		WorldSound.Danger | WorldSound.Combat | WorldSound.Player,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequence, (float)Activity.Land ),
		new( TaskId.GetPathToLastPosition ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.ClearLastPosition ) );

	public static readonly Schedule[] List =
	[
		Fail,
		CombatFail,
		VictoryDance,
		EstablishLineOfFire,
		FoundEnemy,
		CombatFace,
		SignalSuppress,
		Suppress,
		WaitInCover,
		TakeCover,
		GrenadeCover,
		TossGrenadeCover,
		TakeCoverFromBestSound,
		HideReload,
		Sweep,
		RangeAttack1A,
		RangeAttack1B,
		RangeAttack2,
		Repel,
		RepelAttack,
		RepelLand
	];
}

[LinkEntityToClass( "monster_shocktrooper" )]
public class ShockTrooper : SquadMonster
{
	public const int ConditionNoFire = ConditionSpecial1;

	private const int ClipSize = 36;
	private const int Weapon9mmAR = 1 << 0;
	private const int WeaponHandGrenade = 1 << 1;
	private const int WeaponShotgun = 1 << 3;

	private const float LimpHealth = 20f;
	private const float SentenceVolume = 0.35f;

	private const int AnimEventReload = 2;
	private const int AnimEventKick = 3;
	private const int AnimEventShoot = 4;
	private const int AnimEventGrenadeToss = 7;
	private const int AnimEventCaughtEnemy = 10;
	private const int AnimEventDropGun = 11;

	private const int GermanGibCount = 4;
	private const int ShockTrooperGibCount = 6;
	private const int ShockTrooperGibSubModelCount = 8;

	private const int SentenceNone = -1;
	private const int SentenceGren = 0;
	private const int SentenceAlert = 1;
	private const int SentenceMonster = 2;
	private const int SentenceCover = 3;
	private const int SentenceThrow = 4;
	private const int SentenceCharge = 5;
	private const int SentenceTaunt = 6;

	private static readonly string[] GruntSentences =
	[
		"ST_GREN",
		"ST_ALERT",
		"ST_MONSTER",
		"ST_COVER",
		"ST_THROW",
		"ST_CHARGE",
		"ST_TAUNT"
	];

	private static int _question;
	private static int _muzzleFlash;

	[Save( FieldType.Time )]
	private float _nextGrenadeCheck;
	[Save( FieldType.Time )]
	private float _nextPainTime;
	[Save( FieldType.Vector )]
	private Vector3 _tossVelocity;
	[Save( FieldType.Boolean )]
	private bool _throwGrenade;
	[Save( FieldType.Boolean )]
	private bool _standing;
	[Save( FieldType.Boolean )]
	private bool _firstEncounter;
	[Save( FieldType.Integer )]
	private int _clipSize;
	[Save( FieldType.Integer )]
	private int _voicePitch;
	[Save( FieldType.Integer )]
	private int _sentence;
	[Save( FieldType.Float )]
	private float _lastChargeTime;
	[Save( FieldType.Time )]
	private float _lastShot;

	private float _lastBlinkTime;
	private float _lastBlinkInterval;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, ShockTrooperAi.List ) ?? base.ScheduleFromName( name );

	// CBaseMonster::HasAlienGibs in the SDK also returns true for CLASS_ALIEN_RACE_X.
	public override bool HasAlienGibs() => true;

	private void Speak( string group )
	{
		Sentences.PlayRandom( this, group, SentenceVolume, Server.AttenuationNormal, 0, _voicePitch );
	}

	public void SpeakSentence()
	{
		if ( _sentence == SentenceNone )
			return;

		if ( OkToSpeak() )
		{
			Speak( GruntSentences[_sentence] );
			JustSpoke();
		}
	}

	public override int Relationship( BaseEntity target )
	{
		if ( target is not null && target.ClassName is "monster_alien_grunt" or "monster_gargantua" )
			return RelationshipNemesis;

		return base.Relationship( target );
	}

	public override bool CanCheckAttacks() => !HasConditions( ConditionEnemyTooFar );

	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		if ( EnemyEntity is not BaseMonster enemy )
			return false;

		return distance <= 64f && dot >= 0.7 && enemy.Classify() != ClassAlienBioWeapon && enemy.Classify() != ClassPlayerBioWeapon;
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( EnemyEntity is not { } enemy )
			return false;

		if ( Server.Globals.Time - _lastShot <= 0.175f || HasConditions( ConditionEnemyOccluded ) || distance > 2048f || dot < 0.5f || !NoFriendlyFire() )
			return false;

		if ( !enemy.IsPlayer && distance <= 64f )
			return false;

		var source = GetGunPosition();
		var trace = Util.TraceLine( source, enemy.BodyTarget( source ), IgnoreMonsters | IgnoreGlass, this );

		return trace.Fraction == 1.0;
	}

	public override bool CheckRangeAttack2( float dot, float distance )
	{
		if ( (Weapons & WeaponHandGrenade) == 0 )
			return false;

		if ( GroundSpeed != 0f )
		{
			_throwGrenade = false;
			return _throwGrenade;
		}

		if ( Server.Globals.Time < _nextGrenadeCheck )
			return _throwGrenade;

		if ( EnemyEntity is not { } enemy )
		{
			_throwGrenade = false;
			return _throwGrenade;
		}

		if ( (enemy.EntityFlags & EntityFlags.OnGround) != EntityFlags.OnGround && enemy.WaterLevel == 0 && EnemyLastKnownPosition.z > AbsMax.z )
		{
			_throwGrenade = false;
			return _throwGrenade;
		}

		Vector3 target;

		if ( (Weapons & WeaponHandGrenade) != 0 )
		{
			target = Server.RandomLong( 0, 1 ) != 0
				? new Vector3( enemy.Origin.x, enemy.Origin.y, enemy.AbsMin.z )
				: EnemyLastKnownPosition;
		}
		else
		{
			target = EnemyLastKnownPosition + (enemy.BodyTarget( Origin ) - enemy.Origin);

			if ( HasConditions( ConditionSeeEnemy ) )
				target += MathLib.Length( target - Origin ) / HalfLifeDll.SkillData.ShocktrooperGrenadeSpeed * enemy.Velocity;
		}

		if ( InSquad && SquadMemberInRange( target, 256f ) )
		{
			_nextGrenadeCheck = Server.Globals.Time + 1f;
			_throwGrenade = false;
		}

		if ( MathLib.Length2D( target - Origin ) <= 256f )
		{
			_nextGrenadeCheck = Server.Globals.Time + 1f;
			_throwGrenade = false;
			return _throwGrenade;
		}

		var handGrenade = (Weapons & WeaponHandGrenade) != 0;
		var toss = handGrenade
			? Ai.VecCheckToss( this, GetGunPosition(), target, 0.5f )
			: Ai.VecCheckThrow( this, GetGunPosition(), target, HalfLifeDll.SkillData.ShocktrooperGrenadeSpeed, 0.5f );

		if ( !MathLib.VectorCompare( toss, Vector3.Zero ) )
		{
			_tossVelocity = toss;
			_throwGrenade = true;
			_nextGrenadeCheck = handGrenade ? Server.Globals.Time : (float)(Server.Globals.Time + 0.3);
		}
		else
		{
			_throwGrenade = false;
			_nextGrenadeCheck = Server.Globals.Time + 1f;
		}

		return _throwGrenade;
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		base.TraceAttack( attacker, damage, direction, trace, damageType );
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		Forget( MemoryInCover );

		return base.TakeDamage( inflictor, attacker, damage, damageType );
	}

	public override void SetYawSpeed()
	{
		YawSpeed = Activity switch
		{
			Activity.Idle or Activity.Run => 150f,
			Activity.Walk or Activity.TurnLeft or Activity.TurnRight => 180f,
			Activity.RangeAttack1 or Activity.RangeAttack2 or Activity.MeleeAttack1 or Activity.MeleeAttack2 => 120f,
			Activity.Glide or Activity.Fly => 30f,
			_ => 90f
		};
	}

	public override void IdleSound()
	{
		if ( !OkToSpeak() || (_question == 0 && Server.RandomLong( 0, 1 ) == 0) )
			return;

		if ( _question == 0 )
		{
			switch ( Server.RandomLong( 0, 2 ) )
			{
				case 0:
					Speak( "ST_CHECK" );
					_question = 1;
					break;
				case 1:
					Speak( "ST_QUEST" );
					_question = 2;
					break;
				case 2:
					Speak( "ST_IDLE" );
					break;
			}
		}
		else
		{
			switch ( _question )
			{
				case 1:
					Speak( "ST_CLEAR" );
					break;
				case 2:
					Speak( "ST_ANSWER" );
					break;
			}

			_question = 0;
		}

		JustSpoke();
	}

	public override void CheckAmmo()
	{
		if ( AmmoLoaded <= 0 )
			SetConditions( ConditionNoAmmoLoaded );
	}

	public override int Classify() => ClassAlienRaceX;

	public BaseEntity Kick()
	{
		Server.Globals.MakeVectors( Angles );

		var start = Origin;

		start.z = (float)(start.z + (Size.z * 0.5));

		var end = start + (Server.Globals.Forward * 70f);

		return Util.TraceHull( start, end, DontIgnoreMonsters, HeadHull, this ).Ent as BaseEntity;
	}

	public override Vector3 GetGunPosition()
	{
		Server.Globals.MakeVectors( Angles );

		var shootOrigin = Server.GetAttachment( this, 0 );

		return (Server.Globals.Forward * 32f) + shootOrigin;
	}

	public void Shoot()
	{
		if ( EnemyEntity is null )
			return;

		if ( Server.Globals.Time - _lastShot <= 0.11f )
			return;

		var shootOrigin = GetGunPosition();
		var shootDirection = ShootAtEnemy( shootOrigin );
		var directionAngles = MathLib.VectorAngles( shootDirection );

		Server.Globals.MakeVectors( Angles );

		var shootAngles = directionAngles with { x = -directionAngles.x };
		var beam = ShockBeam.Create( shootOrigin, shootAngles, this );

		beam.Velocity = shootDirection * 2000f;
		beam.Speed = 2000f;

		AmmoLoaded--;

		SetBlending( 0, directionAngles.x );

		_lastShot = Server.Globals.Time;
	}

	private void DropShockRoach()
	{
		if ( GetBodygroup( ShockTrooperBodyGroup.Weapons ) == ShockTrooperWeapon.None )
			return;

		// The SDK queries attachment 0 for the yaw-only drop angles. The C# server API
		// only exposes attachment positions, so use the entity yaw.
		_ = Server.GetAttachment( this, 0 );

		var gunAngles = new Vector3( 0f, Angles.y, 0f );

		SetBodygroup( ShockTrooperBodyGroup.Weapons, ShockTrooperWeapon.None );

		var roach = DropItem( "monster_shockroach", Origin + new Vector3( 0f, 0f, 48f ), gunAngles );

		if ( roach is not null )
		{
			roach.Velocity = new Vector3( Server.RandomFloat( -20f, 20f ), Server.RandomFloat( -20f, 20f ), Server.RandomFloat( 20f, 30f ) );
			roach.AVelocity = new Vector3( 0f, Server.RandomFloat( 20f, 40f ), 0f );
		}
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case AnimEventDropGun:
				DropShockRoach();
				break;

			case AnimEventGrenadeToss:
				Server.Globals.MakeVectors( Angles );
				Spore.Create( Origin + new Vector3( 0f, 0f, 98f ), _tossVelocity, this, Spore.TypeGrenade, true, false );

				_throwGrenade = false;
				_nextGrenadeCheck = Server.Globals.Time + 6f;
				break;

			case AnimEventShoot:
				{
					var armPosition = Server.GetAttachment( this, 0 );

					Server.MessageBegin( MessageDest.Pvs, Server.TempEntityMessage, armPosition );
					Server.WriteByte( TempEntity.Sprite );
					Server.WriteCoord( armPosition.x );
					Server.WriteCoord( armPosition.y );
					Server.WriteCoord( armPosition.z );
					Server.WriteShort( _muzzleFlash );
					Server.WriteByte( 4 );
					Server.WriteByte( 128 );
					Server.MessageEnd();

					Shoot();

					Sound.Emit( this, SoundChannel.Weapon, "weapons/shock_fire.wav", 1f, Server.AttenuationNormal );
					SoundEnt.InsertSound( WorldSound.Combat, Origin, 384, 0.3f );
					break;
				}

			case AnimEventKick:
				if ( Kick() is { } hurt )
				{
					Server.Globals.MakeVectors( Angles );

					hurt.PunchAngle = hurt.PunchAngle with { x = 15f };
					hurt.Velocity = hurt.Velocity + (Server.Globals.Forward * 100f) + (Server.Globals.Up * 50f);
					hurt.TakeDamage( this, this, HalfLifeDll.SkillData.ShocktrooperDmgKick, DamageClub );
				}

				break;

			case AnimEventCaughtEnemy:
				if ( OkToSpeak() )
				{
					Speak( "ST_ALERT" );
					JustSpoke();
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

		SetModel( "models/strooper.mdl" );
		SetSize( new Vector3( -24f, -24f, 0f ), new Vector3( 24f, 24f, 72f ) );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorGreen;
		Effects = 0;
		Health = 2.5f * HalfLifeDll.SkillData.ShocktrooperHealth;
		FieldOfView = 0.2f;
		MonsterState = MonsterState.None;
		_nextGrenadeCheck = Server.Globals.Time + 1f;
		_nextPainTime = Server.Globals.Time;
		_sentence = SentenceNone;

		Capability = CapabilitySquad | CapabilityTurnHead | CapabilityDoorsGroup;

		EnemyEluded = false;
		_firstEncounter = true;

		HackedGunPos = new Vector3( 0f, 0f, 55f );

		SetBodygroup( ShockTrooperBodyGroup.Weapons, ShockTrooperWeapon.Roach );

		Weapons = Weapon9mmAR | WeaponHandGrenade;

		_clipSize = (int)HalfLifeDll.SkillData.ShocktrooperMaxCharge;
		AmmoLoaded = _clipSize;

		_lastChargeTime = _lastBlinkTime = _lastBlinkInterval = Server.Globals.Time;

		TalkMonster.TalkWaitTime = 0f;

		_lastShot = Server.Globals.Time;

		Skin = 0;

		MonsterInit();
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/strooper.mdl" );
		Server.PrecacheModel( "models/strooper_gibs.mdl" );

		Server.PrecacheSound( "weapons/shock_fire.wav" );

		Server.PrecacheSound( "shocktrooper/shock_trooper_attack.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_die1.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_die2.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_die3.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_die4.wav" );

		Server.PrecacheSound( "shocktrooper/shock_trooper_pain1.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_pain2.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_pain3.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_pain4.wav" );
		Server.PrecacheSound( "shocktrooper/shock_trooper_pain5.wav" );

		_voicePitch = Server.RandomLong( 0, 1 ) != 0 ? 109 + Server.RandomLong( 0, 7 ) : 100;

		Util.PrecacheOther( "monster_shockroach" );

		_muzzleFlash = Server.PrecacheModel( "sprites/muzzle_shock.spr" );
	}

	public override void StartTask( Task task )
	{
		TaskStatus = TaskState.Running;

		switch ( task.Id )
		{
			case ShockTrooperTask.CheckFire:
				if ( !NoFriendlyFire() )
					SetConditions( ConditionNoFire );

				TaskComplete();
				break;

			case ShockTrooperTask.SpeakSentence:
				SpeakSentence();
				TaskComplete();
				break;

			case TaskId.WalkPath:
			case TaskId.RunPath:
				Forget( MemoryInCover );
				base.StartTask( task );
				break;

			case TaskId.Reload:
				IdealActivity = Activity.Reload;
				break;

			case ShockTrooperTask.FaceTossDir:
				break;

			case TaskId.FaceIdeal:
			case TaskId.FaceEnemy:
				base.StartTask( task );

				if ( MoveType == MoveType.Fly )
					IdealActivity = Activity.Glide;

				break;

			default:
				base.StartTask( task );
				break;
		}
	}

	public override void RunTask( Task task )
	{
		if ( task.Id != ShockTrooperTask.FaceTossDir )
		{
			base.RunTask( task );
			return;
		}

		MakeIdealYaw( Origin + (_tossVelocity * 64f) );
		ChangeYaw( (int)YawSpeed );

		if ( FacingIdeal() )
			TaskStatus = TaskState.Complete;
	}

	public override void PainSound()
	{
		if ( Server.Globals.Time <= _nextPainTime )
			return;

		switch ( Server.RandomLong( 0, 6 ) )
		{
			case 0:
				Sound.Emit( this, SoundChannel.Voice, "ShockTrooper/shock_trooper_pain3.wav", 1f, Server.AttenuationNormal );
				break;
			case 1:
				Sound.Emit( this, SoundChannel.Voice, "ShockTrooper/shock_trooper_pain4.wav", 1f, Server.AttenuationNormal );
				break;
			case 2:
				Sound.Emit( this, SoundChannel.Voice, "ShockTrooper/shock_trooper_pain5.wav", 1f, Server.AttenuationNormal );
				break;
			case 3:
				Sound.Emit( this, SoundChannel.Voice, "ShockTrooper/shock_trooper_pain1.wav", 1f, Server.AttenuationNormal );
				break;
			case 4:
				Sound.Emit( this, SoundChannel.Voice, "ShockTrooper/shock_trooper_pain2.wav", 1f, Server.AttenuationNormal );
				break;
		}

		_nextPainTime = Server.Globals.Time + 1f;
	}

	public bool OkToSpeak()
	{
		if ( Server.Globals.Time <= TalkMonster.TalkWaitTime )
			return false;

		return (SpawnFlags & SpawnFlagGag) == 0 || MonsterState == MonsterState.Combat;
	}

	public void JustSpoke()
	{
		TalkMonster.TalkWaitTime = Server.Globals.Time + Server.RandomFloat( 1.5f, 2f );
		_sentence = SentenceNone;
	}

	public override void PrescheduleThink()
	{
		if ( !InSquad || EnemyEntity is null )
			return;

		if ( HasConditions( ConditionSeeEnemy ) )
			MySquadLeader().LastEnemySightTime = Server.Globals.Time;
		else if ( Server.Globals.Time - MySquadLeader().LastEnemySightTime > 5f )
			MySquadLeader().EnemyEluded = true;
	}

	public override int SoundMask() => WorldSound.World | WorldSound.Combat | WorldSound.Player | WorldSound.Danger;

	private void TossGun( BaseEntity gun )
	{
		if ( gun is null )
			return;

		gun.Velocity = new Vector3( Server.RandomFloat( -100f, 100f ), Server.RandomFloat( -100f, 100f ), Server.RandomFloat( 200f, 300f ) );
		gun.AVelocity = new Vector3( 0f, Server.RandomFloat( 200f, 400f ), 0f );
	}

	public override void GibMonster()
	{
		if ( GetBodygroup( ShockTrooperBodyGroup.Weapons ) != ShockTrooperWeapon.None )
		{
			var gunPosition = Server.GetAttachment( this, 0 );
			var gunAngles = new Vector3( 0f, Angles.y, 0f );

			TossGun( DropItem( "monster_shockroach", gunPosition + new Vector3( 0f, 0f, 32f ), gunAngles ) );
		}

		Sound.Emit( this, SoundChannel.Weapon, "common/bodysplat.wav", 1f, Server.AttenuationNormal );

		if ( Cvar.GetFloat( "violence_agibs" ) != 0f )
			SpawnShockTrooperGibs( ShockTrooperGibCount );

		SetThink( SubRemove );
		NextThink = (float)Server.Globals.Time;
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		// Preserve the SDK death animation DROP_GUN drop when the C# ragdoll path
		// replaces the death animation.
		if ( ShouldBecomeRagdoll( gib ) )
			DropShockRoach();

		base.Killed( attacker, gib );
	}

	private void SpawnShockTrooperGibs( int count )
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
				gib.Spawn( "models/strooper_gibs.mdl" );
				gib.Body = Server.RandomLong( 0, ShockTrooperGibSubModelCount - 1 );
			}

			var x = AbsMin.x + (Size.x * Server.RandomFloat( 0f, 1f ));
			var y = AbsMin.y + (Size.y * Server.RandomFloat( 0f, 1f ));
			var z = AbsMin.z + (Size.z * Server.RandomFloat( 0f, 1f )) + 1f;

			gib.Origin = new Vector3( x, y, z );

			var velocity = AttackDir * -1f;

			velocity.x += Server.RandomFloat( -0.25f, 0.25f );
			velocity.y += Server.RandomFloat( -0.25f, 0.25f );
			velocity.z += Server.RandomFloat( -0.25f, 0.25f );

			gib.Velocity = velocity * Server.RandomFloat( 300f, 400f );
			gib.AVelocity = new Vector3( Server.RandomFloat( 100f, 200f ), Server.RandomFloat( 100f, 300f ), gib.AVelocity.z );
			gib.GibBloodColor = BloodColor;

			if ( Health > -50f )
				gib.Velocity *= 0.7f;
			else if ( Health > -200f )
				gib.Velocity *= 2f;
			else
				gib.Velocity *= 4f;

			gib.Solid = Solid.BBox;
			Server.SetSize( gib, Vector3.Zero, Vector3.Zero );

			gib.LimitVelocity();
		}
	}

	public override void SetActivity( Activity activity )
	{
		int sequence;

		switch ( activity )
		{
			case Activity.RangeAttack1:
				sequence = LookupSequence( _standing ? "standing_mp5" : "crouching_mp5" );
				break;

			case Activity.RangeAttack2:
				sequence = LookupSequence( "throwgrenade" );
				break;

			case Activity.Run:
				sequence = LookupActivity( (int)(Health <= LimpHealth ? Activity.RunHurt : activity) );
				break;

			case Activity.Walk:
				sequence = LookupActivity( (int)(Health <= LimpHealth ? Activity.WalkHurt : activity) );
				break;

			case Activity.Idle:
				if ( MonsterState == MonsterState.Combat )
					activity = Activity.IdleAngry;

				sequence = LookupActivity( (int)activity );
				break;

			default:
				sequence = LookupActivity( (int)activity );
				break;
		}

		Activity = activity;

		if ( sequence > Animation.ActivityNotAvailable )
		{
			if ( Sequence != sequence || !SequenceLoops )
				Frame = 0f;

			Sequence = sequence;
			ResetSequenceInfo();
			SetYawSpeed();
		}
		else
		{
			Util.Alert( AlertType.Console, $"{ClassName} has no sequence for act:{(int)activity}\n" );
			Sequence = 0;
		}
	}

	private Schedule GetCombatSchedule()
	{
		if ( HasConditions( ConditionEnemyDead ) )
			return GetBaseSchedule();

		if ( HasConditions( ConditionNewEnemy ) )
		{
			if ( InSquad )
			{
				MySquadLeader().EnemyEluded = false;

				if ( !IsLeader )
					return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );

				if ( OkToSpeak() )
				{
					if ( EnemyEntity is { } enemy )
					{
						if ( enemy.IsPlayer )
							Speak( "ST_ALERT" );
						else if ( enemy.Classify() != ClassPlayerAlly && enemy.Classify() != ClassHumanPassive && enemy.Classify() != ClassMachine )
							Speak( "ST_MONST" );
					}

					JustSpoke();
				}

				return GetScheduleOfType( HasConditions( ConditionCanRangeAttack1 ) ? ShockTrooperSchedule.Suppress : ShockTrooperSchedule.EstablishLineOfFire );
			}
		}
		else if ( HasConditions( ConditionNoAmmoLoaded ) )
		{
			return GetScheduleOfType( ShockTrooperSchedule.CoverAndReload );
		}
		else if ( HasConditions( ConditionLightDamage ) )
		{
			var percent = Server.RandomLong( 0, 99 );

			if ( percent > 90 || EnemyEntity is null )
				return GetScheduleOfType( ScheduleType.SmallFlinch );

			if ( OkToSpeak() )
				_sentence = SentenceCover;

			return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
		}
		else if ( HasConditions( ConditionCanMeleeAttack1 ) )
		{
			return GetScheduleOfType( ScheduleType.MeleeAttack1 );
		}
		else if ( HasConditions( ConditionCanRangeAttack1 ) )
		{
			if ( InSquad && MySquadLeader().EnemyEluded && !HasConditions( ConditionEnemyFacingMe ) )
			{
				MySquadLeader().EnemyEluded = false;
				return GetScheduleOfType( ShockTrooperSchedule.FoundEnemy );
			}

			if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
				return GetScheduleOfType( ScheduleType.RangeAttack1 );

			if ( HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
				return GetScheduleOfType( ScheduleType.RangeAttack2 );

			return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
		}
		else if ( HasConditions( ConditionEnemyOccluded ) )
		{
			if ( HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
			{
				if ( OkToSpeak() )
				{
					Speak( "ST_THROW" );
					JustSpoke();
				}

				return GetScheduleOfType( ScheduleType.RangeAttack2 );
			}

			if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
			{
				if ( OkToSpeak() )
					_sentence = SentenceCharge;

				return GetScheduleOfType( ShockTrooperSchedule.EstablishLineOfFire );
			}

			if ( OkToSpeak() && Server.RandomLong( 0, 1 ) != 0 )
			{
				Speak( "ST_TAUNT" );
				JustSpoke();
			}

			return GetScheduleOfType( ScheduleType.Standoff );
		}

		if ( HasConditions( ConditionSeeEnemy ) && !HasConditions( ConditionCanRangeAttack1 ) )
			return GetScheduleOfType( ShockTrooperSchedule.EstablishLineOfFire );

		return base.GetSchedule();
	}

	public override Schedule GetSchedule()
	{
		_sentence = SentenceNone;

		if ( MoveType == MoveType.Fly && MonsterState != MonsterState.Prone )
		{
			if ( (EntityFlags & EntityFlags.OnGround) == EntityFlags.OnGround )
			{
				MoveType = MoveType.Step;
				return GetScheduleOfType( ShockTrooperSchedule.RepelLand );
			}

			return GetScheduleOfType( MonsterState == MonsterState.Combat ? ShockTrooperSchedule.RepelAttack : ShockTrooperSchedule.Repel );
		}

		if ( HasConditions( ConditionHearSound ) && BestSound() is { } sound && (sound.Type & WorldSound.Danger) != 0 )
		{
			if ( OkToSpeak() )
			{
				Speak( "ST_GREN" );
				JustSpoke();
			}

			return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );
		}

		return MonsterState == MonsterState.Combat ? GetCombatSchedule() : base.GetSchedule();
	}

	private void SlowRepel()
	{
		if ( Velocity.z > -128f )
			Velocity = Velocity with { z = Velocity.z - 32f };
	}

	public override Schedule GetScheduleOfType( int type )
	{
		switch ( type )
		{
			case ScheduleType.TakeCoverFromEnemy:
				if ( InSquad )
				{
					if ( HalfLifeDll.SkillLevel == SkillData.Hard && HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
					{
						if ( OkToSpeak() )
						{
							Speak( "ST_THROW" );
							JustSpoke();
						}

						return ShockTrooperAi.TossGrenadeCover;
					}

					return ShockTrooperAi.TakeCover;
				}

				return Server.RandomLong( 0, 1 ) != 0 ? ShockTrooperAi.TakeCover : ShockTrooperAi.GrenadeCover;

			case ScheduleType.TakeCoverFromBestSound:
				return ShockTrooperAi.TakeCoverFromBestSound;

			case ShockTrooperSchedule.TakeCoverFailed:
				if ( HasConditions( ConditionCanRangeAttack1 ) && OccupySlot( SquadSlot.HumanGruntEngage ) )
					return GetScheduleOfType( ScheduleType.RangeAttack1 );

				return GetScheduleOfType( ScheduleType.Fail );

			case ShockTrooperSchedule.ElofFail:
				return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );

			case ShockTrooperSchedule.EstablishLineOfFire:
				return ShockTrooperAi.EstablishLineOfFire;

			case ScheduleType.RangeAttack1:
				if ( Server.RandomLong( 0, 9 ) == 0 )
					_standing = Server.RandomLong( 0, 1 ) != 0;

				return _standing ? ShockTrooperAi.RangeAttack1B : ShockTrooperAi.RangeAttack1A;

			case ScheduleType.RangeAttack2:
				return ShockTrooperAi.RangeAttack2;

			case ScheduleType.CombatFace:
				return ShockTrooperAi.CombatFace;

			case ShockTrooperSchedule.WaitFaceEnemy:
				return ShockTrooperAi.WaitInCover;

			case ShockTrooperSchedule.Sweep:
				return ShockTrooperAi.Sweep;

			case ShockTrooperSchedule.CoverAndReload:
				return ShockTrooperAi.HideReload;

			case ShockTrooperSchedule.FoundEnemy:
				return ShockTrooperAi.FoundEnemy;

			case ScheduleType.VictoryDance:
				return InSquad && !IsLeader ? ShockTrooperAi.Fail : ShockTrooperAi.VictoryDance;

			case ShockTrooperSchedule.Suppress:
				if ( EnemyEntity is { IsPlayer: true } && _firstEncounter )
				{
					_firstEncounter = false;
					return ShockTrooperAi.SignalSuppress;
				}

				return ShockTrooperAi.Suppress;

			case ScheduleType.Fail:
				return EnemyEntity is not null ? ShockTrooperAi.CombatFail : ShockTrooperAi.Fail;

			case ShockTrooperSchedule.Repel:
				SlowRepel();
				return ShockTrooperAi.Repel;

			case ShockTrooperSchedule.RepelAttack:
				SlowRepel();
				return ShockTrooperAi.RepelAttack;

			case ShockTrooperSchedule.RepelLand:
				return ShockTrooperAi.RepelLand;

			default:
				return base.GetScheduleOfType( type );
		}
	}

	public override void MonsterThink()
	{
		if ( Server.Globals.Time - _lastChargeTime >= HalfLifeDll.SkillData.ShocktrooperRechargeSpeed )
		{
			if ( AmmoLoaded < _clipSize )
			{
				++AmmoLoaded;
				_lastChargeTime = Server.Globals.Time;
				Util.Alert( AlertType.AiConsole, $"Shocktrooper Reload: {AmmoLoaded}\n" );
			}
		}

		var lastBlink = Server.Globals.Time - _lastBlinkTime;

		if ( lastBlink >= 3.0f )
		{
			if ( lastBlink >= Server.RandomFloat( 3.0f, 7.0f ) )
			{
				Skin = 1;

				_lastBlinkInterval = Server.Globals.Time;
				_lastBlinkTime = Server.Globals.Time;
			}
		}

		if ( Skin > 0 )
		{
			if ( Server.Globals.Time - _lastBlinkInterval >= 0.1f )
			{
				if ( Skin == 3 )
					Skin = 0;
				else
					++Skin;

				_lastBlinkInterval = Server.Globals.Time;
			}
		}

		base.MonsterThink();
	}
}

[LinkEntityToClass( "monster_shocktrooper_repel" )]
public class ShockTrooperRepel : BaseMonster
{
	private int _spriteTexture;

	public override void Spawn()
	{
		Precache();

		Solid = Solid.Not;

		SetUse( RepelUse );
	}

	public override void Precache()
	{
		Util.PrecacheOther( "monster_shocktrooper" );

		_spriteTexture = Server.PrecacheModel( "sprites/rope.spr" );
	}

	public void RepelUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		var trace = Util.TraceLine( Origin, Origin + new Vector3( 0f, 0f, -4096f ), DontIgnoreMonsters, this );
		var grunt = (BaseMonster)Create( "monster_shocktrooper", Origin, Angles, null );

		grunt.MoveType = MoveType.Fly;
		grunt.Velocity = new Vector3( 0f, 0f, Server.RandomFloat( -196f, -128f ) );
		grunt.SetActivity( Activity.Glide );
		grunt.LastPosition = trace.EndPos;

		var beam = Beam.BeamCreate( Server, "sprites/rope.spr", 10 );

		beam.PointEntInit( Origin + new Vector3( 0f, 0f, 112f ), grunt.Index );
		beam.SetBeamFlags( (int)BeamFlags.Solid );
		beam.SetColor( 255, 255, 255 );
		beam.SetThink( beam.SubRemove );
		beam.NextThink = (float)(Server.Globals.Time + (-4096.0 * trace.Fraction / grunt.Velocity.z) + 0.5);

		Remove();
	}
}

[LinkEntityToClass( "monster_ShockTrooper_dead" )]
public class DeadShockTrooper : BaseMonster
{
	private static readonly string[] Poses = ["deadstomach", "deadside", "deadsitting"];

	private int _pose;

	public override int Classify() => ClassHumanMilitary;

	public override bool KeyValue( string key, string value )
	{
		if ( key != "pose" )
			return base.KeyValue( key, value );

		_pose = Util.Atoi( value );
		return true;
	}

	public override void Spawn()
	{
		Server.PrecacheModel( "models/strooper.mdl" );
		SetModel( "models/strooper.mdl" );

		Effects = 0;
		YawSpeed = 8f;
		Sequence = 0;
		MonsterBloodColor = BloodColorGreen;

		var pose = _pose >= 0 && _pose < Poses.Length ? Poses[_pose] : Poses[0];

		Sequence = LookupSequence( pose );

		if ( Sequence == -1 )
			Util.Alert( AlertType.Console, "Dead ShockTrooper with bad pose\n" );

		Health = 8f;
		Skin = 0;

		MonsterInitDead();
	}
}
