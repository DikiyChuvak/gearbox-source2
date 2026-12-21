using System;
using GoldSrc;

namespace HalfLife;

[SkipHotload]
public static class ShockRoachAi
{
	public static readonly Schedule RangeAttack1 = new( "HCRangeAttack1",
		BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TaskId.FaceIdeal ),
		new( TaskId.WaitRandom, 0.5f ) );

	public static readonly Schedule RangeAttack1Fast = new( "HCRAFast",
		BaseMonster.ConditionEnemyOccluded | BaseMonster.ConditionNoAmmoLoaded,
		0,
		new( TaskId.StopMoving ),
		new( TaskId.FaceIdeal ),
		new( TaskId.RangeAttack1 ),
		new( TaskId.SetActivity, (float)Activity.Idle ) );

	public static readonly Schedule[] List =
	[
		RangeAttack1,
		RangeAttack1Fast
	];
}

[LinkEntityToClass( "monster_shockroach" )]
public class ShockRoach : BaseMonster
{
	private const int AnimEventJumpAttack = 2;

	private static readonly string[] IdleSounds =
	[
		"shockroach/shock_idle1.wav",
		"shockroach/shock_idle2.wav",
		"shockroach/shock_idle3.wav"
	];

	private static readonly string[] AlertSounds =
	[
		"shockroach/shock_angry.wav"
	];

	private static readonly string[] PainSounds =
	[
		"shockroach/shock_flinch.wav"
	];

	private static readonly string[] AttackSounds =
	[
		"shockroach/shock_jump1.wav",
		"shockroach/shock_jump2.wav"
	];

	private static readonly string[] DeathSounds =
	[
		"shockroach/shock_die.wav"
	];

	private static readonly string[] BiteSounds =
	[
		"shockroach/shock_bite.wav"
	];

	[Save( FieldType.Time )]
	private float _birthTime;

	private bool _roachSolid;

	public virtual float DamageAmount => HalfLifeDll.SkillData.ShockroachDmgBite;

	public virtual int VoicePitch => 100;

	public virtual float VoiceVolume => 1.0f;

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, ShockRoachAi.List ) ?? base.ScheduleFromName( name );

	public override int Classify() => ClassAlienPrey;

	public override Vector3 Center => new( Origin.x, Origin.y, Origin.z + 6f );

	public override Vector3 BodyTarget( Vector3 source ) => Center;

	public override void SetYawSpeed()
	{
		YawSpeed = Activity switch
		{
			Activity.Idle or Activity.Leap or Activity.Fall or Activity.TurnLeft or Activity.TurnRight => 90f,
			_ => 30f
		};
	}

	public override void HandleAnimEvent( MonsterEvent monsterEvent )
	{
		if ( monsterEvent.Event != AnimEventJumpAttack )
		{
			base.HandleAnimEvent( monsterEvent );
			return;
		}

		EntityFlags &= ~EntityFlags.OnGround;

		SetOrigin( Origin + new Vector3( 0f, 0f, 1f ) );
		Server.Globals.MakeVectors( Angles );

		Vector3 jumpDirection;

		if ( EnemyEntity is { } enemy )
		{
			var gravity = Cvar.GetFloat( "sv_gravity" );

			if ( gravity <= 1f )
				gravity = 1f;

			var height = enemy.Origin.z + enemy.ViewOffset.z - Origin.z;

			if ( height < 16f )
				height = 16f;

			var speed = MathF.Sqrt( (float)(2.0 * gravity * height) );
			var time = speed / gravity;

			jumpDirection = enemy.Origin + enemy.ViewOffset - Origin;
			jumpDirection *= (float)(1.0 / time);
			jumpDirection.z = speed;

			var distance = MathLib.Length( jumpDirection );

			if ( distance > 650f )
				jumpDirection *= (float)(650.0 / distance);
		}
		else
		{
			jumpDirection = new Vector3( Server.Globals.Forward.x, Server.Globals.Forward.y, Server.Globals.Up.z ) * 350f;
		}

		Velocity = jumpDirection;
		NextAttack = (float)(Server.Globals.Time + 2.0);
	}

	public override void Spawn()
	{
		Precache();

		SetModel( "models/w_shock_rifle.mdl" );
		SetSize( new Vector3( -12f, -12f, 0f ), new Vector3( 12f, 12f, 4f ) );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Fly;
		MonsterBloodColor = BloodColorGreen;
		Effects = 0;
		Health = HalfLifeDll.SkillData.ShockroachHealth;
		ViewOffset = new Vector3( 0f, 0f, 20f );
		YawSpeed = 5f;
		FieldOfView = 0.5f;
		MonsterState = MonsterState.None;

		_roachSolid = false;
		_birthTime = Server.Globals.Time;

		MonsterInit();
	}

	public override void Precache()
	{
		PrecacheSounds( IdleSounds );
		PrecacheSounds( AlertSounds );
		PrecacheSounds( PainSounds );
		PrecacheSounds( AttackSounds );
		PrecacheSounds( DeathSounds );
		PrecacheSounds( BiteSounds );

		Server.PrecacheSound( "shockroach/shock_walk.wav" );

		Server.PrecacheModel( "models/w_shock_rifle.mdl" );
	}

	public override void RunTask( Task task )
	{
		if ( task.Id is not (TaskId.RangeAttack1 or TaskId.RangeAttack2) )
		{
			base.RunTask( task );
			return;
		}

		if ( !SequenceFinished )
			return;

		TaskComplete();
		SetTouch( null );
		IdealActivity = Activity.Idle;
	}

	public void LeapTouch( BaseEntity other )
	{
		if ( other.DamageMode == DamageNo )
			return;

		if ( other.Classify() == Classify() )
			return;

		if ( other is Player player && !player.HasNamedPlayerItem( "weapon_shockrifle" ) )
		{
			player.GiveNamedItem( "weapon_shockrifle" );
			SetTouch( null );
			Remove();
			return;
		}

		if ( (EntityFlags & EntityFlags.OnGround) != EntityFlags.OnGround )
		{
			Sound.EmitDyn( this, SoundChannel.Weapon, RandomSound( BiteSounds ), VoiceVolume, Server.AttenuationIdle, 0, VoicePitch );

			other.TakeDamage( this, this, DamageAmount, DamageSlash );
		}

		SetTouch( null );
	}

	public override void PrescheduleThink()
	{
		if ( MonsterState == MonsterState.Combat && Server.RandomFloat( 0f, 5f ) < 0.1f )
			IdleSound();
	}

	public override void StartTask( Task task )
	{
		TaskStatus = TaskState.Running;

		if ( task.Id != TaskId.RangeAttack1 )
		{
			base.StartTask( task );
			return;
		}

		Sound.EmitDyn( this, SoundChannel.Weapon, AttackSounds[0], VoiceVolume, Server.AttenuationIdle, 0, VoicePitch );

		IdealActivity = Activity.RangeAttack1;
		SetTouch( LeapTouch );
	}

	public override bool CheckRangeAttack1( float dot, float distance )
	{
		return (EntityFlags & EntityFlags.OnGround) == EntityFlags.OnGround && distance <= 256f && dot >= 0.65f;
	}

	public override bool CheckRangeAttack2( float dot, float distance ) => false;

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		if ( (damageType & DamageAcid) != 0 )
			damage = 0f;

		if ( Server.Globals.Time - _birthTime < 2f )
			damage = 0f;

		return base.TakeDamage( inflictor, attacker, damage, (damageType & ~DamageAlwaysGib) | DamageNeverGib );
	}

	public override void IdleSound()
	{
	}

	public override void AlertSound()
	{
	}

	public override void PainSound()
	{
	}

	public override void DeathSound()
	{
	}

	public override Schedule GetScheduleOfType( int type )
	{
		return type == ScheduleType.RangeAttack1 ? ShockRoachAi.RangeAttack1 : base.GetScheduleOfType( type );
	}

	public override void MonsterThink()
	{
		var lifeTime = Server.Globals.Time - _birthTime;

		if ( lifeTime >= 0.2f )
			MoveType = MoveType.Step;

		if ( !_roachSolid && lifeTime >= 2.0f )
		{
			SetSize( new Vector3( -12f, -12f, 0f ), new Vector3( 12f, 12f, 4f ) );
			_roachSolid = true;
		}

		if ( lifeTime >= HalfLifeDll.SkillData.ShockroachLifespan )
			TakeDamage( this, this, Health, DamageNeverGib );

		base.MonsterThink();
	}
}
