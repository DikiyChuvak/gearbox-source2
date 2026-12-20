using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "weapon_m249" )]
public class M249 : BasePlayerWeapon
{
	public const int WeaponId = 19;
	public const int WeaponWeight = 20;
	public const int MaxClipSize = 50;
	public const int DefaultGive = 50;
	public const int MaxCarry556 = 200;

	private const int AnimSlowIdle = 0;
	private const int AnimIdle2 = 1;
	private const int AnimReloadStart = 2;
	private const int AnimReloadEnd = 3;
	private const int AnimHolster = 4;
	private const int AnimDraw = 5;
	private const int AnimShoot1 = 6;
	private const int AnimShoot2 = 7;
	private const int AnimShoot3 = 8;

	private int _fireM249;
	[Save( FieldType.Time )]
	private float _reloadStart;
	[Save( FieldType.Boolean )]
	private bool _reloading;
	[Save( FieldType.Boolean )]
	private bool _alternatingEject;

	public override int ItemSlot => 4;

	public override bool UseDecrement => true;

	private static int RecalculateBody( int clip )
	{
		if ( clip == 0 )
			return 8;

		if ( clip is >= 0 and <= 7 )
			return 9 - clip;

		return 0;
	}

	public override void Spawn()
	{
		ClassName = "weapon_m249";

		Precache();

		Id = WeaponId;
		SetModel( "models/w_saw.mdl" );

		DefaultAmmo = DefaultGive;

		FallInit();
	}

	public override void Precache()
	{
		PrecacheModel( "models/v_saw.mdl" );
		PrecacheModel( "models/w_saw.mdl" );
		PrecacheModel( "models/p_saw.mdl" );
		PrecacheModel( "models/saw_shell.mdl" );
		PrecacheModel( "models/saw_link.mdl" );
		PrecacheModel( "sprites/wep_smoke_01.spr" );
		PrecacheModel( "sprites/xfire.spr" );

		PrecacheSound( "weapons/saw_reload.wav" );
		PrecacheSound( "weapons/saw_reload2.wav" );
		PrecacheSound( "weapons/saw_fire1.wav" );
		PrecacheSound( "weapons/357_cock1.wav" );

		_fireM249 = PrecacheEvent( 1, "events/m249.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		Id = WeaponId;

		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = "556",
			MaxAmmo1 = MaxCarry556,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = MaxClipSize,
			Slot = 5,
			Position = 0,
			Flags = 0,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy()
	{
		_reloading = false;
		return DefaultDeploy( "models/v_saw.mdl", "models/p_saw.mdl", AnimDraw, "mp5", 0 );
	}

	public override void Holster( int skipLocal = 0 )
	{
		SetThink( null );
		_reloading = false;
		InReload = false;

		if ( !ClientSide )
		{
			SendWeaponAnim( AnimHolster );
			Player.NextAttack = (float)(WeaponTimeBase + 0.5);
			TimeWeaponIdle = WeaponTimeBase + Util.SharedRandomFloat( (uint)Player.RandomSeed, 10f, 15f );
		}
	}

	public override void WeaponIdle()
	{
		ResetEmptySound();
		Player.GetAutoaimVector( Player.Autoaim5Degrees );

		if ( _reloading && Globals.Time >= _reloadStart + 1.33f )
		{
			_reloading = false;
			Body = 0;
			SendWeaponAnim( AnimReloadEnd, 1, Body );
		}

		if ( TimeWeaponIdle > WeaponTimeBase )
			return;

		var random = Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 1f );

		if ( random <= 0.95f )
		{
			SendWeaponAnim( AnimSlowIdle, 1, Body );
			TimeWeaponIdle = WeaponTimeBase + 5f;
		}
		else
		{
			SendWeaponAnim( AnimIdle2, 1, Body );
			TimeWeaponIdle = WeaponTimeBase + 6.16f;
		}
	}

	public override void PrimaryAttack()
	{
		if ( Player.WaterLevel == 3 )
		{
			PlayEmptySound();
			NextPrimaryAttack = (float)(WeaponTimeBase + 0.15);
			return;
		}

		if ( Clip <= 0 )
		{
			if ( !InReload )
			{
				PlayEmptySound();
				NextPrimaryAttack = (float)(WeaponTimeBase + 0.15);
			}

			return;
		}

		Player.WeaponVolume = NormalGunVolume;
		Player.WeaponFlash = NormalGunFlash;

		Clip--;
		Body = RecalculateBody( Clip );
		_alternatingEject = !_alternatingEject;

		Player.Effects |= Effects.MuzzleFlash;
		Player.SetAnimation( PlayerAnim.Attack1 );

		MakeVectors( Player.ViewAngle + Player.PunchAngle );

		var source = Player.GetGunPosition();
		var aiming = Player.GetAutoaimVector( Player.Autoaim5Degrees );
		Vector3 spread;

		if ( IsMultiplayer )
		{
			if ( (Player.Button & (int)InButtons.Duck) != 0 )
				spread = Cone3Degrees;
			else if ( (Player.Button & (int)(InButtons.MoveRight | InButtons.MoveLeft | InButtons.Forward | InButtons.Back)) != 0 )
				spread = Cone15Degrees;
			else
				spread = Cone6Degrees;
		}
		else
		{
			if ( (Player.Button & (int)InButtons.Duck) != 0 )
				spread = Cone2Degrees;
			else if ( (Player.Button & (int)(InButtons.MoveRight | InButtons.MoveLeft | InButtons.Forward | InButtons.Back)) != 0 )
				spread = Cone10Degrees;
			else
				spread = Cone4Degrees;
		}

		var direction = Player.FireBulletsPlayer( 1, source, aiming, spread, 8192f, Bullet.Player556, 2, 0, Player, Player.RandomSeed );

		PlaybackEvent( EventFlags.NotHost, Player, _fireM249, 0f, Vector3.Zero, Vector3.Zero, direction.x, direction.y, Body, 0, _alternatingEject ? 1 : 0, 0 );

		if ( Clip == 0 && Player.AmmoSlot( PrimaryAmmoType ) <= 0 )
			Player.SetSuitUpdate( "!HEV_AMO0", false, 0 );

		NextPrimaryAttack = WeaponTimeBase + 0.067f;
		TimeWeaponIdle = WeaponTimeBase + 0.2f;

		if ( !ClientSide )
		{
			Player.PunchAngle = Player.PunchAngle with { x = Server.RandomFloat( -2f, 2f ), y = Server.RandomFloat( -1f, 1f ) };
			Player.Velocity -= Globals.Forward * 35f;

			if ( HalfLifeDll.GameRules.IsDeathmatch() )
			{
				var velocity = Player.Velocity;
				velocity.z += Globals.Forward.z * 35f;
				Player.Velocity = velocity;
			}
		}
	}

	public override void Reload()
	{
		if ( DefaultReload( MaxClipSize, AnimReloadStart, 1f ) )
		{
			_reloading = true;
			_reloadStart = Globals.Time;
			NextPrimaryAttack = WeaponTimeBase + 3.78f;
			TimeWeaponIdle = WeaponTimeBase + 3.78f;
		}
	}
}

[LinkEntityToClass( "ammo_556" )]
public class Ammo556 : BasePlayerAmmo
{
	private const int Give = 50;

	public override void Precache()
	{
		PrecacheModel( "models/w_saw_clip.mdl" );
		PrecacheSound( "items/9mmclip1.wav" );
	}

	public override void Spawn()
	{
		Precache();
		SetModel( "models/w_saw_clip.mdl" );
		base.Spawn();
	}

	public override bool AddAmmo( BaseEntity other )
	{
		if ( other.GiveAmmo( Give, "556", M249.MaxCarry556 ) == -1 )
			return false;

		Sound.Emit( this, SoundChannel.Item, "items/9mmclip1.wav", 1f, Server.AttenuationNormal );
		return true;
	}
}
