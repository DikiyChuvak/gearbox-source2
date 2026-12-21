using System;
using GoldSrc;

namespace HalfLife;

public static class MaleAssassinBodygroup
{
	public const int Heads = 1;
	public const int Weapons = 2;
}

public static class MaleAssassinHead
{
	public const int Random = -1;
	public const int White = 0;
	public const int Black = 1;
	public const int ThermalVision = 2;
}

public static class MaleAssassinWeapon
{
	public const int Mp5 = 0;
	public const int SniperRifle = 1;
	public const int None = 2;
}

public static class MaleAssassinWeaponFlag
{
	public const int Mp5 = 1 << 0;
	public const int HandGrenade = 1 << 1;
	public const int GrenadeLauncher = 1 << 2;
	public const int SniperRifle = 1 << 3;
}

public static class MaleAssassinSchedule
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

public static class MaleAssassinTask
{
	public const int FaceTossDir = TaskId.LastCommon + 1;
	public const int SpeakSentence = FaceTossDir + 1;
	public const int CheckFire = FaceTossDir + 2;
}

[SkipHotload]
public static class MaleAssassinAi
{
	public static readonly Schedule AssassinFail = new( "Grunt Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanMeleeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule AssassinCombatFail = new( "Grunt Combat Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule AssassinVictoryDance = new( "GruntVictoryDance",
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

	public static readonly Schedule AssassinEstablishLineOfFire = new( "GruntEstablishLineOfFire",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack2 | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.SetFailSchedule, MaleAssassinSchedule.ElofFail ),
		new( TaskId.GetPathToEnemy ),
		new( MaleAssassinTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ) );

	public static readonly Schedule AssassinFoundEnemy = new( "GruntFoundEnemy",
		BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal1 ) );

	public static readonly Schedule AssassinCombatFace = new( "Combat Face",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceEnemy ),
		new( TaskId.Wait, 1.5f ),
		new( TaskId.SetSchedule, MaleAssassinSchedule.Sweep ) );

	public static readonly Schedule AssassinSignalSuppress = new( "SignalSuppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | MaleAssassin.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Signal2 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule AssassinSuppress = new( "Suppress",
		BaseMonster.ConditionEnemyDead | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | MaleAssassin.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule AssassinWaitInCover = new( "GruntWaitInCover",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionHearSound | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionCanMeleeAttack2,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 1f ) );

	public static readonly Schedule AssassinTakeCover = new( "TakeCover",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, MaleAssassinSchedule.TakeCoverFailed ),
		new( TaskId.Wait, 0.2f ),
		new( TaskId.FindCoverFromEnemy ),
		new( MaleAssassinTask.SpeakSentence ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.SetSchedule, MaleAssassinSchedule.WaitFaceEnemy ) );

	public static readonly Schedule AssassinGrenadeCover = new( "GrenadeCover",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FindCoverFromEnemy, 99f ),
		new( TaskId.FindFarNodeCoverFromEnemy, 384f ),
		new( TaskId.PlaySequence, (float)Activity.SpecialAttack1 ),
		new( TaskId.ClearMoveWait ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.SetSchedule, MaleAssassinSchedule.WaitFaceEnemy ) );

	public static readonly Schedule AssassinTossGrenadeCover = new( "TossGrenadeCover",
		0,
		0,
		new( TaskId.FaceEnemy ),
		new( TaskId.RangeAttack2 ),
		new( TaskId.SetSchedule, ScheduleType.TakeCoverFromEnemy ) );

	public static readonly Schedule AssassinTakeCoverFromBestSound = new( "GruntTakeCoverFromBestSound",
		0,
		0,
		new( TaskId.SetFailSchedule, ScheduleType.Cower ),
		new( TaskId.StopMoving ),
		new( TaskId.FindCoverFromBestSound ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.TurnLeft, 179f ) );

	public static readonly Schedule AssassinHideReload = new( "GruntHideReload",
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

	public static readonly Schedule AssassinSweep = new( "Grunt Sweep",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanRangeAttack2 | BaseMonster.ConditionHearSound,
		WorldSound.World | WorldSound.Danger | WorldSound.Player,
		new( TaskId.TurnLeft, 179f ),
		new( TaskId.Wait, 1f ),
		new( TaskId.TurnLeft, 179f ),
		new( TaskId.Wait, 1f ) );

	public static readonly Schedule AssassinRangeAttack1A = new( "Range Attack1A",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionHearSound | MaleAssassin.ConditionNoFire | BaseMonster.ConditionNoAmmoLoaded,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.Crouch ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule AssassinRangeAttack1B = new( "Range Attack1B",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded | MaleAssassin.ConditionNoFire | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.PlaySequenceFaceEnemy, (float)Activity.IdleAngry ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.FaceEnemy ),
		new( MaleAssassinTask.CheckFire ),
		new( TaskId.RangeAttack1 ) );

	public static readonly Schedule AssassinRangeAttack2 = new( "RangeAttack2",
		0,
		0,
		new( TaskId.StopMoving ),
		new( MaleAssassinTask.FaceTossDir ),
		new( TaskId.PlaySequence, (float)Activity.RangeAttack2 ),
		new( TaskId.SetSchedule, MaleAssassinSchedule.WaitFaceEnemy ) );

	public static readonly Schedule AssassinRepel = new( "Repel",
		BaseMonster.ConditionSeeEnemy | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		WorldSound.Danger | WorldSound.Combat | WorldSound.Player,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.PlaySequence, (float)Activity.Glide ) );

	public static readonly Schedule AssassinRepelAttack = new( "Repel Attack",
		BaseMonster.ConditionEnemyOccluded,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.Fly ) );

	public static readonly Schedule AssassinRepelLand = new( "Repel Land",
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
		AssassinFail,
		AssassinCombatFail,
		AssassinVictoryDance,
		AssassinEstablishLineOfFire,
		AssassinFoundEnemy,
		AssassinCombatFace,
		AssassinSignalSuppress,
		AssassinSuppress,
		AssassinWaitInCover,
		AssassinTakeCover,
		AssassinGrenadeCover,
		AssassinTossGrenadeCover,
		AssassinTakeCoverFromBestSound,
		AssassinHideReload,
		AssassinSweep,
		AssassinRangeAttack1A,
		AssassinRangeAttack1B,
		AssassinRangeAttack2,
		AssassinRepel,
		AssassinRepelAttack,
		AssassinRepelLand
	];
}

[LinkEntityToClass( "monster_male_assassin" )]
public class MaleAssassin : SquadMonster
{
	public const int ConditionNoFire = ConditionSpecial1;

	private const int Mp5ClipSize = 36;
	private const int SniperClipSize = 1;
	private const float SentenceVolume = 0.35f;
	private const float LimpHealth = 20f;

	private const int AnimEventReload = 2;
	private const int AnimEventKick = 3;
	private const int AnimEventBurst1 = 4;
	private const int AnimEventBurst2 = 5;
	private const int AnimEventBurst3 = 6;
	private const int AnimEventGrenadeToss = 7;
	private const int AnimEventGrenadeLaunch = 8;
	private const int AnimEventGrenadeDrop = 9;
	private const int AnimEventDropGun = 11;

	private const int SentenceNone = -1;
	private const int SentenceCharge = 5;

	private static readonly string[] GruntSentences = ["HG_GREN", "HG_ALERT", "HG_MONSTER", "HG_COVER", "HG_THROW", "HG_CHARGE", "HG_TAUNT"];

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
	[Save( FieldType.Integer )]
	private int _assassinHead;
	[Save( FieldType.Time )]
	private float _lastShot;
	[Save( FieldType.Boolean )]
	private bool _standingGround;
	[Save( FieldType.Float )]
	private float _standGroundRange;

	private int _brassShell;
	private int _shotgunShell;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, MaleAssassinAi.List ) ?? base.ScheduleFromName( name );

	//=========================================================
	// SpeakSentence - say your cued up sentence.
	//=========================================================
	private void Speak( string group ) => Sentences.PlayRandom( this, group, SentenceVolume, Server.AttenuationNormal, 0, _voicePitch );

	public void SpeakSentence()
	{
		if ( _sentence == SentenceNone || !OkToSpeak() )
			return;

		Speak( GruntSentences[_sentence] );
		JustSpoke();
	}

	//=========================================================
	// Relationship - overridden because Alien Grunts are
	// this assassin's nemesis.
	//=========================================================
	public override int Relationship( BaseEntity target )
	{
		if ( target.ClassName is "monster_alien_grunt" or "monster_gargantua" )
			return RelationshipNemesis;

		return base.Relationship( target );
	}

	private static void TossItem( BaseEntity item )
	{
		if ( item is null )
			return;

		item.Velocity = new Vector3( Server.RandomFloat( -100f, 100f ), Server.RandomFloat( -100f, 100f ), Server.RandomFloat( 200f, 300f ) );
		item.AVelocity = new Vector3( 0f, Server.RandomFloat( 200f, 400f ), 0f );
	}

	private bool CanDropGun()
	{
		var model = Server.GetModelPtr( this );

		return model is { BodyParts.Length: > MaleAssassinBodygroup.Weapons, Attachments.Length: > 0 }
			&& GetBodygroup( MaleAssassinBodygroup.Weapons ) != MaleAssassinWeapon.None;
	}

	private void DropGun()
	{
		var model = Server.GetModelPtr( this );
		var gunPosition = model is { Attachments.Length: > 0 } ? Server.GetAttachment( this, 0 ) : Origin;
		var gunAngles = Vector3.Zero;

		// Switch to body group with no gun.
		SetBodygroup( MaleAssassinBodygroup.Weapons, MaleAssassinWeapon.None );

		if ( (Weapons & MaleAssassinWeaponFlag.Mp5) != 0 )
			DropItem( "weapon_9mmAR", gunPosition, gunAngles );
		else
			DropItem( "weapon_sniperrifle", gunPosition, gunAngles );

		if ( (Weapons & MaleAssassinWeaponFlag.GrenadeLauncher) != 0 )
			DropItem( "ammo_ARgrenades", BodyTarget( Origin ), gunAngles );
	}

	//=========================================================
	// GibMonster - make gun fly through the air.
	//=========================================================
	public override void GibMonster()
	{
		if ( CanDropGun() )
		{
			var gunPosition = Server.GetAttachment( this, 0 );
			var gunAngles = Vector3.Zero;

			if ( (Weapons & MaleAssassinWeaponFlag.Mp5) != 0 )
				TossItem( DropItem( "weapon_9mmAR", gunPosition, gunAngles ) );
			else
				TossItem( DropItem( "weapon_sniperrifle", gunPosition, gunAngles ) );

			if ( (Weapons & MaleAssassinWeaponFlag.GrenadeLauncher) != 0 )
				TossItem( DropItem( "ammo_ARgrenades", gunPosition, gunAngles ) );
		}

		base.GibMonster();
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		if ( ShouldBecomeRagdoll( gib ) && CanDropGun() )
			DropGun();

		base.Killed( attacker, gib );
	}

	//=========================================================
	// SoundMask - hears DANGER sounds made by hand grenades
	// and other dangerous items.
	//=========================================================
	public override int SoundMask() => WorldSound.World | WorldSound.Combat | WorldSound.Player | WorldSound.Danger;

	//=========================================================
	// someone else is talking - don't speak
	//=========================================================
	public bool OkToSpeak()
	{
		// if someone else is talking, don't speak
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

	//=========================================================
	// PrescheduleThink - runs after conditions are collected
	// and before scheduling code is run.
	//=========================================================
	public override void PrescheduleThink()
	{
		if ( !InSquad || EnemyEntity is null )
			return;

		if ( HasConditions( ConditionSeeEnemy ) )
		{
			// update the squad's last enemy sighting time.
			MySquadLeader().LastEnemySightTime = Server.Globals.Time;
		}
		else if ( Server.Globals.Time - MySquadLeader().LastEnemySightTime > 5f )
		{
			// been a while since we've seen the enemy
			MySquadLeader().EnemyEluded = true;
		}
	}

	//=========================================================
	// FCanCheckAttacks - overridden because the assassin can
	// attack when the enemy is occluded.
	//=========================================================
	public override bool CanCheckAttacks() => !HasConditions( ConditionEnemyTooFar );

	//=========================================================
	// CheckMeleeAttack1
	//=========================================================
	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		if ( EnemyEntity is not BaseMonster enemy )
			return false;

		return distance <= 64f && dot >= 0.7f
			&& enemy.Classify() != ClassAlienBioWeapon
			&& enemy.Classify() != ClassPlayerBioWeapon;
	}

	//=========================================================
	// CheckRangeAttack1
	//=========================================================
	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( Weapons != 0 )
		{
			if ( _standingGround && _standGroundRange >= distance )
				_standingGround = false;

			if ( !HasConditions( ConditionEnemyOccluded ) && distance <= 2048f && dot >= 0.5f && NoFriendlyFire() )
			{
				if ( EnemyEntity is not { } enemy )
					return false;

				if ( !enemy.IsPlayer && distance <= 64f )
				{
					// kick nonclients, but don't shoot at them.
					return false;
				}

				var source = GetGunPosition();

				// verify that a bullet fired from the gun will hit the enemy before the world.
				var trace = Util.TraceLine( source, enemy.BodyTarget( source ), IgnoreMonsters | IgnoreGlass, this );

				if ( trace.Fraction == 1.0 )
					return true;
			}
		}

		return false;
	}

	//=========================================================
	// CheckRangeAttack2 - this checks the assassin's grenade
	// attack.
	//=========================================================
	public override bool CheckRangeAttack2( float dot, float distance )
	{
		if ( (Weapons & (MaleAssassinWeaponFlag.HandGrenade | MaleAssassinWeaponFlag.GrenadeLauncher)) == 0 )
			return false;

		// if the assassin isn't moving, it's ok to check.
		if ( GroundSpeed != 0f )
		{
			_throwGrenade = false;
			return _throwGrenade;
		}

		// assume things haven't changed too much since last time
		if ( Server.Globals.Time < _nextGrenadeCheck )
			return _throwGrenade;

		if ( EnemyEntity is not { } enemy )
			return false;

		if ( (enemy.EntityFlags & EntityFlags.OnGround) != EntityFlags.OnGround && enemy.WaterLevel == 0 && EnemyLastKnownPosition.z > AbsMax.z )
		{
			// don't throw grenades at anything that isn't on the ground!
			_throwGrenade = false;
			return _throwGrenade;
		}

		Vector3 target;

		if ( (Weapons & MaleAssassinWeaponFlag.HandGrenade) != 0 )
		{
			// find feet
			if ( Server.RandomLong( 0, 1 ) != 0 )
			{
				// magically know where they are
				target = new Vector3( enemy.Origin.x, enemy.Origin.y, enemy.AbsMin.z );
			}
			else
			{
				// toss it to where you last saw them
				target = EnemyLastKnownPosition;
			}
		}
		else
		{
			// find target
			target = EnemyLastKnownPosition + (enemy.BodyTarget( Origin ) - enemy.Origin);

			// estimate position
			if ( HasConditions( ConditionSeeEnemy ) )
				target += MathLib.Length( target - Origin ) / HalfLifeDll.SkillData.MassassinGrenadeSpeed * enemy.Velocity;
		}

		// are any of my squad members near the intended grenade impact area?
		if ( InSquad && SquadMemberInRange( target, 256f ) )
		{
			// crap, I might blow my own guy up. Don't throw a grenade and don't check again for a while.
			_nextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			_throwGrenade = false;
		}

		if ( MathLib.Length2D( target - Origin ) <= 256f )
		{
			// crap, I don't want to blow myself up
			_nextGrenadeCheck = Server.Globals.Time + 1f; // one full second.
			_throwGrenade = false;
			return _throwGrenade;
		}

		if ( (Weapons & MaleAssassinWeaponFlag.HandGrenade) != 0 )
		{
			var toss = Ai.VecCheckToss( this, GetGunPosition(), target, 0.5f );

			if ( !MathLib.VectorCompare( toss, Vector3.Zero ) )
			{
				_tossVelocity = toss;

				// throw a hand grenade
				_throwGrenade = true;
				// don't check again for a while.
				_nextGrenadeCheck = Server.Globals.Time;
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
			var toss = Ai.VecCheckThrow( this, GetGunPosition(), target, HalfLifeDll.SkillData.MassassinGrenadeSpeed, 0.5f );

			if ( !MathLib.VectorCompare( toss, Vector3.Zero ) )
			{
				_tossVelocity = toss;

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
			// it's head shot anyways
			hit.HitGroup = HitGroupHead;
		}

		base.TraceAttack( attacker, damage, direction, hit, damageType );
	}

	//=========================================================
	// TakeDamage - forget that he is in cover if he's hurt.
	//=========================================================
	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		Forget( MemoryInCover );

		return base.TakeDamage( inflictor, attacker, damage, damageType );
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
			Activity.Walk => 180f,
			Activity.RangeAttack1 or Activity.RangeAttack2 or Activity.MeleeAttack1 or Activity.MeleeAttack2 => 120f,
			Activity.TurnLeft or Activity.TurnRight => 180f,
			Activity.Glide or Activity.Fly => 30f,
			_ => 90f
		};
	}

	public override void IdleSound()
	{
	}

	//=========================================================
	// CheckAmmo - overridden because the assassin actually
	// uses ammo!
	//=========================================================
	public override void CheckAmmo()
	{
		if ( Weapons != 0 && AmmoLoaded <= 0 )
			SetConditions( ConditionNoAmmoLoaded );
	}

	public override int Classify() => ClassHumanMilitary;

	public BaseEntity Kick()
	{
		Server.Globals.MakeVectors( Angles );

		var start = Origin;

		start.z = (float)(start.z + (Size.z * 0.5));

		var end = start + (Server.Globals.Forward * 70f);

		return Util.TraceHull( start, end, DontIgnoreMonsters, HeadHull, this ).Ent as BaseEntity;
	}

	//=========================================================
	// GetGunPosition - return the end of the barrel
	//=========================================================
	public override Vector3 GetGunPosition() => Origin + new Vector3( 0f, 0f, _standing ? 60f : 48f );

	//=========================================================
	// Shoot
	//=========================================================
	public void Shoot()
	{
		if ( EnemyEntity is null )
			return;

		var globals = Server.Globals;

		if ( (Weapons & MaleAssassinWeaponFlag.SniperRifle) != 0 && globals.Time - _lastShot <= 0.11f )
			return;

		var shootOrigin = GetGunPosition();
		var shootDirection = ShootAtEnemy( shootOrigin );

		globals.MakeVectors( Angles );

		if ( (Weapons & MaleAssassinWeaponFlag.Mp5) != 0 )
		{
			var shellVelocity = (globals.Right * Server.RandomFloat( 40f, 90f ))
				+ (globals.Up * Server.RandomFloat( 75f, 200f ))
				+ (globals.Forward * Server.RandomFloat( -40f, 40f ));

			Combat.EjectBrass( shootOrigin - (shootDirection * 24f), shellVelocity, Angles.y, _brassShell, TempEntity.BounceShell );
			FireBullets( 1, shootOrigin, shootDirection, BasePlayerWeapon.Cone10Degrees, 2048f, Bullet.MonsterMp5 ); // shoot +-5 degrees
		}
		else
		{
			FireBullets( 1, shootOrigin, shootDirection, BasePlayerWeapon.Cone1Degrees, 2048f, Bullet.Player556 );
		}

		Effects |= Effects.MuzzleFlash;

		AmmoLoaded--; // take away a bullet!

		var angDir = MathLib.VectorAngles( shootDirection );
		SetBlending( 0, angDir.x );
		_lastShot = globals.Time;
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
			case AnimEventDropGun:
				DropGun();
				break;

			case AnimEventReload:
				Sound.Emit( this, SoundChannel.Weapon, "hgrunt/gr_reload1.wav", 1f, Server.AttenuationNormal );
				AmmoLoaded = _clipSize;
				ClearConditions( ConditionNoAmmoLoaded );
				break;

			case AnimEventGrenadeToss:
				globals.MakeVectors( Angles );
				Grenade.ShootTimed( this, GetGunPosition(), _tossVelocity, 3.5f );

				_throwGrenade = false;
				_nextGrenadeCheck = globals.Time + 6f; // wait six seconds before even looking again to see if a grenade can be thrown.
				break;

			case AnimEventGrenadeLaunch:
				Sound.Emit( this, SoundChannel.Weapon, "weapons/glauncher.wav", 0.8f, Server.AttenuationNormal );
				Grenade.ShootContact( this, GetGunPosition(), _tossVelocity );

				_throwGrenade = false;
				_nextGrenadeCheck = HalfLifeDll.SkillLevel == SkillData.Hard
					? globals.Time + Server.RandomFloat( 2f, 5f )
					: globals.Time + 6f;
				break;

			case AnimEventGrenadeDrop:
				globals.MakeVectors( Angles );
				Grenade.ShootTimed( this, Origin + (globals.Forward * 17f) - (globals.Right * 27f) + (globals.Up * 6f), Vector3.Zero, 3f );
				break;

			case AnimEventBurst1:
			{
				Shoot();

				if ( (Weapons & MaleAssassinWeaponFlag.Mp5) != 0 )
				{
					// the first round of the three round burst plays the sound and puts a sound in the world sound list.
					Sound.Emit(
						this,
						SoundChannel.Weapon,
						Server.RandomLong( 0, 1 ) != 0 ? "hgrunt/gr_mgun1.wav" : "hgrunt/gr_mgun2.wav",
						1f,
						Server.AttenuationNormal );
				}
				else
				{
					Sound.Emit( this, SoundChannel.Weapon, "weapons/sniper_fire.wav", 1f, Server.AttenuationNormal );
				}

				SoundEnt.InsertSound( WorldSound.Combat, Origin, 384, 0.3f );
				break;
			}

			case AnimEventBurst2:
			case AnimEventBurst3:
				Shoot();
				break;

			case AnimEventKick:
				if ( Kick() is { } hurt )
				{
					// SOUND HERE!
					globals.MakeVectors( Angles );

					hurt.PunchAngle = hurt.PunchAngle with { x = 15f };
					hurt.Velocity = hurt.Velocity + (globals.Forward * 100f) + (globals.Up * 50f);
					hurt.TakeDamage( this, this, HalfLifeDll.SkillData.MassassinDmgKick, DamageClub );
				}

				break;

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

		SetModel( "models/massn.mdl" );
		SetSize( HumanHullMin, HumanHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorRed;
		Effects = 0;
		Health = HalfLifeDll.SkillData.MassassinHealth;
		FieldOfView = 0.2f; // indicates the width of this monster's forward view cone ( as a dotproduct result )
		MonsterState = MonsterState.None;
		_nextGrenadeCheck = Server.Globals.Time + 1f;
		_nextPainTime = Server.Globals.Time;
		_sentence = SentenceNone;

		Capability = CapabilitySquad | CapabilityTurnHead | CapabilityDoorsGroup;

		EnemyEluded = false;
		_firstEncounter = true; // this is true when the grunt spawns, because he hasn't encountered an enemy yet.

		HackedGunPos = new Vector3( 0f, 0f, 55f );

		if ( Weapons == 0 )
		{
			// initialize to original values
			Weapons = MaleAssassinWeaponFlag.Mp5 | MaleAssassinWeaponFlag.HandGrenade;
		}

		if ( _assassinHead == MaleAssassinHead.Random )
		{
			_assassinHead = Server.RandomLong( MaleAssassinHead.White, MaleAssassinHead.ThermalVision );
		}

		int weaponModel;

		if ( (Weapons & MaleAssassinWeaponFlag.Mp5) != 0 )
		{
			weaponModel = MaleAssassinWeapon.Mp5;
			_clipSize = Mp5ClipSize;
		}
		else if ( (Weapons & MaleAssassinWeaponFlag.SniperRifle) != 0 )
		{
			weaponModel = MaleAssassinWeapon.SniperRifle;
			_clipSize = SniperClipSize;
		}
		else
		{
			weaponModel = MaleAssassinWeapon.None;
			_clipSize = 0;
		}

		SetBodygroup( MaleAssassinBodygroup.Heads, _assassinHead );
		SetBodygroup( MaleAssassinBodygroup.Weapons, weaponModel );

		AmmoLoaded = _clipSize;

		_lastShot = Server.Globals.Time;

		Skin = 0;

		_standingGround = _standGroundRange != 0f;

		TalkMonster.TalkWaitTime = 0f;

		MonsterInit();
	}

	//=========================================================
	// Precache - precaches all resources this monster needs
	//=========================================================
	public override void Precache()
	{
		Server.PrecacheModel( "models/massn.mdl" );

		Server.PrecacheSound( "hgrunt/gr_mgun1.wav" );
		Server.PrecacheSound( "hgrunt/gr_mgun2.wav" );

		Server.PrecacheSound( "hgrunt/gr_die1.wav" );
		Server.PrecacheSound( "hgrunt/gr_die2.wav" );
		Server.PrecacheSound( "hgrunt/gr_die3.wav" );

		Server.PrecacheSound( "hgrunt/gr_reload1.wav" );

		Server.PrecacheSound( "weapons/glauncher.wav" );

		Server.PrecacheSound( "weapons/sbarrel1.wav" );

		Server.PrecacheSound( "zombie/claw_miss2.wav" ); // because we use the basemonster SWIPE animation event

		// get voice pitch
		if ( Server.RandomLong( 0, 1 ) != 0 )
			_voicePitch = 109 + Server.RandomLong( 0, 7 );
		else
			_voicePitch = 100;

		_brassShell = Server.PrecacheModel( "models/shell.mdl" ); // brass shell
	}

	//=========================================================
	// start task
	//=========================================================
	public override void StartTask( Task task )
	{
		TaskStatus = TaskState.Running;

		switch ( task.Id )
		{
			case MaleAssassinTask.CheckFire:
				if ( !NoFriendlyFire() )
					SetConditions( ConditionNoFire );

				TaskComplete();
				break;

			case MaleAssassinTask.SpeakSentence:
				// Assassins don't talk
				// SpeakSentence();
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

			case MaleAssassinTask.FaceTossDir:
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

	//=========================================================
	// RunTask
	//=========================================================
	public override void RunTask( Task task )
	{
		if ( task.Id != MaleAssassinTask.FaceTossDir )
		{
			base.RunTask( task );
			return;
		}

		// project a point along the toss vector and turn to face that point.
		MakeIdealYaw( Origin + (_tossVelocity * 64f) );
		ChangeYaw( (int)YawSpeed );

		if ( FacingIdeal() )
			TaskStatus = TaskState.Complete;
	}

	//=========================================================
	// PainSound
	//=========================================================
	public override void PainSound()
	{
	}

	//=========================================================
	// DeathSound
	//=========================================================
	public override void DeathSound()
	{
		switch ( Server.RandomLong( 0, 2 ) )
		{
			case 0:
				Sound.Emit( this, SoundChannel.Voice, "hgrunt/gr_die1.wav", 1f, Server.AttenuationIdle );
				break;
			case 1:
				Sound.Emit( this, SoundChannel.Voice, "hgrunt/gr_die2.wav", 1f, Server.AttenuationIdle );
				break;
			case 2:
				Sound.Emit( this, SoundChannel.Voice, "hgrunt/gr_die3.wav", 1f, Server.AttenuationIdle );
				break;
		}
	}

	//=========================================================
	// SetActivity
	//=========================================================
	public override void SetActivity( Activity activity )
	{
		int sequence;

		switch ( activity )
		{
			case Activity.RangeAttack1:
				// grunt is either shooting standing or shooting crouched
				// Sniper uses the same set
				sequence = LookupSequence( _standing ? "standing_mp5" : "crouching_mp5" );
				break;

			case Activity.RangeAttack2:
				// grunt is going to a secondary long range attack. This may be a thrown
				// grenade or fired grenade, we must determine which and pick proper sequence
				sequence = LookupSequence( (Weapons & MaleAssassinWeaponFlag.HandGrenade) != 0 ? "throwgrenade" : "launchgrenade" );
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

		Activity = activity; // Go ahead and set this so it doesn't keep trying when the anim is not present

		// Set to the desired anim, or default anim if the desired is not present
		if ( sequence > Animation.ActivityNotAvailable )
		{
			if ( Sequence != sequence || !SequenceLoops )
				Frame = 0f;

			Sequence = sequence; // Set to the reset anim (if it's there)
			ResetSequenceInfo();
			SetYawSpeed();
		}
		else
		{
			// Not available try to get default anim
			Util.Alert( AlertType.Console, $"{ClassName} has no sequence for act:{(int)activity}\n" );
			Sequence = 0; // Set to the reset anim (if it's there)
		}
	}

	private Schedule GetCombatSchedule()
	{
		// dead enemy
		if ( HasConditions( ConditionEnemyDead ) )
		{
			// call base class, all code to handle dead enemies is centralized there.
			return base.GetSchedule();
		}

		// new enemy
		if ( HasConditions( ConditionNewEnemy ) )
		{
			if ( InSquad )
			{
				MySquadLeader().EnemyEluded = false;

				if ( !IsLeader )
				{
					return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
				}

				if ( HasConditions( ConditionCanRangeAttack1 ) )
					return GetScheduleOfType( MaleAssassinSchedule.Suppress );

				return GetScheduleOfType( MaleAssassinSchedule.EstablishLineOfFire );
			}
		}
		// no ammo
		else if ( HasConditions( ConditionNoAmmoLoaded ) )
		{
			return GetScheduleOfType( MaleAssassinSchedule.CoverAndReload );
		}
		// damaged just a little
		else if ( HasConditions( ConditionLightDamage ) )
		{
			// if hurt:
			// 90% chance of taking cover
			// 10% chance of flinch.
			var percent = Server.RandomLong( 0, 99 );

			if ( percent <= 90 && EnemyEntity is not null )
			{
				// only try to take cover if we actually have an enemy!
				return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
			}

			return GetScheduleOfType( ScheduleType.SmallFlinch );
		}
		// can kick
		else if ( HasConditions( ConditionCanMeleeAttack1 ) )
		{
			return GetScheduleOfType( ScheduleType.MeleeAttack1 );
		}
		// can grenade launch
		else if ( (Weapons & MaleAssassinWeaponFlag.GrenadeLauncher) != 0 && HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
		{
			// shoot a grenade if you can
			return GetScheduleOfType( ScheduleType.RangeAttack2 );
		}
		// can shoot
		else if ( HasConditions( ConditionCanRangeAttack1 ) )
		{
			if ( InSquad && MySquadLeader().EnemyEluded && !HasConditions( ConditionEnemyFacingMe ) )
			{
				// if the enemy has eluded the squad and a squad member has just located the enemy
				// and the enemy does not see the squad member, issue a call to the squad to waste a
				// little time and give the player a chance to turn.
				MySquadLeader().EnemyEluded = false;
				return GetScheduleOfType( MaleAssassinSchedule.FoundEnemy );
			}

			if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
			{
				// try to take an available ENGAGE slot
				return GetScheduleOfType( ScheduleType.RangeAttack1 );
			}

			if ( HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
			{
				// throw a grenade if can and no engage slots are available
				return GetScheduleOfType( ScheduleType.RangeAttack2 );
			}

			// hide!
			return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );
		}
		// can't see enemy
		else if ( HasConditions( ConditionEnemyOccluded ) )
		{
			if ( HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
				return GetScheduleOfType( ScheduleType.RangeAttack2 );

			if ( OccupySlot( SquadSlot.HumanGruntEngage ) )
			{
				//!!!KELLY - grunt cannot see the enemy and has just decided to
				// charge the enemy's position.
				if ( OkToSpeak() ) // && RANDOM_LONG(0,1)
				{
					//SENTENCEG_PlayRndSz( ENT(pev), "HG_CHARGE", MASSASSIN_SENTENCE_VOLUME, GRUNT_ATTN, 0, m_voicePitch);
					_sentence = SentenceCharge;
					//JustSpoke();
				}

				return GetScheduleOfType( MaleAssassinSchedule.EstablishLineOfFire );
			}

			return GetScheduleOfType( ScheduleType.Standoff );
		}

		if ( HasConditions( ConditionSeeEnemy ) && !HasConditions( ConditionCanRangeAttack1 ) )
			return GetScheduleOfType( MaleAssassinSchedule.EstablishLineOfFire );

		// no special cases here, call the base class
		return base.GetSchedule();
	}

	//=========================================================
	// Get Schedule!
	//=========================================================
	public override Schedule GetSchedule()
	{
		// clear old sentence
		_sentence = SentenceNone;

		// flying? If PRONE, barnacle has me. If not, it's assumed I am rapelling.
		if ( MoveType == MoveType.Fly && MonsterState != MonsterState.Prone )
		{
			if ( (EntityFlags & EntityFlags.OnGround) == EntityFlags.OnGround )
			{
				// just landed
				MoveType = MoveType.Step;
				return GetScheduleOfType( MaleAssassinSchedule.RepelLand );
			}

			// repel down a rope,
			return GetScheduleOfType( MonsterState == MonsterState.Combat ? MaleAssassinSchedule.RepelAttack : MaleAssassinSchedule.Repel );
		}

		// grunts place HIGH priority on running away from danger sounds.
		if ( HasConditions( ConditionHearSound ) && BestSound() is { } sound && (sound.Type & WorldSound.Danger) != 0 )
			return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );

		if ( MonsterState == MonsterState.Combat )
			return GetCombatSchedule();

		// no special cases here, call the base class
		return base.GetSchedule();
	}

	private void SlowRepel()
	{
		if ( Velocity.z > -128f )
			Velocity = Velocity with { z = Velocity.z - 32f };
	}

	//=========================================================
	// GetScheduleOfType
	//=========================================================
	public override Schedule GetScheduleOfType( int type )
	{
		switch ( type )
		{
			case ScheduleType.TakeCoverFromEnemy:
				if ( InSquad )
				{
					if ( HalfLifeDll.SkillLevel == SkillData.Hard && HasConditions( ConditionCanRangeAttack2 ) && OccupySlot( SquadSlot.HumanGruntGrenade ) )
						return MaleAssassinAi.AssassinTossGrenadeCover;

					return MaleAssassinAi.AssassinTakeCover;
				}

				return Server.RandomLong( 0, 1 ) != 0 ? MaleAssassinAi.AssassinTakeCover : MaleAssassinAi.AssassinGrenadeCover;

			case ScheduleType.TakeCoverFromBestSound:
				return MaleAssassinAi.AssassinTakeCoverFromBestSound;

			case MaleAssassinSchedule.TakeCoverFailed:
				if ( HasConditions( ConditionCanRangeAttack1 ) && OccupySlot( SquadSlot.HumanGruntEngage ) )
					return GetScheduleOfType( ScheduleType.RangeAttack1 );

				return GetScheduleOfType( ScheduleType.Fail );

			case MaleAssassinSchedule.ElofFail:
				// human grunt is unable to move to a position that allows him to attack the enemy.
				return GetScheduleOfType( ScheduleType.TakeCoverFromEnemy );

			case MaleAssassinSchedule.EstablishLineOfFire:
				return MaleAssassinAi.AssassinEstablishLineOfFire;

			case ScheduleType.RangeAttack1:
				// randomly stand or crouch
				if ( Server.RandomLong( 0, 9 ) == 0 )
					_standing = Server.RandomLong( 0, 1 ) != 0;

				return _standing ? MaleAssassinAi.AssassinRangeAttack1B : MaleAssassinAi.AssassinRangeAttack1A;

			case ScheduleType.RangeAttack2:
				return MaleAssassinAi.AssassinRangeAttack2;

			case ScheduleType.CombatFace:
				return MaleAssassinAi.AssassinCombatFace;

			case MaleAssassinSchedule.WaitFaceEnemy:
				return MaleAssassinAi.AssassinWaitInCover;

			case MaleAssassinSchedule.Sweep:
				return MaleAssassinAi.AssassinSweep;

			case MaleAssassinSchedule.CoverAndReload:
				return MaleAssassinAi.AssassinHideReload;

			case MaleAssassinSchedule.FoundEnemy:
				return MaleAssassinAi.AssassinFoundEnemy;

			case ScheduleType.VictoryDance:
				if ( InSquad && !IsLeader )
					return MaleAssassinAi.AssassinFail;

				return MaleAssassinAi.AssassinVictoryDance;

			case MaleAssassinSchedule.Suppress:
				if ( EnemyEntity is { IsPlayer: true } && _firstEncounter )
				{
					_firstEncounter = false; // after first encounter, leader won't issue handsigns anymore when he has a new enemy
					return MaleAssassinAi.AssassinSignalSuppress;
				}

				return MaleAssassinAi.AssassinSuppress;

			case ScheduleType.Fail:
				if ( EnemyEntity is not null )
				{
					// grunt has an enemy, so pick a different default fail schedule most likely to help recover.
					return MaleAssassinAi.AssassinCombatFail;
				}

				return MaleAssassinAi.AssassinFail;

			case MaleAssassinSchedule.Repel:
				SlowRepel();
				return MaleAssassinAi.AssassinRepel;

			case MaleAssassinSchedule.RepelAttack:
				SlowRepel();
				return MaleAssassinAi.AssassinRepelAttack;

			case MaleAssassinSchedule.RepelLand:
				return MaleAssassinAi.AssassinRepelLand;

			default:
				return base.GetScheduleOfType( type );
		}
	}

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			_assassinHead = Util.Atoi( value );
			return true;
		}

		if ( key == "standgroundrange" )
		{
			_standGroundRange = Util.Atof( value );
			return true;
		}

		return base.KeyValue( key, value );
	}
}

//=========================================================
// AssassinRepel - when triggered, spawns a monster_male_assassin
// repelling down a line.
//=========================================================
[LinkEntityToClass( "monster_assassin_repel" )]
public class AssassinRepel : BaseMonster
{
	private int _spriteTexture; // Don't save, precache

	public override void Spawn()
	{
		Precache();
		Solid = Solid.Not;

		SetUse( RepelUse );
	}

	public override void Precache()
	{
		Util.PrecacheOther( "monster_male_assassin" );
		_spriteTexture = Server.PrecacheModel( "sprites/rope.spr" );
	}

	public void RepelUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		var trace = Util.TraceLine( Origin, Origin + new Vector3( 0f, 0f, -4096f ), DontIgnoreMonsters, this );

		if ( Create( "monster_male_assassin", Origin, Angles, null ) is not BaseMonster grunt )
			return;

		grunt.MoveType = MoveType.Fly;
		grunt.Velocity = new Vector3( 0f, 0f, Server.RandomFloat( -196f, -128f ) );
		grunt.SetActivity( Activity.Glide );
		// UNDONE: position?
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

//=========================================================
// DEAD MALE ASSASSIN PROP
//=========================================================
[LinkEntityToClass( "monster_massassin_dead" )]
public class DeadMaleAssassin : DeadProp
{
	protected override string DeadModel => "models/massn.mdl";
	protected override string[] Poses => ["deadstomach", "deadside", "deadsitting"];
	protected override int DeadClassify => ClassHumanMilitary;

	protected override void ConfigureDead()
	{
		// map old bodies onto new bodies
		switch ( Body )
		{
			case 0: // Grunt with Gun
				Body = 0;
				Skin = 0;
				SetBodygroup( MaleAssassinBodygroup.Heads, MaleAssassinHead.White );
				SetBodygroup( MaleAssassinBodygroup.Weapons, MaleAssassinWeapon.Mp5 );
				break;

			case 1: // Commander with Gun
				Body = 0;
				Skin = 0;
				SetBodygroup( MaleAssassinBodygroup.Heads, MaleAssassinHead.ThermalVision );
				SetBodygroup( MaleAssassinBodygroup.Weapons, MaleAssassinWeapon.Mp5 );
				break;

			case 2: // Grunt no Gun
				Body = 0;
				Skin = 0;
				SetBodygroup( MaleAssassinBodygroup.Heads, MaleAssassinHead.Black );
				SetBodygroup( MaleAssassinBodygroup.Weapons, MaleAssassinWeapon.None );
				break;

			case 3: // Commander no Gun
				Body = 0;
				Skin = 0;
				SetBodygroup( MaleAssassinBodygroup.Heads, MaleAssassinHead.ThermalVision );
				SetBodygroup( MaleAssassinBodygroup.Weapons, MaleAssassinWeapon.None );
				break;
		}
	}
}
