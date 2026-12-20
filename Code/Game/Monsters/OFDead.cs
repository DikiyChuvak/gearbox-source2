using System;
using GoldSrc;

namespace HalfLife;

public abstract class DeadProp : BaseMonster
{
	protected int Pose;

	protected abstract string DeadModel { get; }
	protected virtual string[] Poses => ["dead"];
	protected virtual int DeadBloodColor => BloodColorRed;
	protected virtual int DeadClassify => ClassNone;

	public override int Classify() => DeadClassify;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "pose" )
		{
			Pose = Util.Atoi( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Spawn()
	{
		Server.PrecacheModel( DeadModel );
		SetModel( DeadModel );

		Effects = 0;
		YawSpeed = 8f;
		Sequence = 0;
		MonsterBloodColor = DeadBloodColor;

		var poses = Poses;
		var pose = poses.Length > 0 ? poses[Math.Clamp( Pose, 0, poses.Length - 1 )] : "dead";

		Sequence = LookupSequence( pose );

		if ( Sequence == -1 )
			Util.Alert( AlertType.Console, $"Dead prop with bad pose: {ClassName}\n" );

		Health = 8f;

		ConfigureDead();

		MonsterInitDead();
	}

	protected virtual void ConfigureDead()
	{
	}
}

[LinkEntityToClass( "monster_human_grunt_ally_dead" )]
public class DeadHGruntAlly : DeadProp
{
	protected override string DeadModel => "models/hgrunt_opfor.mdl";
	protected override string[] Poses => ["deadstomach", "deadside", "deadsitting", "dead_on_back", "hgrunt_dead_stomach", "dead_headcrabed", "dead_canyon"];
	protected override int DeadBloodColor => BloodColorRed;
	protected override int DeadClassify => ClassHumanMilitaryFriendly;

	private int _head;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			_head = Util.Atoi( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	protected override void ConfigureDead()
	{
		var torso = 0;
		var weapon = 0;

		if ( (Weapons & (1 << 0)) != 0 )
		{
			torso = 0;
			weapon = 0;
		}
		else if ( (Weapons & (1 << 3)) != 0 )
		{
			torso = 3;
			weapon = 1;
		}
		else if ( (Weapons & (1 << 4)) != 0 )
		{
			torso = 1;
			weapon = 2;
		}
		else
		{
			torso = 0;
			weapon = 3;
		}

		SetBodygroup( 1, _head );
		SetBodygroup( 2, torso );
		SetBodygroup( 3, weapon );
		Skin = 0;
	}
}

[LinkEntityToClass( "monster_cleansuit_scientist_dead" )]
public class DeadCleansuitScientist : DeadProp
{
	protected override string DeadModel => "models/cleansuit_scientist.mdl";
	protected override string[] Poses => ["lying_on_back", "lying_on_stomach", "dead_sitting", "dead_hang", "dead_table1", "dead_table2", "dead_table3", "scientist_deadpose1", "dead_against_wall"];
	protected override int DeadClassify => ClassHumanPassive;

	protected override void ConfigureDead()
	{
		if ( Body == -1 )
			Body = Server.RandomLong( 0, 3 );

		Skin = Body == 2 ? 1 : 0;
	}
}

[LinkEntityToClass( "monster_otis_dead" )]
public class DeadOtis : DeadProp
{
	protected override string DeadModel => "models/otis.mdl";
	protected override string[] Poses => ["lying_on_back", "lying_on_side", "lying_on_stomach", "stuffed_in_vent", "dead_sitting"];
	protected override int DeadClassify => ClassPlayerAlly;
}

[LinkEntityToClass( "monster_gonome_dead" )]
public class DeadGonome : DeadProp
{
	protected override string DeadModel => "models/gonome.mdl";
	protected override string[] Poses => ["dead_on_stomach1", "dead_on_back", "dead_on_side"];
	protected override int DeadBloodColor => BloodColorGreen;
	protected override int DeadClassify => ClassAlienPassive;
}

[LinkEntityToClass( "monster_houndeye_dead" )]
public class DeadHoundeye : DeadProp
{
	protected override string DeadModel => "models/houndeye_dead.mdl";
	protected override string[] Poses => ["dead"];
	protected override int DeadBloodColor => BloodColorGreen;
	protected override int DeadClassify => ClassAlienMonster;
}

[LinkEntityToClass( "monster_alien_slave_dead" )]
public class DeadISlave : DeadProp
{
	protected override string DeadModel => "models/islave.mdl";
	protected override string[] Poses => ["dead_on_stomach"];
	protected override int DeadBloodColor => BloodColorGreen;
	protected override int DeadClassify => ClassAlienMilitary;
}

[LinkEntityToClass( "monster_skeleton_dead" )]
public class DeadSkeleton : DeadProp
{
	protected override string DeadModel => "models/skeleton.mdl";
	protected override string[] Poses => ["s_onback", "s_sitting", "dead_against_wall", "dead_stomach"];
	protected override int DeadBloodColor => DontBleed;
	protected override int DeadClassify => ClassNone;

	protected override void ConfigureDead()
	{
		if ( Body == -1 )
			Body = Server.RandomLong( 0, 1 );
	}
}

[LinkEntityToClass( "monster_zombie_soldier_dead" )]
public class DeadZombieSoldier : DeadProp
{
	protected override string DeadModel => "models/zombie_soldier.mdl";
	protected override string[] Poses => ["dead_on_stomach", "dead_on_back"];
	protected override int DeadClassify => ClassAlienMonster;
}
