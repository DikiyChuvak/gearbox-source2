using System;
using GoldSrc;

namespace HalfLife;

public static class GonomeTask
{
	public const int GetPathToEnemyCorpse = TaskId.LastCommon + 1;
}

[SkipHotload]
public static class GonomeAi
{
	// The SDK names this schedule "BabyVoltigoreVictoryDance" (it is a copy of the Baby Voltigore schedule).
	public static readonly Schedule VictoryDance = new( "BabyVoltigoreVictoryDance",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		WorldSound.None,
		new( TaskId.StopMoving ),
		new( TaskId.SetFailSchedule, ScheduleType.IdleStand ),
		new( TaskId.Wait, 0.2f ),
		new( GonomeTask.GetPathToEnemyCorpse ),
		new( TaskId.WalkPath ),
		new( TaskId.WaitForMovement ),
		new( TaskId.FaceEnemy ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ),
		new( TaskId.PlaySequence, (float)Activity.VictoryDance ) );

	public static readonly Schedule[] List =
	[
		VictoryDance
	];
}

[LinkEntityToClass( "gonomeguts" )]
public class COFGonomeGuts : BaseEntity
{
	[Save( FieldType.Integer )]
	private int _maxFrame;

	public override void Spawn()
	{
		MoveType = MoveType.Fly;
		ClassName = "gonomeguts";

		Solid = Solid.BBox;
		RenderMode = RenderMode.TransAlpha;
		RenderAmt = 255f;

		SetModel( "sprites/bigspit.spr" );

		// The SDK source assigns rendercolor.x three times (typo for x/y/z).
		// The resulting effective color is (128, 0, 0) in non-German and (0, 0, 0) in German.
		if ( HalfLifeDll.Language == HalfLifeDll.LanguageGerman )
			RenderColor = new Vector3( 0f, 0f, 0f );
		else
			RenderColor = new Vector3( 128f, 0f, 0f );

		Frame = 0f;
		Scale = 0.5f;

		SetSize( Vector3.Zero, Vector3.Zero );

		_maxFrame = Server.ModelFrames( ModelIndex ) - 1;
	}

	public override void Touch( BaseEntity other )
	{
		// splat sound
		var pitch = (int)Server.RandomFloat( 90f, 110f );

		Sound.EmitDyn( this, SoundChannel.Voice, "bullchicken/bc_acid1.wav", 1f, Server.AttenuationNormal, 0, pitch );

		switch ( Server.RandomLong( 0, 1 ) )
		{
			case 0:
				Sound.EmitDyn( this, SoundChannel.Weapon, "bullchicken/bc_spithit1.wav", 1f, Server.AttenuationNormal, 0, pitch );
				break;
			case 1:
				Sound.EmitDyn( this, SoundChannel.Weapon, "bullchicken/bc_spithit2.wav", 1f, Server.AttenuationNormal, 0, pitch );
				break;
		}

		if ( other.DamageMode == DamageNo )
		{
			// make a splat on the wall
			var trace = Util.TraceLine( Origin, Origin + (Velocity * 10f), DontIgnoreMonsters, this );
			Util.BloodDecalTrace( trace, BloodColorRed );
			Util.BloodDrips( trace.EndPos, trace.PlaneNormal, BloodColorRed, 35 );
		}
		else
		{
			other.TakeDamage( this, this, HalfLifeDll.SkillData.GonomeDmgGuts, DamageGeneric );
		}

		SetThink( SubRemove );
		NextThink = Server.Globals.Time;
	}

	public void Animate()
	{
		NextThink = (float)(Server.Globals.Time + 0.1);

		if ( Frame++ != 0f )
		{
			if ( Frame > _maxFrame )
				Frame = 0f;
		}
	}

	public static void Shoot( BaseEntity owner, Vector3 start, Vector3 velocity )
	{
		var guts = owner.Server.CreateEntity<COFGonomeGuts>();
		guts.Spawn();

		guts.SetOrigin( start );
		guts.Velocity = velocity;
		guts.Owner = owner;

		if ( guts._maxFrame > 0 )
		{
			guts.SetThink( guts.Animate );
			guts.NextThink = (float)(guts.Server.Globals.Time + 0.1);
		}
	}

	public static COFGonomeGuts GonomeGutsCreate( Vector3 origin )
	{
		var guts = Server.Current.CreateEntity<COFGonomeGuts>();
		guts.Spawn();

		guts.Origin = origin;

		return guts;
	}

	public void Launch( BaseEntity owner, Vector3 start, Vector3 velocity )
	{
		SetOrigin( start );
		Velocity = velocity;
		Owner = owner;

		SetThink( Animate );
		NextThink = (float)(Server.Globals.Time + 0.1);
	}
}

[LinkEntityToClass( "monster_gonome" )]
public class COFGonome : BaseMonster
{
	private const int AnimEventAttackRight = 0x01;
	private const int AnimEventAttackLeft = 0x02;
	private const int AnimEventAttackGutsGrab = 0x03;
	private const int AnimEventAttackGutsThrow = 4;
	private const int AnimEventAttackBiteFirst = 19;
	private const int AnimEventAttackBiteSecond = 20;
	private const int AnimEventAttackBiteThird = 21;
	private const int AnimEventAttackBiteFinish = 22;

	private const float FlinchDelay = 2f;

	private static readonly string[] AttackHitSounds = ["zombie/claw_strike1.wav", "zombie/claw_strike2.wav", "zombie/claw_strike3.wav"];
	private static readonly string[] AttackMissSounds = ["zombie/claw_miss1.wav", "zombie/claw_miss2.wav"];
	private static readonly string[] IdleSounds = ["gonome/gonome_idle1.wav", "gonome/gonome_idle2.wav", "gonome/gonome_idle3.wav"];
	private static readonly string[] AlertSounds = ["zombie/zo_alert10.wav", "zombie/zo_alert20.wav", "zombie/zo_alert30.wav"];
	private static readonly string[] PainSounds = ["gonome/gonome_pain1.wav", "gonome/gonome_pain2.wav", "gonome/gonome_pain3.wav", "gonome/gonome_pain4.wav"];

	[Save( FieldType.Time )]
	private float _nextFlinch;
	[Save( FieldType.Time )]
	private float _nextThrowTime;

	// The SDK left m_pGonomeGuts unsaved (with a TODO to make it an EHANDLE); it is saved here as an EHANDLE.
	[Save( FieldType.EHandle )]
	private BaseEntity _gonomeGuts;
	[Save( FieldType.EHandle )]
	private BaseEntity _playerLocked;

	private COFGonomeGuts GonomeGuts => _gonomeGuts is not null && _gonomeGuts.IsValid() ? _gonomeGuts as COFGonomeGuts : null;

	private Player LockedPlayer => _playerLocked is not null && _playerLocked.IsValid() ? _playerLocked as Player : null;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, GonomeAi.List ) ?? base.ScheduleFromName( name );

	public override int Classify() => ClassAlienMonster;

	public override void SetYawSpeed() => YawSpeed = 120f;

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		// Take 15% damage from bullets
		if ( damageType == DamageBullet )
		{
			var direction = Util.Normalize( Origin - ((inflictor.AbsMin + inflictor.AbsMax) * 0.5f) );
			var force = DamageForce( damage );
			Velocity += direction * force;
			damage *= 0.15f;
		}

		// HACK HACK -- until we fix this.
		if ( IsAlive )
			PainSound();

		return base.TakeDamage( inflictor, attacker, damage, damageType );
	}

	public override void PainSound()
	{
		var pitch = 95 + Server.RandomLong( 0, 9 );

		if ( Server.RandomLong( 0, 5 ) < 2 )
			Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( PainSounds ), 1.0f, Server.AttenuationNormal, 0, pitch );
	}

	public override void AlertSound()
	{
		var pitch = 95 + Server.RandomLong( 0, 9 );

		Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( AlertSounds ), 1.0f, Server.AttenuationNormal, 0, pitch );
	}

	public override void IdleSound()
	{
		var pitch = 100 + Server.RandomLong( -5, 5 );

		// Play a random idle sound
		Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( IdleSounds ), 1.0f, Server.AttenuationNormal, 0, pitch );
	}

	private void Slash( float punchRoll, float pushDirection )
	{
		var skill = HalfLifeDll.SkillData;

		if ( CheckTraceHullAttack( 70f, (int)skill.GonomeDmgOneSlash, DamageSlash ) is { } hurt )
		{
			if ( (hurt.EntityFlags & (EntityFlags.Monster | EntityFlags.Client)) != 0 )
			{
				hurt.PunchAngle = hurt.PunchAngle with { z = punchRoll, x = 5f };
				hurt.Velocity += Server.Globals.Right * pushDirection;
			}

			Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackHitSounds ), 1.0f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );
		}
		else
		{
			Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackMissSounds ), 1.0f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );
		}
	}

	private void Bite()
	{
		var skill = HalfLifeDll.SkillData;

		if ( CheckTraceHullAttack( 70f, (int)skill.GonomeDmgOneBite, DamageSlash ) is { } hurt )
		{
			if ( (hurt.EntityFlags & (EntityFlags.Monster | EntityFlags.Client)) != 0 )
			{
				hurt.PunchAngle = hurt.PunchAngle with { x = 9f };
				hurt.Velocity += Server.Globals.Forward * 25f;
			}

			Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackHitSounds ), 1.0f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );
		}
		else
		{
			Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( AttackMissSounds ), 1.0f, Server.AttenuationNormal, 0, 100 + Server.RandomLong( -5, 5 ) );
		}
	}

	private void LockEnemyForBite()
	{
		var enemy = EnemyEntity;

		if ( enemy is null || MathLib.Length( Origin - enemy.Origin ) < 48f )
		{
			// Unfreeze previous player if they were locked.
			var previousPlayer = LockedPlayer;
			_playerLocked = null;

			if ( previousPlayer is not null && previousPlayer.IsAlive )
				previousPlayer.EnableControl( true );

			if ( enemy is Player enemyPlayer && enemyPlayer.IsAlive )
			{
				enemyPlayer.EnableControl( false );
				_playerLocked = enemyPlayer;
			}
		}
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		switch ( monsterEvent.Event )
		{
			case AnimEventAttackRight:
				Slash( -9f, -25f );
				break;

			case AnimEventAttackLeft:
				Slash( 9f, 25f );
				break;

			case AnimEventAttackGutsGrab:
				{
					// Only if we still have an enemy at this point
					if ( EnemyEntity is { } enemy )
					{
						var gutsPosition = Server.GetAttachment( this, 0 );

						var guts = GonomeGuts;

						if ( guts is null )
						{
							guts = COFGonomeGuts.GonomeGutsCreate( gutsPosition );
							_gonomeGuts = guts;
						}

						// Attach to hand for throwing
						guts.Skin = Index;
						guts.Body = 1;
						guts.AimEntity = this;
						guts.MoveType = MoveType.Follow;

						var direction = Util.Normalize( enemy.Origin + enemy.ViewOffset - gutsPosition );
						direction += new Vector3(
							Server.RandomFloat( -0.05f, 0.05f ),
							Server.RandomFloat( -0.05f, 0.05f ),
							Server.RandomFloat( -0.05f, 0f ) );

						Util.BloodDrips( gutsPosition, direction, BloodColorRed, 35 );
					}

					break;
				}

			case AnimEventAttackGutsThrow:
				{
					// Note: this check wasn't in the original. If an enemy dies during gut throw windup, this can be null and crash
					if ( EnemyEntity is { } enemy )
					{
						var gutsPosition = Server.GetAttachment( this, 0 );

						Server.Globals.MakeVectors( Angles );

						var guts = GonomeGuts;

						if ( guts is null )
						{
							guts = COFGonomeGuts.GonomeGutsCreate( gutsPosition );
							_gonomeGuts = guts;
						}

						var direction = Util.Normalize( enemy.Origin + enemy.ViewOffset - gutsPosition );
						direction += new Vector3(
							Server.RandomFloat( -0.05f, 0.05f ),
							Server.RandomFloat( -0.05f, 0.05f ),
							Server.RandomFloat( -0.05f, 0f ) );

						Util.BloodDrips( gutsPosition, direction, BloodColorRed, 35 );

						// Detach from owner
						guts.Skin = 0;
						guts.Body = 0;
						guts.AimEntity = null;
						guts.MoveType = MoveType.Fly;

						guts.Launch( this, gutsPosition, direction * 900f );
					}
					else
					{
						GonomeGuts?.Remove();
					}

					_gonomeGuts = null;
					break;
				}

			case AnimEventAttackBiteFirst:
			case AnimEventAttackBiteSecond:
			case AnimEventAttackBiteThird:
				LockEnemyForBite();
				Bite();
				break;

			case AnimEventAttackBiteFinish:
				{
					var lockedPlayer = LockedPlayer;

					if ( lockedPlayer is not null && lockedPlayer.IsAlive )
						lockedPlayer.EnableControl( true );

					_playerLocked = null;

					Bite();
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

		SetModel( "models/gonome.mdl" );
		SetSize( HumanHullMin, HumanHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorGreen;
		Health = HalfLifeDll.SkillData.GonomeHealth;
		ViewOffset = ViewVector; // position of the eyes relative to monster's origin.
		FieldOfView = 0.5f; // indicates the width of this monster's forward view cone ( as a dotproduct result )
		MonsterState = MonsterState.None;
		Capability = CapabilityDoorsGroup;

		_nextThrowTime = Server.Globals.Time;
		_gonomeGuts = null;
		_playerLocked = null;

		MonsterInit();
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/gonome.mdl" );
		Server.PrecacheModel( "sprites/bigspit.spr" );

		PrecacheSounds( AttackHitSounds );
		PrecacheSounds( AttackMissSounds );
		PrecacheSounds( IdleSounds );
		PrecacheSounds( AlertSounds );
		PrecacheSounds( PainSounds );

		Server.PrecacheSound( "gonome/gonome_death2.wav" );
		Server.PrecacheSound( "gonome/gonome_death3.wav" );
		Server.PrecacheSound( "gonome/gonome_death4.wav" );

		Server.PrecacheSound( "gonome/gonome_jumpattack.wav" );

		Server.PrecacheSound( "gonome/gonome_melee1.wav" );
		Server.PrecacheSound( "gonome/gonome_melee2.wav" );

		Server.PrecacheSound( "gonome/gonome_run.wav" );
		Server.PrecacheSound( "gonome/gonome_eat.wav" );

		Server.PrecacheSound( "bullchicken/bc_acid1.wav" );
		Server.PrecacheSound( "bullchicken/bc_spithit1.wav" );
		Server.PrecacheSound( "bullchicken/bc_spithit2.wav" );
	}

	public override int IgnoreConditions()
	{
		var ignore = base.IgnoreConditions();

		if ( Activity == Activity.RangeAttack1 )
		{
			ignore |= ConditionLightDamage | ConditionHeavyDamage | ConditionEnemyTooFar | ConditionEnemyOccluded;
		}
		else if ( Activity == Activity.MeleeAttack1 )
		{
			// The SDK checks ACT_MELEE_ATTACK1 twice (likely meant ACT_MELEE_ATTACK2 for the second check); kept as written.
			if ( _nextFlinch >= Server.Globals.Time )
				ignore |= ConditionLightDamage | ConditionHeavyDamage;
		}

		if ( Activity is Activity.SmallFlinch or Activity.BigFlinch )
		{
			if ( _nextFlinch < Server.Globals.Time )
				_nextFlinch = Server.Globals.Time + FlinchDelay;
		}

		return ignore;
	}

	public override bool CheckMeleeAttack1( float dot, float distance )
	{
		if ( distance <= 64.0f && dot >= 0.7f && EnemyEntity is { } enemy )
			return (enemy.EntityFlags & EntityFlags.OnGround) != 0;

		return false;
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		if ( distance < 256.0f )
			return false;

		if ( IsMoving && distance >= 512.0f )
			return false;

		if ( distance > 64.0f && distance <= 784.0f && dot >= 0.5f && Server.Globals.Time >= _nextThrowTime )
		{
			if ( EnemyEntity is not { } enemy || Math.Abs( Origin.z - enemy.Origin.z ) <= 256.0f )
			{
				if ( IsMoving )
					_nextThrowTime = Server.Globals.Time + 5.0f;
				else
					_nextThrowTime = Server.Globals.Time + 0.5f;

				return true;
			}
		}

		return false;
	}

	public override bool CheckRangeAttack2( float dot, float distance ) => false;

	public override Schedule GetScheduleOfType( int type )
	{
		if ( type == ScheduleType.VictoryDance )
			return GonomeAi.VictoryDance;

		return base.GetScheduleOfType( type );
	}

	public override void Killed( BaseEntity attacker, int gib )
	{
		if ( GonomeGuts is { } guts )
		{
			guts.Remove();
			_gonomeGuts = null;
		}

		if ( LockedPlayer is { } player )
		{
			if ( player.IsAlive )
				player.EnableControl( true );

			_playerLocked = null;
		}

		base.Killed( attacker, gib );
	}

	public override void StartTask( Task task )
	{
		switch ( task.Id )
		{
			case GonomeTask.GetPathToEnemyCorpse:
				{
					if ( GonomeGuts is { } guts )
					{
						guts.Remove();
						_gonomeGuts = null;
					}

					Server.Globals.MakeVectors( Angles );

					if ( BuildRoute( EnemyLastKnownPosition - (Server.Globals.Forward * 64f), MoveFlag.ToLocation, null ) )
					{
						TaskComplete();
					}
					else
					{
						Util.Alert( AlertType.AiConsole, "GonomeGetPathToEnemyCorpse failed!!\n" );
						TaskFail();
					}

					break;
				}

			default:
				base.StartTask( task );
				break;
		}
	}

	public override void SetActivity( Activity newActivity )
	{
		var sequence = Animation.ActivityNotAvailable;

		if ( newActivity != Activity.RangeAttack1 && GonomeGuts is { } heldGuts )
		{
			heldGuts.Remove();
			_gonomeGuts = null;
		}

		if ( LockedPlayer is { } lockedPlayer && newActivity != Activity.MeleeAttack1 )
		{
			if ( lockedPlayer.IsAlive )
				lockedPlayer.EnableControl( true );

			_playerLocked = null;
		}

		switch ( newActivity )
		{
			case Activity.MeleeAttack1:
				if ( EnemyEntity is { } enemy )
				{
					if ( MathLib.Length2D( Origin - enemy.Origin ) >= 48f )
						sequence = LookupSequence( "attack1" );
					else
						sequence = LookupSequence( "attack2" );
				}
				else
				{
					sequence = LookupActivity( (int)Activity.MeleeAttack1 );
				}

				break;

			case Activity.Run:
				if ( EnemyEntity is { } runEnemy )
				{
					if ( MathLib.Length( Origin - runEnemy.Origin ) <= 512f )
						sequence = LookupSequence( "runshort" );
					else
						sequence = LookupSequence( "runlong" );
				}
				else
				{
					sequence = LookupActivity( (int)Activity.Run );
				}

				break;

			default:
				sequence = LookupActivity( (int)newActivity );
				break;
		}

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
			Util.Alert( AlertType.Console, $"{ClassName} has no sequence for act:{(int)newActivity}\n" );
			Sequence = 0; // Set to the reset anim (if it's there)
		}

		Activity = newActivity; // Go ahead and set this so it doesn't keep trying when the anim is not present
		IdealActivity = newActivity;
	}
}
