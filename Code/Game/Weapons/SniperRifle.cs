using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "weapon_sniperrifle" )]
public class SniperRifle : BasePlayerWeapon
{
	public const int WeaponId = 23;
	public const int WeaponWeight = 10;
	public const int MaxClipSize = 5;
	public const int DefaultGive = 5;
	public const int MaxCarry762 = 15;

	private const int AnimDraw = 0;
	private const int AnimSlowIdle = 1;
	private const int AnimFire = 2;
	private const int AnimFireLastRound = 3;
	private const int AnimReload1 = 4;
	private const int AnimReload2 = 5;
	private const int AnimReload3 = 6;
	private const int AnimSlowIdle2 = 7;
	private const int AnimHolster = 8;

	private int _fireSniper;
	[Save( FieldType.Boolean )]
	private bool _reloading;
	[Save( FieldType.Time )]
	private float _reloadStart;

	public override int ItemSlot => 4;

	public override bool UseDecrement => true;

	public override void Spawn()
	{
		ClassName = "weapon_sniperrifle";
		Precache();

		Id = WeaponId;
		SetModel( "models/w_m40a1.mdl" );

		DefaultAmmo = DefaultGive;

		FallInit();
	}

	public override void Precache()
	{
		PrecacheModel( "models/w_m40a1.mdl" );
		PrecacheModel( "models/v_m40a1.mdl" );
		PrecacheModel( "models/p_m40a1.mdl" );

		PrecacheSound( "weapons/sniper_fire.wav" );
		PrecacheSound( "weapons/sniper_zoom.wav" );
		PrecacheSound( "weapons/sniper_reload_first_seq.wav" );
		PrecacheSound( "weapons/sniper_reload_second_seq.wav" );
		PrecacheSound( "weapons/sniper_miss.wav" );
		PrecacheSound( "weapons/sniper_bolt1.wav" );
		PrecacheSound( "weapons/sniper_bolt2.wav" );

		_fireSniper = PrecacheEvent( 1, "events/sniper.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		Id = WeaponId;

		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = "762",
			MaxAmmo1 = MaxCarry762,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = MaxClipSize,
			Slot = 5,
			Position = 2,
			Flags = 0,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy() => DefaultDeploy( "models/v_m40a1.mdl", "models/p_m40a1.mdl", AnimDraw, "bow", 0 );

	public override void Holster( int skipLocal = 0 )
	{
		InReload = false;

		if ( Player.Fov != 0f )
			ToggleZoom();

		if ( !ClientSide )
		{
			Player.NextAttack = (float)(WeaponTimeBase + 0.25);
			SendWeaponAnim( AnimHolster );
		}
	}

	private void ToggleZoom()
	{
		if ( Player.Fov == 0f )
		{
			Player.Fov = 18f;
			Player.FieldOfViewSetting = 18;
		}
		else
		{
			Player.Fov = 0f;
			Player.FieldOfViewSetting = 0;
		}
	}

	public override void WeaponIdle()
	{
		Player.GetAutoaimVector( Player.Autoaim2Degrees );
		ResetEmptySound();

		if ( _reloading && Globals.Time >= _reloadStart + 2.324f )
		{
			SendWeaponAnim( AnimReload2 );
			_reloading = false;
		}

		if ( TimeWeaponIdle < WeaponTimeBase )
		{
			SendWeaponAnim( Clip != 0 ? AnimSlowIdle : AnimSlowIdle2 );
			TimeWeaponIdle = WeaponTimeBase + 4.348f;
		}
	}

	public override void PrimaryAttack()
	{
		if ( Player.WaterLevel == 3 )
		{
			PlayEmptySound();
			NextPrimaryAttack = WeaponTimeBase + 1f;
			return;
		}

		if ( Clip == 0 )
		{
			PlayEmptySound();
			return;
		}

		Player.WeaponVolume = QuietGunVolume;
		Clip--;

		Player.SetAnimation( PlayerAnim.Attack1 );

		MakeVectors( Player.ViewAngle + Player.PunchAngle );

		var source = Player.GetGunPosition();
		var aiming = Player.GetAutoaimVector( Player.Autoaim2Degrees );
		var direction = Player.FireBulletsPlayer( 1, source, aiming, Vector3.Zero, 8192f, Bullet.Player762, 0, 0, Player, Player.RandomSeed );

		PlaybackEvent( EventFlags.NotHost, Player, _fireSniper, 0f, Vector3.Zero, Vector3.Zero, direction.x, direction.y, Clip, Player.AmmoSlot( PrimaryAmmoType ), 0, 0 );

		NextPrimaryAttack = WeaponTimeBase + 2f;
		TimeWeaponIdle = WeaponTimeBase + 2f;
	}

	public override void SecondaryAttack()
	{
		if ( ClientSide )
			ClientWeapons.PlaySound( "weapons/sniper_zoom.wav", 1f );
		else
			Sound.Emit( Player, SoundChannel.Item, "weapons/sniper_zoom.wav", 1f, Server.AttenuationNormal );

		ToggleZoom();
		TimeWeaponIdle = WeaponTimeBase + 0.1f;
		NextSecondaryAttack = WeaponTimeBase + 0.5f;
	}

	public override void Reload()
	{
		if ( Player.AmmoSlot( PrimaryAmmoType ) <= 0 )
			return;

		if ( Player.Fov != 0f )
			ToggleZoom();

		if ( Clip != 0 )
		{
			if ( DefaultReload( MaxClipSize, AnimReload3, 2.324f ) )
				NextPrimaryAttack = WeaponTimeBase + 2.324f;
		}
		else if ( DefaultReload( MaxClipSize, AnimReload1, 2.324f ) )
		{
			NextPrimaryAttack = WeaponTimeBase + 4.102f;
			_reloadStart = Globals.Time;
			_reloading = true;
		}
		else
		{
			_reloading = false;
		}

		TimeWeaponIdle = WeaponTimeBase + 4.102f;
	}
}

[LinkEntityToClass( "ammo_762" )]
public class Ammo762 : BasePlayerAmmo
{
	private const int Give = 5;

	public override void Spawn()
	{
		Precache();
		SetModel( "models/w_m40a1clip.mdl" );
		base.Spawn();
	}

	public override void Precache()
	{
		PrecacheModel( "models/w_m40a1clip.mdl" );
		PrecacheSound( "items/9mmclip1.wav" );
	}

	public override bool AddAmmo( BaseEntity other )
	{
		if ( other.GiveAmmo( Give, "762", SniperRifle.MaxCarry762 ) == -1 )
			return false;

		Sound.Emit( this, SoundChannel.Item, "items/9mmclip1.wav", 1f, Server.AttenuationNormal );
		return true;
	}
}
