using GoldSrc;

namespace HalfLife;

//=========================================================
// Torch Ally constants
//=========================================================
public static class TorchAllyConstants
{
	public const int DeagleClipSize = 8;
	public const float GruntVolume = 0.35f;
	public const float LimpHealth = 20f;
	public const float SentenceVolume = 0.35f;
	public const string BeamSprite = "sprites/xbeam3.spr";

	public const int AnimEventReload = 2;
	public const int AnimEventKick = 3;
	public const int AnimEventShoot = 4;
	public const int AnimEventGrenadeToss = 7;
	public const int AnimEventGrenadeDrop = 9;
	public const int AnimEventCaughtEnemy = 10;
	public const int AnimEventDropGun = 11;
	public const int AnimEventHolsterTorch = 17;
	public const int AnimEventHolsterGun = 18;
	public const int AnimEventHolsterBoth = 19;
	public const int AnimEventActivateTorch = 20;
	public const int AnimEventDeactivateTorch = 21;
}

public static class TorchAllyBodygroup
{
	public const int Head = 1;
	public const int Weapons = 2;
}

public static class TorchAllyWeapon
{
	public const int DesertEagle = 0;
	public const int Torch = 1;
	public const int None = 2;
}

public static class TorchAllyWeaponFlag
{
	public const int DesertEagle = 1 << 0;
	public const int Torch = 1 << 1;
	public const int HandGrenade = 1 << 2;
}

public static class TorchAllySentence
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

//=========================================================
// monster-specific schedule types
//=========================================================
public static class TorchSchedule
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

//=========================================================
// monster-specific tasks
//=========================================================
public static class TorchTask
{
	public const int FaceTossDir = TalkTask.LastTalkMonster + 1;
	public const int SpeakSentence = FaceTossDir + 1;
	public const int CheckFire = FaceTossDir + 2;
}

//=========================================================
// AI Schedules Specific to this monster
//=========================================================
[SkipHotload]
public static class TorchAllyAi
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
		new( TaskId.SetFailSchedule, TorchSchedule.ElofFail ),
		new( TaskId.GetPathToEnemy ),
		new( TorchTask.SpeakSentence ),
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
		new( TaskId.SetSchedule, TorchSchedule.Sweep ) );

	public static readonly Schedule SignalSuppress = new( "SignalSuppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | TorchAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal2 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule Suppress = new( "Suppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | TorchAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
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
		new( TaskId.SetFailSchedule, TorchSchedule.TakeCoverFailed ),
		new( TaskId.Wait, 0.2f ),
		new( TaskId.FindCoverFromEnemy ),
		new( TorchTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.SetSchedule, TorchSchedule.WaitFaceEnemy ) );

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
		new( TaskId.SetSchedule, TorchSchedule.WaitFaceEnemy ) );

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
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionHearSound | TorchAlly.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Crouch ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule RangeAttack1B = new( "Range Attack1B",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded | TorchAlly.ConditionNoFire | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.IdleAngry ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( TorchTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule RangeAttack2 = new( "RangeAttack2",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TorchTask.FaceTossDir ),
		new( TaskId.PlaySequence, (float)Activity.RangeAttack2 ),
		new( TaskId.SetSchedule, TorchSchedule.WaitFaceEnemy ) );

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
		RepelLand
	];
}

//=========================================================
// COFTorchAlly
//=========================================================
[LinkEntityToClass( "monster_human_torch_ally" )]
public class TorchAlly : OFSquadTalkMonster
{
	public const int ConditionNoFire = ConditionSpecial1;

	private static readonly string[] TorchSentences =
	[
		"FG_GREN",    // grenade scared grunt
		"FG_ALERT",   // sees player
		"FG_MONSTER", // sees monster
		"FG_COVER",   // running to cover
		"FG_THROW",   // about to throw grenade
		"FG_CHARGE",  // running out to get the enemy
		"FG_TAUNT"    // say rude things
	];

	// global state (not saved)
	public static int g_fTorchAllyQuestion;

	// keyvalue (not saved; C++ COFTorchAlly has no m_iGruntHead save field)
	public int CustomHead = -1;

	// m_SaveData fields
	[Save( FieldType.Time )]
	public float m_painTime;
	[Save( FieldType.Time )]
	public float m_checkAttackTime;
	[Save( FieldType.Boolean )]
	public bool m_lastAttackCheck;
	[Save( FieldType.Time )]
	public float m_flNextGrenadeCheck;
	[Save( FieldType.Time )]
	public float m_flNextPainTime;
	[Save( FieldType.Vector )]
	public Vector3 m_vecTossVelocity;
	[Save( FieldType.Boolean )]
	public bool m_fThrowGrenade;
	[Save( FieldType.Boolean )]
	public bool m_fStanding;
	[Save( FieldType.Boolean )]
	public bool m_fFirstEncounter; // only put on the handsign show in the squad's first encounter.
	[Save( FieldType.Integer )]
	public int m_cClipSize;
	[Save( FieldType.Integer )]
	public int m_iSentence;
	[Save( FieldType.Integer )]
	public int m_iBlackOrWhite;
	[Save( FieldType.Boolean )]
	public bool m_fUseTorch;
	[Save( FieldType.Boolean )]
	public bool m_fGunHolstered;
	[Save( FieldType.Boolean )]
	public bool m_fTorchHolstered;
	[Save( FieldType.Boolean )]
	public bool m_fTorchActive;
	[Save( FieldType.ClassPtr )]
	public Beam m_pTorchBeam;
	[Save( FieldType.Time )]
	public float m_flLastShot;

	// not saved (matching COFTorchAlly::m_SaveData)
	public bool m_fGunDrawn;
	public float m_flPlayerDamage;
	public BaseEntity m_hNewTargetEnt;

	public override ObjectCaps ObjectCaps => ObjectCaps.AcrossTransition | ObjectCaps.ImpulseUse;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, TorchAllyAi.List ) ?? base.ScheduleFromName( name );

	//=========================================================
	// Speak Sentence - say your cued up sentence.
	//=========================================================
	public void SpeakSentence()
	{
		if ( m_iSentence == TorchAllySentence.None )
		{
			// no sentence cued up.
			return;
		}

		if ( OkToSpeak() )
		{
			Sentences.PlayRandom( this, TorchSentences[m_iSentence], TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
			JustSpoke();
		}
	}

	//=========================================================
	// GibMonster - make gun fly through the air.
	//=========================================================
	public override void GibMonster()
	{
		if ( m_hWaitMedic is not null )
		{
			var pMedic = m_hWaitMedic.IsValid() ? m_hWaitMedic : null;

			if ( pMedic is null || pMedic.DeadFlag != DeadNo )
				m_hWaitMedic = null;
			else
				pMedic.HealMe( null );
		}

		if ( GetBodygroup( TorchAllyBodygroup.Weapons ) == TorchAllyWeapon.DesertEagle )
		{ // throw a gun if the grunt has one
			var vecGunPos = Server.GetAttachment( this, 0 );

			var pGun = DropItem( "weapon_eagle", vecGunPos, Vector3.Zero );

			if ( pGun is not null )
			{
				pGun.Velocity = new Vector3( Server.RandomFloat( -100f, 100f ), Server.RandomFloat( -100f, 100f ), Server.RandomFloat( 200f, 300f ) );
				pGun.AVelocity = new Vector3( 0f, Server.RandomFloat( 200f, 400f ), 0f );
			}

			//Note: this wasn't in the original
			SetBodygroup( TorchAllyBodygroup.Weapons, TorchAllyWeapon.None );
		}

		if ( m_fTorchActive )
		{
			m_fTorchActive = false;
			m_pTorchBeam?.Remove();
			m_pTorchBeam = null;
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

		// if player is not in pvs, don't speak
		//	if (FNullEnt(FIND_CLIENT_IN_PVS(edict())))
		//		return false;

		return true;
	}

	//=========================================================
	//=========================================================
	public void JustSpoke()
	{
		TalkMonster.TalkWaitTime = Server.Globals.Time + Server.RandomFloat( 1.5f, 2.0f );
		m_iSentence = TorchAllySentence.None;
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
				MySquadLeader().m_flLastEnemySightTime = Server.Globals.Time;
			}
			else
			{
				if ( Server.Globals.Time - MySquadLeader().m_flLastEnemySightTime > 5f )
				{
					// been a while since we've seen the enemy
					MySquadLeader().m_fEnemyEluded = true;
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
	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		if ( EnemyEntity is not BaseMonster pEnemy )
			return false;

		if ( distance <= 64f && dot >= 0.7f &&
			pEnemy.Classify() != ClassAlienBioWeapon &&
			pEnemy.Classify() != ClassPlayerBioWeapon )
		{
			return true;
		}

		return false;
	}

	//=========================================================
	// CheckRangeAttack1 - overridden for HGrunt, cause
	// FCanCheckAttacks() doesn't disqualify all attacks based
	// on whether or not the enemy is occluded because unlike
	// the base class, the HGrunt can attack when the enemy is
	// occluded (throw grenade over wall, etc). We must
	// disqualify the machine gun attack if the enemy is occluded.
	//=========================================================
	public override bool CheckRangeAttack1( float dot, float distance )
	{
		//Only if we have a weapon
		if ( !m_fGunHolstered && distance <= 1024f && dot >= 0.5f /*&& NoFriendlyFire()*/ )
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

			m_lastAttackCheck = tr.Fraction == 1.0f || (tr.Ent is not null && tr.Ent == pEnemy);

			return m_lastAttackCheck;
		}

		return false;
	}

	//=========================================================
	// CheckRangeAttack2 - this checks the Grunt's grenade
	// attack.
	//=========================================================
	public override bool CheckRangeAttack2( float dot, float distance )
	{
		if ( m_fGunHolstered || (Weapons & TorchAllyWeaponFlag.HandGrenade) == 0 )
		{
			return false;
		}

		// if the grunt isn't moving, it's ok to check.
		if ( GroundSpeed != 0f )
		{
			m_fThrowGrenade = false;
			return m_fThrowGrenade;
		}

		// assume things haven't changed too much since last time
		if ( Server.Globals.Time < m_flNextGrenadeCheck )
		{
			return m_fThrowGrenade;
		}

		if ( EnemyEntity is not { } pEnemy )
		{
			m_fThrowGrenade = false;
			return m_fThrowGrenade;
		}

		if ( (pEnemy.EntityFlags & EntityFlags.OnGround) != EntityFlags.OnGround && pEnemy.WaterLevel == 0 && EnemyLastKnownPosition.z > AbsMax.z )
		{
			//!!!BUGBUG - we should make this check movetype and make sure it isn't FLY? Players who jump a lot are unlikely to
			// be grenaded.
			// don't throw grenades at anything that isn't on the ground!
			m_fThrowGrenade = false;
			return m_fThrowGrenade;
		}

		Vector3 vecTarget;

		if ( (Weapons & TorchAllyWeaponFlag.HandGrenade) != 0 )
		{
			// find feet
			if ( Server.RandomLong( 0, 1 ) != 0 )
			{
				// magically know where they are
				vecTarget = new Vector3( pEnemy.Origin.x, pEnemy.Origin.y, pEnemy.AbsMin.z );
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
			vecTarget = EnemyLastKnownPosition + (pEnemy.BodyTarget( Origin ) - pEnemy.Origin);

			// estimate position
			if ( HasConditions( ConditionSeeEnemy ) )
				vecTarget += MathLib.Length( vecTarget - Origin ) / HalfLifeDll.SkillData.TorchAllyGrenadeSpeed * pEnemy.Velocity;
		}

		// are any of my squad members near the intended grenade impact area?
		if ( InSquad )
		{
			if ( SquadMemberInRange( vecTarget, 256f ) )
			{
				// crap, I might blow my own guy up. Don't throw a grenade and don't check again for a while.
				m_flNextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
				m_fThrowGrenade = false;
			}
		}

		if ( MathLib.Length2D( vecTarget - Origin ) <= 256f )
		{
			// crap, I don't want to blow myself up
			m_flNextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			m_fThrowGrenade = false;
			return m_fThrowGrenade;
		}

		if ( (Weapons & TorchAllyWeaponFlag.HandGrenade) != 0 )
		{
			var vecToss = Ai.VecCheckToss( this, GetGunPosition(), vecTarget, 0.5f );

			if ( !MathLib.VectorCompare( vecToss, Vector3.Zero ) )
			{
				m_vecTossVelocity = vecToss;

				// throw a hand grenade
				m_fThrowGrenade = true;
				// don't check again for a while.
				m_flNextGrenadeCheck = Server.Globals.Time; // 1/3 second.
			}
			else
			{
				// don't throw
				m_fThrowGrenade = false;
				// don't check again for a while.
				m_flNextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			}
		}
		else
		{
			var vecToss = Ai.VecCheckThrow( this, GetGunPosition(), vecTarget, HalfLifeDll.SkillData.TorchAllyGrenadeSpeed, 0.5f );

			if ( !MathLib.VectorCompare( vecToss, Vector3.Zero ) )
			{
				m_vecTossVelocity = vecToss;

				// throw a hand grenade
				m_fThrowGrenade = true;
				// don't check again for a while.
				m_flNextGrenadeCheck = Server.Globals.Time + 0.3f; // 1/3 second.
			}
			else
			{
				// don't throw
				m_fThrowGrenade = false;
				// don't check again for a while.
				m_flNextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			}
		}

		return m_fThrowGrenade;
	}

	//=========================================================
	// TraceAttack - make sure we're not taking it in the helmet
	//=========================================================
	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		var hit = trace;

		// check for Torch fuel tank hit
		if ( hit.HitGroup == 8 )
		{
			//Make sure it kills this grunt
			damageType = DamageAlwaysGib | DamageBlast;
			damage = Health;
			ExplosionCreate( hit.EndPos, Angles, this, 100, true );
		}
		// check for helmet shot
		else if ( hit.HitGroup == 11 )
		{
			// make sure we're wearing one
			//TODO: disabled for ally
			if ( /*GetBodygroup( HGruntAllyBodygroup::Head ) == HGruntAllyHead::GasMask &&*/ (damageType & (DamageBullet | DamageSlash | DamageClub)) != 0 )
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
	// needs to forget that he is in cover if he's hurt. (Obviously
	// not in a safe place anymore).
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
			m_flPlayerDamage += damage;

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
			else if ( !EnemyEntity.IsPlayer )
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
		if ( OkToSpeak() && (g_fTorchAllyQuestion != 0 || Server.RandomLong( 0, 1 ) != 0) )
		{
			if ( g_fTorchAllyQuestion == 0 )
			{
				// ask question or make statement
				switch ( Server.RandomLong( 0, 2 ) )
				{
					case 0: // check in
						Sentences.PlayRandom( this, "FG_CHECK", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						g_fTorchAllyQuestion = 1;
						break;
					case 1: // question
						Sentences.PlayRandom( this, "FG_QUEST", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						g_fTorchAllyQuestion = 2;
						break;
					case 2: // statement
						Sentences.PlayRandom( this, "FG_IDLE", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						break;
				}
			}
			else
			{
				switch ( g_fTorchAllyQuestion )
				{
					case 1: // check in
						Sentences.PlayRandom( this, "FG_CLEAR", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						break;
					case 2: // question
						Sentences.PlayRandom( this, "FG_ANSWER", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
						break;
				}
				g_fTorchAllyQuestion = 0;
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
		if ( m_fStanding )
			return Origin + new Vector3( 0f, 0f, 60f );

		return Origin + new Vector3( 0f, 0f, 48f );
	}

	//=========================================================
	// Shoot
	//=========================================================
	public void Shoot()
	{
		//Limit fire rate
		if ( EnemyEntity is null || Server.Globals.Time - m_flLastShot <= 0.11f )
			return;

		var vecShootOrigin = GetGunPosition();
		var vecShootDir = ShootAtEnemy( vecShootOrigin );

		Server.Globals.MakeVectors( Angles );

		FireBullets( 1, vecShootOrigin, vecShootDir, BasePlayerWeapon.Cone2Degrees, 1024f, Bullet.Player357, 0 ); // shoot +-5 degrees

		var random = Server.RandomLong( 0, 20 );

		var pitch = random <= 10 ? random + 95 : 100;

		Sound.EmitDyn( this, SoundChannel.Weapon, "weapons/desert_eagle_fire.wav", Server.VolumeNormal, Server.AttenuationNormal, 0, pitch );

		Effects |= Effects.MuzzleFlash;

		AmmoLoaded--; // take away a bullet!

		SetBlending( 0, MathLib.VectorAngles( vecShootDir ).x );

		m_flLastShot = Server.Globals.Time;
	}

	//=========================================================
	// HandleAnimEvent - catches the monster-specific messages
	// that occur when tagged animation frames are played.
	//=========================================================
	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case TorchAllyConstants.AnimEventDropGun:
				{
					//If we don't have a gun equipped
					if ( GetBodygroup( TorchAllyBodygroup.Weapons ) == TorchAllyWeapon.DesertEagle )
					{
						var vecGunPos = Server.GetAttachment( this, 0 );

						// switch to body group with no gun.
						SetBodygroup( TorchAllyBodygroup.Weapons, TorchAllyWeapon.None );

						// now spawn a gun.
						DropItem( "weapon_eagle", vecGunPos, Vector3.Zero );
					}
				}
				break;

			case TorchAllyConstants.AnimEventReload:
				Sound.Emit( this, SoundChannel.Weapon, "weapons/desert_eagle_reload.wav", 1f, Server.AttenuationNormal );

				AmmoLoaded = m_cClipSize;
				ClearConditions( ConditionNoAmmoLoaded );
				break;

			case TorchAllyConstants.AnimEventGrenadeToss:
				{
					Server.Globals.MakeVectors( Angles );
					// CGrenade::ShootTimed( pev, pev->origin + gpGlobals->v_forward * 34 + Vector (0, 0, 32), m_vecTossVelocity, 3.5 );
					Grenade.ShootTimed( this, GetGunPosition(), m_vecTossVelocity, 3.5f );

					m_fThrowGrenade = false;
					m_flNextGrenadeCheck = Server.Globals.Time + 6f; // wait six seconds before even looking again to see if a grenade can be thrown.
				}
				break;

			case TorchAllyConstants.AnimEventGrenadeDrop:
				{
					Server.Globals.MakeVectors( Angles );
					Grenade.ShootTimed( this, Origin + (Server.Globals.Forward * 17f) - (Server.Globals.Right * 27f) + (Server.Globals.Up * 6f), Vector3.Zero, 3f );
				}
				break;

			case TorchAllyConstants.AnimEventShoot:
				{
					Shoot();
				}
				break;

			case TorchAllyConstants.AnimEventKick:
				{
					if ( Kick() is { } pHurt )
					{
						// SOUND HERE!
						Server.Globals.MakeVectors( Angles );
						pHurt.PunchAngle = pHurt.PunchAngle with { x = 15f };
						pHurt.Velocity = pHurt.Velocity + (Server.Globals.Forward * 100f) + (Server.Globals.Up * 50f);
						pHurt.TakeDamage( this, this, HalfLifeDll.SkillData.TorchAllyDmgKick, DamageClub );
					}
				}
				break;

			case TorchAllyConstants.AnimEventHolsterTorch:
				{
					SetBodygroup( TorchAllyBodygroup.Weapons, TorchAllyWeapon.DesertEagle );
					m_fGunHolstered = false;
					m_fTorchHolstered = true;
					break;
				}

			case TorchAllyConstants.AnimEventHolsterGun:
				{
					SetBodygroup( TorchAllyBodygroup.Weapons, TorchAllyWeapon.Torch );
					m_fGunHolstered = true;
					m_fTorchHolstered = false;
					break;
				}

			case TorchAllyConstants.AnimEventHolsterBoth:
				{
					SetBodygroup( TorchAllyBodygroup.Weapons, TorchAllyWeapon.None );
					m_fGunHolstered = true;
					m_fTorchHolstered = true;
					break;
				}

			case TorchAllyConstants.AnimEventActivateTorch:
				{
					m_fTorchActive = true;
					m_pTorchBeam = Beam.BeamCreate( Server, TorchAllyConstants.BeamSprite, 5 );

					if ( m_pTorchBeam is not null )
					{
						var vecTorchPos = Server.GetAttachment( this, 2 );

						m_pTorchBeam.EntsInit( Index, Index );

						m_pTorchBeam.SetStartAttachment( 4 );
						m_pTorchBeam.SetEndAttachment( 3 );

						m_pTorchBeam.SetColor( 0, 0, 255 );
						m_pTorchBeam.SetBrightness( 255 );
						m_pTorchBeam.SetWidth( 5 );
						m_pTorchBeam.SetBeamFlags( (int)BeamFlags.ShadeIn );
						m_pTorchBeam.SetScrollRate( 20 );

						m_pTorchBeam.SpawnFlags |= Beam.SpawnFlagSparkEnd;
						BeamDoSparks( m_pTorchBeam, vecTorchPos, vecTorchPos );
					}
					break;
				}

			case TorchAllyConstants.AnimEventDeactivateTorch:
				{
					if ( m_pTorchBeam is not null )
					{
						m_fTorchActive = false;
						m_pTorchBeam.Remove();
						m_pTorchBeam = null;
					}
					break;
				}

			case TorchAllyConstants.AnimEventCaughtEnemy:
				{
					if ( OkToSpeak() )
					{
						Sentences.PlayRandom( this, "FG_ALERT", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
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

		SetModel( "models/hgrunt_torch.mdl" );
		SetSize( HumanHullMin, HumanHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorRed;
		Effects = 0;
		Health = HalfLifeDll.SkillData.TorchAllyHealth;
		FieldOfView = 0.2f; // indicates the width of this monster's forward view cone ( as a dotproduct result )
		MonsterState = MonsterState.None;
		m_flNextGrenadeCheck = Server.Globals.Time + 1f;
		m_flNextPainTime = Server.Globals.Time;
		m_iSentence = TorchAllySentence.None;

		Capability = CapabilitySquad | CapabilityTurnHead | CapabilityDoorsGroup | CapabilityHear;

		m_fEnemyEluded = false;
		m_fFirstEncounter = true; // this is true when the grunt spawns, because he hasn't encountered an enemy yet.

		HackedGunPos = new Vector3( 0f, 0f, 55f );

		//Note: this code has been rewritten to use SetBodygroup since it relies on hardcoded offsets in the original
		Body = 0;

		if ( CustomHead >= 0 )
			SetBodygroup( TorchAllyBodygroup.Head, CustomHead );

		m_fGunDrawn = false;
		m_fGunHolstered = false;
		m_fTorchHolstered = true;
		m_fTorchActive = false;

		if ( 0 == Weapons )
		{
			Weapons |= TorchAllyWeaponFlag.DesertEagle;
		}

		int weaponIndex;

		if ( (Weapons & TorchAllyWeaponFlag.DesertEagle) != 0 )
		{
			weaponIndex = TorchAllyWeapon.DesertEagle;
			m_cClipSize = TorchAllyConstants.DeagleClipSize;
		}
		else
		{
			weaponIndex = TorchAllyWeapon.Torch;
			m_cClipSize = 0;
			m_fGunHolstered = true;
			m_fTorchHolstered = false;
		}

		SetBodygroup( TorchAllyBodygroup.Weapons, weaponIndex );

		AmmoLoaded = m_cClipSize;

		m_flLastShot = Server.Globals.Time;

		Skin = 0;

		TalkMonster.TalkWaitTime = 0f;

		m_flMedicWaitTime = Server.Globals.Time;

		MonsterInit();

		SetUse( FollowerUse );
	}

	//=========================================================
	// Precache - precaches all resources this monster needs
	//=========================================================
	public override void Precache()
	{
		Server.PrecacheModel( "models/hgrunt_torch.mdl" );
		Server.PrecacheModel( TorchAllyConstants.BeamSprite );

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

		Server.PrecacheSound( "weapons/desert_eagle_fire.wav" );
		Server.PrecacheSound( "weapons/desert_eagle_reload.wav" );

		Server.PrecacheSound( "zombie/claw_miss2.wav" ); // because we use the basemonster SWIPE animation event

		Server.PrecacheSound( "fgrunt/torch_light.wav" );
		Server.PrecacheSound( "fgrunt/torch_cut_loop.wav" );
		Server.PrecacheSound( "fgrunt/medic.wav" );

		// get voice pitch
		VoicePitch = 95;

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
			case TorchTask.CheckFire:
				if ( !NoFriendlyFire() )
				{
					SetConditions( ConditionNoFire );
				}
				TaskComplete();
				break;

			case TorchTask.SpeakSentence:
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

			case TorchTask.FaceTossDir:
				break;

			case TaskId.FaceIdeal:
			case TaskId.FaceEnemy:
				base.StartTask( task );
				if ( MoveType == MoveType.Fly )
				{
					IdealActivity = Activity.Glide;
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
			case TorchTask.FaceTossDir:
				{
					// project a point along the toss vector and turn to face that point.
					MakeIdealYaw( Origin + m_vecTossVelocity * 64f );
					ChangeYaw( (int)YawSpeed );

					if ( FacingIdeal() )
					{
						TaskStatus = TaskState.Complete;
					}
					break;
				}
			default:
				{
					base.RunTask( task );
					break;
				}
		}
	}

	//=========================================================
	// PainSound
	//=========================================================
	public override void PainSound()
	{
		if ( Server.Globals.Time > m_flNextPainTime )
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

			m_flNextPainTime = Server.Globals.Time + 1f;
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
	public override void SetActivity( Activity newActivity )
	{
		var iSequence = Animation.ActivityNotAvailable;

		switch ( newActivity )
		{
			case Activity.RangeAttack1:
				// grunt is either shooting standing or shooting crouched
				if ( m_fStanding )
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
				if ( Health <= TorchAllyConstants.LimpHealth )
				{
					// limp!
					iSequence = LookupActivity( (int)Activity.RunHurt );
				}
				else
				{
					iSequence = LookupActivity( (int)newActivity );
				}
				break;

			case Activity.Walk:
				if ( Health <= TorchAllyConstants.LimpHealth )
				{
					// limp!
					iSequence = LookupActivity( (int)Activity.WalkHurt );
				}
				else
				{
					iSequence = LookupActivity( (int)newActivity );
				}
				break;

			case Activity.Idle:
				if ( MonsterState == MonsterState.Combat )
				{
					newActivity = Activity.IdleAngry;
				}
				iSequence = LookupActivity( (int)newActivity );
				break;

			default:
				iSequence = LookupActivity( (int)newActivity );
				break;
		}

		Activity = newActivity; // Go ahead and set this so it doesn't keep trying when the anim is not present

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
			Util.Alert( AlertType.Console, $"{ClassName} has no sequence for act:{(int)newActivity}\n" );
			Sequence = 0; // Set to the reset anim (if it's there)
		}
	}

	//=========================================================
	// Get Schedule!
	//=========================================================
	public override Schedule GetSchedule()
	{
		// clear old sentence
		m_iSentence = TorchAllySentence.None;

		// flying? If PRONE, barnacle has me. IF not, it's assumed I am rapelling.
		if ( MoveType == MoveType.Fly && MonsterState != MonsterState.Prone )
		{
			if ( (EntityFlags & EntityFlags.OnGround) != 0 )
			{
				// just landed
				MoveType = MoveType.Step;
				return GetScheduleOfType( TorchSchedule.RepelLand );
			}
			else
			{
				// repel down a rope,
				if ( MonsterState == MonsterState.Combat )
					return GetScheduleOfType( TorchSchedule.RepelAttack );
				else
					return GetScheduleOfType( TorchSchedule.Repel );
			}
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

					//!!!KELLY - currently, this is the grunt's signal that a grenade has landed nearby,
					// and the grunt should find cover from the blast
					// good place for "SHIT!" or some other colorful verbal indicator of dismay.
					// It's not safe to play a verbal order here "Scatter", etc cause
					// this may only affect a single individual in a squad.

					if ( OkToSpeak() )
					{
						Sentences.PlayRandom( this, "FG_GREN", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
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

					if ( m_hWaitMedic is not null )
					{
						var pMedic = m_hWaitMedic.IsValid() ? m_hWaitMedic : null;

						if ( pMedic is not null )
						{
							if ( pMedic.DeadFlag != DeadNo )
								m_hWaitMedic = null;
							else
								pMedic.HealMe( null );

							m_flMedicWaitTime = Server.Globals.Time + 5.0f;
						}
						else
						{
							m_hWaitMedic = null;
						}
					}

					if ( !m_fTorchHolstered )
					{
						return base.GetSchedule();
					}

					// new enemy
					//Do not fire until fired upon
					if ( HasAllConditions( ConditionNewEnemy | ConditionLightDamage ) )
					{
						if ( InSquad )
						{
							MySquadLeader().m_fEnemyEluded = false;

							if ( !IsLeader )
							{
								return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
							}
							else
							{
								if ( OkToSpeak() ) // && RANDOM_LONG(0,1))
								{
									if ( EnemyEntity is { IsPlayer: true } )
										// player
										Sentences.PlayRandom( this, "FG_ALERT", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
									else if ( EnemyEntity is { } pEnemy &&
										pEnemy.Classify() != ClassPlayerAlly &&
										pEnemy.Classify() != ClassHumanPassive &&
										pEnemy.Classify() != ClassMachine )
										// monster
										Sentences.PlayRandom( this, "FG_MONST", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );

									JustSpoke();
								}

								if ( HasConditions( ConditionCanRangeAttack1 ) )
								{
									return GetScheduleOfType( TorchSchedule.Suppress );
								}
								else
								{
									return GetScheduleOfType( TorchSchedule.EstablishLineOfFire );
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
					else if ( HasConditions( ConditionNoAmmoLoaded ) )
					{
						//!!!KELLY - this individual just realized he's out of bullet ammo.
						// He's going to try to find cover to run to and reload, but rarely, if
						// none is available, he'll drop and reload in the open here.
						return GetScheduleOfType( TorchSchedule.CoverAndReload );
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

							//!!!KELLY - this grunt was hit and is going to run to cover.
							if ( OkToSpeak() ) // && RANDOM_LONG(0,1))
							{
								//SENTENCEG_PlayRndSz( ENT(pev), "FG_COVER", TORCH_SENTENCE_VOLUME, GRUNT_ATTN, 0, m_voicePitch);
								m_iSentence = TorchAllySentence.Cover;
								//JustSpoke();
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
							if ( MySquadLeader().m_fEnemyEluded && !HasConditions( ConditionEnemyFacingMe ) )
							{
								MySquadLeader().m_fEnemyEluded = false;
								return GetScheduleOfType( TorchSchedule.FoundEnemy );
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
							//!!!KELLY - this grunt is about to throw or fire a grenade at the player. Great place for "fire in the hole"  "frag out" etc
							if ( OkToSpeak() )
							{
								Sentences.PlayRandom( this, "FG_THROW", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
								JustSpoke();
							}
							return GetScheduleOfType( ScheduleType.RangeAttack2 );
						}
						else if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
						{
							//!!!KELLY - grunt cannot see the enemy and has just decided to
							// charge the enemy's position.
							if ( OkToSpeak() ) // && RANDOM_LONG(0,1))
							{
								//SENTENCEG_PlayRndSz( ENT(pev), "FG_CHARGE", TORCH_SENTENCE_VOLUME, GRUNT_ATTN, 0, m_voicePitch);
								m_iSentence = TorchAllySentence.Charge;
								//JustSpoke();
							}

							return GetScheduleOfType( TorchSchedule.EstablishLineOfFire );
						}
						else
						{
							//!!!KELLY - grunt is going to stay put for a couple seconds to see if
							// the enemy wanders back out into the open, or approaches the
							// grunt's covered position. Good place for a taunt, I guess?
							if ( OkToSpeak() && Server.RandomLong( 0, 1 ) != 0 )
							{
								Sentences.PlayRandom( this, "FG_TAUNT", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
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
							return GetScheduleOfType( TorchSchedule.EstablishLineOfFire );
						}
					}

					//Don't fall through to idle schedules
					break;
				}

			case MonsterState.Alert:
			case MonsterState.Idle:
				if ( HasConditions( ConditionLightDamage | ConditionHeavyDamage ) )
				{
					// flinch if hurt
					return GetScheduleOfType( ScheduleType.SmallFlinch );
				}

				//if we're not waiting on a medic and we're hurt, call out for a medic
				if ( m_hWaitMedic is null && Server.Globals.Time > m_flMedicWaitTime && Health <= 20.0f )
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
								m_flMedicWaitTime = Server.Globals.Time + 5.0f;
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
								Sentences.PlayRandom( this, "FG_THROW", TorchAllyConstants.SentenceVolume, Server.AttenuationNormal, 0, VoicePitch );
								JustSpoke();
							}
							return TorchAllyAi.TossGrenadeCover;
						}
						else
						{
							return TorchAllyAi.TakeCover;
						}
					}
					else
					{
						//if ( RANDOM_LONG(0,1) )
						//{
						return TorchAllyAi.TakeCover;
						//}
						//else
						//{
						//	return &slTorchAllyGrenadeCover[ 0 ];
						//}
					}
				}

			case ScheduleType.TakeCoverFromBestSound:
				return TorchAllyAi.TakeCoverFromBestSound;

			case TorchSchedule.TakeCoverFailed:
				{
					if ( HasConditions( ConditionCanRangeAttack1 ) && OccupySlot( SquadSlot.HumanGruntEngage ) )
					{
						return GetScheduleOfType( ScheduleType.RangeAttack1 );
					}

					return GetScheduleOfType( ScheduleType.Fail );
				}

			case TorchSchedule.ElofFail:
				// human grunt is unable to move to a position that allows him to attack the enemy.
				return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );

			case TorchSchedule.EstablishLineOfFire:
				return TorchAllyAi.EstablishLineOfFire;

			case ScheduleType.RangeAttack1:
				// randomly stand or crouch
				if ( Server.RandomLong( 0, 9 ) == 0 )
					m_fStanding = Server.RandomLong( 0, 1 ) != 0;

				if ( m_fStanding )
					return TorchAllyAi.RangeAttack1B;
				else
					return TorchAllyAi.RangeAttack1A;

			case ScheduleType.RangeAttack2:
				return TorchAllyAi.RangeAttack2;

			case ScheduleType.CombatFace:
				return TorchAllyAi.CombatFace;

			case TorchSchedule.WaitFaceEnemy:
				return TorchAllyAi.WaitInCover;

			case TorchSchedule.Sweep:
				return TorchAllyAi.Sweep;

			case TorchSchedule.CoverAndReload:
				return TorchAllyAi.HideReload;

			case TorchSchedule.FoundEnemy:
				return TorchAllyAi.FoundEnemy;

			case ScheduleType.VictoryDance:
				{
					if ( InSquad )
					{
						if ( !IsLeader )
						{
							return TorchAllyAi.Fail;
						}
					}

					return TorchAllyAi.VictoryDance;
				}

			case TorchSchedule.Suppress:
				{
					if ( EnemyEntity is { IsPlayer: true } && m_fFirstEncounter )
					{
						m_fFirstEncounter = false; // after first encounter, leader won't issue handsigns anymore when he has a new enemy
						return TorchAllyAi.SignalSuppress;
					}
					else
					{
						return TorchAllyAi.Suppress;
					}
				}

			case ScheduleType.Fail:
				{
					if ( EnemyEntity is not null )
					{
						// grunt has an enemy, so pick a different default fail schedule most likely to help recover.
						return TorchAllyAi.CombatFail;
					}

					return TorchAllyAi.Fail;
				}

			case TorchSchedule.Repel:
				if ( Velocity.z > -128f )
					Velocity = Velocity with { z = Velocity.z - 32f };
				return TorchAllyAi.Repel;

			case TorchSchedule.RepelAttack:
				if ( Velocity.z > -128f )
					Velocity = Velocity with { z = Velocity.z - 32f };
				return TorchAllyAi.RepelAttack;

			case TorchSchedule.RepelLand:
				return TorchAllyAi.RepelLand;

			case ScheduleType.TargetChase:
				return TorchAllyAi.Follow;

			case ScheduleType.TargetFace:
				{
					schedule = base.GetScheduleOfType( type );

					if ( schedule == DefaultAi.IdleStand )
						return TorchAllyAi.FaceTarget;
					return schedule;
				}

			case ScheduleType.IdleStand:
				{
					schedule = base.GetScheduleOfType( type );

					if ( schedule == DefaultAi.IdleStand )
						return TorchAllyAi.IdleStand;
					return schedule;
				}

			case TalkSchedule.CantFollow:
				return TorchAllyAi.Fail;

			default:
				{
					return base.GetScheduleOfType( type );
				}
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
		switch ( key )
		{
			case "weapons":
				Weapons = Util.Atoi( value );
				return true;
			case "head":
				CustomHead = Util.Atoi( value );
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		if ( TargetEntity is not null )
		{
			if ( TargetEntity is OFSquadTalkMonster pSquadMonster )
				pSquadMonster.WaitMedic = null;
		}

		if ( MonsterState != MonsterState.Dead )
		{
			if ( HasMemory( MemorySuspicious ) || (attacker is not null && IsFacing( attacker, Origin )) )
			{
				Remember( MemoryProvoked );

				StopFollowing( true );
			}
		}

		if ( m_hWaitMedic is not null )
		{
			var pMedic = m_hWaitMedic.IsValid() ? m_hWaitMedic : null;

			if ( pMedic is null || pMedic.DeadFlag != DeadNo )
				m_hWaitMedic = null;
			else
				pMedic.HealMe( null );
		}

		SetUse( null );

		if ( m_fTorchActive )
		{
			m_fTorchActive = false;
			m_pTorchBeam?.Remove();
			m_pTorchBeam = null;
		}

		base.Killed( attacker, gib );
	}

	public override void MonsterThink()
	{
		if ( m_fTorchActive && m_pTorchBeam is not null )
		{
			var vecTorchPos = Server.GetAttachment( this, 2 );
			var vecEndPos = Server.GetAttachment( this, 3 );

			var tr = Util.TraceLine( vecTorchPos, Util.Normalize( vecEndPos - vecTorchPos ) * 4f + vecTorchPos, IgnoreMonsters, this );

			if ( tr.Fraction != 1.0f )
			{
				m_pTorchBeam.SpawnFlags &= ~Beam.SpawnFlagSparkStart;
				//TODO: looks like a bug to me, shouldn't be bitwise inverting
				m_pTorchBeam.SpawnFlags |= ~Beam.SpawnFlagSparkEnd;

				Util.DecalTrace( tr, Decals.Gunshot1 + Server.RandomLong( 0, 4 ) );
				BeamDoSparks( m_pTorchBeam, tr.EndPos, tr.EndPos );
			}

			m_pTorchBeam.SetBrightness( Server.RandomLong( 192, 255 ) );
		}

		base.MonsterThink();
	}

	public override MonsterState GetIdealState()
	{
		return base.GetIdealState();
	}

	// Beam.DoSparks is protected in Effects.cs; this mirrors its exact logic.
	private static void BeamDoSparks( Beam beam, Vector3 start, Vector3 end )
	{
		if ( (beam.SpawnFlags & (Beam.SpawnFlagSparkStart | Beam.SpawnFlagSparkEnd)) != 0 )
		{
			if ( (beam.SpawnFlags & Beam.SpawnFlagSparkStart) != 0 )
			{
				Util.Sparks( start );
			}
			if ( (beam.SpawnFlags & Beam.SpawnFlagSparkEnd) != 0 )
			{
				Util.Sparks( end );
			}
		}
	}

	private static bool IsFacing( BaseEntity test, Vector3 reference )
	{
		var direction = Util.Normalize( (reference - test.Origin) with { z = 0f } );

		MathLib.AngleVectors( test.ViewAngle with { x = 0f }, out var forward, out _, out _ );

		return Vector3.Dot( forward, direction ) > 0.96f;
	}
}

//=========================================================
// COFTorchAllyRepel - when triggered, spawns a monster_human_torch_ally
// repelling down a line.
//=========================================================
[LinkEntityToClass( "monster_torch_ally_repel" )]
public class TorchAllyRepel : BaseEntity
{
	private int _spriteTexture; // Don't save, precache

	[Save( FieldType.String )]
	public string m_iszUse;
	[Save( FieldType.String )]
	public string m_iszUnUse;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "UseSentence" )
		{
			m_iszUse = Server.AllocString( value );
			return true;
		}
		else if ( key == "UnUseSentence" )
		{
			m_iszUnUse = Server.AllocString( value );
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
		Util.PrecacheOther( "monster_human_torch_ally" );
		_spriteTexture = Server.PrecacheModel( "sprites/rope.spr" );
	}

	public void RepelUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		var tr = Util.TraceLine( Origin, Origin + new Vector3( 0f, 0f, -4096f ), DontIgnoreMonsters, this );

		var pEntity = Create( "monster_human_torch_ally", Origin, Angles, null );
		var pGrunt = pEntity as TorchAlly;

		if ( pGrunt is not null )
		{
			pGrunt.Weapons = Weapons;
			pGrunt.NetName = NetName;

			//Carry over these spawn flags
			pGrunt.SpawnFlags |= SpawnFlags & (BaseMonster.SpawnFlagWaitTillSeen | BaseMonster.SpawnFlagGag | BaseMonster.SpawnFlagHitMonsterClip | BaseMonster.SpawnFlagPrisoner | OFSquadTalkMonster.SpawnFlagLeader | BaseMonster.SpawnFlagPreDisaster);

			pGrunt.UseSentence = m_iszUse;
			pGrunt.UnUseSentence = m_iszUnUse;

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
