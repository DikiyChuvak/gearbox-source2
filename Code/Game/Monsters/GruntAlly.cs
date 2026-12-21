using GoldSrc;

namespace HalfLife;

public static class HGruntAllyWeaponFlag
{
	public const int Mp5 = 1 << 0;
	public const int HandGrenade = 1 << 1;
	public const int GrenadeLauncher = 1 << 2;
	public const int Shotgun = 1 << 3;
	public const int Saw = 1 << 4;
}

public static class HGruntAllyBodygroup
{
	public const int Head = 1;
	public const int Torso = 2;
	public const int Weapons = 3;
}

public static class HGruntAllyHead
{
	public const int Default = -1;
	public const int GasMask = 0;
	public const int BeretWhite = 1;
	public const int OpsMask = 2;
	public const int BandanaWhite = 3;
	public const int BandanaBlack = 4;
	public const int MilitaryPolice = 5;
	public const int Commander = 6;
	public const int BeretBlack = 7;
}

public static class HGruntAllyTorso
{
	public const int Normal = 0;
	public const int Saw = 1;
	public const int Nothing = 2;
	public const int Shotgun = 3;
}

public static class HGruntAllyWeapon
{
	public const int Mp5 = 0;
	public const int Shotgun = 1;
	public const int Saw = 2;
	public const int None = 3;
}

public static class GruntAllySchedule
{
	public const int Suppress = TalkSchedule.LastTalkMonster + 1;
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

public static class GruntAllyTask
{
	public const int FaceTossDir = TalkTask.LastTalkMonster + 1;
	public const int SpeakSentence = FaceTossDir + 1;
	public const int CheckFire = FaceTossDir + 2;
}

[SkipHotload]
public static class HGruntAllyAi
{
	public static readonly Schedule GruntFail = new( "Grunt Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanMeleeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule GruntCombatFail = new( "Grunt Combat Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule GruntVictoryDance = new( "GruntVictoryDance",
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

	public static readonly Schedule GruntEstablishLineOfFire = new( "GruntEstablishLineOfFire",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack2 | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.SetFailSchedule, GruntAllySchedule.ElofFail ),
		new( TaskId.GetPathToEnemy ),
		new( GruntAllyTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ) );

	public static readonly Schedule GruntFoundEnemy = new( "GruntFoundEnemy",
		BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal1 ) );

	public static readonly Schedule GruntCombatFace = new( "Combat Face",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceEnemy ),
		new( TaskId.Wait, 1.5f ),
		new( TaskId.SetSchedule, GruntAllySchedule.Sweep ) );

	public static readonly Schedule GruntSignalSuppress = new( "SignalSuppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | GruntAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal2 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule GruntSuppress = new( "Suppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | GruntAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule GruntWaitInCover = new( "GruntWaitInCover",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionHearSound | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanMeleeAttack2,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 1f ) );

	public static readonly Schedule GruntTakeCover = new( "TakeCover",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, GruntAllySchedule.TakeCoverFailed ),
		new( TaskId.Wait, 0.2f ),
		new( TaskId.FindCoverFromEnemy ),
		new( GruntAllyTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.SetSchedule, GruntAllySchedule.WaitFaceEnemy ) );

	public static readonly Schedule GruntGrenadeCover = new( "GrenadeCover",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FindCoverFromEnemy, 99f ),
		new( TaskId.FindFarNodeCoverFromEnemy, 384f ),
		new( TaskId.PlaySequence, (float)Activity.SpecialAttack1 ),
		new( TaskId.ClearMoveWait ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.SetSchedule, GruntAllySchedule.WaitFaceEnemy ) );

	public static readonly Schedule GruntTossGrenadeCover = new( "TossGrenadeCover",
		0,
		0,
		new( TaskId.FaceEnemy ),
		new( TaskId.RangeAttack2 ),
		new( TaskId.SetSchedule, ScheduleType.TakeCoverFromEnemy ) );

	public static readonly Schedule GruntTakeCoverFromBestSound = new( "GruntTakeCoverFromBestSound",
		0,
		0,
		new( TaskId.SetFailSchedule, ScheduleType.Cower ),
		new( TaskId.StopMoving ),
		new( TaskId.FindCoverFromBestSound ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.TurnLeft, 179f ) );

	public static readonly Schedule GruntHideReload = new( "GruntHideReload",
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

	public static readonly Schedule GruntSweep = new( "Grunt Sweep",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionHearSound,
		WorldSound.World | WorldSound.Danger | WorldSound.Player,
		new( TaskId.TurnLeft, 179f ),
		new( TaskId.Wait, 1f ),
		new( TaskId.TurnLeft, 179f ),
		new( TaskId.Wait, 1f ) );

	public static readonly Schedule GruntRangeAttack1A = new( "Range Attack1A",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionHearSound | GruntAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Crouch ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule GruntRangeAttack1B = new( "Range Attack1B",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded | GruntAlly.ConditionNoFire | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.IdleAngry ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( GruntAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule GruntRangeAttack2 = new( "RangeAttack2",
		0,
		0,
		new( TaskId.StopMoving ),
		new( GruntAllyTask.FaceTossDir ),
		new( TaskId.PlaySequence, (float)Activity.RangeAttack2 ),
		new( TaskId.SetSchedule, GruntAllySchedule.WaitFaceEnemy ) );

	public static readonly Schedule GruntRepel = new( "Repel",
		BaseMonster.ConditionSeeEnemy | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		WorldSound.Danger | WorldSound.Combat | WorldSound.Player,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequence, (float)Activity.Glide ) );

	public static readonly Schedule GruntRepelAttack = new( "Repel Attack",
		BaseMonster.ConditionEnemyOccluded,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.Fly ) );

	public static readonly Schedule GruntRepelLand = new( "Repel Land",
		BaseMonster.ConditionSeeEnemy | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		WorldSound.Danger | WorldSound.Combat | WorldSound.Player,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequence, (float)Activity.Land ),
		new( TaskId.GetPathToLastPosition ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.ClearLastPosition ) );

	public static readonly Schedule GruntFollow = new( "Follow",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Danger,
		new( TaskId.MoveToTargetRange, 128f ),
		new( TaskId.SetSchedule, ScheduleType.TargetFace ) );

	public static readonly Schedule GruntFaceTarget = new( "FaceTarget",
		TalkMonster.ConditionClientPush | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Danger,
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceTarget ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.SetSchedule, ScheduleType.TargetChase ) );

	public static readonly Schedule GruntIdleStand = new( "IdleStand",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionSmell | BaseMonster.ConditionProvoked,
		WorldSound.Combat | WorldSound.Danger | WorldSound.Meat | WorldSound.Carcass | WorldSound.Garbage,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TalkTask.HeadReset ) );

	public static readonly Schedule[] List =
	[
		GruntFollow,
		GruntFaceTarget,
		GruntIdleStand,
		GruntFail,
		GruntCombatFail,
		GruntVictoryDance,
		GruntEstablishLineOfFire,
		GruntFoundEnemy,
		GruntCombatFace,
		GruntSignalSuppress,
		GruntSuppress,
		GruntWaitInCover,
		GruntTakeCover,
		GruntGrenadeCover,
		GruntTossGrenadeCover,
		GruntTakeCoverFromBestSound,
		GruntHideReload,
		GruntSweep,
		GruntRangeAttack1A,
		GruntRangeAttack1B,
		GruntRangeAttack2,
		GruntRepel,
		GruntRepelAttack,
		GruntRepelLand
	];
}

[LinkEntityToClass( "monster_human_grunt_ally" )]
public class GruntAlly : OFSquadTalkMonster
{
	public const int ConditionNoFire = ConditionSpecial1;

	private const int GruntMp5ClipSize = 36;
	private const int GruntShotgunClipSize = 8;
	private const int GruntSawClipSize = 36;
	private const float LimpHealth = 20f;
	private const float SentenceVolume = 0.35f;

	private const int AnimEventReload = 2;
	private const int AnimEventKick = 3;
	private const int AnimEventBurst1 = 4;
	private const int AnimEventBurst2 = 5;
	private const int AnimEventBurst3 = 6;
	private const int AnimEventGrenadeToss = 7;
	private const int AnimEventGrenadeLaunch = 8;
	private const int AnimEventGrenadeDrop = 9;
	private const int AnimEventCaughtEnemy = 10;
	private const int AnimEventDropGun = 11;

	private const int SentenceNone = -1;
	private const int SentenceGren = 0;
	private const int SentenceAlert = 1;
	private const int SentenceMonster = 2;
	private const int SentenceCover = 3;
	private const int SentenceThrow = 4;
	private const int SentenceCharge = 5;
	private const int SentenceTaunt = 6;

	private static readonly string[] GruntSentences = ["FG_GREN", "FG_ALERT", "FG_MONSTER", "FG_COVER", "FG_THROW", "FG_CHARGE", "FG_TAUNT"];

	private static int _gruntQuestion;

	[Save( FieldType.Float )]
	private float _playerDamage;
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
	private int _sentence;
	[Save( FieldType.Integer )]
	private int _weaponIdx;
	[Save( FieldType.Integer )]
	private int _gruntHead = HGruntAllyHead.Default;
	[Save( FieldType.Integer )]
	private int _gruntTorso;

	private bool _lastAttackCheck;
	private int _brassShell;
	private int _shotgunShell;
	private int _sawShell;
	private int _sawLink;

	public override ObjectCaps ObjectCaps => base.ObjectCaps | ObjectCaps.ImpulseUse;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, HGruntAllyAi.List ) ?? base.ScheduleFromName( name );

	private void Speak( string group )
	{
		Sentences.PlayRandom( this, group, SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
	}

	public void SpeakSentence()
	{
		if ( _sentence == SentenceNone || !OkToSpeak() )
			return;

		Speak( GruntSentences[_sentence] );
		JustSpoke();
	}

	public override void GibMonster()
	{
		if ( WaitMedic is { } medic )
		{
			if ( medic.DeadFlag != DeadNo )
				m_hWaitMedic = null;
			else
				medic.HealMe( null );
		}

		if ( _weaponIdx != HGruntAllyWeapon.None )
		{
			var gunPosition = Server.GetAttachment( this, 0 );

			BaseEntity gun;

			if ( (Weapons & HGruntAllyWeaponFlag.Shotgun) != 0 )
				gun = DropItem( "weapon_shotgun", gunPosition, Vector3.Zero );
			else if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
				gun = DropItem( "weapon_m249", gunPosition, Vector3.Zero );
			else
				gun = DropItem( "weapon_9mmAR", gunPosition, Vector3.Zero );

			if ( gun is not null )
			{
				gun.Velocity = new Vector3( Server.RandomFloat( -100f, 100f ), Server.RandomFloat( -100f, 100f ), Server.RandomFloat( 200f, 300f ) );
				gun.AVelocity = new Vector3( 0f, Server.RandomFloat( 200f, 400f ), 0f );
			}

			if ( (Weapons & HGruntAllyWeaponFlag.GrenadeLauncher) != 0 )
			{
				gun = DropItem( "ammo_ARgrenades", gunPosition, Vector3.Zero );

				if ( gun is not null )
				{
					gun.Velocity = new Vector3( Server.RandomFloat( -100f, 100f ), Server.RandomFloat( -100f, 100f ), Server.RandomFloat( 200f, 300f ) );
					gun.AVelocity = new Vector3( 0f, Server.RandomFloat( 200f, 400f ), 0f );
				}
			}

			_weaponIdx = HGruntAllyWeapon.None;
		}

		base.GibMonster();
	}

	public override int SoundMask()
	{
		return WorldSound.World | WorldSound.Combat | WorldSound.Player | WorldSound.Danger | WorldSound.Carcass | WorldSound.Meat | WorldSound.Garbage;
	}

	// CHGruntAlly::FOkToSpeak. Hidden (like HGrunt.OkToSpeak) because
	// TalkMonster.OkToSpeak is not virtual.
	public new bool OkToSpeak()
	{
		if ( Server.Globals.Time <= TalkMonster.TalkWaitTime )
			return false;

		if ( (SpawnFlags & SpawnFlagGag) != 0 && MonsterState != MonsterState.Combat )
			return false;

		return true;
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
		{
			MySquadLeader().LastEnemySightTime = Server.Globals.Time;
		}
		else if ( Server.Globals.Time - MySquadLeader().LastEnemySightTime > 5f )
		{
			MySquadLeader().EnemyEluded = true;
		}
	}

	public override bool CanCheckAttacks() => !HasConditions( ConditionEnemyTooFar );

	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		if ( EnemyEntity is not BaseMonster enemy )
			return false;

		return distance <= 64f && dot >= 0.7f && enemy.Classify() != ClassAlienBioWeapon && enemy.Classify() != ClassPlayerBioWeapon;
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( Weapons == 0 )
			return false;

		var maxDistance = (Weapons & HGruntAllyWeaponFlag.Shotgun) != 0 ? 640f : 1024f;

		// Friendly fire is allowed.
		if ( HasConditions( ConditionEnemyOccluded ) || distance > maxDistance || dot < 0.5f )
			return false;

		if ( EnemyEntity is not { } enemy )
			return false;

		var source = Origin + new Vector3( 0f, 0f, 55f );
		var targetOrigin = enemy.BodyTarget( source );
		var targetPosition = targetOrigin - enemy.Origin + EnemyLastKnownPosition;
		var trace = Util.TraceLine( source, targetPosition, DontIgnoreMonsters, this );

		_lastAttackCheck = trace.Fraction == 1f || (trace.Ent is not null && trace.Ent == enemy);

		return _lastAttackCheck;
	}

	public override bool CheckRangeAttack2( float dot, float distance )
	{
		if ( (Weapons & (HGruntAllyWeaponFlag.HandGrenade | HGruntAllyWeaponFlag.GrenadeLauncher)) == 0 )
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

		if ( (Weapons & HGruntAllyWeaponFlag.HandGrenade) != 0 )
		{
			if ( Server.RandomLong( 0, 1 ) != 0 )
				target = new Vector3( enemy.Origin.x, enemy.Origin.y, enemy.AbsMin.z );
			else
				target = EnemyLastKnownPosition;
		}
		else
		{
			target = EnemyLastKnownPosition + (enemy.BodyTarget( Origin ) - enemy.Origin);

			if ( HasConditions( ConditionSeeEnemy ) )
				target += MathLib.Length( target - Origin ) / HalfLifeDll.SkillData.HgruntAllyGrenadeSpeed * enemy.Velocity;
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

		if ( (Weapons & HGruntAllyWeaponFlag.HandGrenade) != 0 )
		{
			var toss = Ai.VecCheckToss( this, GetGunPosition(), target, 0.5f );

			if ( !MathLib.VectorCompare( toss, Vector3.Zero ) )
			{
				_tossVelocity = toss;
				_throwGrenade = true;
				_nextGrenadeCheck = Server.Globals.Time;
			}
			else
			{
				_throwGrenade = false;
				_nextGrenadeCheck = Server.Globals.Time + 1f;
			}
		}
		else
		{
			var toss = Ai.VecCheckThrow( this, GetGunPosition(), target, HalfLifeDll.SkillData.HgruntAllyGrenadeSpeed, 0.5f );

			if ( !MathLib.VectorCompare( toss, Vector3.Zero ) )
			{
				_tossVelocity = toss;
				_throwGrenade = true;
				_nextGrenadeCheck = (float)(Server.Globals.Time + 0.3);
			}
			else
			{
				_throwGrenade = false;
				_nextGrenadeCheck = Server.Globals.Time + 1f;
			}
		}

		return _throwGrenade;
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		var hit = trace;

		if ( hit.HitGroup == 11 )
		{
			// Gas mask helmet (bodygroup check disabled for allies in the SDK).
			if ( (damageType & (DamageBullet | DamageSlash | DamageClub)) != 0 )
			{
				damage -= 20f;

				if ( damage <= 0f )
				{
					Util.Ricochet( hit.EndPos, 1f );
					damage = 0.01f;
				}
			}

			hit.HitGroup = HitGroupHead;
		}
		else if ( (hit.HitGroup is HitGroupChest or HitGroupStomach) && (damageType & (DamageBlast | DamageBullet | DamageSlash)) != 0 )
		{
			// PCV absorbs some damage types.
			damage *= 0.5f;
		}

		base.TraceAttack( attacker, damage, direction, hit, damageType );
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		var result = base.TakeDamage( inflictor, attacker, damage, damageType );

		if ( DeadFlag != DeadNo )
			return result;

		Forget( MemoryInCover );

		if ( MonsterState != MonsterState.Prone && attacker is not null && (attacker.EntityFlags & EntityFlags.Client) == EntityFlags.Client )
		{
			_playerDamage += damage;

			// This is a heuristic to determine if the player intended to harm me.
			// If I have an enemy, we can't establish intent (may just be crossfire).
			if ( EnemyEntity is not { } enemy )
			{
				if ( Server.Globals.Time - m_flLastHitByPlayer < 4.0f && m_iPlayerHits > 2 && (HasMemory( MemorySuspicious ) || IsFacing( attacker, Origin )) )
				{
					PlaySentence( "FG_MAD", 4f, Server.VolumeNormal, Server.AttenuationNormal );

					Remember( MemoryProvoked );
					StopFollowing( true );
					Util.Alert( AlertType.Console, "HGrunt Ally is now MAD!\n" );
				}
				else
				{
					PlaySentence( "FG_SHOT", 4f, Server.VolumeNormal, Server.AttenuationNormal );
					Remember( MemorySuspicious );

					if ( 4.0f > Server.Globals.Time - m_flLastHitByPlayer )
						++m_iPlayerHits;
					else
						m_iPlayerHits = 0;

					m_flLastHitByPlayer = Server.Globals.Time;

					Util.Alert( AlertType.Console, "HGrunt Ally is now SUSPICIOUS!\n" );
				}
			}
			else if ( !enemy.IsPlayer )
			{
				PlaySentence( "FG_SHOT", 4f, Server.VolumeNormal, Server.AttenuationNormal );
			}
		}

		return result;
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
		if ( !OkToSpeak() || (_gruntQuestion == 0 && Server.RandomLong( 0, 1 ) == 0) )
			return;

		if ( _gruntQuestion == 0 )
		{
			switch ( Server.RandomLong( 0, 2 ) )
			{
				case 0:
					Speak( "FG_CHECK" );
					_gruntQuestion = 1;
					break;
				case 1:
					Speak( "FG_QUEST" );
					_gruntQuestion = 2;
					break;
				case 2:
					Speak( "FG_IDLE" );
					break;
			}
		}
		else
		{
			switch ( _gruntQuestion )
			{
				case 1:
					Speak( "FG_CLEAR" );
					break;
				case 2:
					Speak( "FG_ANSWER" );
					break;
			}

			_gruntQuestion = 0;
		}

		JustSpoke();
	}

	public override void CheckAmmo()
	{
		if ( Weapons != 0 && AmmoLoaded <= 0 )
			SetConditions( ConditionNoAmmoLoaded );
	}

	public override int Classify() => ClassHumanMilitaryFriendly;

	public BaseEntity Kick()
	{
		Server.Globals.MakeVectors( Angles );

		var start = Origin;

		start.z += Size.z * 0.5f;

		var end = start + (Server.Globals.Forward * 70f);

		return Util.TraceHull( start, end, DontIgnoreMonsters, HeadHull, this ).Ent as BaseEntity;
	}

	public override Vector3 GetGunPosition() => Origin + new Vector3( 0f, 0f, _standing ? 60f : 48f );

	public void Shoot()
	{
		if ( EnemyEntity is null )
			return;

		var globals = Server.Globals;
		var shootOrigin = GetGunPosition();
		var shootDirection = ShootAtEnemy( shootOrigin );

		globals.MakeVectors( Angles );

		var shellVelocity = (globals.Right * Server.RandomFloat( 40f, 90f )) + (globals.Up * Server.RandomFloat( 75f, 200f )) + (globals.Forward * Server.RandomFloat( -40f, 40f ));

		Combat.EjectBrass( shootOrigin - (shootDirection * 24f), shellVelocity, Angles.y, _brassShell, TempEntity.BounceShell );
		FireBullets( 1, shootOrigin, shootDirection, BasePlayerWeapon.Cone10Degrees, 2048f, Bullet.MonsterMp5 );

		Effects |= Effects.MuzzleFlash;

		AmmoLoaded--;

		SetBlending( 0, MathLib.VectorAngles( shootDirection ).x );
	}

	public void Shotgun()
	{
		if ( EnemyEntity is null )
			return;

		var globals = Server.Globals;
		var shootOrigin = GetGunPosition();
		var shootDirection = ShootAtEnemy( shootOrigin );

		globals.MakeVectors( Angles );

		var shellVelocity = (globals.Right * Server.RandomFloat( 40f, 90f )) + (globals.Up * Server.RandomFloat( 75f, 200f )) + (globals.Forward * Server.RandomFloat( -40f, 40f ));

		Combat.EjectBrass( shootOrigin - (shootDirection * 24f), shellVelocity, Angles.y, _shotgunShell, TempEntity.BounceShotShell );
		FireBullets( (uint)HalfLifeDll.SkillData.HgruntAllyShotgunPellets, shootOrigin, shootDirection, BasePlayerWeapon.Cone15Degrees, 2048f, Bullet.PlayerBuckshot, 0 );

		Effects |= Effects.MuzzleFlash;

		AmmoLoaded--;

		SetBlending( 0, MathLib.VectorAngles( shootDirection ).x );
	}

	public void ShootSaw()
	{
		if ( EnemyEntity is null )
			return;

		var globals = Server.Globals;
		var shootOrigin = GetGunPosition();
		var shootDirection = ShootAtEnemy( shootOrigin );

		globals.MakeVectors( Angles );

		switch ( Server.RandomLong( 0, 1 ) )
		{
			case 0:
			{
				var shellVelocity = (globals.Right * Server.RandomFloat( 75f, 200f )) + (globals.Up * Server.RandomFloat( 150f, 200f )) + (globals.Forward * 25f);
				Combat.EjectBrass( shootOrigin - (shootDirection * 6f), shellVelocity, Angles.y, _sawLink, TempEntity.BounceShell );
				break;
			}
			case 1:
			{
				var shellVelocity = (globals.Right * Server.RandomFloat( 100f, 250f )) + (globals.Up * Server.RandomFloat( 100f, 150f )) + (globals.Forward * 25f);
				Combat.EjectBrass( shootOrigin - (shootDirection * 6f), shellVelocity, Angles.y, _sawShell, TempEntity.BounceShell );
				break;
			}
		}

		FireBullets( 1, shootOrigin, shootDirection, BasePlayerWeapon.Cone5Degrees, 8192f, Bullet.Player556, 2 );

		switch ( Server.RandomLong( 0, 2 ) )
		{
			case 0:
				Sound.EmitDyn( this, SoundChannel.Weapon, "weapons/saw_fire1.wav", Server.VolumeNormal, Server.AttenuationNormal, 0, Server.RandomLong( 0, 15 ) + 94 );
				break;
			case 1:
				Sound.EmitDyn( this, SoundChannel.Weapon, "weapons/saw_fire2.wav", Server.VolumeNormal, Server.AttenuationNormal, 0, Server.RandomLong( 0, 15 ) + 94 );
				break;
			case 2:
				Sound.EmitDyn( this, SoundChannel.Weapon, "weapons/saw_fire3.wav", Server.VolumeNormal, Server.AttenuationNormal, 0, Server.RandomLong( 0, 15 ) + 94 );
				break;
		}

		Effects |= Effects.MuzzleFlash;

		AmmoLoaded--;

		SetBlending( 0, MathLib.VectorAngles( shootDirection ).x );
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		var globals = Server.Globals;

		switch ( monsterEvent.Event )
		{
			case AnimEventDropGun:
			{
				var gunPosition = Server.GetAttachment( this, 0 );

				// Switch to body group with no gun.
				SetBodygroup( HGruntAllyBodygroup.Weapons, HGruntAllyWeapon.None );

				if ( (Weapons & HGruntAllyWeaponFlag.Shotgun) != 0 )
					DropItem( "weapon_shotgun", gunPosition, Vector3.Zero );
				else if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
					DropItem( "weapon_m249", gunPosition, Vector3.Zero );
				else
					DropItem( "weapon_9mmAR", gunPosition, Vector3.Zero );

				if ( (Weapons & HGruntAllyWeaponFlag.GrenadeLauncher) != 0 )
					DropItem( "ammo_ARgrenades", BodyTarget( Origin ), Vector3.Zero );

				_weaponIdx = HGruntAllyWeapon.None;
				break;
			}

			case AnimEventReload:
				if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
					Sound.Emit( this, SoundChannel.Weapon, "weapons/saw_reload.wav", 1f, Server.AttenuationNormal );
				else
					Sound.Emit( this, SoundChannel.Weapon, "hgrunt/gr_reload1.wav", 1f, Server.AttenuationNormal );

				AmmoLoaded = _clipSize;
				ClearConditions( ConditionNoAmmoLoaded );
				break;

			case AnimEventGrenadeToss:
				globals.MakeVectors( Angles );
				Grenade.ShootTimed( this, GetGunPosition(), _tossVelocity, 3.5f );

				_throwGrenade = false;
				_nextGrenadeCheck = globals.Time + 6f;
				break;

			case AnimEventGrenadeLaunch:
				Sound.Emit( this, SoundChannel.Weapon, "weapons/glauncher.wav", 0.8f, Server.AttenuationNormal );
				Grenade.ShootContact( this, GetGunPosition(), _tossVelocity );

				_throwGrenade = false;
				_nextGrenadeCheck = HalfLifeDll.SkillLevel == SkillData.Hard ? globals.Time + Server.RandomFloat( 2f, 5f ) : globals.Time + 6f;
				break;

			case AnimEventGrenadeDrop:
				globals.MakeVectors( Angles );
				Grenade.ShootTimed( this, Origin + (globals.Forward * 17f) - (globals.Right * 27f) + (globals.Up * 6f), Vector3.Zero, 3f );
				break;

			case AnimEventBurst1:
			{
				if ( (Weapons & HGruntAllyWeaponFlag.Mp5) != 0 )
				{
					Shoot();

					Sound.Emit( this, SoundChannel.Weapon, Server.RandomLong( 0, 1 ) != 0 ? "hgrunt/gr_mgun1.wav" : "hgrunt/gr_mgun2.wav", 1f, Server.AttenuationNormal );
				}
				else if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
				{
					ShootSaw();
				}
				else
				{
					Shotgun();
					Sound.Emit( this, SoundChannel.Weapon, "weapons/sbarrel1.wav", 1f, Server.AttenuationNormal );
				}

				SoundEnt.InsertSound( WorldSound.Combat, Origin, 384, 0.3f );
				break;
			}

			case AnimEventBurst2:
			case AnimEventBurst3:
				if ( (Weapons & HGruntAllyWeaponFlag.Mp5) != 0 )
					Shoot();
				else if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
					ShootSaw();

				break;

			case AnimEventKick:
				if ( Kick() is { } hurt )
				{
					globals.MakeVectors( Angles );

					hurt.PunchAngle = hurt.PunchAngle with { x = 15f };
					hurt.Velocity = hurt.Velocity + (globals.Forward * 100f) + (globals.Up * 50f);
					hurt.TakeDamage( this, this, HalfLifeDll.SkillData.HgruntAllyDmgKick, DamageClub );
				}

				break;

			case AnimEventCaughtEnemy:
				if ( OkToSpeak() )
				{
					Speak( "FG_ALERT" );
					JustSpoke();
				}

				goto default;

			default:
				base.HandleAnimEvent( monsterEvent );
				break;
		}
	}

	public override void Spawn()
	{
		Precache();

		SetModel( "models/hgrunt_opfor.mdl" );
		SetSize( HumanHullMin, HumanHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorRed;
		Effects = 0;
		Health = HalfLifeDll.SkillData.HgruntAllyHealth;
		FieldOfView = 0.2f;
		MonsterState = MonsterState.None;
		_nextGrenadeCheck = Server.Globals.Time + 1f;
		_nextPainTime = Server.Globals.Time;
		_sentence = SentenceNone;

		Capability = CapabilitySquad | CapabilityTurnHead | CapabilityDoorsGroup | CapabilityHear;

		EnemyEluded = false;
		_firstEncounter = true;

		HackedGunPos = new Vector3( 0f, 0f, 55f );

		Body = 0;
		_gruntTorso = HGruntAllyTorso.Normal;

		if ( (Weapons & HGruntAllyWeaponFlag.Mp5) != 0 )
		{
			_weaponIdx = HGruntAllyWeapon.Mp5;
			_clipSize = GruntMp5ClipSize;
		}
		else if ( (Weapons & HGruntAllyWeaponFlag.Shotgun) != 0 )
		{
			_clipSize = GruntShotgunClipSize;
			_weaponIdx = HGruntAllyWeapon.Shotgun;
			_gruntTorso = HGruntAllyTorso.Shotgun;
		}
		else if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
		{
			_weaponIdx = HGruntAllyWeapon.Saw;
			_clipSize = GruntSawClipSize;
			_gruntTorso = HGruntAllyTorso.Saw;
		}
		else
		{
			_weaponIdx = HGruntAllyWeapon.None;
			_clipSize = 0;
		}

		AmmoLoaded = _clipSize;

		if ( _gruntHead == HGruntAllyHead.Default )
		{
			if ( (SpawnFlags & SpawnFlagLeader) != 0 )
				_gruntHead = HGruntAllyHead.BeretWhite;
			else if ( _weaponIdx == HGruntAllyWeapon.Shotgun )
				_gruntHead = HGruntAllyHead.OpsMask;
			else if ( _weaponIdx == HGruntAllyWeapon.Saw )
				_gruntHead = Server.RandomLong( 0, 1 ) + HGruntAllyHead.BandanaWhite;
			else if ( _weaponIdx == HGruntAllyWeapon.None )
				_gruntHead = HGruntAllyHead.MilitaryPolice;
			else
				_gruntHead = HGruntAllyHead.GasMask;
		}

		SetBodygroup( HGruntAllyBodygroup.Head, _gruntHead );
		SetBodygroup( HGruntAllyBodygroup.Torso, _gruntTorso );
		SetBodygroup( HGruntAllyBodygroup.Weapons, _weaponIdx );

		if ( _gruntHead == HGruntAllyHead.OpsMask || _gruntHead == HGruntAllyHead.BandanaBlack )
			VoicePitch = 90;

		Skin = 0;

		_sawShell = Server.PrecacheModel( "models/saw_shell.mdl" );
		_sawLink = Server.PrecacheModel( "models/saw_link.mdl" );

		TalkMonster.TalkWaitTime = 0f;

		m_flMedicWaitTime = Server.Globals.Time;

		MonsterInit();

		SetUse( FollowerUse );
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/hgrunt_opfor.mdl" );

		TalkInit();

		Server.PrecacheSound( "hgrunt/gr_mgun1.wav" );
		Server.PrecacheSound( "hgrunt/gr_mgun2.wav" );

		Server.PrecacheSound( "fgrunt/death1.wav" );
		Server.PrecacheSound( "fgrunt/death2.wav" );
		Server.PrecacheSound( "fgrunt/death3.wav" );
		Server.PrecacheSound( "fgrunt/death4.wav" );
		Server.PrecacheSound( "fgrunt/death5.wav" );
		Server.PrecacheSound( "fgrunt/death6.wav" );

		Server.PrecacheSound( "fgrunt/pain1.wav" );
		Server.PrecacheSound( "fgrunt/pain2.wav" );
		Server.PrecacheSound( "fgrunt/pain3.wav" );
		Server.PrecacheSound( "fgrunt/pain4.wav" );
		Server.PrecacheSound( "fgrunt/pain5.wav" );
		Server.PrecacheSound( "fgrunt/pain6.wav" );

		Server.PrecacheSound( "hgrunt/gr_reload1.wav" );

		Server.PrecacheSound( "weapons/saw_fire1.wav" );
		Server.PrecacheSound( "weapons/saw_fire2.wav" );
		Server.PrecacheSound( "weapons/saw_fire3.wav" );
		Server.PrecacheSound( "weapons/saw_reload.wav" );

		Server.PrecacheSound( "weapons/glauncher.wav" );

		Server.PrecacheSound( "weapons/sbarrel1.wav" );

		Server.PrecacheSound( "fgrunt/medic.wav" );

		Server.PrecacheSound( "zombie/claw_miss2.wav" );

		// Get voice pitch.
		VoicePitch = 100;

		_brassShell = Server.PrecacheModel( "models/shell.mdl" );
		_shotgunShell = Server.PrecacheModel( "models/shotgunshell.mdl" );

		base.Precache();
	}

	public override void StartTask( Task task )
	{
		TaskStatus = TaskState.Running;

		switch ( task.Id )
		{
			case GruntAllyTask.CheckFire:
				if ( !NoFriendlyFire() )
					SetConditions( ConditionNoFire );

				TaskComplete();
				break;

			case GruntAllyTask.SpeakSentence:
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

			case GruntAllyTask.FaceTossDir:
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
		if ( task.Id != GruntAllyTask.FaceTossDir )
		{
			base.RunTask( task );
			return;
		}

		// Project a point along the toss vector and turn to face that point.
		MakeIdealYaw( Origin + (_tossVelocity * 64f) );
		ChangeYaw( (int)YawSpeed );

		if ( FacingIdeal() )
			TaskStatus = TaskState.Complete;
	}

	public override void PainSound()
	{
		if ( Server.Globals.Time <= _nextPainTime )
			return;

		switch ( Server.RandomLong( 0, 7 ) )
		{
			case 0:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/pain3.wav", 1f, Server.AttenuationNormal );
				break;
			case 1:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/pain4.wav", 1f, Server.AttenuationNormal );
				break;
			case 2:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/pain5.wav", 1f, Server.AttenuationNormal );
				break;
			case 3:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/pain1.wav", 1f, Server.AttenuationNormal );
				break;
			case 4:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/pain2.wav", 1f, Server.AttenuationNormal );
				break;
			case 5:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/pain6.wav", 1f, Server.AttenuationNormal );
				break;
		}

		_nextPainTime = Server.Globals.Time + 1f;
	}

	public override void DeathSound()
	{
		switch ( Server.RandomLong( 0, 5 ) )
		{
			case 0:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/death1.wav", 1f, Server.AttenuationIdle );
				break;
			case 1:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/death2.wav", 1f, Server.AttenuationIdle );
				break;
			case 2:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/death3.wav", 1f, Server.AttenuationIdle );
				break;
			case 3:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/death4.wav", 1f, Server.AttenuationIdle );
				break;
			case 4:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/death5.wav", 1f, Server.AttenuationIdle );
				break;
			case 5:
				Sound.Emit( this, SoundChannel.Voice, "fgrunt/death6.wav", 1f, Server.AttenuationIdle );
				break;
		}
	}

	public override void SetActivity( Activity activity )
	{
		int sequence;

		switch ( activity )
		{
			case Activity.RangeAttack1:
				if ( (Weapons & HGruntAllyWeaponFlag.Mp5) != 0 )
					sequence = LookupSequence( _standing ? "standing_mp5" : "crouching_mp5" );
				else if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
					sequence = LookupSequence( _standing ? "standing_saw" : "crouching_saw" );
				else
					sequence = LookupSequence( _standing ? "standing_shotgun" : "crouching_shotgun" );

				break;

			case Activity.RangeAttack2:
				sequence = LookupSequence( (Weapons & HGruntAllyWeaponFlag.HandGrenade) != 0 ? "throwgrenade" : "launchgrenade" );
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
		IdealActivity = Activity;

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

	public override Schedule GetSchedule()
	{
		// Clear old sentence.
		_sentence = SentenceNone;

		// Flying? If prone, barnacle has me. If not, it's assumed I am rappelling.
		if ( MoveType == MoveType.Fly && MonsterState != MonsterState.Prone )
		{
			if ( (EntityFlags & EntityFlags.OnGround) == EntityFlags.OnGround )
			{
				// Just landed.
				MoveType = MoveType.Step;
				return GetScheduleOfType( GruntAllySchedule.RepelLand );
			}

			// Repel down a rope.
			return MonsterState == MonsterState.Combat
				? GetScheduleOfType( GruntAllySchedule.RepelAttack )
				: GetScheduleOfType( GruntAllySchedule.Repel );
		}

		// Grunts place high priority on running away from danger sounds.
		if ( HasConditions( ConditionHearSound ) && BestSound() is { } sound && (sound.Type & WorldSound.Danger) != 0 )
		{
			if ( OkToSpeak() )
			{
				Speak( "FG_GREN" );
				JustSpoke();
			}

			return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );
		}

		switch ( MonsterState )
		{
			case MonsterState.Combat:
			{
				// Dead enemy.
				if ( HasConditions( ConditionEnemyDead ) )
				{
					if ( OkToSpeak() )
						PlaySentence( "FG_KILL", 4f, Server.VolumeNormal, Server.AttenuationNormal );

					// Call base class, all code to handle dead enemies is centralized there.
					return base.GetSchedule();
				}

				if ( WaitMedic is { } medic )
				{
					if ( medic.DeadFlag != DeadNo )
						m_hWaitMedic = null;
					else
						medic.HealMe( null );

					m_flMedicWaitTime = (float)(Server.Globals.Time + 5.0);
				}

				// New enemy. Do not fire until fired upon.
				if ( HasAllConditions( ConditionNewEnemy | ConditionLightDamage ) )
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
								{
									Speak( "FG_ALERT" );
								}
								else if ( enemy.Classify() != ClassPlayerAlly && enemy.Classify() != ClassHumanPassive && enemy.Classify() != ClassMachine )
								{
									Speak( "FG_MONST" );
								}
							}

							JustSpoke();
						}

						if ( HasConditions( ConditionCanRangeAttack1 ) )
							return GetScheduleOfType( GruntAllySchedule.Suppress );

						return GetScheduleOfType( GruntAllySchedule.EstablishLineOfFire );
					}

					return GetScheduleOfType( ScheduleType.SmallFlinch );
				}
				else if ( HasConditions( ConditionHeavyDamage ) )
				{
					return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
				}
				else if ( Weapons != 0 && HasConditions( ConditionNoAmmoLoaded ) )
				{
					return GetScheduleOfType( GruntAllySchedule.CoverAndReload );
				}
				else if ( HasConditions( ConditionLightDamage ) )
				{
					// If hurt: 90% chance of taking cover, 10% chance of flinch.
					var percent = Server.RandomLong( 0, 99 );

					if ( percent <= 90 && EnemyEntity is not null )
					{
						if ( OkToSpeak() )
							_sentence = SentenceCover;

						return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
					}

					return GetScheduleOfType( ScheduleType.SmallFlinch );
				}
				else if ( HasConditions( ConditionCanMeleeAttack1 ) )
				{
					return GetScheduleOfType( ScheduleType.MeleeAttack1 );
				}
				else if ( (Weapons & HGruntAllyWeaponFlag.GrenadeLauncher) != 0 && HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
				{
					return GetScheduleOfType( ScheduleType.RangeAttack2 );
				}
				else if ( HasConditions( ConditionCanRangeAttack1 ) )
				{
					if ( InSquad && MySquadLeader().EnemyEluded && !HasConditions( ConditionEnemyFacingMe ) )
					{
						MySquadLeader().EnemyEluded = false;
						return GetScheduleOfType( GruntAllySchedule.FoundEnemy );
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
							Speak( "FG_THROW" );
							JustSpoke();
						}

						return GetScheduleOfType( ScheduleType.RangeAttack2 );
					}

					if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
					{
						if ( OkToSpeak() )
							_sentence = SentenceCharge;

						return GetScheduleOfType( GruntAllySchedule.EstablishLineOfFire );
					}

					if ( OkToSpeak() && Server.RandomLong( 0, 1 ) != 0 )
					{
						Speak( "FG_TAUNT" );
						JustSpoke();
					}

					return GetScheduleOfType( ScheduleType.Standoff );
				}

				// Only if not following a player.
				if ( TargetEntity is not { IsPlayer: true } && HasConditions( ConditionSeeEnemy ) && !HasConditions( ConditionCanRangeAttack1 ) )
					return GetScheduleOfType( GruntAllySchedule.EstablishLineOfFire );

				// Don't fall through to idle schedules.
				break;
			}

			case MonsterState.Alert:
			case MonsterState.Idle:
			{
				if ( HasConditions( ConditionLightDamage | ConditionHeavyDamage ) )
					return GetScheduleOfType( ScheduleType.SmallFlinch );

				// If we're not waiting on a medic and we're hurt, call out for a medic.
				if ( WaitMedic is null && Server.Globals.Time > m_flMedicWaitTime && Health <= 20f )
				{
					var squadMedic = MySquadMedic() ?? FindSquadMedic( 1024 );

					if ( squadMedic is not null && squadMedic.DeadFlag == DeadNo )
					{
						Util.Alert( AlertType.AiConsole, "Injured Grunt found Medic\n" );

						if ( squadMedic.HealMe( this ) )
						{
							Util.Alert( AlertType.AiConsole, "Injured Grunt called for Medic\n" );

							Sound.Emit( this, SoundChannel.Voice, "fgrunt/medic.wav", Server.VolumeNormal, Server.AttenuationNormal );

							JustSpoke();
							m_flMedicWaitTime = (float)(Server.Globals.Time + 5.0);
						}
					}
				}

				if ( EnemyEntity is null && IsFollowing )
				{
					if ( TargetEntity is not { IsAlive: true } )
					{
						StopFollowing( false );
						break;
					}

					if ( HasConditions( ConditionClientPush ) )
						return GetScheduleOfType( TalkSchedule.MoveAwayFollow );

					return GetScheduleOfType( ScheduleType.TargetFace );
				}

				if ( HasConditions( ConditionClientPush ) )
					return GetScheduleOfType( TalkSchedule.MoveAway );

				// Try to say something about smells.
				TrySmellTalk();
				break;
			}
		}

		// No special cases here, call the base class.
		return base.GetSchedule();
	}

	public override Schedule GetScheduleOfType( int type )
	{
		switch ( type )
		{
			case ScheduleType.TakeCoverFromEnemy:
			{
				if ( InSquad )
				{
					if ( HalfLifeDll.SkillLevel == SkillData.Hard && HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
					{
						if ( OkToSpeak() )
						{
							Speak( "FG_THROW" );
							JustSpoke();
						}

						return HGruntAllyAi.GruntTossGrenadeCover;
					}
				}

				return HGruntAllyAi.GruntTakeCover;
			}

			case ScheduleType.TakeCoverFromBestSound:
				return HGruntAllyAi.GruntTakeCoverFromBestSound;

			case GruntAllySchedule.TakeCoverFailed:
				if ( HasConditions( ConditionCanRangeAttack1 ) && OccupySlot( SquadSlot.HumanGruntEngage ) )
					return GetScheduleOfType( ScheduleType.RangeAttack1 );

				return GetScheduleOfType( ScheduleType.Fail );

			case GruntAllySchedule.ElofFail:
				// Human grunt is unable to move to a position that allows him to attack the enemy.
				return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );

			case GruntAllySchedule.EstablishLineOfFire:
				return HGruntAllyAi.GruntEstablishLineOfFire;

			case ScheduleType.RangeAttack1:
			{
				// Always stand when using the saw.
				if ( (Weapons & HGruntAllyWeaponFlag.Saw) != 0 )
				{
					_standing = true;
					return HGruntAllyAi.GruntRangeAttack1B;
				}

				// Randomly stand or crouch.
				if ( Server.RandomLong( 0, 9 ) == 0 )
					_standing = Server.RandomLong( 0, 1 ) != 0;

				return _standing ? HGruntAllyAi.GruntRangeAttack1B : HGruntAllyAi.GruntRangeAttack1A;
			}

			case ScheduleType.RangeAttack2:
				return HGruntAllyAi.GruntRangeAttack2;

			case ScheduleType.CombatFace:
				return HGruntAllyAi.GruntCombatFace;

			case GruntAllySchedule.WaitFaceEnemy:
				return HGruntAllyAi.GruntWaitInCover;

			case GruntAllySchedule.Sweep:
				return HGruntAllyAi.GruntSweep;

			case GruntAllySchedule.CoverAndReload:
				return HGruntAllyAi.GruntHideReload;

			case GruntAllySchedule.FoundEnemy:
				return HGruntAllyAi.GruntFoundEnemy;

			case ScheduleType.VictoryDance:
				if ( InSquad && !IsLeader )
					return HGruntAllyAi.GruntFail;

				return HGruntAllyAi.GruntVictoryDance;

			case GruntAllySchedule.Suppress:
				if ( EnemyEntity is { IsPlayer: true } && _firstEncounter )
				{
					_firstEncounter = false;
					return HGruntAllyAi.GruntSignalSuppress;
				}

				return HGruntAllyAi.GruntSuppress;

			case ScheduleType.Fail:
				return EnemyEntity is not null ? HGruntAllyAi.GruntCombatFail : HGruntAllyAi.GruntFail;

			case GruntAllySchedule.Repel:
				if ( Velocity.z > -128f )
					Velocity = Velocity with { z = Velocity.z - 32f };

				return HGruntAllyAi.GruntRepel;

			case GruntAllySchedule.RepelAttack:
				if ( Velocity.z > -128f )
					Velocity = Velocity with { z = Velocity.z - 32f };

				return HGruntAllyAi.GruntRepelAttack;

			case GruntAllySchedule.RepelLand:
				return HGruntAllyAi.GruntRepelLand;

			case ScheduleType.TargetChase:
				return HGruntAllyAi.GruntFollow;

			case ScheduleType.TargetFace:
			{
				var schedule = base.GetScheduleOfType( type );
				return schedule == DefaultAi.IdleStand ? HGruntAllyAi.GruntFaceTarget : schedule;
			}

			case ScheduleType.IdleStand:
			{
				var schedule = base.GetScheduleOfType( type );
				return schedule == DefaultAi.IdleStand ? HGruntAllyAi.GruntIdleStand : schedule;
			}

			case TalkSchedule.CantFollow:
				return HGruntAllyAi.GruntFail;

			default:
				return base.GetScheduleOfType( type );
		}
	}

	public new void TalkInit()
	{
		base.TalkInit();

		Groups[TalkGroup.Answer] = "FG_ANSWER";
		Groups[TalkGroup.Question] = "FG_QUESTION";
		Groups[TalkGroup.Idle] = "FG_IDLE";
		Groups[TalkGroup.Stare] = "FG_STARE";
		Groups[TalkGroup.Use] = "FG_OK";
		Groups[TalkGroup.UnUse] = "FG_WAIT";
		Groups[TalkGroup.Stop] = "FG_STOP";

		Groups[TalkGroup.NoShoot] = "FG_SCARED";
		Groups[TalkGroup.Hello] = "FG_HELLO";

		Groups[TalkGroup.PlayerHurt1] = "!FG_CUREA";
		Groups[TalkGroup.PlayerHurt2] = "!FG_CUREB";
		Groups[TalkGroup.PlayerHurt3] = "!FG_CUREC";

		Groups[TalkGroup.PreHello] = null;
		Groups[TalkGroup.PreIdle] = null;
		Groups[TalkGroup.PreQuestion] = "FG_PQUEST";

		Groups[TalkGroup.Smell] = "FG_SMELL";

		Groups[TalkGroup.Wound] = "FG_WOUND";
		Groups[TalkGroup.Mortal] = "FG_MORTAL";

		// Get voice for head - just one grunt voice for now.
		VoicePitch = 100;
	}

	public override void AlertSound()
	{
		if ( EnemyEntity is not null && OkToSpeak() )
			PlaySentence( "FG_ATTACK", Server.RandomFloat( 2.8f, 3.2f ), Server.VolumeNormal, Server.AttenuationNormal );
	}

	public override void DeclineFollowing()
	{
		PlaySentence( "FG_POK", 2f, Server.VolumeNormal, Server.AttenuationNormal );
	}

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			_gruntHead = Util.Atoi( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		if ( MonsterState != MonsterState.Dead )
		{
			if ( HasMemory( MemorySuspicious ) || (attacker is not null && IsFacing( attacker, Origin )) )
			{
				Remember( MemoryProvoked );
				StopFollowing( true );
			}
		}

		if ( WaitMedic is { } medic )
		{
			if ( medic.DeadFlag != DeadNo )
				m_hWaitMedic = null;
			else
				medic.HealMe( null );
		}

		SetUse( null );
		base.Killed( attacker, gib );
	}

	public override MonsterState GetIdealState() => base.GetIdealState();

	internal void ConfigureRepel( int head, string useSentence, string unUseSentence )
	{
		_gruntHead = head;
		UseSentence = useSentence;
		UnUseSentence = unUseSentence;
	}

	private static bool IsFacing( BaseEntity test, Vector3 reference )
	{
		var direction = Util.Normalize( (reference - test.Origin) with { z = 0f } );

		MathLib.AngleVectors( test.ViewAngle with { x = 0f }, out var forward, out _, out _ );

		return Vector3.Dot( forward, direction ) > 0.96f;
	}
}

[LinkEntityToClass( "monster_grunt_ally_repel" )]
public class GruntAllyRepel : BaseEntity
{
	[Save( FieldType.Integer )]
	private int _gruntHead = HGruntAllyHead.Default;
	[Save( FieldType.String )]
	private string _useSentence;
	[Save( FieldType.String )]
	private string _unUseSentence;

	private int _spriteTexture;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			_gruntHead = Util.Atoi( value );
			return true;
		}

		if ( key == "UseSentence" )
		{
			_useSentence = Server.AllocString( value );
			return true;
		}

		if ( key == "UnUseSentence" )
		{
			_unUseSentence = Server.AllocString( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Spawn()
	{
		Precache();
		Solid = Solid.Not;

		SetUse( RepelUse );
	}

	public override void Precache()
	{
		if ( ClientSide )
			return;

		Util.PrecacheOther( "monster_human_grunt_ally" );
		_spriteTexture = Server.PrecacheModel( "sprites/rope.spr" );
	}

	private void RepelUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		var trace = Util.TraceLine( Origin, Origin + new Vector3( 0f, 0f, -4096f ), DontIgnoreMonsters, this );

		if ( Create( "monster_human_grunt_ally", Origin, Angles, null ) is not GruntAlly grunt )
			return;

		grunt.Weapons = Weapons;
		grunt.NetName = NetName;

		// Carry over these spawn flags.
		grunt.SpawnFlags |= SpawnFlags & (BaseMonster.SpawnFlagWaitTillSeen | BaseMonster.SpawnFlagGag | BaseMonster.SpawnFlagHitMonsterClip | BaseMonster.SpawnFlagPrisoner | OFSquadTalkMonster.SpawnFlagLeader | BaseMonster.SpawnFlagPreDisaster);

		grunt.ConfigureRepel( _gruntHead, _useSentence, _unUseSentence );

		// Run logic to set up body groups (Spawn was already called once by Create above).
		grunt.Spawn();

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
