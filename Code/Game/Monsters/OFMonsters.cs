using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "monster_pitdrone" )]
public class Pitdrone : Bullsquid
{
	private static readonly string[] PitIdle = ["pitdrone/pit_drone_idle1.wav", "pitdrone/pit_drone_idle2.wav", "pitdrone/pit_drone_idle3.wav"];
	private static readonly string[] PitPain = ["pitdrone/pit_drone_pain1.wav", "pitdrone/pit_drone_pain2.wav", "pitdrone/pit_drone_pain3.wav", "pitdrone/pit_drone_pain4.wav"];
	private static readonly string[] PitDie = ["pitdrone/pit_drone_die1.wav", "pitdrone/pit_drone_die2.wav", "pitdrone/pit_drone_die3.wav"];
	private static readonly string[] PitAlert = ["pitdrone/pit_drone_alert1.wav", "pitdrone/pit_drone_alert2.wav", "pitdrone/pit_drone_alert3.wav"];

	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( "models/pit_drone.mdl" );
		PrecacheSounds( PitIdle );
		PrecacheSounds( PitPain );
		PrecacheSounds( PitDie );
		PrecacheSounds( PitAlert );
	}

	public override void Spawn()
	{
		base.Spawn();
		SetModel( "models/pit_drone.mdl" );
		SetSize( new Vector3( -24f, -24f, 0f ), new Vector3( 24f, 24f, 64f ) );
		Health = HalfLifeDll.SkillData.PitdroneHealth;
		Sequence = LookupActivity( (int)Activity.Idle );
	}

	public override void IdleSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( PitIdle ), 1f, Server.AttenuationIdle );
	public override void PainSound() => Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( PitPain ), 1f, Server.AttenuationNormal, 0, Server.RandomLong( 85, 120 ) );
	public override void AlertSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( PitAlert ), 1f, Server.AttenuationNormal );
	public override void DeathSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( PitDie ), 1f, Server.AttenuationNormal );
}

[LinkEntityToClass( "monster_alien_voltigore" )]
public class Voltigore : Bullsquid
{
	private static readonly string[] VoltPain = ["voltigore/voltigore_pain1.wav", "voltigore/voltigore_pain2.wav", "voltigore/voltigore_pain3.wav", "voltigore/voltigore_pain4.wav"];
	private static readonly string[] VoltAlert = ["voltigore/voltigore_alert1.wav", "voltigore/voltigore_alert2.wav", "voltigore/voltigore_alert3.wav"];
	private static readonly string[] VoltDie = ["voltigore/voltigore_die1.wav", "voltigore/voltigore_die2.wav", "voltigore/voltigore_die3.wav"];
	private static readonly string[] VoltIdle = ["voltigore/voltigore_communicate1.wav", "voltigore/voltigore_communicate2.wav", "voltigore/voltigore_communicate3.wav"];

	protected virtual string VoltModel => "models/voltigore.mdl";
	protected virtual float VoltHealth => HalfLifeDll.SkillData.VoltigoreHealth;
	protected virtual Vector3 VoltMin => new( -32f, -32f, 0f );
	protected virtual Vector3 VoltMax => new( 32f, 32f, 72f );

	public override int Classify() => ClassAlienMilitary;

	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( VoltModel );
		PrecacheSounds( VoltPain );
		PrecacheSounds( VoltAlert );
		PrecacheSounds( VoltDie );
		PrecacheSounds( VoltIdle );
		Server.PrecacheSound( "voltigore/voltigore_attack_melee1.wav" );
		Server.PrecacheSound( "voltigore/voltigore_attack_melee2.wav" );
		Server.PrecacheSound( "voltigore/voltigore_attack_shock.wav" );
	}

	public override void Spawn()
	{
		base.Spawn();
		SetModel( VoltModel );
		SetSize( VoltMin, VoltMax );
		Health = VoltHealth;
		Sequence = LookupActivity( (int)Activity.Idle );
	}

	public override void IdleSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( VoltIdle ), 1f, Server.AttenuationIdle );
	public override void PainSound() => Sound.EmitDyn( this, SoundChannel.Voice, RandomSound( VoltPain ), 1f, Server.AttenuationNormal, 0, Server.RandomLong( 90, 110 ) );
	public override void AlertSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( VoltAlert ), 1f, Server.AttenuationNormal );
	public override void DeathSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( VoltDie ), 1f, Server.AttenuationNormal );
}

[LinkEntityToClass( "monster_alien_babyvoltigore" )]
public class BabyVoltigore : Voltigore
{
	protected override string VoltModel => "models/baby_voltigore.mdl";
	protected override float VoltHealth => HalfLifeDll.SkillData.BabyVoltigoreHealth;
	protected override Vector3 VoltMin => new( -18f, -18f, 0f );
	protected override Vector3 VoltMax => new( 18f, 18f, 36f );
}

[LinkEntityToClass( "monster_shocktrooper" )]
public class ShockTrooper : HGrunt
{
	private static readonly string[] ShockDie = ["shocktrooper/shock_trooper_die1.wav", "shocktrooper/shock_trooper_die2.wav", "shocktrooper/shock_trooper_die3.wav", "shocktrooper/shock_trooper_die4.wav"];
	private static readonly string[] ShockPain = ["shocktrooper/shock_trooper_pain1.wav", "shocktrooper/shock_trooper_pain2.wav", "shocktrooper/shock_trooper_pain3.wav", "shocktrooper/shock_trooper_pain4.wav", "shocktrooper/shock_trooper_pain5.wav"];

	public override int Classify() => ClassAlienRaceX;

	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( "models/strooper.mdl" );
		PrecacheSounds( ShockDie );
		PrecacheSounds( ShockPain );
		Server.PrecacheSound( "shocktrooper/shock_trooper_attack.wav" );
		Server.PrecacheSound( "weapons/shock_fire.wav" );
	}

	public override void Spawn()
	{
		base.Spawn();
		SetModel( "models/strooper.mdl" );
		Health = 2.5f * HalfLifeDll.SkillData.ShocktrooperHealth;
		Sequence = LookupActivity( (int)Activity.Idle );
	}

	public override void DeathSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( ShockDie ), 1f, Server.AttenuationIdle );
	public override void PainSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( ShockPain ), 1f, Server.AttenuationNormal );
}

public abstract class ZombieVariant : Zombie
{
	protected abstract string ZombieModel { get; }
	protected virtual Vector3 ZombieHullMin => HumanHullMin;
	protected virtual Vector3 ZombieHullMax => HumanHullMax;

	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( ZombieModel );
	}

	public override void Spawn()
	{
		Precache();

		SetModel( ZombieModel );
		SetSize( ZombieHullMin, ZombieHullMax );

		Solid = Solid.SlideBox;
		MoveType = MoveType.Step;
		MonsterBloodColor = BloodColorGreen;
		Health = VariantHealth;
		ViewOffset = ViewVector;
		FieldOfView = 0.5f;
		MonsterState = MonsterState.None;
		Capability = CapabilityDoorsGroup;

		MonsterInit();
	}

	protected virtual float VariantHealth => HalfLifeDll.SkillData.ZombieHealth;
}

[LinkEntityToClass( "monster_zombie_barney" )]
public class ZombieBarney : ZombieVariant
{
	protected override string ZombieModel => "models/zombie_barney.mdl";
	protected override float VariantHealth => HalfLifeDll.SkillData.ZombieBarneyHealth;
}

[LinkEntityToClass( "monster_zombie_soldier" )]
public class ZombieSoldier : ZombieVariant
{
	protected override string ZombieModel => "models/zombie_soldier.mdl";
	protected override float VariantHealth => HalfLifeDll.SkillData.ZombieSoldierHealth;
}

[LinkEntityToClass( "monster_gonome" )]
public class Gonome : ZombieVariant
{
	protected override string ZombieModel => "models/gonome.mdl";
	protected override float VariantHealth => HalfLifeDll.SkillData.GonomeHealth;
	protected override Vector3 ZombieHullMin => new( -32f, -32f, 0f );
	protected override Vector3 ZombieHullMax => new( 32f, 32f, 72f );
}

[LinkEntityToClass( "monster_male_assassin" )]
public class MaleAssassin : HGrunt
{
	public override int Classify() => ClassHumanMilitary;

	public override void Precache()
	{
		base.Precache();
		Server.PrecacheModel( "models/massn.mdl" );
	}

	public override void Spawn()
	{
		base.Spawn();
		SetModel( "models/massn.mdl" );
		Health = HalfLifeDll.SkillData.MassassinHealth;
		Sequence = LookupActivity( (int)Activity.Idle );
		Skin = 0;
	}

	public override void DeathSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( ["hgrunt/gr_die1.wav", "hgrunt/gr_die2.wav", "hgrunt/gr_die3.wav"] ), 1f, Server.AttenuationIdle );
	public override void PainSound() => Sound.Emit( this, SoundChannel.Voice, RandomSound( ["hgrunt/gr_pain1.wav", "hgrunt/gr_pain2.wav", "hgrunt/gr_pain3.wav"] ), 1f, Server.AttenuationNormal );
}

[LinkEntityToClass( "monster_assassin_repel" )]
public class AssassinRepel : BaseEntity
{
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
			Util.PrecacheOther( "monster_male_assassin" );
			Server.PrecacheModel( "sprites/rope.spr" );
		}
	}

	private void RepelUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		var trace = Util.TraceLine( Origin, Origin + new Vector3( 0f, 0f, -4096f ), DontIgnoreMonsters, this );
		var grunt = (BaseMonster)Create( "monster_male_assassin", Origin, Angles, null );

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

[LinkEntityToClass( "monster_grunt_ally_repel" )]
public class GruntAllyRepel : BaseEntity
{
	private int _head = -1;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "head" )
		{
			_head = Util.Atoi( value );
			return true;
		}

		if ( key is "UseSentence" or "UnUseSentence" )
			return true;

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
			Util.PrecacheOther( "monster_human_grunt_ally" );
			Server.PrecacheModel( "sprites/rope.spr" );
		}
	}

	private void RepelUse( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		var trace = Util.TraceLine( Origin, Origin + new Vector3( 0f, 0f, -4096f ), DontIgnoreMonsters, this );
		var grunt = (GruntAlly)Create( "monster_human_grunt_ally", Origin, Angles, null );

		grunt.Weapons = Weapons;
		grunt.NetName = NetName;
		grunt.SpawnFlags |= SpawnFlags & (1 | 2 | 4 | 16 | 64 | 128 | 256);
		grunt.CustomHead = _head;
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

[LinkEntityToClass( "monster_massassin_dead" )]
public class DeadMaleAssassin : DeadProp
{
	protected override string DeadModel => "models/massn.mdl";
	protected override string[] Poses => ["deadstomach", "deadside", "deadsitting"];
	protected override int DeadClassify => ClassHumanMilitary;
}
