using System;
using GoldSrc;

namespace HalfLife;

//=========================================================
// monster-specific DEFINE's
//=========================================================
public static class MedicAllyConstants
{
	public const int DesertEagleClipSize = 9;
	public const int GlockClipSize = 9;
	public const float GruntVolume = 0.35f;
	public const float LimpHealth = 20f;
	public const float SentenceVolume = 0.35f;

	public const int AnimEventReload = 2;
	public const int AnimEventKick = 3;
	public const int AnimEventShoot = 4;
	public const int AnimEventGrenadeToss = 7;
	public const int AnimEventGrenadeDrop = 9;
	public const int AnimEventCaughtEnemy = 10;
	public const int AnimEventDropGun = 11;
	public const int AnimEventHolsterGun = 15;
	public const int AnimEventEquipNeedle = 16;
	public const int AnimEventHolsterNeedle = 17;
	public const int AnimEventEquipGun = 18;
}

public static class MedicAllyBodygroup
{
	public const int Head = 2;
	public const int Weapons = 3;
}

public static class MedicAllyHead
{
	public const int Default = -1;
	public const int White = 0;
	public const int Black = 1;
}

public static class MedicAllyWeapon
{
	public const int DesertEagle = 0;
	public const int Glock = 1;
	public const int Needle = 2;
	public const int None = 3;
}

public static class MedicAllyWeaponFlag
{
	public const int DesertEagle = 1 << 0;
	public const int Glock = 1 << 1;
	public const int Needle = 1 << 2;
	public const int HandGrenade = 1 << 3;
}

//=========================================================
// monster-specific schedule types
//=========================================================
public static class MedicAllySchedule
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
	public const int HealAlly = Suppress + 10;
	public const int ElofFail = Suppress + 11;
}

//=========================================================
// monster-specific tasks
//=========================================================
public static class MedicAllyTask
{
	public const int FaceTossDir = TaskId.LastCommon + 1;
	public const int SpeakSentence = FaceTossDir + 1;
	public const int CheckFire = FaceTossDir + 2;
}

public static class MedicAllySentence
{
	public const int None = -1;
	public const int Gren = 0;
	public const int Alert = 1;
	public const int Monster = 2;
	public const int Cover = 3;
	public const int Throw = 4;
	public const int Charge = 5;
	public const int Taunt = 6;
}

[SkipHotload]
public static class MedicAllyAi
{
	public static readonly Schedule Follow = new( "Follow",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Danger,
		new( TaskId.MoveToTargetRange, 128f ),
		new( TaskId.SetSchedule, ScheduleType.TargetFace ) );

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
		new( TaskId.SetFailSchedule, MedicAllySchedule.ElofFail ),
		new( TaskId.GetPathToEnemy ),
		new( MedicAllyTask.SpeakSentence ),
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
		new( TaskId.SetSchedule, MedicAllySchedule.Sweep ) );

	public static readonly Schedule SignalSuppress = new( "SignalSuppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | MedicAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal2 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule Suppress = new( "Suppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | MedicAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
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
		new( TaskId.SetFailSchedule, MedicAllySchedule.TakeCoverFailed ),
		new( TaskId.Wait, 0.2f ),
		new( TaskId.FindCoverFromEnemy ),
		new( MedicAllyTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.SetSchedule, MedicAllySchedule.WaitFaceEnemy ) );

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
		new( TaskId.SetSchedule, MedicAllySchedule.WaitFaceEnemy ) );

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
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionHearSound | MedicAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Crouch ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule RangeAttack1B = new( "Range Attack1B",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded | MedicAlly.ConditionNoFire | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.IdleAngry ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MedicAllyTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule RangeAttack2 = new( "RangeAttack2",
		0,
		0,
		new( TaskId.StopMoving ),
		new( MedicAllyTask.FaceTossDir ),
		new( TaskId.PlaySequence, (float)Activity.RangeAttack2 ),
		new( TaskId.SetSchedule, MedicAllySchedule.WaitFaceEnemy ) );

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

	public static readonly Schedule NewHealTarget = new( "Draw Needle",
		0,
		0,
		new( TaskId.SetFailSchedule, ScheduleType.TargetChase ),
		new( TaskId.MoveToTargetRange, 50f ),
		new( TaskId.FaceIdeal ),
		new( MedicAllyTask.SpeakSentence ) );

	public static readonly Schedule DrawNeedle = new( "Draw Needle",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceTarget, (float)Activity.Arm ),
		new( TaskId.SetFailSchedule, ScheduleType.TargetChase ),
		new( TaskId.MoveToTargetRange, 50f ),
		new( TaskId.FaceIdeal ),
		new( MedicAllyTask.SpeakSentence ) );

	public static readonly Schedule DrawGun = new( "Draw Gun",
		0,
		0,
		new( TaskId.PlaySequence, (float)Activity.Disarm ),
		new( TaskId.WaitForMovement ) );

	public static readonly Schedule HealTarget = new( "Medic Ally Heal Target",
		0,
		0,
		new( TaskId.MeleeAttack2 ),
		new( TaskId.Wait, 0.2f ),
		new( TalkTask.HeadReset ) );

	public static readonly Schedule[] List =
	[
		Follow,
		FaceTarget,
		IdleStand,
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
		RepelLand,
		NewHealTarget,
		DrawNeedle,
		DrawGun,
		HealTarget
	];
}

[LinkEntityToClass( "monster_human_medic_ally" )]
public class MedicAlly : OFSquadTalkMonster
{
	public const int ConditionNoFire = ConditionSpecial1;

	private static readonly string[] MedicSentences =
	[
		"FG_GREN",   // grenade scared grunt
		"FG_ALERT",  // sees player
		"FG_MONSTER", // sees monster
		"FG_COVER",  // running to cover
		"FG_THROW",  // about to throw grenade
		"FG_CHARGE", // running out to get the enemy
		"FG_TAUNT"   // say rude things
	];

	// global state shared by all medics (not saved)
	private static int _medicAllyQuestion;

	[Save( FieldType.Boolean )]
	private bool _lastAttackCheck;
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
	[Save( FieldType.Float )]
	private float _followCheckTime;
	[Save( FieldType.Boolean )]
	private bool _followChecking;
	[Save( FieldType.Boolean )]
	private bool _followChecked;
	[Save( FieldType.Float )]
	private float _lastRejectAudio;
	[Save( FieldType.Integer )]
	internal int _blackOrWhite;
	[Save( FieldType.Integer )]
	private int _healCharge;
	[Save( FieldType.Boolean )]
	private bool _useHealing;
	[Save( FieldType.Boolean )]
	private bool _healing;
	[Save( FieldType.Time )]
	private float _lastUseTime;
	[Save( FieldType.EHandle )]
	private BaseEntity _newTargetEnt;
	[Save( FieldType.Boolean )]
	private bool _gunHolstered;
	[Save( FieldType.Boolean )]
	private bool _hypoHolstered;
	[Save( FieldType.Boolean )]
	private bool _healActive;
	[Save( FieldType.Integer )]
	private int _weaponIdx;
	[Save( FieldType.Time )]
	private float _lastShot;

	// not saved
	private float _playerDamage;
	private float _lastEnemySightTime;
	private bool _queueFollow;
	private bool _healAudioPlaying;
	private int _brassShell;

	public override ObjectCaps ObjectCaps => ObjectCaps.AcrossTransition | ObjectCaps.ContinuousUse;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, MedicAllyAi.List ) ?? base.ScheduleFromName( name );

	private static bool IsFacing( BaseEntity test, Vector3 reference )
	{
		var direction = Util.Normalize( (reference - test.Origin) with { z = 0f } );

		MathLib.AngleVectors( test.ViewAngle with { x = 0f }, out var forward, out _, out _ );

		return Vector3.Dot( forward, direction ) > 0.96f;
	}

	//=========================================================
	// Speak Sentence - say your cued up sentence.
	//=========================================================
	public void SpeakSentence()
	{
		if ( _sentence == MedicAllySentence.None )
		{
			// no sentence cued up.
			return;
		}

		if ( OkToSpeak() )
		{
			Sentences.PlayRandom( this, MedicSentences[_sentence], MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
			JustSpoke();
		}
	}

	//=========================================================
	// GibMonster - make gun fly through the air.
	//=========================================================
	public override void GibMonster()
	{
		//TODO: probably the wrong logic, but it was in the original
		if ( _weaponIdx != MedicAllyWeapon.None )
		{ // throw a gun if the grunt has one
			var vecGunPos = Server.GetAttachment( this, 0 );

			BaseEntity pGun = null;

			if ( (Weapons & MedicAllyWeaponFlag.Glock) != 0 )
			{
				pGun = DropItem( "weapon_9mmhandgun", vecGunPos, Vector3.Zero );
			}
			else if ( (Weapons & MedicAllyWeaponFlag.DesertEagle) != 0 )
			{
				pGun = DropItem( "weapon_eagle", vecGunPos, Vector3.Zero );
			}

			if ( pGun is not null )
			{
				pGun.Velocity = new Vector3( Server.RandomFloat( -100f, 100f ), Server.RandomFloat( -100f, 100f ), Server.RandomFloat( 200f, 300f ) );
				pGun.AVelocity = new Vector3( 0f, Server.RandomFloat( 200f, 400f ), 0f );
			}

			_weaponIdx = MedicAllyWeapon.None;

			//Note: this wasn't in the original
			SetBodygroup( MedicAllyBodygroup.Weapons, MedicAllyWeapon.None );
		}

		base.GibMonster();
	}

	//=========================================================
	// ISoundMask - Overidden for human grunts because they
	// hear the DANGER sound that is made by hand grenades and
	// other dangerous items.
	//=========================================================
	public override int SoundMask()
	{
		return WorldSound.World |
			WorldSound.Combat |
			WorldSound.Player |
			WorldSound.Danger |
			WorldSound.Carcass |
			WorldSound.Meat |
			WorldSound.Garbage;
	}

	//=========================================================
	// someone else is talking - don't speak
	//=========================================================
	public new bool OkToSpeak()
	{
		// if someone else is talking, don't speak
		if ( Server.Globals.Time <= TalkMonster.TalkWaitTime )
			return false;

		if ( (SpawnFlags & SpawnFlagGag) != 0 )
		{
			if ( MonsterState != MonsterState.Combat )
			{
				// no talking outside of combat if gagged.
				return false;
			}
		}

		return true;
	}

	public void JustSpoke()
	{
		TalkMonster.TalkWaitTime = Server.Globals.Time + Server.RandomFloat( 1.5f, 2.0f );
		_sentence = MedicAllySentence.None;
	}

	//=========================================================
	// PrescheduleThink - this function runs after conditions
	// are collected and before scheduling code is run.
	//=========================================================
	public override void PrescheduleThink()
	{
		if ( InSquad && EnemyEntity is not null )
		{
			if ( HasConditions( ConditionSeeEnemy ) )
			{
				// update the squad's last enemy sighting time.
				MySquadLeader().LastEnemySightTime = Server.Globals.Time;
			}
			else
			{
				if ( Server.Globals.Time - MySquadLeader().LastEnemySightTime > 5f )
				{
					// been a while since we've seen the enemy
					MySquadLeader().EnemyEluded = true;
				}
			}
		}
	}

	//=========================================================
	// FCanCheckAttacks - this is overridden for human grunts
	// because they can throw/shoot grenades when they can't see their
	// target and the base class doesn't check attacks if the monster
	// cannot see its enemy.
	//=========================================================
	public override bool CanCheckAttacks() => !HasConditions( ConditionEnemyTooFar );

	//=========================================================
	// CheckMeleeAttack1
	//=========================================================
	public override bool CheckMeleeAttack1( float flDot, float flDist )
	{
		if ( EnemyEntity is not BaseMonster pEnemy )
			return false;

		if ( flDist <= 64f && flDot >= 0.7f &&
			pEnemy.Classify() != ClassAlienBioWeapon &&
			pEnemy.Classify() != ClassPlayerBioWeapon )
		{
			return true;
		}

		return false;
	}

	//=========================================================
	// CheckRangeAttack1
	//=========================================================
	public override bool CheckRangeAttack1( float flDot, float flDist )
	{
		//Only if we have a weapon
		if ( Weapons != 0 )
		{
			//Friendly fire is allowed
			if ( !HasConditions( ConditionEnemyOccluded ) && flDist <= 1024f && flDot >= 0.5f )
			{
				if ( EnemyEntity is not { } pEnemy )
					return false;

				//TODO: kinda odd that this doesn't use GetGunPosition like the original
				var vecSrc = Origin + new Vector3( 0f, 0f, 55f );

				//Fire at last known position, adjusting for target origin being offset from entity origin
				var targetOrigin = pEnemy.BodyTarget( vecSrc );

				var targetPosition = targetOrigin - pEnemy.Origin + EnemyLastKnownPosition;

				// verify that a bullet fired from the gun will hit the enemy before the world.
				var tr = Util.TraceLine( vecSrc, targetPosition, DontIgnoreMonsters, this );

				_lastAttackCheck = tr.Fraction == 1f || (tr.Ent is not null && tr.Ent == pEnemy);

				return _lastAttackCheck;
			}
		}

		return false;
	}

	//=========================================================
	// CheckRangeAttack2 - this checks the Grunt's grenade
	// attack.
	//=========================================================
	public override bool CheckRangeAttack2( float flDot, float flDist )
	{
		if ( (Weapons & MedicAllyWeaponFlag.HandGrenade) == 0 )
		{
			return false;
		}

		// if the grunt isn't moving, it's ok to check.
		if ( GroundSpeed != 0f )
		{
			_throwGrenade = false;
			return _throwGrenade;
		}

		// assume things haven't changed too much since last time
		if ( Server.Globals.Time < _nextGrenadeCheck )
		{
			return _throwGrenade;
		}

		if ( EnemyEntity is not { } enemy )
			return false;

		if ( (enemy.EntityFlags & EntityFlags.OnGround) != EntityFlags.OnGround && enemy.WaterLevel == 0 && EnemyLastKnownPosition.z > AbsMax.z )
		{
			// don't throw grenades at anything that isn't on the ground!
			_throwGrenade = false;
			return _throwGrenade;
		}

		Vector3 vecTarget;

		if ( (Weapons & MedicAllyWeaponFlag.HandGrenade) != 0 )
		{
			// find feet
			if ( Server.RandomLong( 0, 1 ) != 0 )
			{
				// magically know where they are
				vecTarget = new Vector3( enemy.Origin.x, enemy.Origin.y, enemy.AbsMin.z );
			}
			else
			{
				// toss it to where you last saw them
				vecTarget = EnemyLastKnownPosition;
			}
		}
		else
		{
			// find target
			vecTarget = EnemyLastKnownPosition + (enemy.BodyTarget( Origin ) - enemy.Origin);

			// estimate position
			if ( HasConditions( ConditionSeeEnemy ) )
				vecTarget = vecTarget + (MathLib.Length( vecTarget - Origin ) / HalfLifeDll.SkillData.MedicAllyGrenadeSpeed) * enemy.Velocity;
		}

		// are any of my squad members near the intended grenade impact area?
		if ( InSquad )
		{
			if ( SquadMemberInRange( vecTarget, 256f ) )
			{
				// crap, I might blow my own guy up. Don't throw a grenade and don't check again for a while.
				_nextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
				_throwGrenade = false;
			}
		}

		if ( MathLib.Length2D( vecTarget - Origin ) <= 256f )
		{
			// crap, I don't want to blow myself up
			_nextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			_throwGrenade = false;
			return _throwGrenade;
		}

		if ( (Weapons & MedicAllyWeaponFlag.HandGrenade) != 0 )
		{
			var vecToss = Ai.VecCheckToss( this, GetGunPosition(), vecTarget, 0.5f );

			if ( !MathLib.VectorCompare( vecToss, Vector3.Zero ) )
			{
				_tossVelocity = vecToss;

				// throw a hand grenade
				_throwGrenade = true;
				// don't check again for a while.
				_nextGrenadeCheck = Server.Globals.Time; // 1/3 second.
			}
			else
			{
				// don't throw
				_throwGrenade = false;
				// don't check again for a while.
				_nextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			}
		}
		else
		{
			var vecToss = Ai.VecCheckThrow( this, GetGunPosition(), vecTarget, HalfLifeDll.SkillData.MedicAllyGrenadeSpeed, 0.5f );

			if ( !MathLib.VectorCompare( vecToss, Vector3.Zero ) )
			{
				_tossVelocity = vecToss;

				// throw a hand grenade
				_throwGrenade = true;
				// don't check again for a while.
				_nextGrenadeCheck = Server.Globals.Time + 0.3f; // 1/3 second.
			}
			else
			{
				// don't throw
				_throwGrenade = false;
				// don't check again for a while.
				_nextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			}
		}

		return _throwGrenade;
	}

	//=========================================================
	// TraceAttack - make sure we're not taking it in the helmet
	//=========================================================
	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		var hit = trace;

		// check for helmet shot
		if ( hit.HitGroup == 11 )
		{
			// make sure we're wearing one
			//TODO: disabled for ally
			if ( /*GetBodygroup( Head ) == Black &&*/ (damageType & (DamageBullet | DamageSlash | DamageClub)) != 0 )
			{
				// absorb damage
				damage -= 20f;

				if ( damage <= 0f )
				{
					Util.Ricochet( hit.EndPos, 1f );
					damage = 0.01f;
				}
			}

			// it's head shot anyways
			hit.HitGroup = HitGroupHead;
		}
		//PCV absorbs some damage types
		else if ( (hit.HitGroup == HitGroupChest || hit.HitGroup == HitGroupStomach) && (damageType & (DamageBlast | DamageBullet | DamageSlash)) != 0 )
		{
			damage *= 0.5f;
		}

		base.TraceAttack( attacker, damage, direction, hit, damageType );
	}

	//=========================================================
	// TakeDamage - overridden for the grunt because the grunt
	// needs to forget that he is in cover if he's hurt.
	//=========================================================
	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		// make sure friends talk about it if player hurts talkmonsters...
		var ret = base.TakeDamage( inflictor, attacker, damage, damageType );

		if ( !IsAlive || DeadFlag == DeadDying )
			return ret;

		Forget( MemoryInCover );

		if ( MonsterState != MonsterState.Prone && attacker is not null && (attacker.EntityFlags & EntityFlags.Client) != 0 )
		{
			_playerDamage += damage;

			// This is a heurstic to determine if the player intended to harm me
			// If I have an enemy, we can't establish intent (may just be crossfire)
			if ( EnemyEntity is null )
			{
				// If the player was facing directly at me, or I'm already suspicious, get mad
				if ( Server.Globals.Time - m_flLastHitByPlayer < 4.0f && m_iPlayerHits > 2 && (HasMemory( MemorySuspicious ) || IsFacing( attacker, Origin )) )
				{
					// Alright, now I'm pissed!
					PlaySentence( "FG_MAD", 4f, Server.VolumeNormal, Server.AttenuationNormal );

					Remember( MemoryProvoked );
					StopFollowing( true );
					Util.Alert( AlertType.Console, "HGrunt Ally is now MAD!\n" );
				}
				else
				{
					// Hey, be careful with that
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
			else if ( EnemyEntity is { IsPlayer: false } )
			{
				PlaySentence( "FG_SHOT", 4f, Server.VolumeNormal, Server.AttenuationNormal );
			}
		}

		return ret;
	}

	//=========================================================
	// SetYawSpeed - allows each sequence to have a different
	// turn rate associated with it.
	//=========================================================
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
		if ( OkToSpeak() && (_medicAllyQuestion != 0 || Server.RandomLong( 0, 1 ) != 0) )
		{
			if ( _medicAllyQuestion == 0 )
			{
				// ask question or make statement
				switch ( Server.RandomLong( 0, 2 ) )
				{
					case 0: // check in
						Sentences.PlayRandom( this, "FG_CHECK", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						_medicAllyQuestion = 1;
						break;
					case 1: // question
						Sentences.PlayRandom( this, "FG_QUEST", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						_medicAllyQuestion = 2;
						break;
					case 2: // statement
						Sentences.PlayRandom( this, "FG_IDLE", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						break;
				}
			}
			else
			{
				switch ( _medicAllyQuestion )
				{
					case 1: // check in
						Sentences.PlayRandom( this, "FG_CLEAR", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						break;
					case 2: // question
						Sentences.PlayRandom( this, "FG_ANSWER", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						break;
				}

				_medicAllyQuestion = 0;
			}

			JustSpoke();
		}
	}

	//=========================================================
	// CheckAmmo - overridden for the grunt because he actually
	// uses ammo! (base class doesn't)
	//=========================================================
	public override void CheckAmmo()
	{
		if ( AmmoLoaded <= 0 )
		{
			SetConditions( ConditionNoAmmoLoaded );
		}
	}

	//=========================================================
	// Classify - indicates this monster's place in the
	// relationship table.
	//=========================================================
	public override int Classify() => ClassHumanMilitaryFriendly;

	//=========================================================
	//=========================================================
	public BaseEntity Kick()
	{
		Server.Globals.MakeVectors( Angles );

		var vecStart = Origin;
		vecStart.z += Size.z * 0.5f;
		var vecEnd = vecStart + (Server.Globals.Forward * 70f);

		return Util.TraceHull( vecStart, vecEnd, DontIgnoreMonsters, HeadHull, this ).Ent as BaseEntity;
	}

	//=========================================================
	// GetGunPosition	return the end of the barrel
	//=========================================================
	public override Vector3 GetGunPosition()
	{
		if ( _standing )
			return Origin + new Vector3( 0f, 0f, 60f );

		return Origin + new Vector3( 0f, 0f, 48f );
	}

	//=========================================================
	// Shoot
	//=========================================================
	public void Shoot()
	{
		//Limit fire rate
		if ( EnemyEntity is null || Server.Globals.Time - _lastShot <= 0.11f )
		{
			return;
		}

		var vecShootOrigin = GetGunPosition();
		var vecShootDir = ShootAtEnemy( vecShootOrigin );

		Server.Globals.MakeVectors( Angles );

		string pszSoundName = null;

		if ( (Weapons & MedicAllyWeaponFlag.Glock) != 0 )
		{
			FireBullets( 1, vecShootOrigin, vecShootDir, BasePlayerWeapon.Cone2Degrees, 1024f, Bullet.Monster9mm ); // shoot +-5 degrees
			pszSoundName = "weapons/pl_gun3.wav";
		}
		else if ( (Weapons & MedicAllyWeaponFlag.DesertEagle) != 0 )
		{
			FireBullets( 1, vecShootOrigin, vecShootDir, BasePlayerWeapon.Cone2Degrees, 1024f, Bullet.Player357 ); // shoot +-5 degrees
			pszSoundName = "weapons/desert_eagle_fire.wav";
		}

		var random = Server.RandomLong( 0, 20 );

		var pitch = random <= 10 ? random + 95 : 100;

		if ( pszSoundName is not null )
			Sound.EmitDyn( this, SoundChannel.Weapon, pszSoundName, Server.VolumeNormal, Server.AttenuationNormal, 0, pitch );

		Effects |= Effects.MuzzleFlash;

		AmmoLoaded--; // take away a bullet!

		var angDir = MathLib.VectorAngles( vecShootDir );
		SetBlending( 0, angDir.x );

		_lastShot = Server.Globals.Time;
	}

	//=========================================================
	// HandleAnimEvent - catches the monster-specific messages
	// that occur when tagged animation frames are played.
	//=========================================================
	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		var globals = Server.Globals;

		switch ( monsterEvent.Event )
		{
			case MedicAllyConstants.AnimEventDropGun:
				{
					var vecGunPos = Server.GetAttachment( this, 0 );

					// switch to body group with no gun.
					SetBodygroup( MedicAllyBodygroup.Weapons, MedicAllyWeapon.None );

					// now spawn a gun.
					if ( (Weapons & MedicAllyWeaponFlag.Glock) != 0 )
					{
						DropItem( "weapon_9mmhandgun", vecGunPos, Vector3.Zero );
					}
					else
					{
						DropItem( "weapon_eagle", vecGunPos, Vector3.Zero );
					}

					_weaponIdx = MedicAllyWeapon.None;
				}
				break;

			case MedicAllyConstants.AnimEventReload:

				if ( (Weapons & MedicAllyWeaponFlag.DesertEagle) != 0 )
				{
					Sound.Emit( this, SoundChannel.Weapon, "weapons/desert_eagle_reload.wav", 1f, Server.AttenuationNormal );
				}
				else
				{
					Sound.Emit( this, SoundChannel.Weapon, "hgrunt/gr_reload1.wav", 1f, Server.AttenuationNormal );
				}

				AmmoLoaded = _clipSize;
				ClearConditions( ConditionNoAmmoLoaded );
				break;

			case MedicAllyConstants.AnimEventGrenadeToss:
				{
					globals.MakeVectors( Angles );
					// CGrenade::ShootTimed( pev, pev->origin + gpGlobals->v_forward * 34 + Vector (0, 0, 32), m_vecTossVelocity, 3.5 );
					Grenade.ShootTimed( this, GetGunPosition(), _tossVelocity, 3.5f );

					_throwGrenade = false;
					_nextGrenadeCheck = globals.Time + 6f; // wait six seconds before even looking again to see if a grenade can be thrown.
				}
				break;

			case MedicAllyConstants.AnimEventGrenadeDrop:
				{
					globals.MakeVectors( Angles );
					Grenade.ShootTimed( this, Origin + (globals.Forward * 17f) - (globals.Right * 27f) + (globals.Up * 6f), Vector3.Zero, 3f );
				}
				break;

			case MedicAllyConstants.AnimEventShoot:
				{
					Shoot();
				}
				break;

			case MedicAllyConstants.AnimEventKick:
				{
					var pHurt = Kick();

					if ( pHurt is not null )
					{
						// SOUND HERE!
						globals.MakeVectors( Angles );
						pHurt.PunchAngle = pHurt.PunchAngle with { x = 15f };
						pHurt.Velocity = pHurt.Velocity + (globals.Forward * 100f) + (globals.Up * 50f);
						pHurt.TakeDamage( this, this, HalfLifeDll.SkillData.MedicAllyDmgKick, DamageClub );
					}
				}
				break;

			case MedicAllyConstants.AnimEventHolsterGun:
				SetBodygroup( MedicAllyBodygroup.Weapons, MedicAllyWeapon.None );
				_gunHolstered = true;
				break;

			case MedicAllyConstants.AnimEventEquipNeedle:
				SetBodygroup( MedicAllyBodygroup.Weapons, MedicAllyWeapon.Needle );
				_hypoHolstered = false;
				break;

			case MedicAllyConstants.AnimEventHolsterNeedle:
				SetBodygroup( MedicAllyBodygroup.Weapons, MedicAllyWeapon.None );
				_hypoHolstered = true;
				break;

			case MedicAllyConstants.AnimEventEquipGun:
				SetBodygroup( MedicAllyBodygroup.Weapons, (Weapons & MedicAllyWeaponFlag.Glock) != 0 ? MedicAllyWeapon.Glock : MedicAllyWeapon.DesertEagle );
				_gunHolstered = false;
				break;

			case MedicAllyConstants.AnimEventCaughtEnemy:
				{
					if ( OkToSpeak() )
					{
						Sentences.PlayRandom( this, "FG_ALERT", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						JustSpoke();
					}
				}
				goto default;

			default:
				base.HandleAnimEvent( monsterEvent );
				break;
		}
	}

	//=========================================================
	// Spawn
	//=========================================================
	public override void Spawn()
	{
		Precache();

		SetModel( "models/hgrunt_medic.mdl" );
		SetSize( HumanHullMin, HumanHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorRed;
		Effects = 0;
		Health = HalfLifeDll.SkillData.MedicAllyHealth;
		FieldOfView = 0.2f; // indicates the width of this monster's forward view cone ( as a dotproduct result )
		MonsterState = MonsterState.None;
		_nextGrenadeCheck = Server.Globals.Time + 1f;
		_nextPainTime = Server.Globals.Time;
		_sentence = MedicAllySentence.None;

		Capability = CapabilitySquad | CapabilityTurnHead | CapabilityDoorsGroup | CapabilityHear;

		EnemyEluded = false;
		_firstEncounter = true; // this is true when the grunt spawns, because he hasn't encountered an enemy yet.

		HackedGunPos = new Vector3( 0f, 0f, 55f );

		//Note: this code has been rewritten to use SetBodygroup since it relies on hardcoded offsets in the original
		Body = 0;

		_lastUseTime = 0f;
		_healCharge = (int)HalfLifeDll.SkillData.MedicAllyHeal;
		_gunHolstered = false;
		_hypoHolstered = true;
		_healActive = false;
		_queueFollow = false;
		_useHealing = false;
		_healing = false;
		_newTargetEnt = null;
		_followChecked = false;
		_followChecking = false;

		if ( Weapons == 0 )
		{
			Weapons |= MedicAllyWeaponFlag.Glock;
		}

		if ( _blackOrWhite == MedicAllyHead.Default )
		{
			_blackOrWhite = (Server.RandomLong( 0, 99 ) % 2) == 0 ? MedicAllyHead.White : MedicAllyHead.Black;
		}

		if ( (Weapons & MedicAllyWeaponFlag.Glock) != 0 )
		{
			_weaponIdx = MedicAllyWeapon.Glock;
			_clipSize = MedicAllyConstants.GlockClipSize;
		}
		else if ( (Weapons & MedicAllyWeaponFlag.DesertEagle) != 0 )
		{
			_weaponIdx = MedicAllyWeapon.DesertEagle;
			_clipSize = MedicAllyConstants.DesertEagleClipSize;
		}
		else if ( (Weapons & MedicAllyWeaponFlag.Needle) != 0 )
		{
			_weaponIdx = MedicAllyWeapon.Needle;
			_clipSize = 1;
			_gunHolstered = true;
			_hypoHolstered = false;
		}
		else
		{
			_weaponIdx = MedicAllyWeapon.None;
			_clipSize = 0;
		}

		SetBodygroup( MedicAllyBodygroup.Head, _blackOrWhite );
		SetBodygroup( MedicAllyBodygroup.Weapons, _weaponIdx );

		AmmoLoaded = _clipSize;

		_lastShot = Server.Globals.Time;

		Skin = 0;

		if ( _blackOrWhite == MedicAllyHead.Black )
		{
			VoicePitch = 95;
		}

		TalkMonster.TalkWaitTime = 0f;

		MonsterInit();

		SetUse( HealerUse );
	}

	//=========================================================
	// Precache - precaches all resources this monster needs
	//=========================================================
	public override void Precache()
	{
		Server.PrecacheModel( "models/hgrunt_medic.mdl" );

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

		Server.PrecacheSound( "weapons/desert_eagle_fire.wav" );
		Server.PrecacheSound( "weapons/desert_eagle_reload.wav" );
		Server.PrecacheSound( "weapons/sbarrel1.wav" );

		Server.PrecacheSound( "fgrunt/medic_give_shot.wav" );
		Server.PrecacheSound( "fgrunt/medical.wav" );

		Server.PrecacheSound( "zombie/claw_miss2.wav" ); // because we use the basemonster SWIPE animation event

		// get voice pitch
		VoicePitch = 105;

		_brassShell = Server.PrecacheModel( "models/shell.mdl" );

		base.Precache();
	}

	//=========================================================
	// start task
	//=========================================================
	public override void StartTask( Task task )
	{
		TaskStatus = TaskState.Running;

		switch ( task.Id )
		{
			case MedicAllyTask.CheckFire:
				if ( !NoFriendlyFire() )
				{
					SetConditions( ConditionNoFire );
				}

				TaskComplete();
				break;

			case MedicAllyTask.SpeakSentence:
				SpeakSentence();
				TaskComplete();
				break;

			case TaskId.WalkPath:
			case TaskId.RunPath:
				// grunt no longer assumes he is covered if he moves
				Forget( MemoryInCover );
				base.StartTask( task );
				break;

			case TaskId.Reload:
				IdealActivity = Activity.Reload;
				break;

			case MedicAllyTask.FaceTossDir:
				break;

			case TaskId.FaceIdeal:
			case TaskId.FaceEnemy:
				base.StartTask( task );

				if ( MoveType == MoveType.Fly )
				{
					IdealActivity = Activity.Glide;
				}

				break;

			case TaskId.MeleeAttack2:
				{
					IdealActivity = Activity.MeleeAttack2;

					if ( !_healAudioPlaying )
					{
						Sound.Emit( this, SoundChannel.Weapon, "fgrunt/medic_give_shot.wav", Server.VolumeNormal, Server.AttenuationNormal );
						_healAudioPlaying = true;
					}
				}
				break;

			case TaskId.WaitForMovement:
				{
					if ( !_healing )
					{
						base.StartTask( task );
						break;
					}

					if ( TargetEntity is not null )
					{
						var pTarget = TargetEntity;
						var pTargetMonster = pTarget as OFSquadTalkMonster;

						if ( pTargetMonster is not null )
							pTargetMonster.WaitMedic = null;

						_healing = false;
						_useHealing = false;

						Sound.Stop( this, SoundChannel.Weapon, "fgrunt/medic_give_shot.wav" );

						_followChecked = false;
						_followChecking = false;

						if ( MovementGoal == MoveGoalType.TargetEntity )
							RouteClear();

						TargetEntity = null;

						_healActive = false;

						base.StartTask( task );
						break;
					}

					_healing = false;
					_useHealing = false;

					Sound.Stop( this, SoundChannel.Weapon, "fgrunt/medic_give_shot.wav" );

					_followChecked = false;
					_followChecking = false;

					if ( MovementGoal == MoveGoalType.TargetEntity )
						RouteClear();

					IdealActivity = Activity.Disarm;
					_healActive = false;
				}
				break;

			default:
				base.StartTask( task );
				break;
		}
	}

	//=========================================================
	// RunTask
	//=========================================================
	public override void RunTask( Task task )
	{
		switch ( task.Id )
		{
			case MedicAllyTask.FaceTossDir:
				{
					// project a point along the toss vector and turn to face that point.
					MakeIdealYaw( Origin + (_tossVelocity * 64f) );
					ChangeYaw( (int)YawSpeed );

					if ( FacingIdeal() )
					{
						TaskStatus = TaskState.Complete;
					}
				}
				break;

			case TaskId.MeleeAttack2:
				{
					if ( SequenceFinished )
					{
						if ( _useHealing )
						{
							if ( Server.Globals.Time - _lastUseTime > 0.3f )
								Activity = Activity.Reset;
						}
						else
						{
							_healActive = true;

							if ( TargetEntity is not null )
							{
								var pHealTarget = TargetEntity;

								var toHeal = MathF.Min( 5f, pHealTarget.MaxHealth - pHealTarget.Health );

								if ( toHeal != 0f && pHealTarget.TakeHealth( toHeal, DamageGeneric ) )
								{
									_healCharge = (int)(_healCharge - toHeal);
								}
								else
								{
									Activity = Activity.Reset;
								}
							}
							else
							{
								Activity = _healing ? Activity.MeleeAttack2 : Activity.Reset;
							}
						}

						TaskComplete();
					}
				}
				break;

			default:
				base.RunTask( task );
				break;
		}
	}

	//=========================================================
	// PainSound
	//=========================================================
	public override void PainSound()
	{
		if ( Server.Globals.Time > _nextPainTime )
		{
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
	}

	//=========================================================
	// DeathSound
	//=========================================================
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

	//=========================================================
	// SetActivity
	//=========================================================
	public override void SetActivity( Activity NewActivity )
	{
		var iSequence = Animation.ActivityNotAvailable;

		switch ( NewActivity )
		{
			case Activity.RangeAttack1:
				// grunt is either shooting standing or shooting crouched
				if ( _standing )
				{
					// get aimable sequence
					iSequence = LookupSequence( "standing_mp5" );
				}
				else
				{
					// get crouching shoot
					iSequence = LookupSequence( "crouching_mp5" );
				}

				break;

			case Activity.Run:
				if ( Health <= MedicAllyConstants.LimpHealth )
				{
					// limp!
					iSequence = LookupActivity( (int)Activity.RunHurt );
				}
				else
				{
					iSequence = LookupActivity( (int)NewActivity );
				}

				break;

			case Activity.Walk:
				if ( Health <= MedicAllyConstants.LimpHealth )
				{
					// limp!
					iSequence = LookupActivity( (int)Activity.WalkHurt );
				}
				else
				{
					iSequence = LookupActivity( (int)NewActivity );
				}

				break;

			case Activity.Idle:
				if ( MonsterState == MonsterState.Combat )
				{
					NewActivity = Activity.IdleAngry;
				}

				iSequence = LookupActivity( (int)NewActivity );
				break;

			default:
				iSequence = LookupActivity( (int)NewActivity );
				break;
		}

		Activity = NewActivity; // Go ahead and set this so it doesn't keep trying when the anim is not present

		// Set to the desired anim, or default anim if the desired is not present
		if ( iSequence > Animation.ActivityNotAvailable )
		{
			if ( Sequence != iSequence || !SequenceLoops )
			{
				Frame = 0f;
			}

			Sequence = iSequence; // Set to the reset anim (if it's there)
			ResetSequenceInfo();
			SetYawSpeed();
		}
		else
		{
			// Not available try to get default anim
			Util.Alert( AlertType.Console, $"{ClassName} has no sequence for act:{(int)NewActivity}\n" );
			Sequence = 0; // Set to the reset anim (if it's there)
		}
	}

	//=========================================================
	// Get Schedule!
	//=========================================================
	public override Schedule GetSchedule()
	{
		// clear old sentence
		_sentence = MedicAllySentence.None;

		// flying? If PRONE, barnacle has me. IF not, it's assumed I am rapelling.
		if ( MoveType == MoveType.Fly && MonsterState != MonsterState.Prone )
		{
			if ( (EntityFlags & EntityFlags.OnGround) != 0 )
			{
				// just landed
				MoveType = MoveType.Step;
				return GetScheduleOfType( MedicAllySchedule.RepelLand );
			}
			else
			{
				// repel down a rope,
				if ( MonsterState == MonsterState.Combat )
					return GetScheduleOfType( MedicAllySchedule.RepelAttack );
				else
					return GetScheduleOfType( MedicAllySchedule.Repel );
			}
		}

		if ( _healing )
		{
			if ( TargetEntity is { } pHealTarget )
			{
				if ( MathLib.Length2D( pHealTarget.Origin - Origin ) <= 50.0f && (!_useHealing || Server.Globals.Time - _lastUseTime <= 0.25f) && 0 != _healCharge && pHealTarget.IsAlive && pHealTarget.Health != pHealTarget.MaxHealth )
				{
					return MedicAllyAi.HealTarget;
				}
			}

			return MedicAllyAi.DrawGun;
		}

		// grunts place HIGH priority on running away from danger sounds.
		if ( HasConditions( ConditionHearSound ) )
		{
			var pSound = BestSound();

			if ( pSound is not null )
			{
				if ( (pSound.Type & WorldSound.Danger) != 0 )
				{
					// dangerous sound nearby!
					if ( OkToSpeak() )
					{
						Sentences.PlayRandom( this, "FG_GREN", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						JustSpoke();
					}

					return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );
				}
			}
		}

		switch ( MonsterState )
		{
			case MonsterState.Combat:
				{
					// dead enemy
					if ( HasConditions( ConditionEnemyDead ) )
					{
						if ( OkToSpeak() )
						{
							PlaySentence( "FG_KILL", 4f, Server.VolumeNormal, Server.AttenuationNormal );
						}

						// call base class, all code to handle dead enemies is centralized there.
						return base.GetSchedule();
					}

					if ( WaitMedic is { } pMedicWait )
					{
						if ( pMedicWait.DeadFlag != DeadNo )
							WaitMedic = null;
						else
							pMedicWait.HealMe( null );

						MedicWaitTime = Server.Globals.Time + 5.0f;
					}

					// new enemy
					//Do not fire until fired upon
					if ( HasAllConditions( ConditionNewEnemy | ConditionLightDamage ) )
					{
						if ( InSquad )
						{
							MySquadLeader().EnemyEluded = false;

							if ( !IsLeader )
							{
								return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
							}
							else
							{
								if ( OkToSpeak() )
								{
									if ( EnemyEntity is { IsPlayer: true } )
										// player
										Sentences.PlayRandom( this, "FG_ALERT", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
									else if ( EnemyEntity is { } pEnemy &&
										pEnemy.Classify() != ClassPlayerAlly &&
										pEnemy.Classify() != ClassHumanPassive &&
										pEnemy.Classify() != ClassMachine )
										// monster
										Sentences.PlayRandom( this, "FG_MONST", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );

									JustSpoke();
								}

								if ( HasConditions( ConditionCanRangeAttack1 ) )
								{
									return GetScheduleOfType( MedicAllySchedule.Suppress );
								}
								else
								{
									return GetScheduleOfType( MedicAllySchedule.EstablishLineOfFire );
								}
							}
						}

						return GetScheduleOfType( ScheduleType.SmallFlinch );
					}
					else if ( HasConditions( ConditionHeavyDamage ) )
					{
						return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
					}
					// no ammo
					//Only if the grunt has a weapon
					else if ( Weapons != 0 && HasConditions( ConditionNoAmmoLoaded ) )
					{
						return GetScheduleOfType( MedicAllySchedule.CoverAndReload );
					}
					// damaged just a little
					else if ( HasConditions( ConditionLightDamage ) )
					{
						// if hurt:
						// 90% chance of taking cover
						// 10% chance of flinch.
						var iPercent = Server.RandomLong( 0, 99 );

						if ( iPercent <= 90 && EnemyEntity is not null )
						{
							// only try to take cover if we actually have an enemy!
							if ( OkToSpeak() )
							{
								_sentence = MedicAllySentence.Cover;
							}

							return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
						}
						else
						{
							return GetScheduleOfType( ScheduleType.SmallFlinch );
						}
					}
					// can kick
					else if ( HasConditions( ConditionCanMeleeAttack1 ) )
					{
						return GetScheduleOfType( ScheduleType.MeleeAttack1 );
					}
					// can shoot
					else if ( HasConditions( ConditionCanRangeAttack1 ) )
					{
						if ( InSquad )
						{
							// if the enemy has eluded the squad and a squad member has just located the enemy
							// and the enemy does not see the squad member, issue a call to the squad to waste a
							// little time and give the player a chance to turn.
							if ( MySquadLeader().EnemyEluded && !HasConditions( ConditionEnemyFacingMe ) )
							{
								MySquadLeader().EnemyEluded = false;
								return GetScheduleOfType( MedicAllySchedule.FoundEnemy );
							}
						}

						if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
						{
							// try to take an available ENGAGE slot
							return GetScheduleOfType( ScheduleType.RangeAttack1 );
						}
						else if ( HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
						{
							// throw a grenade if can and no engage slots are available
							return GetScheduleOfType( ScheduleType.RangeAttack2 );
						}
						else
						{
							// hide!
							return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
						}
					}
					// can't see enemy
					else if ( HasConditions( ConditionEnemyOccluded ) )
					{
						if ( HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
						{
							if ( OkToSpeak() )
							{
								Sentences.PlayRandom( this, "FG_THROW", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
								JustSpoke();
							}

							return GetScheduleOfType( ScheduleType.RangeAttack2 );
						}
						else if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
						{
							if ( OkToSpeak() )
							{
								_sentence = MedicAllySentence.Charge;
							}

							return GetScheduleOfType( MedicAllySchedule.EstablishLineOfFire );
						}
						else
						{
							if ( OkToSpeak() && Server.RandomLong( 0, 1 ) != 0 )
							{
								Sentences.PlayRandom( this, "FG_TAUNT", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
								JustSpoke();
							}

							return GetScheduleOfType( ScheduleType.Standoff );
						}
					}

					//Only if not following a player
					if ( !(TargetEntity is { IsPlayer: true }) )
					{
						if ( HasConditions( ConditionSeeEnemy ) && !HasConditions( ConditionCanRangeAttack1 ) )
						{
							return GetScheduleOfType( MedicAllySchedule.EstablishLineOfFire );
						}
					}

					//Don't fall through to idle schedules
					break;
				}

			case MonsterState.Alert:
			case MonsterState.Idle:
				{
					if ( HasConditions( ConditionLightDamage | ConditionHeavyDamage ) )
					{
						// flinch if hurt
						return GetScheduleOfType( ScheduleType.SmallFlinch );
					}

					//if we're not waiting on a medic and we're hurt, call out for a medic
					if ( WaitMedic is null && Server.Globals.Time > MedicWaitTime && Health <= 20.0f )
					{
						var pMedic = MySquadMedic();

						if ( pMedic is null )
						{
							pMedic = FindSquadMedic( 1024 );
						}

						if ( pMedic is not null )
						{
							if ( pMedic.DeadFlag == DeadNo )
							{
								Util.Alert( AlertType.AiConsole, "Injured Grunt found Medic\n" );

								if ( pMedic.HealMe( this ) )
								{
									Util.Alert( AlertType.AiConsole, "Injured Grunt called for Medic\n" );

									Sound.Emit( this, SoundChannel.Voice, "fgrunt/medic.wav", Server.VolumeNormal, Server.AttenuationNormal );

									JustSpoke();
									MedicWaitTime = Server.Globals.Time + 5.0f;
								}
							}
						}
					}

					if ( EnemyEntity is null && IsFollowing )
					{
						if ( !TargetEntity.IsAlive )
						{
							// UNDONE: Comment about the recently dead player here?
							StopFollowing( false );
							break;
						}
						else
						{
							if ( HasConditions( ConditionClientPush ) )
							{
								return GetScheduleOfType( TalkSchedule.MoveAwayFollow );
							}

							return GetScheduleOfType( ScheduleType.TargetFace );
						}
					}

					if ( HasConditions( ConditionClientPush ) )
					{
						return GetScheduleOfType( TalkSchedule.MoveAway );
					}

					// try to say something about smells
					TrySmellTalk();
					break;
				}
		}

		// no special cases here, call the base class
		return base.GetSchedule();
	}

	//=========================================================
	//=========================================================
	public override Schedule GetScheduleOfType( int type )
	{
		Schedule schedule;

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
								Sentences.PlayRandom( this, "FG_THROW", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
								JustSpoke();
							}

							return MedicAllyAi.TossGrenadeCover;
						}
						else
						{
							return MedicAllyAi.TakeCover;
						}
					}
					else
					{
						return MedicAllyAi.TakeCover;
					}
				}

			case ScheduleType.TakeCoverFromBestSound:
				return MedicAllyAi.TakeCoverFromBestSound;

			case MedicAllySchedule.TakeCoverFailed:
				{
					if ( HasConditions( ConditionCanRangeAttack1 ) && OccupySlot( SquadSlot.HumanGruntEngage ) )
					{
						return GetScheduleOfType( ScheduleType.RangeAttack1 );
					}

					return GetScheduleOfType( ScheduleType.Fail );
				}

			case MedicAllySchedule.ElofFail:
				// human grunt is unable to move to a position that allows him to attack the enemy.
				return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );

			case MedicAllySchedule.EstablishLineOfFire:
				return MedicAllyAi.EstablishLineOfFire;

			case ScheduleType.RangeAttack1:
				{
					// randomly stand or crouch
					if ( Server.RandomLong( 0, 9 ) == 0 )
						_standing = Server.RandomLong( 0, 1 ) != 0;

					if ( _standing )
						return MedicAllyAi.RangeAttack1B;
					else
						return MedicAllyAi.RangeAttack1A;
				}

			case ScheduleType.RangeAttack2:
				return MedicAllyAi.RangeAttack2;

			case ScheduleType.CombatFace:
				return MedicAllyAi.CombatFace;

			case MedicAllySchedule.WaitFaceEnemy:
				return MedicAllyAi.WaitInCover;

			case MedicAllySchedule.Sweep:
				return MedicAllyAi.Sweep;

			case MedicAllySchedule.CoverAndReload:
				return MedicAllyAi.HideReload;

			case MedicAllySchedule.FoundEnemy:
				return MedicAllyAi.FoundEnemy;

			case ScheduleType.VictoryDance:
				if ( InSquad )
				{
					if ( !IsLeader )
					{
						return MedicAllyAi.Fail;
					}
				}

				return MedicAllyAi.VictoryDance;

			case MedicAllySchedule.Suppress:
				{
					if ( EnemyEntity is { IsPlayer: true } && _firstEncounter )
					{
						_firstEncounter = false; // after first encounter, leader won't issue handsigns anymore when he has a new enemy
						return MedicAllyAi.SignalSuppress;
					}
					else
					{
						return MedicAllyAi.Suppress;
					}
				}

			case ScheduleType.Fail:
				if ( EnemyEntity is not null )
				{
					// grunt has an enemy, so pick a different default fail schedule most likely to help recover.
					return MedicAllyAi.CombatFail;
				}

				return MedicAllyAi.Fail;

			case MedicAllySchedule.Repel:
				if ( Velocity.z > -128f )
					Velocity = Velocity with { z = Velocity.z - 32f };

				return MedicAllyAi.Repel;

			case MedicAllySchedule.RepelAttack:
				if ( Velocity.z > -128f )
					Velocity = Velocity with { z = Velocity.z - 32f };

				return MedicAllyAi.RepelAttack;

			case MedicAllySchedule.RepelLand:
				return MedicAllyAi.RepelLand;

			case ScheduleType.TargetChase:
				return MedicAllyAi.Follow;

			case ScheduleType.TargetFace:
				{
					schedule = base.GetScheduleOfType( type );

					if ( schedule == DefaultAi.IdleStand )
						return MedicAllyAi.FaceTarget;

					return schedule;
				}

			case ScheduleType.IdleStand:
				{
					schedule = base.GetScheduleOfType( type );

					if ( schedule == DefaultAi.IdleStand )
						return MedicAllyAi.IdleStand;

					return schedule;
				}

			case MedicAllySchedule.HealAlly:
				return MedicAllyAi.HealTarget;

			case TalkSchedule.CantFollow:
				return MedicAllyAi.Fail;

			default:
				return base.GetScheduleOfType( type );
		}
	}

	//=========================================================
	// TalkInit
	//=========================================================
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

		Groups[TalkGroup.PreHello] = null; //"BA_PHELLO"; // UNDONE
		Groups[TalkGroup.PreIdle] = null; //"BA_PIDLE"; // UNDONE
		Groups[TalkGroup.PreQuestion] = "FG_PQUEST"; // UNDONE

		Groups[TalkGroup.Smell] = "FG_SMELL";

		Groups[TalkGroup.Wound] = "FG_WOUND";
		Groups[TalkGroup.Mortal] = "FG_MORTAL";

		// get voice for head - just one barney voice for now
		VoicePitch = 100;
	}

	public override void AlertSound()
	{
		if ( EnemyEntity is not null && OkToSpeak() )
		{
			PlaySentence( "FG_ATTACK", Server.RandomFloat( 2.8f, 3.2f ), Server.VolumeNormal, Server.AttenuationNormal );
		}
	}

	public override void DeclineFollowing()
	{
		PlaySentence( "FG_POK", 2f, Server.VolumeNormal, Server.AttenuationNormal );
	}

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			_blackOrWhite = Util.Atoi( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		if ( TargetEntity is not null )
		{
			var pSquadMonster = TargetEntity as OFSquadTalkMonster;

			if ( pSquadMonster is not null )
				pSquadMonster.WaitMedic = null;
		}

		SetUse( null );

		base.Killed( attacker, gib );
	}

	public override void MonsterThink()
	{
		if ( _followChecking && !_followChecked && Server.Globals.Time - _followCheckTime > 0.5f )
		{
			_followChecking = false;

			//TODO: not suited for multiplayer
			var pPlayer = Util.FindEntityByClassname( null, "player" );

			FollowerUse( pPlayer, pPlayer, UseType.Toggle, 0f );
		}

		base.MonsterThink();
	}

	public override bool HealMe( OFSquadTalkMonster target )
	{
		if ( target is not null )
		{
			if ( TargetEntity is { IsPlayer: false } pCurrentTargetEnt )
			{
				var pCurrentTarget = pCurrentTargetEnt as OFSquadTalkMonster;

				if ( pCurrentTarget is not null && pCurrentTarget.MySquadLeader() == MySquadLeader() )
				{
					return false;
				}

				if ( target.MySquadLeader() != MySquadLeader() )
				{
					return false;
				}
			}

			if ( MonsterState != MonsterState.Combat && 0 != _healCharge )
			{
				HealerActivate( target );
				return true;
			}
		}
		else
		{
			if ( TargetEntity is not null )
			{
				var v14 = TargetEntity as OFSquadTalkMonster;

				if ( v14 is not null )
					v14.WaitMedic = null;
			}

			TargetEntity = null;

			if ( MovementGoal == MoveGoalType.TargetEntity )
				RouteClear();

			ClearSchedule();
			ChangeSchedule( MedicAllyAi.DrawGun );
		}

		return false;
	}

	public void HealOff()
	{
		_healing = false;

		if ( MovementGoal == MoveGoalType.TargetEntity )
			RouteClear();

		TargetEntity = null;
		ClearSchedule();

		SetThink( null );
		NextThink = 0f;
	}

	public void HealerActivate( OFSquadTalkMonster pTarget )
	{
		if ( TargetEntity is not null )
		{
			var pMonster = TargetEntity as OFSquadTalkMonster;

			if ( pMonster is not null )
				pMonster.WaitMedic = null;

			pTarget.WaitMedic = this;

			TargetEntity = pTarget;

			_healing = false;

			ClearSchedule();

			ChangeSchedule( MedicAllyAi.NewHealTarget );
		}
		else if ( _healCharge > 0 && pTarget.IsAlive && pTarget.MaxHealth > pTarget.Health && !_healing )
		{
			if ( TargetEntity is { IsPlayer: true } )
			{
				StopFollowing( false );
			}

			TargetEntity = pTarget;

			pTarget.WaitMedic = this;

			_healing = true;

			ClearSchedule();

			Sound.Emit( this, SoundChannel.Voice, "fgrunt/medical.wav", Server.VolumeNormal, Server.AttenuationNormal );

			ChangeSchedule( MedicAllyAi.DrawNeedle );
		}
	}

	public void HealerUse( BaseEntity pActivator, BaseEntity pCaller, UseType useType, float value )
	{
		if ( pActivator is null || UseTime > Server.Globals.Time || _lastUseTime > Server.Globals.Time || pActivator == EnemyEntity )
		{
			return;
		}

		if ( _followChecked || _followChecking )
		{
			if ( !_followChecked && _followChecking )
			{
				if ( Server.Globals.Time - _followCheckTime < 0.3f )
					return;

				_followChecked = true;
				_followChecking = false;
			}

			var newTarget = !_useHealing && TargetEntity is not null && _healing;

			if ( newTarget )
			{
				if ( pActivator.Health >= pActivator.MaxHealth )
					return;

				_healing = false;

				var pMonster = TargetEntity as OFSquadTalkMonster;

				if ( pMonster is not null )
					pMonster.WaitMedic = null;
			}

			if ( _healCharge > 0 && pActivator.IsAlive && pActivator.MaxHealth > pActivator.Health )
			{
				if ( !_healing )
				{
					if ( TargetEntity is { IsPlayer: true } )
					{
						StopFollowing( false );
					}

					TargetEntity = pActivator;

					_healing = true;
					_useHealing = true;

					ClearSchedule();

					_healAudioPlaying = false;

					if ( newTarget )
					{
						ChangeSchedule( MedicAllyAi.NewHealTarget );
					}
					else
					{
						Sentences.PlayRandom( this, "MG_HEAL", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						ChangeSchedule( MedicAllyAi.DrawNeedle );
					}
				}

				if ( _healActive )
				{
					if ( pActivator.TakeHealth( 2f, DamageGeneric ) )
					{
						_healCharge -= 2;
					}
				}
				else if ( pActivator.TakeHealth( 1f, DamageGeneric ) )
				{
					--_healCharge;
				}
			}
			else
			{
				_followChecked = false;
				_followChecking = false;

				if ( Server.Globals.Time - _lastRejectAudio > 4.0f && _healCharge <= 0 && !_healing )
				{
					_lastRejectAudio = Server.Globals.Time;
					Sentences.PlayRandom( this, "MG_NOTHEAL", MedicAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
				}
			}

			_lastUseTime = Server.Globals.Time + 0.2f;
			return;
		}

		_followChecking = true;
		_followCheckTime = Server.Globals.Time;
	}

	public override MonsterState GetIdealState()
	{
		return base.GetIdealState();
	}
}

//=========================================================
// COFMedicAllyRepel - when triggered, spawns a monster_human_medic_ally
// repelling down a line.
//=========================================================
[LinkEntityToClass( "monster_medic_ally_repel" )]
public class MedicAllyRepel : BaseEntity
{
	private int _spriteTexture; // Don't save, precache

	[Save( FieldType.Integer )]
	internal int _blackOrWhite;
	[Save( FieldType.String )]
	internal string _useSentence;
	[Save( FieldType.String )]
	internal string _unUseSentence;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			_blackOrWhite = Util.Atoi( value );
			return true;
		}
		else if ( key == "UseSentence" )
		{
			_useSentence = Server.AllocString( value );
			return true;
		}
		else if ( key == "UnUseSentence" )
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
		if ( !ClientSide )
		{
			Util.PrecacheOther( "monster_human_medic_ally" );
			_spriteTexture = Server.PrecacheModel( "sprites/rope.spr" );
		}
	}

	public void RepelUse( BaseEntity pActivator, BaseEntity pCaller, UseType useType, float value )
	{
		var tr = Util.TraceLine( Origin, Origin + new Vector3( 0f, 0f, -4096f ), DontIgnoreMonsters, this );

		var pEntity = Create( "monster_human_medic_ally", Origin, Angles, null );
		var pGrunt = pEntity as MedicAlly;

		if ( pGrunt is not null )
		{
			pGrunt.Weapons = Weapons;
			pGrunt.NetName = NetName;

			//Carry over these spawn flags
			pGrunt.SpawnFlags |= SpawnFlags & (BaseMonster.SpawnFlagWaitTillSeen | BaseMonster.SpawnFlagGag | BaseMonster.SpawnFlagHitMonsterClip | BaseMonster.SpawnFlagPrisoner | OFSquadTalkMonster.SpawnFlagLeader | BaseMonster.SpawnFlagPreDisaster);

			pGrunt._blackOrWhite = _blackOrWhite;
			pGrunt.UseSentence = _useSentence;
			pGrunt.UnUseSentence = _unUseSentence;

			//Run logic to set up body groups (Spawn was already called once by Create above)
			pGrunt.Spawn();

			pGrunt.MoveType = MoveType.Fly;
			pGrunt.Velocity = new Vector3( 0f, 0f, Server.RandomFloat( -196f, -128f ) );
			pGrunt.SetActivity( Activity.Glide );
			// UNDONE: position?
			pGrunt.LastPosition = tr.EndPos;

			var pBeam = Beam.BeamCreate( Server, "sprites/rope.spr", 10 );
			pBeam.PointEntInit( Origin + new Vector3( 0f, 0f, 112f ), pGrunt.Index );
			pBeam.SetBeamFlags( (int)BeamFlags.Solid );
			pBeam.SetColor( 255, 255, 255 );
			pBeam.SetThink( pBeam.SubRemove );
			pBeam.NextThink = (float)(Server.Globals.Time + (-4096.0 * tr.Fraction / pGrunt.Velocity.z) + 0.5);

			Remove();
		}
	}
}
