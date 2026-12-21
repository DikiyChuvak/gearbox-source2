using System;
using GoldSrc;

namespace HalfLife;

//=========================================================
// Opposing Force ally talk schedules
// Port of the schedules defined in COFAllyMonster.cpp.
// Unlike TalkAi, these do not use Activity.Signal3.
//=========================================================
[SkipHotload]
public static class OFAllyAi
{
	public static readonly Schedule IdleResponse = new( "Idle Response",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		0,
		new( TaskId.SetActivity, (float)Activity.Idle ), // Stop and listen
		new( TaskId.Wait, 0.5f ), // Wait until sure it's me they are talking to
		new( TalkTask.EyeContact ), // Wait until speaker is done
		new( TalkTask.Respond ), // Wait and then say my response
		new( TalkTask.IdealYaw ), // look at who I'm talking to
		new( TaskId.FaceIdeal ),
		new( TalkTask.EyeContact ) );

	public static readonly Schedule IdleSpeak = new( "Idle Speak",
		BaseMonster.ConditionNewEnemy | TalkMonster.ConditionClientPush | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		0,
		new( TalkTask.Speak ), // question or remark
		new( TalkTask.IdealYaw ), // look at who I'm talking to
		new( TaskId.FaceIdeal ),
		new( TalkTask.EyeContact ),
		new( TaskId.WaitRandom, 0.5f ) );

	public static readonly Schedule IdleSpeakWait = new( "Idle Speak Wait",
		BaseMonster.ConditionNewEnemy | TalkMonster.ConditionClientPush | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		0,
		new( TalkTask.Speak ), // question or remark
		new( TalkTask.EyeContact ),
		new( TaskId.Wait, 2f ) ); // wait - used when in 'use' mode to keep head turned

	public static readonly Schedule IdleHello = new( "Idle Hello",
		BaseMonster.ConditionNewEnemy | TalkMonster.ConditionClientPush | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionProvoked,
		WorldSound.Combat,
		new( TalkTask.Hello ), // Try to say hello to player
		new( TalkTask.EyeContact ),
		new( TaskId.Wait, 0.5f ),
		new( TalkTask.Hello ),
		new( TalkTask.EyeContact ),
		new( TaskId.Wait, 0.5f ),
		new( TalkTask.Hello ),
		new( TalkTask.EyeContact ),
		new( TaskId.Wait, 0.5f ),
		new( TalkTask.Hello ),
		new( TalkTask.EyeContact ),
		new( TaskId.Wait, 0.5f ) );

	public static readonly Schedule IdleStopShooting = new( "Idle Stop Shooting",
		BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound,
		0,
		new Task( TalkTask.StopShooting ) );

	public static readonly Schedule MoveAway = new( "MoveAway",
		0,
		0,
		new( TaskId.SetFailSchedule, TalkSchedule.MoveAwayFail ),
		new( TaskId.StoreLastPosition ),
		new( TalkTask.MoveAwayPath, 100f ),
		new( TalkTask.WalkPathForUnits, 100f ),
		new( TaskId.StopMoving ),
		new( TalkTask.FacePlayer, 0.5f ) );

	public static readonly Schedule MoveAwayFollow = new( "MoveAwayFollow",
		0,
		0,
		new( TaskId.SetFailSchedule, ScheduleType.TargetFace ),
		new( TaskId.StoreLastPosition ),
		new( TalkTask.MoveAwayPath, 100f ),
		new( TalkTask.WalkPathForUnits, 100f ),
		new( TaskId.StopMoving ),
		new( TaskId.SetSchedule, ScheduleType.TargetFace ) );

	public static readonly Schedule MoveAwayFail = new( "MoveAwayFail",
		0,
		0,
		new( TaskId.StopMoving ),
		new( TalkTask.FacePlayer, 0.5f ) );

	public static readonly Schedule TlkIdleEyecontact = new( "TlkIdleEyecontact",
		BaseMonster.ConditionNewEnemy | TalkMonster.ConditionClientPush | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage,
		0,
		new( TalkTask.IdealYaw ), // look at who I'm talking to
		new( TaskId.FaceIdeal ),
		new( TalkTask.EyeContact ) );

	private const int WatchClientInterrupts = BaseMonster.ConditionNewEnemy | BaseMonster.ConditionLightDamage | BaseMonster.ConditionHeavyDamage | BaseMonster.ConditionHearSound | BaseMonster.ConditionSmell | TalkMonster.ConditionClientPush | TalkMonster.ConditionClientUnseen | BaseMonster.ConditionProvoked;
	private const int WatchClientSounds = WorldSound.Combat | WorldSound.Danger | WorldSound.Meat | WorldSound.Carcass | WorldSound.Garbage;

	public static readonly Schedule TlkIdleWatchClient = new( "TlkIdleWatchClient",
		WatchClientInterrupts,
		WatchClientSounds,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TalkTask.LookAtClient, 6f ) );

	public static readonly Schedule TlkIdleWatchClientStare = new( "TlkIdleWatchClientStare",
		WatchClientInterrupts,
		WatchClientSounds,
		new( TaskId.StopMoving ),
		new( TaskId.SetActivity, (float)Activity.Idle ),
		new( TalkTask.ClientStare, 6f ),
		new( TalkTask.Stare ),
		new( TalkTask.IdealYaw ), // look at who I'm talking to
		new( TaskId.FaceIdeal ),
		new( TalkTask.EyeContact ) );

	public static readonly Schedule[] List =
	[
		IdleResponse,
		IdleSpeak,
		IdleHello,
		IdleSpeakWait,
		IdleStopShooting,
		MoveAway,
		MoveAwayFollow,
		MoveAwayFail,
		TlkIdleWatchClient,
		TlkIdleWatchClientStare,
		TlkIdleEyecontact
	];
}

//=========================================================
// OFAllyMonster - base class for Opposing Force allies
// Port of COFAllyMonster.cpp/.h (a copy of CTalkMonster).
//=========================================================
public abstract class OFAllyMonster : TalkMonster
{
	// array of friend names
	public static readonly string[] AllyFriendClasses =
	[
		"monster_human_grunt_ally",
		"monster_human_medic_ally",
		"monster_human_torch_ally"
	];

	public override string[] FriendClasses => AllyFriendClasses;

	// COFAllyMonster::Precache does not alter m_szFriends, and TalkInit only resets
	// the talk wait time and voice pitch, which TalkMonster.TalkInit already does.
	public new void TalkInit() => base.TalkInit();

	public override Schedule ScheduleFromName( string name ) => ScheduleInList( name, OFAllyAi.List ) ?? base.ScheduleFromName( name );

	// COFAllyMonster derives from CBaseMonster, so it does not perform the
	// CTalkMonster SetActivity Idle -> Signal3 substitution.
	public override void SetActivity( Activity activity )
	{
		var sequence = LookupActivity( (int)activity );

		if ( sequence > Animation.ActivityNotAvailable )
		{
			if ( Sequence != sequence || !SequenceLoops )
			{
				if ( !(Activity is Activity.Walk or Activity.Run) || !(activity is Activity.Walk or Activity.Run) )
					Frame = 0f;
			}

			Sequence = sequence;
			ResetSequenceInfo();
			SetYawSpeed();
		}
		else
		{
			Util.Alert( AlertType.AiConsole, $"{ClassName} has no sequence for act:{(int)activity}\n" );
			Sequence = 0;
		}

		Activity = activity;
		IdealActivity = Activity;
	}

	public override void SetAnswerQuestion( TalkMonster speaker )
	{
		if ( Cine is null )
			ChangeSchedule( OFAllyAi.IdleResponse );

		TalkTarget = speaker;
	}

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		// Don't inform friends if I'm in a script or if I'm dying/dead
		if ( MonsterState != MonsterState.Script && DeadFlag == DeadNo )
		{
			// if player damaged this entity, have other friends talk about it
			if ( attacker is not null && MonsterState != MonsterState.Prone && (attacker.EntityFlags & EntityFlags.Client) == EntityFlags.Client )
			{
				if ( FindNearestFriend( false ) is { IsAlive: true, DeadFlag: DeadNo } friend && friend is OFAllyMonster ally )
					ally.ChangeSchedule( OFAllyAi.IdleStopShooting );
			}
		}

		// COFAllyMonster calls CBaseMonster::TakeDamage directly; skip
		// TalkMonster.TakeDamage so the friend notification is not duplicated.
		return EntityTakeDamage( inflictor, attacker, damage, damageType );
	}

	public override Schedule GetScheduleOfType( int type )
	{
		switch ( type )
		{
			case TalkSchedule.MoveAway:
				return OFAllyAi.MoveAway;

			case TalkSchedule.MoveAwayFollow:
				return OFAllyAi.MoveAwayFollow;

			case TalkSchedule.MoveAwayFail:
				return OFAllyAi.MoveAwayFail;

			case ScheduleType.TargetFace:
				// speak during 'use'
				return Server.RandomLong( 0, 99 ) < 2 ? OFAllyAi.IdleSpeakWait : DefaultAi.IdleStand;

			case ScheduleType.IdleStand:
				// if never seen player, try to greet him
				if ( (Said & SaidHelloPlayer) == 0 )
					return OFAllyAi.IdleHello;

				// sustained light wounds?
				if ( (Said & SaidWoundLight) == 0 && Health <= MaxHealth * 0.75f )
				{
					PlaySentence( Groups[TalkGroup.Wound], Server.RandomFloat( 2.8f, 3.2f ), Server.VolumeNormal, Server.AttenuationIdle );
					Said |= SaidWoundLight;

					return DefaultAi.IdleStand;
				}

				// sustained heavy wounds?
				if ( (Said & SaidWoundHeavy) == 0 && Health <= MaxHealth * 0.5f )
				{
					PlaySentence( Groups[TalkGroup.Mortal], Server.RandomFloat( 2.8f, 3.2f ), Server.VolumeNormal, Server.AttenuationIdle );
					Said |= SaidWoundHeavy;

					return DefaultAi.IdleStand;
				}

				// talk about world
				if ( OkToSpeak() && Server.RandomLong( 0, SpeakCount * 2 ) == 0 )
					return OFAllyAi.IdleSpeak;

				if ( IsTalking || !HasConditions( ConditionSeeClient ) || Server.RandomLong( 0, 6 ) != 0 )
					return IsTalking ? OFAllyAi.TlkIdleEyecontact : DefaultAi.IdleStand;

				if ( Server.EntityOfEntIndex( 1 ) is { } player )
				{
					// watch the client.
					Server.Globals.MakeVectors( player.Angles );

					if ( MathLib.Length2D( player.Origin - Origin ) < StareDistance && Util.DotPoints( player.Origin, Origin, Server.Globals.Forward ) >= FieldOfView )
					{
						// go into the special STARE schedule if the player is close, and looking at me too.
						return OFAllyAi.TlkIdleWatchClientStare;
					}

					return OFAllyAi.TlkIdleWatchClient;
				}

				break;
		}

		return base.GetScheduleOfType( type );
	}
}

//=========================================================
// OFSquadTalkMonster - squad / medic coordination for Opposing Force allies
// Port of COFSquadTalkMonster.cpp/.h. Squad storage and logic is integrated
// directly because C# has no multiple inheritance with SquadMonster.
//=========================================================
public abstract class OFSquadTalkMonster : OFAllyMonster
{
	public const int SpawnFlagLeader = 32;
	public const int MaxSquadMembers = 5;
	public const string MedicClassName = "monster_human_medic_ally";

	// squad leader info.
	// m_afSquadSlots is intentionally not saved, matching the SDK save table.
	[Save( FieldType.EHandle )]
	public OFSquadTalkMonster m_hSquadLeader; // who is my leader
	[Save( FieldType.EHandle )]
	public readonly OFSquadTalkMonster[] m_hSquadMember = new OFSquadTalkMonster[MaxSquadMembers - 1]; // valid only for leader
	public int m_afSquadSlots;
	[Save( FieldType.Time )]
	public float m_flLastEnemySightTime; // last time anyone in the squad saw the enemy
	[Save( FieldType.Boolean )]
	public bool m_fEnemyEluded;

	[Save( FieldType.EHandle )]
	public OFSquadTalkMonster m_hWaitMedic;
	[Save( FieldType.Time )]
	public float m_flMedicWaitTime;
	[Save( FieldType.Time )]
	public float m_flLastHitByPlayer;
	[Save( FieldType.Integer )]
	public int m_iPlayerHits;

	// squad member info
	[Save( FieldType.Integer )]
	public int m_iMySlot; // this is the behaviour slot that the monster currently holds in the squad

	// C#-style aliases matching the names used by SquadMonster.cs
	public OFSquadTalkMonster SquadLeader => m_hSquadLeader is not null && m_hSquadLeader.IsValid() ? m_hSquadLeader : null;
	public int SquadSlots { get => m_afSquadSlots; set => m_afSquadSlots = value; }
	public float LastEnemySightTime { get => m_flLastEnemySightTime; set => m_flLastEnemySightTime = value; }
	public bool EnemyEluded { get => m_fEnemyEluded; set => m_fEnemyEluded = value; }
	public int MySlot { get => m_iMySlot; set => m_iMySlot = value; }
	public OFSquadTalkMonster WaitMedic { get => m_hWaitMedic is not null && m_hWaitMedic.IsValid() ? m_hWaitMedic : null; set => m_hWaitMedic = value; }
	public float MedicWaitTime { get => m_flMedicWaitTime; set => m_flMedicWaitTime = value; }
	public float LastHitByPlayer { get => m_flLastHitByPlayer; set => m_flLastHitByPlayer = value; }
	public int PlayerHits { get => m_iPlayerHits; set => m_iPlayerHits = value; }

	public bool InSquad => SquadLeader is not null;
	public bool IsLeader => SquadLeader == this;

	private readonly struct Plane( Vector3 normal, Vector3 point )
	{
		private readonly Vector3 _normal = normal;
		private readonly float _distance = Vector3.Dot( normal, point );

		public bool PointInFront( Vector3 point ) => Vector3.Dot( _normal, point ) - _distance >= 0f;
	}

	public OFSquadTalkMonster MySquadLeader()
	{
		return SquadLeader ?? this;
	}

	public OFSquadTalkMonster MySquadMember( int i )
	{
		if ( i >= MaxSquadMembers - 1 )
			return this;

		if ( i < 0 )
			return null;

		var member = m_hSquadMember[i];

		return member is not null && member.IsValid() ? member : null;
	}

	public OFSquadTalkMonster MySquadTalkMonsterPointer() => this;

	//=========================================================
	// OccupySlot - if any slots of the passed slots are
	// available, the monster will be assigned to one.
	//=========================================================
	public bool OccupySlot( int desiredSlots )
	{
		if ( !InSquad )
			return true;

		if ( SquadEnemySplit() )
		{
			// if the squad members aren't all fighting the same enemy, slots are disabled
			// so that a squad member doesn't get stranded unable to engage his enemy because
			// all of the attack slots are taken by squad members fighting other enemies.
			m_iMySlot = SquadSlot.SquadSplit;
			return true;
		}

		var squadLeader = MySquadLeader();

		if ( (desiredSlots ^ squadLeader.m_afSquadSlots) == 0 )
		{
			// none of the desired slots are available.
			return false;
		}

		var squadSlots = squadLeader.m_afSquadSlots;

		for ( var i = 0; i < SquadSlot.Count; i++ )
		{
			var mask = 1 << i;

			if ( (desiredSlots & mask) == 0 )
				continue;

			if ( (squadSlots & mask) != 0 )
				continue;

			// No, use this bit
			squadLeader.m_afSquadSlots |= mask;
			m_iMySlot = mask;

			return true;
		}

		return false;
	}

	//=========================================================
	// VacateSlot
	//=========================================================
	public void VacateSlot()
	{
		if ( m_iMySlot != SquadSlot.None && InSquad )
		{
			MySquadLeader().m_afSquadSlots &= ~m_iMySlot;
			m_iMySlot = SquadSlot.None;
		}
	}

	public override void ScheduleChange() => VacateSlot();

	public override void Killed( BaseEntity attacker, int gib )
	{
		VacateSlot();

		if ( InSquad )
			MySquadLeader().SquadRemove( this );

		base.Killed( attacker, gib );
	}

	//=========================================================
	// SquadRemove(), remove pRemove from my squad.
	// If I am pRemove, get rid of my squad.
	//=========================================================
	public void SquadRemove( OFSquadTalkMonster remove )
	{
		if ( remove is null )
			return;

		// If I'm the leader, get rid of my squad
		if ( remove == MySquadLeader() )
		{
			for ( var i = 0; i < MaxSquadMembers - 1; i++ )
			{
				if ( MySquadMember( i ) is not { } member )
					continue;

				member.m_hSquadLeader = null;
				m_hSquadMember[i] = null;
			}
		}
		else
		{
			var squadLeader = MySquadLeader();

			if ( squadLeader is not null )
			{
				for ( var i = 0; i < MaxSquadMembers - 1; i++ )
				{
					if ( squadLeader.m_hSquadMember[i] == this )
					{
						squadLeader.m_hSquadMember[i] = null;
						break;
					}
				}
			}
		}

		remove.m_hSquadLeader = null;
	}

	//=========================================================
	// SquadAdd(), add pAdd to my squad
	//=========================================================
	public bool SquadAdd( OFSquadTalkMonster add )
	{
		if ( add is null )
			return false;

		for ( var i = 0; i < MaxSquadMembers - 1; i++ )
		{
			if ( m_hSquadMember[i] is not null && m_hSquadMember[i].IsValid() )
				continue;

			m_hSquadMember[i] = add;
			add.m_hSquadLeader = this;

			return true;
		}

		return false;
	}

	//=========================================================
	// SquadPasteEnemyInfo - called by squad members that have
	// current info on the enemy so that it can be stored for
	// members who don't have current info.
	//=========================================================
	public void SquadPasteEnemyInfo()
	{
		var squadLeader = MySquadLeader();

		if ( squadLeader is not null )
			squadLeader.EnemyLastKnownPosition = EnemyLastKnownPosition;
	}

	//=========================================================
	// SquadCopyEnemyInfo - called by squad members who don't
	// have current info on the enemy. Reads from the same fields
	// in the leader's data that other squad members write to,
	// so the most recent data is always available here.
	//=========================================================
	public void SquadCopyEnemyInfo()
	{
		var squadLeader = MySquadLeader();

		if ( squadLeader is not null )
			EnemyLastKnownPosition = squadLeader.EnemyLastKnownPosition;
	}

	//=========================================================
	// SquadMakeEnemy - makes everyone in the squad angry at
	// the same entity.
	//=========================================================
	public void SquadMakeEnemy( BaseEntity enemy )
	{
		if ( MonsterState == MonsterState.Script )
			return;

		if ( !InSquad )
		{
			if ( EnemyEntity is not null )
			{
				// remember their current enemy
				PushEnemy( EnemyEntity, EnemyLastKnownPosition );
			}

			if ( enemy is null )
			{
				Util.Alert( AlertType.Console, "ERROR: SquadMakeEnemy() - pEnemy is NULL!\n" );
				return;
			}

			Util.Alert( AlertType.AiConsole, $"Non-Squad friendly grunt adopted enemy of type {enemy.ClassName}\n" );

			// give them a new enemy
			EnemyEntity = enemy;
			EnemyLastKnownPosition = enemy.Origin;
			SetConditions( ConditionNewEnemy );
		}

		if ( enemy is null )
		{
			Util.Alert( AlertType.Console, "ERROR: SquadMakeEnemy() - pEnemy is NULL!\n" );
			return;
		}

		var squadLeader = MySquadLeader();

		var leaderIsFollowing = squadLeader.TargetEntity is { IsPlayer: true };
		var imFollowing = TargetEntity is { IsPlayer: true };

		if ( !IsLeader && leaderIsFollowing != imFollowing )
		{
			Util.Alert( AlertType.AiConsole, "Squad Member is not leader, and following state doesn't match in MakeEnemy\n" );
			return;
		}

		foreach ( var squadMember in squadLeader.m_hSquadMember )
		{
			if ( squadMember is null || !squadMember.IsValid() )
				continue;

			var isFollowing = squadMember.TargetEntity is { IsPlayer: true };

			// reset members who aren't actively engaged in fighting
			if ( leaderIsFollowing == isFollowing && squadMember.EnemyEntity != enemy && !squadMember.HasConditions( ConditionSeeEnemy ) )
			{
				if ( squadMember.EnemyEntity is not null )
				{
					// remember their current enemy
					squadMember.PushEnemy( squadMember.EnemyEntity, squadMember.EnemyLastKnownPosition );
				}

				Util.Alert( AlertType.AiConsole, $"Non-Squad friendly grunt adopted enemy of type {enemy.ClassName}\n" );

				// give them a new enemy
				squadMember.EnemyEntity = enemy;
				squadMember.EnemyLastKnownPosition = enemy.Origin;
				squadMember.SetConditions( ConditionNewEnemy );
			}
		}

		var leaderIsStillFollowing = squadLeader.TargetEntity is { IsPlayer: true };

		// reset members who aren't actively engaged in fighting
		if ( leaderIsFollowing == leaderIsStillFollowing && squadLeader.EnemyEntity != enemy && !squadLeader.HasConditions( ConditionSeeEnemy ) )
		{
			if ( squadLeader.EnemyEntity is not null )
			{
				// remember their current enemy
				squadLeader.PushEnemy( squadLeader.EnemyEntity, squadLeader.EnemyLastKnownPosition );
			}

			Util.Alert( AlertType.AiConsole, $"Non-Squad friendly grunt adopted enemy of type {enemy.ClassName}\n" );

			// give them a new enemy
			squadLeader.EnemyEntity = enemy;
			squadLeader.EnemyLastKnownPosition = enemy.Origin;
			squadLeader.SetConditions( ConditionNewEnemy );
		}

		if ( squadLeader.EnemyEntity != enemy && !squadLeader.HasConditions( ConditionSeeEnemy ) )
		{
			if ( squadLeader.EnemyEntity is not null )
			{
				// remember their current enemy
				squadLeader.PushEnemy( squadLeader.EnemyEntity, squadLeader.EnemyLastKnownPosition );
			}

			Util.Alert( AlertType.AiConsole, $"Squad Leader friendly grunt adopted enemy of type {enemy.ClassName}\n" );

			// give them a new enemy
			squadLeader.EnemyEntity = enemy;
			squadLeader.EnemyLastKnownPosition = enemy.Origin;
			squadLeader.SetConditions( ConditionNewEnemy );
		}
	}

	//=========================================================
	// SquadCount(), return the number of members of this squad
	// callable from leaders & followers
	//=========================================================
	public int SquadCount()
	{
		if ( !InSquad )
			return 0;

		var squadLeader = MySquadLeader();
		var squadCount = 0;

		for ( var i = 0; i < MaxSquadMembers; i++ )
		{
			if ( squadLeader.MySquadMember( i ) is not null )
				squadCount++;
		}

		return squadCount;
	}

	//=========================================================
	// SquadRecruit(), get some monsters of my classification and
	// link them as a group. returns the group size
	//=========================================================
	public int SquadRecruit( int searchRadius, int maxMembers )
	{
		var myClass = Classify();

		// Don't recruit if I'm already in a group
		if ( InSquad )
			return 0;

		if ( maxMembers < 2 )
			return 0;

		// I am my own leader
		m_hSquadLeader = this;
		var count = 1;

		BaseEntity entity = null;

		if ( !string.IsNullOrEmpty( NetName ) )
		{
			// I have a netname, so unconditionally recruit everyone else with that name.
			while ( (entity = Util.FindEntityByString( entity, "netname", NetName )) is not null )
			{
				if ( entity is not OFSquadTalkMonster recruit )
					continue;

				if ( recruit.InSquad || recruit.Classify() != myClass || recruit == this )
					continue;

				// minimum protection here against user error in worldcraft.
				if ( !SquadAdd( recruit ) )
					break;

				count++;
			}
		}
		else
		{
			while ( (entity = Util.FindEntityInSphere( entity, Origin, searchRadius )) is not null )
			{
				if ( entity is not OFSquadTalkMonster recruit || recruit == this || !recruit.IsAlive || recruit.Cine is not null )
					continue;

				// Can we recruit this guy?
				if ( recruit.InSquad || recruit.Classify() != myClass
					|| (myClass == ClassAlienMonster && ClassName != recruit.ClassName)
					|| !string.IsNullOrEmpty( recruit.NetName ) )
				{
					continue;
				}

				// try to hit recruit with a traceline.
				var trace = Util.TraceLine( Origin + ViewOffset, recruit.Origin + recruit.ViewOffset, IgnoreMonsters, recruit );

				if ( trace.Fraction != 1f )
					continue;

				if ( !SquadAdd( recruit ) )
					break;

				count++;
			}
		}

		// no single member squads
		if ( count == 1 )
			m_hSquadLeader = null;

		return count;
	}

	//=========================================================
	// SquadJoin - attempt to join an existing squad of the same
	// classification within searchRadius. Returns the resulting
	// squad size, or 0 if no squad could be joined.
	// (Declared in COFSquadTalkMonster.h without a definition in
	// the SDK sources, implemented here.)
	//=========================================================
	public int SquadJoin( int searchRadius )
	{
		if ( InSquad )
			return SquadCount();

		var myClass = Classify();
		BaseEntity entity = null;

		while ( (entity = Util.FindEntityInSphere( entity, Origin, searchRadius )) is not null )
		{
			if ( entity is not OFSquadTalkMonster leader || leader == this || !leader.IsAlive || leader.Cine is not null )
				continue;

			if ( !leader.IsLeader || leader.Classify() != myClass )
				continue;

			if ( myClass == ClassAlienMonster && leader.ClassName != ClassName )
				continue;

			if ( !string.IsNullOrEmpty( NetName ) )
			{
				if ( leader.NetName != NetName )
					continue;
			}
			else if ( !string.IsNullOrEmpty( leader.NetName ) )
			{
				continue;
			}

			if ( !leader.SquadAdd( this ) )
				continue;

			return leader.SquadCount();
		}

		return 0;
	}

	//=========================================================
	// SquadUnlink - remove myself from my current squad.
	// (Declared in COFSquadTalkMonster.h without a definition in
	// the SDK sources, implemented here.)
	//=========================================================
	public void SquadUnlink()
	{
		if ( !InSquad )
		{
			VacateSlot();
			m_hSquadLeader = null;
			return;
		}

		if ( IsLeader )
		{
			SquadDisband();
			return;
		}

		var leader = MySquadLeader();
		leader.SquadRemove( this );

		// make sure the leader's member array no longer references us.
		for ( var i = 0; i < MaxSquadMembers - 1; i++ )
		{
			if ( leader.m_hSquadMember[i] == this )
				leader.m_hSquadMember[i] = null;
		}

		VacateSlot();
		m_hSquadLeader = null;
	}

	//=========================================================
	// SquadDisband - unlink all squad members, including myself.
	// (Declared in COFSquadTalkMonster.h without a definition in
	// the SDK sources, implemented here.)
	//=========================================================
	public void SquadDisband()
	{
		if ( InSquad && !IsLeader )
		{
			SquadUnlink();
			return;
		}

		for ( var i = 0; i < MaxSquadMembers - 1; i++ )
		{
			var member = m_hSquadMember[i];

			if ( member is not null && member.IsValid() )
			{
				member.VacateSlot();
				member.m_hSquadLeader = null;
			}

			m_hSquadMember[i] = null;
		}

		VacateSlot();
		m_iMySlot = SquadSlot.None;
		m_afSquadSlots = 0;
		m_hSquadLeader = null;
	}

	//=========================================================
	// SquadAddConditions - add conditions to the whole squad.
	// (Declared in COFSquadTalkMonster.h without a definition in
	// the SDK sources, implemented here.)
	//=========================================================
	public void SquadAddConditions( int conditions )
	{
		if ( !InSquad )
		{
			SetConditions( conditions );
			return;
		}

		var leader = MySquadLeader();
		leader.SetConditions( conditions );

		for ( var i = 0; i < MaxSquadMembers - 1; i++ )
		{
			var member = leader.m_hSquadMember[i];

			if ( member is not null && member.IsValid() && member != leader )
				member.SetConditions( conditions );
		}
	}

	public override bool CheckEnemy( BaseEntity enemy )
	{
		var updatedLastKnownPosition = base.CheckEnemy( EnemyEntity );

		// communicate with squad members about the enemy IF this individual has the same enemy as the squad leader.
		if ( InSquad && EnemyEntity == MySquadLeader().EnemyEntity )
		{
			if ( updatedLastKnownPosition )
			{
				// have new enemy information, so paste to the squad.
				SquadPasteEnemyInfo();
			}
			else
			{
				// enemy unseen, copy from the squad knowledge.
				SquadCopyEnemyInfo();
			}
		}

		return updatedLastKnownPosition;
	}

	public override void StartMonster()
	{
		base.StartMonster();

		if ( (Capability & CapabilitySquad) != 0 && !InSquad )
		{
			if ( !string.IsNullOrEmpty( NetName ) )
			{
				// if I have a groupname, I can only recruit if I'm flagged as leader
				if ( (SpawnFlags & SpawnFlagLeader) == 0 )
					return;
			}

			// try to form squads now.
			var squadSize = SquadRecruit( 1024, 4 );

			if ( squadSize != 0 )
				Util.Alert( AlertType.AiConsole, $"Squad of {squadSize} {ClassName} formed\n" );
		}

		m_flLastHitByPlayer = Server.Globals.Time;
		m_iPlayerHits = 0;
	}

	//=========================================================
	// NoFriendlyFire - checks for possibility of friendly fire
	// Builds a large box in front of the grunt and checks to see
	// if any squad members are in that box.
	//=========================================================
	public bool NoFriendlyFire()
	{
		if ( !InSquad )
			return true;

		if ( EnemyEntity is not { } enemy )
		{
			// if there's no enemy, pretend there's a friendly in the way, so the grunt won't shoot.
			return false;
		}

		Server.Globals.MakeVectors( MathLib.VectorAngles( enemy.Center - Origin ) );

		var right = Server.Globals.Right;
		var leftPlane = new Plane( right, Origin - (right * (Size.x * 1.5f)) );
		var rightPlane = new Plane( right * -1f, Origin + (right * (Size.x * 1.5f)) );
		var backPlane = new Plane( Server.Globals.Forward, Origin );

		var squadLeader = MySquadLeader();

		for ( var i = 0; i < MaxSquadMembers; i++ )
		{
			var member = squadLeader.MySquadMember( i );

			if ( member is null || member == this )
				continue;

			if ( backPlane.PointInFront( member.Origin ) && leftPlane.PointInFront( member.Origin ) && rightPlane.PointInFront( member.Origin ) )
			{
				// this guy is in the check volume! Don't shoot!
				return false;
			}
		}

		return true;
	}

	//=========================================================
	// GetIdealState - surveys the Conditions information available
	// and finds the best new state for a monster.
	//=========================================================
	public override MonsterState GetIdealState()
	{
		if ( (MonsterState is MonsterState.Idle or MonsterState.Alert) && HasConditions( ConditionNewEnemy ) && InSquad )
			SquadMakeEnemy( EnemyEntity );

		return base.GetIdealState();
	}

	//=========================================================
	// ValidateCover (FValidateCover) - determines whether or not the chosen
	// cover location is a good one to move to. (based on proximity to
	// others in the squad)
	//=========================================================
	public override bool ValidateCover( Vector3 coverLocation )
	{
		if ( !InSquad )
			return true;

		if ( SquadMemberInRange( coverLocation, 128f ) )
		{
			// another squad member is too close to this piece of cover.
			return false;
		}

		return true;
	}

	public bool FValidateCover( Vector3 coverLocation ) => ValidateCover( coverLocation );

	//=========================================================
	// SquadEnemySplit - returns true if not all squad members
	// are fighting the same enemy.
	//=========================================================
	public bool SquadEnemySplit()
	{
		if ( !InSquad )
			return false;

		var squadLeader = MySquadLeader();
		var enemy = squadLeader.EnemyEntity;

		for ( var i = 0; i < MaxSquadMembers; i++ )
		{
			if ( squadLeader.MySquadMember( i ) is { EnemyEntity: { } memberEnemy } && memberEnemy != enemy )
				return true;
		}

		return false;
	}

	public bool SquadMemberInRange( Vector3 location, float distance )
	{
		if ( !InSquad )
			return false;

		var squadLeader = MySquadLeader();

		for ( var i = 0; i < MaxSquadMembers; i++ )
		{
			if ( squadLeader.MySquadMember( i ) is { } member && MathLib.Length2D( location - member.Origin ) <= distance )
				return true;
		}

		return false;
	}

	public override Schedule GetScheduleOfType( int type )
	{
		return type == ScheduleType.ChaseEnemyFailed ? DefaultAi.ChaseEnemyFailed : base.GetScheduleOfType( type );
	}

	//=========================================================
	// FollowerUse - squad allies allow the player to lead up to 6 NPCs.
	//=========================================================
	public new void FollowerUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		// Don't allow use during a scripted_sentence
		if ( UseTime > Server.Globals.Time )
			return;

		if ( caller is { IsPlayer: true } player )
		{
			// Pre-disaster followers can't be used
			if ( (SpawnFlags & SpawnFlagPreDisaster) != 0 )
			{
				DeclineFollowing();
			}
			else if ( CanFollow() )
			{
				// Player can form squads of up to 6 NPCs
				LimitFollowers( player, 6 );

				if ( HasMemory( MemoryProvoked ) )
				{
					Util.Alert( AlertType.Console, "I'm not following you, you evil person!\n" );
				}
				else
				{
					StartFollowing( player );
					Said |= SaidHelloPlayer; // Don't say hi after you've started following
				}
			}
			else
			{
				StopFollowing( true );
			}
		}
	}

	//=========================================================
	// Medic coordination
	//=========================================================
	public OFSquadTalkMonster MySquadMedic()
	{
		for ( var i = 0; i < MaxSquadMembers - 1; i++ )
		{
			var member = m_hSquadMember[i];

			if ( member is not null && member.IsValid() && IsMedic( member ) )
				return member;
		}

		return null;
	}

	public OFSquadTalkMonster FindSquadMedic( int searchRadius )
	{
		BaseEntity entity = null;

		while ( (entity = Util.FindEntityInSphere( entity, Origin, searchRadius )) is not null )
		{
			if ( entity is OFSquadTalkMonster monster && monster != this && monster.IsAlive && monster.Cine is null && IsMedic( monster ) )
				return monster;
		}

		return null;
	}

	private static bool IsMedic( OFSquadTalkMonster monster )
	{
		return string.Equals( monster.ClassName, MedicClassName, StringComparison.OrdinalIgnoreCase );
	}

	public virtual bool HealMe( OFSquadTalkMonster target ) => false;

	public override bool TakeDamage( BaseEntity inflictor, BaseEntity attacker, float damage, int damageType )
	{
		if ( MonsterState == MonsterState.Script )
			return base.TakeDamage( inflictor, attacker, damage, damageType );

		// If this attack deals enough damage to instakill me...
		if ( DeadFlag == DeadNo && damage >= MaxHealth )
		{
			// Tell my squad mates...
			var squadLeader = MySquadLeader();

			for ( var i = 0; i < MaxSquadMembers; i++ )
			{
				var squadMember = squadLeader.MySquadMember( i );

				// If they're alive and have no enemy...
				if ( squadMember is null || !squadMember.IsAlive || squadMember.EnemyEntity is not null )
					continue;

				// If they're not being eaten by a barnacle and the attacker is a player...
				if ( MonsterState != MonsterState.Prone && attacker is not null && (attacker.EntityFlags & EntityFlags.Client) == EntityFlags.Client )
				{
					// Friendly fire!
					squadMember.Remember( MemoryProvoked );
				}
				// Attacked by an NPC...
				else if ( attacker is not null )
				{
					BaseEntity.AttackDir = Util.Normalize( (attacker.Origin + attacker.ViewOffset) - (squadMember.Origin + squadMember.ViewOffset) );

					var vecStart = squadMember.Origin + squadMember.ViewOffset;
					var vecEnd = attacker.Origin + attacker.ViewOffset + (BaseEntity.AttackDir * DistLook);

					// don't ignore monsters
					var trace = Util.TraceLine( vecStart, vecEnd, DontIgnoreMonsters, squadMember );

					// If they didn't see any enemy...
					if ( trace.Fraction == 1.0f )
					{
						// Hunt for enemies
						IdealMonsterState = MonsterState.Hunt;
					}
					// They can see an enemy
					else
					{
						// Make the enemy an enemy of my squadmate
						squadMember.EnemyEntity = trace.Ent as BaseEntity;
						squadMember.EnemyLastKnownPosition = attacker.Origin;
						squadMember.SetConditions( ConditionNewEnemy );
					}
				}
			}
		}

		WaitFinished = Server.Globals.Time;

		return base.TakeDamage( inflictor, attacker, damage, damageType );
	}
}
