using GoldSrc;

namespace HalfLife;

public abstract class AllyGruntBase : HGrunt
{
	protected abstract string AllyModel { get; }
	protected virtual float AllyHealth => HalfLifeDll.SkillData.HgruntAllyHealth;
	protected virtual int DefaultHead => -1;
	protected virtual string[] DeathSounds => ["fgrunt/death1.wav", "fgrunt/death2.wav", "fgrunt/death3.wav", "fgrunt/death4.wav", "fgrunt/death5.wav", "fgrunt/death6.wav"];
	protected virtual string[] PainSounds => ["fgrunt/pain1.wav", "fgrunt/pain2.wav", "fgrunt/pain3.wav", "fgrunt/pain4.wav", "fgrunt/pain5.wav", "fgrunt/pain6.wav"];

	public int CustomHead = -1;

	public override int Classify() => ClassHumanMilitaryFriendly;

	public override int Relationship( BaseEntity target )
	{
		var theirs = target.Classify();

		if ( theirs is ClassAlienMilitary or ClassAlienMonster or ClassAlienPredator or ClassAlienPrey or ClassAlienRaceX or ClassAlienBioWeapon )
			return RelationshipHate;

		return base.Relationship( target );
	}

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			CustomHead = Util.Atoi( value );
			return true;
		}

		if ( key == "UseSentence" || key == "UnUseSentence" )
			return true;

		return base.KeyValue( key, value );
	}

	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( AllyModel );

		if ( !ClientSide )
		{
			foreach ( var s in DeathSounds )
				Server.PrecacheSound( s );
			foreach ( var s in PainSounds )
				Server.PrecacheSound( s );
		}
	}

	public override void Spawn()
	{
		base.Spawn();

		SetModel( AllyModel );
		Health = AllyHealth;
		Body = 0;
		Skin = 0;

		var head = CustomHead >= 0 ? CustomHead : DefaultHead;

		if ( head < 0 )
			head = (Weapons & WeaponShotgun) != 0 ? 2 : (Weapons & 16) != 0 ? Server.RandomLong( 3, 4 ) : (Weapons & Weapon9mmAR) != 0 ? 0 : 5;

		SetBodygroup( 1, head );

		if ( (Weapons & WeaponShotgun) != 0 )
		{
			SetBodygroup( 2, 3 );
			SetBodygroup( 3, 1 );
		}
		else if ( (Weapons & 16) != 0 )
		{
			SetBodygroup( 2, 1 );
			SetBodygroup( 3, 2 );
		}
		else if ( (Weapons & Weapon9mmAR) != 0 )
		{
			SetBodygroup( 2, 0 );
			SetBodygroup( 3, 0 );
		}
		else
		{
			SetBodygroup( 2, 2 );
			SetBodygroup( 3, 3 );
		}
	}

	public override void SetActivity( Activity activity )
	{
		int sequence = -1;

		switch ( activity )
		{
			case Activity.RangeAttack1:
				sequence = LookupSequence( "standing_mp5" );

				if ( sequence <= Animation.ActivityNotAvailable )
					sequence = LookupSequence( "standing_shotgun" );

				if ( sequence <= Animation.ActivityNotAvailable )
					sequence = LookupSequence( "crouching_mp5" );

				if ( sequence <= Animation.ActivityNotAvailable )
					sequence = LookupSequence( "crouching_shotgun" );

				break;

			case Activity.RangeAttack2:
				sequence = LookupSequence( "throwgrenade" );

				if ( sequence <= Animation.ActivityNotAvailable )
					sequence = LookupSequence( "launchgrenade" );

				break;
		}

		if ( sequence <= Animation.ActivityNotAvailable )
			sequence = LookupActivity( (int)activity );

		if ( sequence <= Animation.ActivityNotAvailable && activity == Activity.Idle )
			sequence = LookupActivity( (int)Activity.Idle );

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
			Sequence = 0;
		}
	}

	public override void DeathSound()
	{
		Sound.Emit( this, SoundChannel.Voice, RandomSound( DeathSounds ), 1f, Server.AttenuationIdle );
	}

	public override void PainSound()
	{
		Sound.Emit( this, SoundChannel.Voice, RandomSound( PainSounds ), 1f, Server.AttenuationNormal );
	}
}

[LinkEntityToClass( "monster_human_grunt_ally" )]
public class GruntAlly : AllyGruntBase
{
	protected override string AllyModel => "models/hgrunt_opfor.mdl";
}

[LinkEntityToClass( "monster_human_medic_ally" )]
public class MedicAlly : AllyGruntBase
{
	protected override string AllyModel => "models/hgrunt_medic.mdl";
	protected override float AllyHealth => HalfLifeDll.SkillData.MedicAllyHealth;
	protected override int DefaultHead => 0;

	public override void Precache()
	{
		base.Precache();
	}

	public override void Spawn()
	{
		base.Spawn();
		SetBodygroup( 2, (CustomHead >= 0 ? CustomHead : 0) & 1 );
		SetBodygroup( 3, (Weapons & Weapon9mmAR) != 0 ? 1 : 0 );
	}
}

[LinkEntityToClass( "monster_human_torch_ally" )]
public class TorchAlly : AllyGruntBase
{
	protected override string AllyModel => "models/hgrunt_torch.mdl";
	protected override float AllyHealth => HalfLifeDll.SkillData.TorchAllyHealth;
}

[LinkEntityToClass( "monster_recruit" )]
public class Recruit : AllyGruntBase
{
	protected override string AllyModel => "models/recruit.mdl";
	protected override float AllyHealth => 50f;
}

[LinkEntityToClass( "monster_drillsergeant" )]
public class DrillSergeant : AllyGruntBase
{
	protected override string AllyModel => "models/drill.mdl";
	protected override float AllyHealth => 100f;
}

[LinkEntityToClass( "monster_otis" )]
public class Otis : Barney
{
	private const int BodygroupWeapons = 1;
	private const int BodygroupHeads = 2;
	private const int WeaponNone = 0;
	private const int WeaponDesertEagle = 1;

	[Save( FieldType.Integer )]
	private int _head;
	[Save( FieldType.Integer )]
	private int _bodyState;

	protected override string AllyModel => "models/otis.mdl";
	protected override float SpawnHealth => HalfLifeDll.SkillData.OtisHealth;
	protected override string TalkPrefix => "OT";
	protected override Bullet FireBullet => Bullet.Player357;
	protected override string FireSound => "weapons/de_shot1.wav";

	public override int Relationship( BaseEntity target )
	{
		var theirs = target.Classify();

		if ( theirs is ClassAlienMilitary or ClassAlienMonster or ClassAlienPredator or ClassAlienPrey or ClassAlienRaceX or ClassAlienBioWeapon )
			return RelationshipHate;

		return base.Relationship( target );
	}

	public override bool KeyValue( string key, string value )
	{
		switch ( key )
		{
			case "head":
				_head = Util.Atoi( value );
				return true;
			case "bodystate":
				_bodyState = Util.Atoi( value );
				return true;
			default:
				return base.KeyValue( key, value );
		}
	}

	protected override void PrecacheExtra()
	{
		Server.PrecacheSound( "weapons/de_shot1.wav" );
	}

	public override void ConfigureModel()
	{
		if ( _head < 0 )
			_head = Server.RandomLong( 0, 1 );
		else if ( _head > 1 )
			_head %= 2;

		if ( _bodyState < 0 )
			_bodyState = WeaponNone;
		else if ( _bodyState > 2 )
			_bodyState = WeaponNone;

		SetBodygroup( BodygroupWeapons, _bodyState );
		SetBodygroup( BodygroupHeads, _head );

		_gunDrawn = _bodyState == WeaponDesertEagle;
	}

	protected override void DrawWeapon()
	{
		if ( GetBodygroup( BodygroupWeapons ) != WeaponNone )
			return;

		SetBodygroup( BodygroupWeapons, WeaponDesertEagle );
		_bodyState = WeaponDesertEagle;
		_gunDrawn = true;
	}

	protected override void HolsterWeapon()
	{
		if ( GetBodygroup( BodygroupWeapons ) != WeaponDesertEagle )
			return;

		SetBodygroup( BodygroupWeapons, WeaponNone );
		_bodyState = WeaponNone;
		_gunDrawn = false;
	}

	protected override void DropWeaponOnDeath()
	{
		if ( GetBodygroup( BodygroupWeapons ) != WeaponDesertEagle )
			return;

		SetBodygroup( BodygroupWeapons, WeaponNone );
		_bodyState = WeaponNone;

		DropItem( "weapon_eagle", Server.GetAttachment( this, 0 ), Vector3.Zero );
	}
}

[LinkEntityToClass( "monster_cleansuit_scientist" )]
public class CleansuitScientist : Scientist
{
	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( "models/cleansuit_scientist.mdl" );
	}

	public override void Spawn()
	{
		base.Spawn();
		SetModel( "models/cleansuit_scientist.mdl" );
		Health = HalfLifeDll.SkillData.CleansuitScientistHealth;
		MaxHealth = Health;
		Sequence = LookupActivity( (int)Activity.Idle );
	}
}
