using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "shock_beam" )]
public class ShockBeam : BaseEntity
{
	public static ShockBeam Create( Vector3 origin, Vector3 angles, BaseEntity owner )
	{
		var beam = owner.Server.CreateEntity<ShockBeam>();

		beam.ClassName = "shock_beam";
		beam.SetOrigin( origin );

		MathLib.AngleVectors( angles, out var forward, out _, out _ );
		beam.Velocity = forward * 2000f;
		beam.Owner = owner;

		beam.Spawn();
		return beam;
	}

	public override void Precache()
	{
		PrecacheModel( "sprites/flare3.spr" );
		PrecacheModel( "sprites/lgtning.spr" );
		PrecacheModel( "sprites/glow01.spr" );
		PrecacheModel( "models/shock_effect.mdl" );
		PrecacheSound( "weapons/shock_impact.wav" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Fly;
		Solid = Solid.BBox;

		SetModel( "models/shock_effect.mdl" );
		SetOrigin( Origin );
		SetSize( new Vector3( -4f, -4f, -4f ), new Vector3( 4f, 4f, 4f ) );

		SetTouch( BallTouch );
		SetThink( FlyThink );
		NextThink = (float)(Globals.Time + 0.01);
	}

	private void FlyThink()
	{
		if ( WaterLevel == 3 )
		{
			WaterExplode();
			return;
		}

		NextThink = (float)(Globals.Time + 0.01);
	}

	private void BallTouch( BaseEntity other )
	{
		SetTouch( null );
		SetThink( null );

		if ( other.DamageMode != DamageNo )
		{
			var damage = HalfLifeDll.GameRules.IsMultiplayer() ? HalfLifeDll.SkillData.PlrDmgShockRoachM : HalfLifeDll.SkillData.PlrDmgShockRoachS;

			other.TakeDamage( this, Owner as BaseEntity, damage, DamageShock | DamageAlwaysGib );
			Velocity = Vector3.Zero;
		}

		SetThink( ExplodeThink );
		NextThink = (float)(Globals.Time + 0.01);
	}

	private void ExplodeThink()
	{
		Sound.Emit( this, SoundChannel.Weapon, "weapons/shock_impact.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
		Remove();
	}

	private void WaterExplode()
	{
		Combat.RadiusDamage( Origin, this, Owner as BaseEntity, 100f, 150f, ClassNone, DamageBlast | DamageAlwaysGib );
		Sound.Emit( this, SoundChannel.Weapon, "weapons/shock_impact.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
		Remove();
	}
}

[LinkEntityToClass( "weapon_shockrifle" )]
[LinkEntityToClass( "weapon_shockroach" )]
public class ShockRifle : BasePlayerWeapon
{
	public const int WeaponId = 21;
	public const int WeaponWeight = 15;
	public const int MaxAmmo = 10;
	public const int DefaultGive = 10;
	public const int MaxCarryShock = 10;

	private const int AnimIdle1 = 0;
	private const int AnimFire = 1;
	private const int AnimDraw = 2;
	private const int AnimHolster = 3;
	private const int AnimIdle3 = 4;

	private int _shockEvent;
	[Save( FieldType.Time )]
	private float _rechargeTime;
	public override int ItemSlot => 4;

	public override bool UseDecrement => true;

	public override void Spawn()
	{
		ClassName = "weapon_shockrifle";
		Id = WeaponId;

		Precache();

		SetModel( "models/w_shock_rifle.mdl" );
		DefaultAmmo = DefaultGive;

		FallInit();

		Sequence = 0;
		AnimTime = Globals.Time;
		FrameRate = 1f;
	}

	public override void Precache()
	{
		PrecacheModel( "models/v_shock.mdl" );
		PrecacheModel( "models/w_shock_rifle.mdl" );
		PrecacheModel( "models/p_shock.mdl" );
		PrecacheModel( "sprites/shockwave.spr" );
		PrecacheModel( "sprites/lgtning.spr" );

		PrecacheSound( "weapons/shock_fire.wav" );
		PrecacheSound( "weapons/shock_draw.wav" );
		PrecacheSound( "weapons/shock_recharge.wav" );
		PrecacheSound( "weapons/shock_discharge.wav" );

		if ( !ClientSide )
			Util.PrecacheOther( "shock_beam" );

		_shockEvent = PrecacheEvent( 1, "events/shock.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		Id = WeaponId;

		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = "shock",
			MaxAmmo1 = MaxCarryShock,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = NoClip,
			Slot = 6,
			Position = 1,
			Flags = ItemFlags.NoAutoReload | ItemFlags.NoAutoSwitchEmpty,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override void AttachToPlayer( Player player )
	{
		if ( DefaultAmmo == 0 )
			DefaultAmmo = 1;

		base.AttachToPlayer( player );
	}

	public override bool CanDeploy() => true;

	public override bool Deploy()
	{
		_rechargeTime = Globals.Time + ( IsMultiplayer ? 0.25f : 0.5f );
		return DefaultDeploy( "models/v_shock.mdl", "models/p_shock.mdl", AnimDraw, "bow", 0 );
	}

	public override void Holster( int skipLocal = 0 )
	{
		InReload = false;
		SetThink( null );

		if ( ClientSide )
			return;

		Player.NextAttack = (float)(WeaponTimeBase + 1f);
		SendWeaponAnim( AnimHolster );

		if ( Player.AmmoSlot( PrimaryAmmoType ) == 0 )
			Player.SetAmmoSlot( PrimaryAmmoType, 1 );
	}

	public override void WeaponIdle()
	{
		Reload();
		ResetEmptySound();
		Player.GetAutoaimVector( Player.Autoaim10Degrees );

		if ( TimeWeaponIdle > WeaponTimeBase )
			return;

		var random = Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 1f );

		if ( random <= 0.75f )
		{
			SendWeaponAnim( AnimIdle3 );
			TimeWeaponIdle = WeaponTimeBase + (51f / 15f);
		}
		else
		{
			SendWeaponAnim( AnimIdle1 );
			TimeWeaponIdle = WeaponTimeBase + (101f / 30f);
		}
	}

	public override void PrimaryAttack()
	{
		if ( Player.WaterLevel == 3 )
		{
			if ( !ClientSide )
			{
				var ammo = Player.AmmoSlot( PrimaryAmmoType );

				Sound.Emit( Player, SoundChannel.Item, "weapons/shock_discharge.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNone );
				Combat.RadiusDamage( Origin, Player, Player, ammo * 100f, ammo * 150f, ClassNone, DamageBlast | DamageAlwaysGib );
				Player.SetAmmoSlot( PrimaryAmmoType, 0 );
			}

			return;
		}

		Reload();

		if ( Player.AmmoSlot( PrimaryAmmoType ) <= 0 )
			return;

		Player.WeaponVolume = LoudGunVolume;
		Player.WeaponFlash = BrightGunFlash;

		Player.SetAmmoSlot( PrimaryAmmoType, Player.AmmoSlot( PrimaryAmmoType ) - 1 );
		_rechargeTime = Globals.Time + 1f;

		PlaybackEvent( EventFlags.NotHost, Player, _shockEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, 0, 0, 0, 0 );

		Player.SetAnimation( PlayerAnim.Attack1 );
		Player.Effects |= Effects.MuzzleFlash;

		if ( !ClientSide )
		{
			var aimAngles = Player.ViewAngle + Player.PunchAngle;
			MakeVectors( aimAngles );

			var source = Player.GetGunPosition() + (Globals.Forward * 16f) + (Globals.Right * 9f) + (Globals.Up * -7f);
			Player.GetAutoaimVector( Player.Autoaim10Degrees );

			ShockBeam.Create( source, aimAngles, Player );
		}

		NextPrimaryAttack = WeaponTimeBase + ( IsMultiplayer ? 0.1f : 0.2f );
		TimeWeaponIdle = WeaponTimeBase + 0.33f;
	}

	public override void SecondaryAttack()
	{
	}

	public override void Reload()
	{
		RechargeAmmo( true );
	}

	public override void ItemPostFrame()
	{
		if ( ClientSide )
		{
			base.ItemPostFrame();
			return;
		}

		base.ItemPostFrame();

		RechargeAmmo( true );
	}

	private void RechargeAmmo( bool loud )
	{
		if ( ClientSide || PrimaryAmmoType < 0 )
			return;

		var ammo = Player.AmmoSlot( PrimaryAmmoType );

		while ( ammo < DefaultGive && _rechargeTime < Globals.Time )
		{
			ammo++;
			Player.SetAmmoSlot( PrimaryAmmoType, ammo );

			if ( loud )
				Sound.Emit( Player, SoundChannel.Weapon, "weapons/shock_recharge.wav", 1f, Server.AttenuationNormal );

			_rechargeTime += IsMultiplayer ? 0.25f : 0.5f;
		}
	}
}
