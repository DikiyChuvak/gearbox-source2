using GoldSrc;

namespace HalfLife;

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
