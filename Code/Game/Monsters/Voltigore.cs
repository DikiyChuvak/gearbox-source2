using System;
using GoldSrc;

namespace HalfLife;

public static class VoltigoreSchedule
{
	public const int ThreatDisplay = ScheduleType.LastCommon + 1;
}

public static class VoltigoreTask
{
	public const int GetPathToEnemyCorpse = TaskId.LastCommon + 1;
}

[SkipHotload]
public static class VoltigoreAi
{
	public static readonly Schedule VoltigoreFail = new( "Voltigore Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule VoltigoreCombatFail = new( "Voltigore Combat Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule VoltigoreStandoff = new( "Voltigore Standoff",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionSeeEnemy | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 2f ) );

	public static readonly Schedule VoltigoreRangeAttack1 = new( "Voltigore Range Attack1",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionHearSound,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.RangeAttack1NoTurn ),
		new( TaskId.Wait, 0.5f ) );

	public static readonly Schedule VoltigoreTakeCoverFromEnemy = new( "VoltigoreTakeCoverFromEnemy",
		BaseMonster.ConditionNewEnemy,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.Wait, 0.2f ),
		new( TaskId.FindCoverFromEnemy ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.FaceEnemy ) );

	public static readonly Schedule VoltigoreVictoryDance = new( "VoltigoreVictoryDance",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, VoltigoreSchedule.ThreatDisplay ),
		new( TaskId.Wait, 0.2f ),
		new( VoltigoreTask.GetPathToEnemyCorpse ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.Crouch ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.Stand ),
		new( TaskId.PlaySequence, (float)Activity.ThreatDisplay ),
		new( TaskId.PlaySequence, (float)Activity.Crouch ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.Stand ) );

	public static readonly Schedule VoltigoreThreatDisplay = new( "VoltigoreThreatDisplay",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		WorldSound.Player | WorldSound.Combat | WorldSound.World,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.ThreatDisplay ) );

	public static readonly Schedule[] List =
	[
		VoltigoreFail,
		VoltigoreCombatFail,
		VoltigoreStandoff,
		VoltigoreRangeAttack1,
		VoltigoreTakeCoverFromEnemy,
		VoltigoreVictoryDance,
		VoltigoreThreatDisplay
	];
}

public static class BabyVoltigoreSchedule
{
	public const int ThreatDisplay = ScheduleType.LastCommon + 1;
}

public static class BabyVoltigoreTask
{
	public const int GetPathToEnemyCorpse = TaskId.LastCommon + 1;
}

[SkipHotload]
public static class BabyVoltigoreAi
{
	public static readonly Schedule BabyVoltigoreFail = new( "BabyVoltigore Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.Wait, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule BabyVoltigoreCombatFail = new( "BabyVoltigore Combat Fail",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 2f ),
		new( TaskId.WaitPvs ) );

	public static readonly Schedule BabyVoltigoreStandoff = new( "BabyVoltigore Standoff",
		BaseMonster.ConditionCanRangeAttack1 | BaseMonster.ConditionCanMeleeAttack1 | BaseMonster.ConditionSeeEnemy | BaseMonster.ConditionNewEnemy | BaseMonster.ConditionHearSound,
		WorldSound.Danger,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.WaitFaceEnemy, 2f ) );

	public static readonly Schedule BabyVoltigoreRangeAttack1 = new( "BabyVoltigore Range Attack1",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionEnemyDead | BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionHearSound | BaseMonster.ConditionHeavyDamage,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.RangeAttack1NoTurn ),
		new( TaskId.Wait, 0.5f ) );

	public static readonly Schedule BabyVoltigoreTakeCoverFromEnemy = new( "BabyVoltigoreTakeCoverFromEnemy",
		BaseMonster.ConditionNewEnemy,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.Wait, 0.2f ),
		new( TaskId.FindCoverFromEnemy ),
		new( TaskId.RunPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.Remember, BaseMonster.MemoryInCover ),
		new( TaskId.FaceEnemy ) );

	public static readonly Schedule BabyVoltigoreVictoryDance = new( "BabyVoltigoreVictoryDance",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, BabyVoltigoreSchedule.ThreatDisplay ),
		new( TaskId.Wait, 0.2f ),
		new( BabyVoltigoreTask.GetPathToEnemyCorpse ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.Crouch ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.Stand ),
		new( TaskId.PlaySequence, (float)Activity.ThreatDisplay ),
		new( TaskId.PlaySequence, (float)Activity.Crouch ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.Stand ) );

	public static readonly Schedule BabyVoltigoreThreatDisplay = new( "BabyVoltigoreThreatDisplay",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		WorldSound.Player | WorldSound.Combat | WorldSound.World,
		new( TaskId.StopMoving ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.ThreatDisplay ) );

	public static readonly Schedule[] List =
	[
		BabyVoltigoreFail,
		BabyVoltigoreCombatFail,
		BabyVoltigoreStandoff,
		BabyVoltigoreRangeAttack1,
		BabyVoltigoreTakeCoverFromEnemy,
		BabyVoltigoreVictoryDance,
		BabyVoltigoreThreatDisplay
	];
}

[LinkEntityToClass( "charged_bolt" )]
public class COFChargedBolt : BaseEntity
{
	private const int BeamCount = 8;

	[Save( FieldType.Integer )]
	private int _showerSparks;
	[Save( FieldType.ClassPtr )]
	private readonly Beam[] _beams = new Beam[BeamCount];
	[Save( FieldType.Integer )]
	private int _beamCount;
	[Save( FieldType.ClassPtr )]
	private BaseAnimating _attachEnt;
	[Save( FieldType.Integer )]
	private int _attachIdx;

	public override int Classify() => ClassNone;

	public override void Precache()
	{
		PrecacheModel( "sprites/blueflare2.spr" );
		PrecacheModel( "sprites/lgtning.spr" );
		_showerSparks = PrecacheModel( "sprites/spark1.spr" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Fly;
		Solid = Solid.BBox;
		Gravity = 0.5f;

		SetModel( "sprites/blueflare2.spr" );
		SetOrigin( Origin );
		SetSize( Vector3.Zero, Vector3.Zero );

		RenderMode = RenderMode.TransAdd;
		RenderAmt = 255f;
		Scale = 0.75f;

		InitBeams();
	}

	public void InitBeams()
	{
		for ( var i = 0; i < _beams.Length; i++ )
			_beams[i] = null;

		_beamCount = 0;
		Skin = 0;
	}

	public void ClearBeams()
	{
		for ( var i = 0; i < _beams.Length; i++ )
		{
			if ( _beams[i] is null )
				continue;

			_beams[i].Remove();
			_beams[i] = null;
		}

		_beamCount = 0;
		Skin = 0;
	}

	public void ShutdownChargedBolt()
	{
		ClearBeams();
		Remove();
	}

	public static COFChargedBolt ChargedBoltCreate()
	{
		var bolt = Server.Current.CreateEntity<COFChargedBolt>();

		bolt.ClassName = "charged_bolt";
		bolt.Spawn();

		return bolt;
	}

	public void LaunchChargedBolt( Vector3 aim, Edict owner, int speed, int acceleration )
	{
		Angles = aim;
		Owner = owner;
		Velocity = aim * speed;
		Speed = speed;

		SetTouch( ChargedBoltTouch );
		SetThink( FlyThink );

		NextThink = (float)(Server.Globals.Time + 0.15);
	}

	public void SetAttachment( BaseAnimating attachEnt, int attachIdx )
	{
		_attachIdx = attachIdx;
		_attachEnt = attachEnt;

		var origin = Server.GetAttachment( attachEnt, attachIdx );
		SetOrigin( origin );

		SetThink( AttachThink );
		NextThink = (float)(Server.Globals.Time + 0.05);
	}

	public void ArmBeam( int side )
	{
		var globals = Server.Globals;
		var distance = 1f;

		if ( _beamCount >= BeamCount )
			_beamCount = 0;

		Util.MakeAimVectors( Angles, globals );

		var source = Origin + (globals.Up * 36f) + (globals.Right * (side * 16f)) + (globals.Forward * 32f);
		var trace = default( Trace );

		for ( var i = 0; i < 3; i++ )
		{
			var aim = (globals.Right * (side * Server.RandomFloat( 0f, 1f ))) + (globals.Up * Server.RandomFloat( -1f, 1f ));
			var candidate = Util.TraceLine( source, source + (aim * 512f), DontIgnoreMonsters, this );

			if ( distance > candidate.Fraction )
			{
				trace = candidate;
				distance = candidate.Fraction;
			}
		}

		// Couldn't find anything close enough
		if ( distance == 1f )
			return;

		var beam = _beams[_beamCount];

		if ( beam is null )
			_beams[_beamCount] = beam = Beam.BeamCreate( Server, "sprites/lgtning.spr", 30 );

		if ( beam is null )
			return;

		if ( trace.Ent is BaseEntity hit && hit.DamageMode != DamageNo )
		{
			beam.EntsInit( Index, hit.Index );
			beam.SetColor( 255, 16, 255 );
			beam.SetBrightness( 255 );
			beam.SetNoise( 20 );
		}
		else
		{
			beam.PointEntInit( trace.EndPos, Index );
			beam.SetColor( 180, 16, 255 );
			beam.SetBrightness( 255 );
			beam.SetNoise( 80 );
		}

		_beamCount++;
	}

	public void AttachThink()
	{
		if ( _attachEnt is null || !_attachEnt.IsValid() )
		{
			Remove();
			return;
		}

		var origin = Server.GetAttachment( _attachEnt, _attachIdx );
		SetOrigin( origin );

		NextThink = (float)(Server.Globals.Time + 0.05);
	}

	public void FlyThink()
	{
		ArmBeam( -1 );
		ArmBeam( 1 );

		NextThink = (float)(Server.Globals.Time + 0.05);
	}

	public void ChargedBoltTouch( BaseEntity other )
	{
		SetTouch( null );
		SetThink( null );

		if ( other.DamageMode == DamageNo )
		{
			if ( other.ClassName == "worldspawn" )
			{
				var trace = Util.TraceLine( Origin, Origin + (Velocity * 10f), DontIgnoreMonsters, this );
				Util.DecalTrace( trace, Decals.Scorch1 + Server.RandomLong( 0, 1 ) );
			}
		}
		else
		{
			Combat.ClearMultiDamage();
			other.TakeDamage( this, this, HalfLifeDll.SkillData.VoltigoreDmgBeam, DamageAlwaysGib | DamageShock );
		}

		Velocity = Vector3.Zero;

		var owner = Owner as BaseEntity;

		// Null out the owner to avoid issues with radius damage
		Owner = null;

		Combat.ClearMultiDamage();

		Combat.RadiusDamage( Origin, this, owner, HalfLifeDll.SkillData.VoltigoreDmgBeam, 128f, ClassNone, DamageAlwaysGib | DamageShock );

		SetThink( ShutdownChargedBolt );
		NextThink = (float)(Server.Globals.Time + 0.5);
	}
}

[LinkEntityToClass( "monster_alien_voltigore" )]
public class COFVoltigore : SquadMonster
{
	private const int AnimEventBolt1 = 1;
	private const int AnimEventBolt2 = 2;
	private const int AnimEventBolt3 = 3;
	private const int AnimEventBolt4 = 4;
	private const int AnimEventBolt5 = 5;
	private const int AnimEventPunch = 6;
	private const int AnimEventBite = 7;
	private const int AnimEventLeftPunch = 12;
	private const int AnimEventRightPunch = 13;

	private const float VoltigoreMeleeDist = 128f;
	private const int BeamCount = 8;
	private const int GermanGibCount = 4;
	private const int VoltigoreGibCount = 12;

	private static readonly int[] VoltigoreGibLimits = [1, 1, 1, 1, 2, 1, 2, 1, 2];

	private static readonly string[] AttackHitSounds =
	[
		"zombie/claw_strike1.wav",
		"zombie/claw_strike2.wav",
		"zombie/claw_strike3.wav"
	];

	private static readonly string[] AttackMissSounds =
	[
		"zombie/claw_miss1.wav",
		"zombie/claw_miss2.wav"
	];

	private static readonly string[] PainSounds =
	[
		"voltigore/voltigore_pain1.wav",
		"voltigore/voltigore_pain2.wav",
		"voltigore/voltigore_pain3.wav",
		"voltigore/voltigore_pain4.wav"
	];

	private static readonly string[] AlertSounds =
	[
		"voltigore/voltigore_alert1.wav",
		"voltigore/voltigore_alert2.wav",
		"voltigore/voltigore_alert3.wav"
	];

	[Save( FieldType.ClassPtr )]
	private readonly Beam[] _beams = new Beam[BeamCount];
	[Save( FieldType.Integer )]
	private int _beamCount;
	[Save( FieldType.Time )]
	private float _nextBeamAttackCheck;
	[Save( FieldType.Time )]
	private float _nextPainTime;
	[Save( FieldType.Time )]
	private float _nextSpeakTime;
	[Save( FieldType.Time )]
	private float _nextWordTime;
	[Save( FieldType.Integer )]
	private int _lastWord;
	[Save( FieldType.EHandle )]
	private BaseEntity _chargedBolt;
	[Save( FieldType.Integer )]
	private int _voltigoreGibs;
	[Save( FieldType.Boolean )]
	private bool _deathCharge;
	[Save( FieldType.Time )]
	private float _deathStartTime;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, VoltigoreAi.List ) ?? base.ScheduleFromName( name );

	public override void SetObjectCollisionBox()
	{
		AbsMin = Origin + new Vector3( -80f, -80f, 0f );
		AbsMax = Origin + new Vector3( 80f, 80f, 90f );
	}

	public override int Relationship( BaseEntity target )
	{
		if ( target.ClassName == "monster_human_grunt" )
			return RelationshipNemesis;

		return base.Relationship( target );
	}

	public override int SoundMask()
	{
		return WorldSound.World | WorldSound.Combat | WorldSound.Player | WorldSound.Danger;
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		// Ignore shock damage since we have a shock based attack
		if ( (damageType & DamageShock) == 0 )
		{
			ForceBone = trace.HitBone;
			Combat.SpawnBlood( trace.EndPos, BloodColor, damage );
			TraceBleed( damage, direction, trace, damageType );
			Combat.AddMultiDamage( attacker, this, damage, damageType );
		}
	}

	public void StopTalking()
	{
		_nextWordTime = _nextSpeakTime = (float)(Server.Globals.Time + 10 + Server.RandomLong( 0, 10 ));
	}

	public bool ShouldSpeak()
	{
		if ( _nextSpeakTime > Server.Globals.Time )
			return false;

		if ( (SpawnFlags & SpawnFlagGag) != 0 && MonsterState != MonsterState.Combat )
		{
			_nextSpeakTime = Server.Globals.Time + 3f;
			return false;
		}

		return true;
	}

	public override void AlertSound()
	{
		StopTalking();

		Sound.Emit( this, SoundChannel.Voice, RandomSound( AlertSounds ), 1f, Server.AttenuationNormal );
	}

	public override void PainSound()
	{
		if ( _nextPainTime > Server.Globals.Time )
			return;

		_nextPainTime = Server.Globals.Time + 0.6f;

		StopTalking();

		Sound.Emit( this, SoundChannel.Voice, RandomSound( PainSounds ), 1f, Server.AttenuationNormal );
	}

	public override int Classify() => ClassAlienMilitary;

	public override void SetYawSpeed()
	{
		YawSpeed = Activity is Activity.TurnLeft or Activity.TurnRight ? 80f : 70f;
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case AnimEventBolt1:
			case AnimEventBolt2:
			case AnimEventBolt3:
			case AnimEventBolt4:
			case AnimEventBolt5:
				{
					if ( _chargedBolt.IsValid() && _chargedBolt is COFChargedBolt bolt )
					{
						var globals = Server.Globals;

						globals.MakeVectors( Angles );

						var shootPosition = Origin + (globals.Forward * 50f) + (globals.Up * 32f);
						var direction = ShootAtEnemy( shootPosition );

						Util.TraceLine( shootPosition, shootPosition + (direction * 1024f), DontIgnoreMonsters, this );

						bolt.LaunchChargedBolt( direction, this, 1000, 10 );

						// We no longer have to manage the bolt now
						_chargedBolt = null;

						ClearBeams();
					}

					break;
				}

			case AnimEventLeftPunch:
				{
					if ( CheckTraceHullAttack( VoltigoreMeleeDist, (int)HalfLifeDll.SkillData.VoltigoreDmgPunch, DamageClub ) is { } hurt )
					{
						hurt.PunchAngle = hurt.PunchAngle with { y = -25f, x = 8f };

						// OK to use gpGlobals without calling MakeVectors, cause CheckTraceHullAttack called it above.
						if ( hurt.IsPlayer )
							hurt.Velocity += Server.Globals.Right * 250f;

						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackHitSounds ), 1f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );

						Combat.SpawnBlood( Server.GetAttachment( this, 0 ), hurt.BloodColor, 25f );
					}
					else
					{
						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackMissSounds ), 1f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );
					}

					break;
				}

			case AnimEventRightPunch:
				{
					if ( CheckTraceHullAttack( VoltigoreMeleeDist, (int)HalfLifeDll.SkillData.VoltigoreDmgPunch, DamageClub ) is { } hurt )
					{
						hurt.PunchAngle = hurt.PunchAngle with { y = 25f, x = 8f };

						if ( hurt.IsPlayer )
							hurt.Velocity += Server.Globals.Right * -250f;

						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackHitSounds ), 1f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );

						Combat.SpawnBlood( Server.GetAttachment( this, 0 ), hurt.BloodColor, 25f );
					}
					else
					{
						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackMissSounds ), 1f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );
					}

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

		SetModel( "models/voltigore.mdl" );
		SetSize( new Vector3( -80f, -80f, 0f ), new Vector3( 80f, 80f, 90f ) );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorGreen;
		Effects = 0;
		Health = HalfLifeDll.SkillData.VoltigoreHealth;
		FieldOfView = 0.2f;
		MonsterState = MonsterState.None;
		Capability = 0;
		Capability |= CapabilitySquad | CapabilityTurnHead;

		HackedGunPos = new Vector3( 24f, 64f, 48f );

		_nextSpeakTime = _nextWordTime = (float)(Server.Globals.Time + 10 + Server.RandomLong( 0, 10));

		_nextBeamAttackCheck = Server.Globals.Time;
		_deathCharge = false;
		_deathStartTime = Server.Globals.Time;

		MonsterInit();
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/voltigore.mdl" );

		PrecacheSounds( AttackHitSounds );
		PrecacheSounds( AttackMissSounds );
		PrecacheSounds( PainSounds );
		PrecacheSounds( AlertSounds );

		Server.PrecacheSound( "voltigore/voltigore_attack_melee1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_attack_melee2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_attack_shock.wav" );

		Server.PrecacheSound( "voltigore/voltigore_communicate1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_communicate2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_communicate3.wav" );

		Server.PrecacheSound( "voltigore/voltigore_die1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_die2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_die3.wav" );

		Server.PrecacheSound( "voltigore/voltigore_footstep1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_footstep2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_footstep3.wav" );

		Server.PrecacheSound( "voltigore/voltigore_run_grunt1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_run_grunt2.wav" );

		Server.PrecacheSound( "hassault/hw_shoot1.wav" );

		Server.PrecacheSound( "debris/beamstart2.wav" );

		Util.PrecacheOther( "charged_bolt" );

		_voltigoreGibs = PrecacheModel( "models/vgibs.mdl" );
	}

	public override bool CanCheckAttacks() => !HasConditions( ConditionEnemyTooFar );

	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		return HasConditions( ConditionSeeEnemy ) && distance <= VoltigoreMeleeDist && dot >= 0.6f && EnemyEntity is not null;
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( IsMoving && distance >= 512f )
			return false;

		if ( distance >= VoltigoreMeleeDist && distance <= 1024f && dot >= 0.5f && Server.Globals.Time >= _nextBeamAttackCheck )
		{
			if ( EnemyEntity is not { } enemy )
				return false;

			// verify that a shot fired from the gun will hit the enemy before the world.
			Server.Globals.MakeVectors( Angles );

			var armPosition = Server.GetAttachment( this, 0 );
			var trace = Util.TraceLine( armPosition, enemy.BodyTarget( armPosition ), DontIgnoreMonsters, this );

			if ( trace.Fraction == 1f || trace.Ent == enemy )
			{
				_nextBeamAttackCheck = Server.Globals.Time + Server.RandomFloat( 20f, 30f );
				return true;
			}

			_nextBeamAttackCheck = Server.Globals.Time + 0.2f; // don't check for half second if this check wasn't successful
		}

		return false;
	}

	public override void StartTask( Task task )
	{
		switch ( task.Id )
		{
			case VoltigoreTask.GetPathToEnemyCorpse:
				{
					ClearBeams();

					Server.Globals.MakeVectors( Angles );

					if ( BuildRoute( EnemyLastKnownPosition - (Server.Globals.Forward * 50f), MoveFlag.ToLocation, null ) )
					{
						TaskComplete();
					}
					else
					{
						Util.Alert( AlertType.AiConsole, "VoltigoreGetPathToEnemyCorpse failed!!\n" );
						TaskFail();
					}

					break;
				}

			case TaskId.Die:
				SetThink( CallDeathGibThink );
				base.StartTask( task );
				break;

			case TaskId.RangeAttack1NoTurn:
				{
					ClearBeams();

					var globals = Server.Globals;

					globals.MakeVectors( Angles );

					var converge = Origin + (globals.Forward * 50f) + (globals.Up * 32f);

					for ( var i = 0; i < 3; i++ )
					{
						var beam = Beam.BeamCreate( Server, "sprites/lgtning.spr", 50 );
						_beams[_beamCount] = beam;

						if ( beam is null )
							return;

						beam.PointEntInit( converge, Index );
						beam.SetEndAttachment( i + 1 );
						beam.SetColor( 180, 16, 255 );
						beam.SetBrightness( 255 );
						beam.SetNoise( 20 );

						_beamCount++;
					}

					_chargedBolt = COFChargedBolt.ChargedBoltCreate();

					if ( _chargedBolt is not null )
						Server.SetOrigin( _chargedBolt, converge );

					Sound.EmitAmbient( this, Origin, "debris/beamstart2.wav", 0.5f, Server.AttenuationNormal, 0, Server.RandomLong( 140, 160 ) );
					base.StartTask( task );

					break;
				}

			default:
				ClearBeams();
				base.StartTask( task );
				break;
		}
	}

	public override void RunTask( Task task )
	{
		switch ( task.Id )
		{
			case TaskId.Die:
				{
					if ( SequenceFinished )
					{
						if ( Frame >= 255f )
						{
							DeadFlag = DeadDead;
							FrameRate = 0f;

							// Flatten the bounding box so players can step on it
							if ( BBoxFlat() )
								SetSize( Mins, new Vector3( Maxs.x, Maxs.y, Mins.z + 1f ) );
							else
								SetSize( new Vector3( -4f, -4f, 0f ), new Vector3( 4f, 4f, 1f ) );

							if ( ShouldFadeOnDeath() )
								SubStartFadeOut();
							else
								SoundEnt.InsertSound( WorldSound.Carcass, Origin, 384, 30f );
						}
					}

					break;
				}

			default:
				base.RunTask( task );
				break;
		}
	}

	public override Schedule GetSchedule()
	{
		if ( HasConditions( ConditionHearSound ) && BestSound() is { } sound && (sound.Type & WorldSound.Danger) != 0 )
			return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );

		if ( MonsterState != MonsterState.Combat )
			return base.GetSchedule();

		if ( HasConditions( ConditionEnemyDead ) )
			return GetBaseSchedule();

		if ( HasConditions( ConditionNewEnemy ) )
			return GetScheduleOfType( ScheduleType.WakeAngry );

		if ( HasConditions( ConditionCanMeleeAttack1 ) )
			return GetScheduleOfType( ScheduleType.MeleeAttack1 );

		if ( HasConditions( ConditionHeavyDamage ) )
			return GetScheduleOfType( ScheduleType.SmallFlinch );

		if ( HasConditions( ConditionCanRangeAttack1 ) )
			return GetScheduleOfType( ScheduleType.RangeAttack1 );

		if ( OccupySlot( SquadSlot.AlienGruntChase ) )
			return GetScheduleOfType( ScheduleType.ChaseEnemy );

		return GetScheduleOfType( ScheduleType.Standoff );
	}

	public override Schedule GetScheduleOfType( int type )
	{
		return type switch
		{
			ScheduleType.TakeCoverFromEnemy => VoltigoreAi.VoltigoreTakeCoverFromEnemy,
			ScheduleType.RangeAttack1 => HasConditions( ConditionSeeEnemy ) ? VoltigoreAi.VoltigoreRangeAttack1 : VoltigoreAi.VoltigoreCombatFail,
			ScheduleType.ChaseEnemyFailed => VoltigoreAi.VoltigoreRangeAttack1,
			VoltigoreSchedule.ThreatDisplay => VoltigoreAi.VoltigoreThreatDisplay,
			ScheduleType.Standoff => VoltigoreAi.VoltigoreStandoff,
			ScheduleType.VictoryDance => VoltigoreAi.VoltigoreVictoryDance,
			ScheduleType.Fail => EnemyEntity is not null ? VoltigoreAi.VoltigoreCombatFail : VoltigoreAi.VoltigoreFail,
			_ => base.GetScheduleOfType( type )
		};
	}

	public void ClearBeams()
	{
		for ( var i = 0; i < _beams.Length; i++ )
		{
			if ( _beams[i] is null )
				continue;

			_beams[i].Remove();
			_beams[i] = null;
		}

		_beamCount = 0;

		Skin = 0;

		if ( _chargedBolt.IsValid() )
			_chargedBolt.Remove();

		_chargedBolt = null;
	}

	public void CallDeathGibThink() => DeathGibThink();

	public virtual void DeathGibThink()
	{
		NextThink = (float)(Server.Globals.Time + 0.1);
		DispatchAnimEvents( 0.1f );
		StudioFrameAdvance( 0.0f );

		if ( SequenceFinished )
		{
			GibMonster();
		}
		else
		{
			for ( var i = 0; i < 2; i++ )
			{
				var side = i == 0 ? -1 : 1;
				var globals = Server.Globals;

				Util.MakeAimVectors( Angles, globals );

				var trace = default( Trace );
				var source = Origin + (globals.Forward * 32f) + (globals.Right * (side * 16f)) + (globals.Up * 36f);
				var closest = 1f;

				// Do 3 ray traces and use the closest one to make a beam
				for ( var ray = 0; ray < 3; ray++ )
				{
					var aim = (globals.Right * (side * Server.RandomFloat( 0f, 1f ))) + (globals.Up * Server.RandomFloat( -1f, 1f ));
					var candidate = Util.TraceLine( source, source + (aim * 512f), DontIgnoreMonsters, this );

					if ( candidate.Fraction < closest )
					{
						trace = candidate;
						closest = candidate.Fraction;
					}
				}

				// No nearby objects found
				if ( closest == 1f )
					return;

				var beam = Beam.BeamCreate( Server, "sprites/lgtning.spr", 30 );

				if ( beam is null )
					return;

				if ( trace.Ent is BaseEntity hit && hit.DamageMode != DamageNo )
				{
					beam.PointEntInit( Origin + new Vector3( 0f, 0f, 32f ), hit.Index );
					beam.SetColor( 180, 16, 255 );
					beam.SetBrightness( 255 );
					beam.SetNoise( 128 );
				}
				else
				{
					beam.PointsInit( trace.EndPos, Origin + new Vector3( 0f, 0f, 32f ) );
					beam.SetColor( 180, 16, 255 );
					beam.SetBrightness( 255 );
					beam.SetNoise( 192 );
				}

				beam.SetThink( beam.SubRemove );
				beam.NextThink = (float)(Server.Globals.Time + 0.6);
			}

			Combat.ClearMultiDamage();

			Combat.RadiusDamage( Origin, this, this, HalfLifeDll.SkillData.VoltigoreDmgBeam, 160f, ClassNone, DamageAlwaysGib | DamageShock );
		}
	}

	public override void GibMonster()
	{
		Sound.Emit( this, SoundChannel.Weapon, "common/bodysplat.wav", 1f, Server.AttenuationNormal );

		RenderFx = RenderFx.Explode;
		RenderColor = new Vector3( 255f, 0f, 0f );
		FrameRate = 0f;

		// don't remove players!
		SetThink( SubRemove );
		NextThink = (float)(Server.Globals.Time + 0.15);

		// Note: the original didn't have the violence check
		if ( Cvar.GetFloat( "violence_agibs" ) != 0f )
			SpawnVoltigoreGibs( VoltigoreGibCount );
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		ClearBeams();

		base.Killed( attacker, gib );
	}

	private void SpawnVoltigoreGibs( int count )
	{
		var limitTracking = new int[VoltigoreGibLimits.Length];
		var currentBody = 0;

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
				gib.Spawn( "models/vgibs.mdl" );

				if ( limitTracking[currentBody] >= VoltigoreGibLimits[currentBody] )
					currentBody++;

				if ( currentBody >= VoltigoreGibLimits.Length )
					currentBody = VoltigoreGibLimits.Length - 1;

				gib.Body = currentBody;

				limitTracking[currentBody]++;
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

			gib.AVelocity = new Vector3( Server.RandomFloat( 100f, 200f ), Server.RandomFloat( 100f, 300f ), gib.AVelocity.z );

			// copy owner's blood color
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
}

[LinkEntityToClass( "monster_alien_babyvoltigore" )]
public class COFBabyVoltigore : SquadMonster
{
	private const int AnimEventLeftFoot = 10;
	private const int AnimEventRightFoot = 11;
	private const int AnimEventLeftPunch = 12;
	private const int AnimEventRightPunch = 13;
	private const int AnimEventRun = 14;

	private const float BabyVoltigoreMeleeDist = 64f;
	private const int MaxBeams = 8;

	private static int _babyVoltigoreMuzzleFlash;

	private static readonly string[] AttackHitSounds =
	[
		"zombie/claw_strike1.wav",
		"zombie/claw_strike2.wav",
		"zombie/claw_strike3.wav"
	];

	private static readonly string[] AttackMissSounds =
	[
		"zombie/claw_miss1.wav",
		"zombie/claw_miss2.wav"
	];

	private static readonly string[] AttackSounds =
	[
		"voltigore/voltigore_attack_melee1.wav",
		"voltigore/voltigore_attack_melee2.wav"
	];

	private static readonly string[] PainSounds =
	[
		"voltigore/voltigore_pain1.wav",
		"voltigore/voltigore_pain2.wav",
		"voltigore/voltigore_pain3.wav",
		"voltigore/voltigore_pain4.wav"
	];

	private static readonly string[] AlertSounds =
	[
		"voltigore/voltigore_alert1.wav",
		"voltigore/voltigore_alert2.wav",
		"voltigore/voltigore_alert3.wav"
	];

	[Save( FieldType.ClassPtr )]
	private readonly Beam[] _beams = new Beam[MaxBeams];
	[Save( FieldType.Integer )]
	private int _beamCount;
	[Save( FieldType.Time )]
	private float _nextBeamAttackCheck;
	[Save( FieldType.Time )]
	private float _nextPainTime;
	[Save( FieldType.Time )]
	private float _nextSpeakTime;
	[Save( FieldType.Time )]
	private float _nextWordTime;
	[Save( FieldType.Integer )]
	private int _lastWord;
	[Save( FieldType.Integer )]
	private int _babyVoltigoreGibs;
	[Save( FieldType.Boolean )]
	private bool _deathCharge;
	[Save( FieldType.Time )]
	private float _deathStartTime;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, BabyVoltigoreAi.List ) ?? base.ScheduleFromName( name );

	public override void SetObjectCollisionBox()
	{
		AbsMin = Origin + new Vector3( -16f, -16f, 0f );
		AbsMax = Origin + new Vector3( 16f, 16f, 32f );
	}

	public override int Relationship( BaseEntity target )
	{
		if ( target.ClassName == "monster_human_grunt" )
			return RelationshipNemesis;

		return base.Relationship( target );
	}

	public override int SoundMask()
	{
		return WorldSound.World | WorldSound.Combat | WorldSound.Player | WorldSound.Danger;
	}

	public override void TraceAttack( BaseEntity attacker, float damage, Vector3 direction, in Trace trace, int damageType )
	{
		// Ignore shock damage since we have a shock based attack
		if ( (damageType & DamageShock) != 0 )
			return;

		ForceBone = trace.HitBone;

		if ( trace.HitGroup == 10 && (damageType & (DamageBullet | DamageSlash | DamageClub)) != 0 )
		{
			// hit armor
			if ( DamageTime != Server.Globals.Time || Server.RandomLong( 0, 10 ) < 1 )
			{
				Util.Ricochet( trace.EndPos, Server.RandomFloat( 1f, 2f ) );
				DamageTime = Server.Globals.Time;
			}

			if ( Server.RandomLong( 0, 1 ) == 0 )
			{
				var tracerDirection = direction;

				tracerDirection.x += Server.RandomFloat( -0.3f, 0.3f );
				tracerDirection.y += Server.RandomFloat( -0.3f, 0.3f );
				tracerDirection.z += Server.RandomFloat( -0.3f, 0.3f );

				tracerDirection *= -512f;

				Server.MessageBegin( MessageDest.Pvs, Server.TempEntityMessage, trace.EndPos );
				Server.WriteByte( TempEntity.Tracer );
				Server.WriteCoord( trace.EndPos.x );
				Server.WriteCoord( trace.EndPos.y );
				Server.WriteCoord( trace.EndPos.z );

				Server.WriteCoord( tracerDirection.x );
				Server.WriteCoord( tracerDirection.y );
				Server.WriteCoord( tracerDirection.z );
				Server.MessageEnd();
			}

			damage -= 20f;

			if ( damage <= 0f )
				damage = 0.1f; // don't hurt the monster much, but allow bits_COND_LIGHT_DAMAGE to be generated
		}
		else
		{
			Combat.SpawnBlood( trace.EndPos, BloodColor, damage );
			TraceBleed( damage, direction, trace, damageType );
		}

		Combat.AddMultiDamage( attacker, this, damage, damageType );
	}

	public void StopTalking()
	{
		_nextWordTime = _nextSpeakTime = (float)(Server.Globals.Time + 10 + Server.RandomLong( 0, 10 ));
	}

	public bool ShouldSpeak()
	{
		if ( _nextSpeakTime > Server.Globals.Time )
			return false;

		if ( (SpawnFlags & SpawnFlagGag) != 0 && MonsterState != MonsterState.Combat )
		{
			_nextSpeakTime = Server.Globals.Time + 3f;
			return false;
		}

		return true;
	}

	public override void AlertSound()
	{
		StopTalking();

		Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( AlertSounds ), 1f, Server.AttenuationNormal, 0, 180 );
	}

	public void AttackSound()
	{
		StopTalking();

		Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( AttackSounds ), 1f, Server.AttenuationNormal, 0, 180 );
	}

	public override void PainSound()
	{
		if ( _nextPainTime > Server.Globals.Time )
			return;

		_nextPainTime = Server.Globals.Time + 0.6f;

		StopTalking();

		Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( PainSounds ), 1f, Server.AttenuationNormal, 0, 180 );
	}

	public override int Classify() => ClassAlienMilitary;

	public override void SetYawSpeed()
	{
		YawSpeed = Activity is Activity.TurnLeft or Activity.TurnRight ? 80f : 70f;
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case AnimEventLeftFoot:
			case AnimEventRightFoot:
				switch ( Server.RandomLong( 0, 2 ) )
				{
					case 0:
						Sound.EmitDyn( this, SoundChannel.Body, "voltigore/voltigore_footstep1.wav", 1f, Server.AttenuationIdle, 0, 130 );
						break;

					case 1:
						Sound.EmitDyn( this, SoundChannel.Body, "voltigore/voltigore_footstep2.wav", 1f, Server.AttenuationIdle, 0, 130 );
						break;

					case 2:
						Sound.EmitDyn( this, SoundChannel.Body, "voltigore/voltigore_footstep3.wav", 1f, Server.AttenuationIdle, 0, 130 );
						break;
				}

				break;

			case AnimEventLeftPunch:
				{
					if ( BabyCheckTraceHullAttack( BabyVoltigoreMeleeDist, (int)HalfLifeDll.SkillData.BabyVoltigoreDmgPunch, DamageClub ) is { } hurt )
					{
						hurt.PunchAngle = hurt.PunchAngle with { y = -25f, x = 8f };

						if ( hurt.IsPlayer )
							hurt.Velocity += Server.Globals.Right * 250f;

						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackHitSounds ), 1f, Server.AttenuationIdle, 0, 130 );

						Combat.SpawnBlood( Server.GetAttachment( this, 0 ), hurt.BloodColor, 25f );
					}
					else
					{
						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackMissSounds ), 1f, Server.AttenuationIdle, 0, 130 );
					}

					break;
				}

			case AnimEventRightPunch:
				{
					if ( BabyCheckTraceHullAttack( BabyVoltigoreMeleeDist, (int)HalfLifeDll.SkillData.BabyVoltigoreDmgPunch, DamageClub ) is { } hurt )
					{
						hurt.PunchAngle = hurt.PunchAngle with { y = 25f, x = 8f };

						if ( hurt.IsPlayer )
							hurt.Velocity += Server.Globals.Right * -250f;

						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackHitSounds ), 1f, Server.AttenuationIdle, 0, 130 );

						Combat.SpawnBlood( Server.GetAttachment( this, 0 ), hurt.BloodColor, 25f );
					}
					else
					{
						Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackMissSounds ), 1f, Server.AttenuationIdle, 0, 130 );
					}

					break;
				}

			case AnimEventRun:
				switch ( Server.RandomLong( 0, 1 ) )
				{
					case 0:
						Sound.EmitDyn( this, SoundChannel.Voice, "voltigore/voltigore_run_grunt1.wav", 1f, Server.AttenuationNormal, 0, 180 );
						break;

					case 1:
						Sound.EmitDyn( this, SoundChannel.Voice, "voltigore/voltigore_run_grunt2.wav", 1f, Server.AttenuationNormal, 0, 180 );
						break;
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

		SetModel( "models/baby_voltigore.mdl" );
		SetSize( new Vector3( -16f, -16f, 0f ), new Vector3( 16f, 16f, 32f ) );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorGreen;
		Effects = 0;
		Health = HalfLifeDll.SkillData.BabyVoltigoreHealth;
		FieldOfView = 0.2f;
		MonsterState = MonsterState.None;
		Capability = 0;
		Capability |= CapabilitySquad | CapabilityTurnHead;

		HackedGunPos = new Vector3( 24f, 64f, 48f );

		_nextSpeakTime = _nextWordTime = (float)(Server.Globals.Time + 10 + Server.RandomLong( 0, 10 ));

		_nextBeamAttackCheck = Server.Globals.Time;
		_deathCharge = false;
		_deathStartTime = Server.Globals.Time;

		MonsterInit();
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/baby_voltigore.mdl" );

		PrecacheSounds( AttackHitSounds );
		PrecacheSounds( AttackMissSounds );
		PrecacheSounds( PainSounds );
		PrecacheSounds( AlertSounds );
		PrecacheSounds( AttackSounds );

		Server.PrecacheSound( "voltigore/voltigore_attack_shock.wav" );

		Server.PrecacheSound( "voltigore/voltigore_communicate1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_communicate2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_communicate3.wav" );

		Server.PrecacheSound( "voltigore/voltigore_die1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_die2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_die3.wav" );

		Server.PrecacheSound( "voltigore/voltigore_footstep1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_footstep2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_footstep3.wav" );

		Server.PrecacheSound( "voltigore/voltigore_run_grunt1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_run_grunt2.wav" );

		Server.PrecacheSound( "hassault/hw_shoot1.wav" );

		Server.PrecacheSound( "debris/beamstart2.wav" );

		_babyVoltigoreMuzzleFlash = PrecacheModel( "sprites/muz4.spr" );

		Util.PrecacheOther( "charged_bolt" );

		_babyVoltigoreGibs = PrecacheModel( "models/vgibs.mdl" );
	}

	public override bool CanCheckAttacks() => !HasConditions( ConditionEnemyTooFar );

	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		return HasConditions( ConditionSeeEnemy ) && distance <= BabyVoltigoreMeleeDist && dot >= 0.6f && EnemyEntity is not null;
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( IsMoving && distance >= 512f )
			return false;

		if ( distance >= BabyVoltigoreMeleeDist && distance <= 1024f && dot >= 0.5f && Server.Globals.Time >= _nextBeamAttackCheck )
		{
			if ( EnemyEntity is not { } enemy )
				return false;

			// verify that a shot fired from the gun will hit the enemy before the world.
			Server.Globals.MakeVectors( Angles );

			var armPosition = Server.GetAttachment( this, 0 );
			var trace = Util.TraceLine( armPosition, enemy.BodyTarget( armPosition ), DontIgnoreMonsters, this );

			if ( trace.Fraction == 1f || trace.Ent == enemy )
			{
				_nextBeamAttackCheck = Server.Globals.Time + Server.RandomFloat( 20f, 30f );
				return true;
			}

			_nextBeamAttackCheck = Server.Globals.Time + 0.2f; // don't check for half second if this check wasn't successful
		}

		return false;
	}

	public override void StartTask( Task task )
	{
		switch ( task.Id )
		{
			case BabyVoltigoreTask.GetPathToEnemyCorpse:
				{
					ClearBeams();

					Server.Globals.MakeVectors( Angles );

					if ( BuildRoute( EnemyLastKnownPosition - (Server.Globals.Forward * 50f), MoveFlag.ToLocation, null ) )
					{
						TaskComplete();
					}
					else
					{
						Util.Alert( AlertType.AiConsole, "BabyVoltigoreGetPathToEnemyCorpse failed!!\n" );
						TaskFail();
					}

					break;
				}

			case TaskId.RangeAttack1NoTurn:
				{
					ClearBeams();

					var globals = Server.Globals;

					globals.MakeVectors( Angles );

					var converge = Origin + (globals.Forward * 50f) + (globals.Up * 32f);

					for ( var i = 0; i < 3; i++ )
					{
						var beam = Beam.BeamCreate( Server, "sprites/lgtning.spr", 50 );
						_beams[_beamCount] = beam;

						if ( beam is null )
							return;

						beam.PointEntInit( converge, Index );
						beam.SetEndAttachment( i + 1 );
						beam.SetColor( 180, 16, 255 );
						beam.SetBrightness( 255 );
						beam.SetNoise( 20 );

						_beamCount++;
					}

					Sound.EmitAmbient( this, Origin, "debris/beamstart2.wav", 0.5f, Server.AttenuationNormal, 0, Server.RandomLong( 140, 160 ) );
					base.StartTask( task );

					break;
				}

			default:
				ClearBeams();
				base.StartTask( task );
				break;
		}
	}

	public override void RunTask( Task task )
	{
		switch ( task.Id )
		{
			case TaskId.Die:
				{
					if ( SequenceFinished )
					{
						if ( Frame >= 255f )
						{
							DeadFlag = DeadDead;
							FrameRate = 0f;
							SetThink( null );

							// Flatten the bounding box so players can step on it
							if ( BBoxFlat() )
								SetSize( Mins, new Vector3( Maxs.x, Maxs.y, Mins.z + 1f ) );
							else
								SetSize( new Vector3( -4f, -4f, 0f ), new Vector3( 4f, 4f, 1f ) );

							if ( ShouldFadeOnDeath() )
								SubStartFadeOut();
							else
								SoundEnt.InsertSound( WorldSound.Carcass, Origin, 384, 30f );
						}
					}

					break;
				}

			default:
				base.RunTask( task );
				break;
		}
	}

	public override Schedule GetSchedule()
	{
		if ( HasConditions( ConditionHearSound ) && BestSound() is { } sound && (sound.Type & WorldSound.Danger) != 0 )
			return GetScheduleOfType( ScheduleType.TakeCoverFromBestSound );

		if ( MonsterState != MonsterState.Combat )
			return base.GetSchedule();

		if ( HasConditions( ConditionEnemyDead ) )
			return GetBaseSchedule();

		if ( HasConditions( ConditionNewEnemy ) )
			return GetScheduleOfType( ScheduleType.WakeAngry );

		if ( HasConditions( ConditionCanMeleeAttack1 ) )
		{
			AttackSound(); // this is a total hack. Should be part of the schedule
			return GetScheduleOfType( ScheduleType.MeleeAttack1 );
		}

		if ( HasConditions( ConditionHeavyDamage ) )
			return GetScheduleOfType( ScheduleType.SmallFlinch );

		if ( HasConditions( ConditionCanRangeAttack1 ) )
			return GetScheduleOfType( ScheduleType.RangeAttack1 );

		if ( OccupySlot( SquadSlot.AlienGruntChase ) )
			return GetScheduleOfType( ScheduleType.ChaseEnemy );

		return GetScheduleOfType( ScheduleType.Standoff );
	}

	public override Schedule GetScheduleOfType( int type )
	{
		return type switch
		{
			ScheduleType.TakeCoverFromEnemy => BabyVoltigoreAi.BabyVoltigoreTakeCoverFromEnemy,
			ScheduleType.RangeAttack1 => HasConditions( ConditionSeeEnemy ) ? BabyVoltigoreAi.BabyVoltigoreRangeAttack1 : BabyVoltigoreAi.BabyVoltigoreCombatFail,
			ScheduleType.ChaseEnemyFailed => BabyVoltigoreAi.BabyVoltigoreRangeAttack1,
			BabyVoltigoreSchedule.ThreatDisplay => BabyVoltigoreAi.BabyVoltigoreThreatDisplay,
			ScheduleType.Standoff => BabyVoltigoreAi.BabyVoltigoreStandoff,
			ScheduleType.VictoryDance => BabyVoltigoreAi.BabyVoltigoreVictoryDance,
			ScheduleType.Fail => EnemyEntity is not null ? BabyVoltigoreAi.BabyVoltigoreCombatFail : BabyVoltigoreAi.BabyVoltigoreFail,
			_ => base.GetScheduleOfType( type )
		};
	}

	public void ClearBeams()
	{
		for ( var i = 0; i < _beams.Length; i++ )
		{
			if ( _beams[i] is null )
				continue;

			_beams[i].Remove();
			_beams[i] = null;
		}

		_beamCount = 0;

		Skin = 0;
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		ClearBeams();

		base.Killed( attacker, gib );
	}

	private BaseEntity BabyCheckTraceHullAttack( float distance, int damage, int damageType )
	{
		if ( IsPlayer )
			Server.Globals.MakeVectors( Angles );
		else
			Util.MakeAimVectors( Angles, Server.Globals );

		var start = Origin;

		// Don't rescale the Z size for us since we're just a baby
		start.z += Size.z;

		var end = start + (Server.Globals.Forward * distance);
		var trace = Util.TraceHull( start, end, DontIgnoreMonsters, HeadHull, this );

		if ( trace.Ent is BaseEntity entity )
		{
			if ( damage > 0 )
				entity.TakeDamage( this, this, damage, damageType );

			return entity;
		}

		return null;
	}
}
