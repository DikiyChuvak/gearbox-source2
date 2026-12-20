using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "eagle_laser" )]
public class EagleLaser : LaserSpot
{
	public static new EagleLaser CreateSpot( Server server )
	{
		var spot = server.CreateEntity<EagleLaser>();

		spot.Spawn();
		spot.ClassName = "eagle_laser";
		spot.Scale = 0.5f;

		return spot;
	}
}

[LinkEntityToClass( "weapon_eagle" )]
public class Eagle : BasePlayerWeapon
{
	public const int WeaponId = 17;
	public const int WeaponWeight = 15;
	public const int MaxClipSize = 7;
	public const int DefaultGive = 7;
	public const int MaxCarry357 = 36;

	private const int AnimIdle1 = 0;
	private const int AnimIdle2 = 1;
	private const int AnimIdle3 = 2;
	private const int AnimIdle4 = 3;
	private const int AnimIdle5 = 4;
	private const int AnimShoot = 5;
	private const int AnimShootEmpty = 6;
	private const int AnimReloadNoShot = 7;
	private const int AnimReload = 8;
	private const int AnimDraw = 9;
	private const int AnimHolster = 10;

	private int _fireEagle;
	[Save( FieldType.Boolean )]
	private bool _spotVisible;
	[Save( FieldType.ClassPtr )]
	private EagleLaser _laser;

	public override int ItemSlot => 2;

	public override bool UseDecrement => true;

	public override bool ShouldWeaponIdle => true;

	public override void Spawn()
	{
		ClassName = "weapon_eagle";

		Precache();

		Id = WeaponId;
		SetModel( "models/w_desert_eagle.mdl" );

		DefaultAmmo = DefaultGive;

		FallInit();
	}

	public override void Precache()
	{
		PrecacheModel( "models/v_desert_eagle.mdl" );
		PrecacheModel( "models/w_desert_eagle.mdl" );
		PrecacheModel( "models/p_desert_eagle.mdl" );
		PrecacheModel( "models/shell.mdl" );

		PrecacheSound( "weapons/desert_eagle_fire.wav" );
		PrecacheSound( "weapons/desert_eagle_reload.wav" );
		PrecacheSound( "weapons/desert_eagle_sight.wav" );
		PrecacheSound( "weapons/desert_eagle_sight2.wav" );
		PrecacheSound( "weapons/357_cock1.wav" );

		_fireEagle = PrecacheEvent( 1, "events/eagle.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		Id = WeaponId;

		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = "357",
			MaxAmmo1 = MaxCarry357,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = MaxClipSize,
			Slot = 1,
			Position = 2,
			Flags = 0,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy()
	{
		_spotVisible = true;

		return DefaultDeploy( "models/v_desert_eagle.mdl", "models/p_desert_eagle.mdl", AnimDraw, "onehanded", 0 );
	}

	public override void Holster( int skipLocal = 0 )
	{
		InReload = false;

		if ( !ClientSide && _laser is not null )
		{
			_laser.Remove();
			_laser = null;
			_spotVisible = false;
		}

		if ( !ClientSide )
		{
			Player.NextAttack = (float)(WeaponTimeBase + 0.5);
			TimeWeaponIdle = Util.SharedRandomFloat( (uint)Player.RandomSeed, 10f, 15f );
			SendWeaponAnim( AnimHolster );
		}
	}

	public override void WeaponIdle()
	{
		if ( !ClientSide )
			UpdateLaser();

		ResetEmptySound();

		Player.GetAutoaimVector( Player.Autoaim10Degrees );

		if ( TimeWeaponIdle > WeaponTimeBase || Clip == 0 )
			return;

		var random = Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 1f );
		int anim;

		if ( FireState != 0 )
		{
			if ( random > 0.5f )
			{
				anim = AnimIdle5;
				TimeWeaponIdle = WeaponTimeBase + 2f;
			}
			else
			{
				anim = AnimIdle4;
				TimeWeaponIdle = WeaponTimeBase + 2.5f;
			}
		}
		else if ( random <= 0.3f )
		{
			anim = AnimIdle1;
			TimeWeaponIdle = WeaponTimeBase + 2.5f;
		}
		else if ( random > 0.6f )
		{
			anim = AnimIdle3;
			TimeWeaponIdle = WeaponTimeBase + 1.633f;
		}
		else
		{
			anim = AnimIdle2;
			TimeWeaponIdle = WeaponTimeBase + 2.5f;
		}

		SendWeaponAnim( anim );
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
			if ( !InReload && FireOnEmpty )
			{
				PlayEmptySound();
				NextPrimaryAttack = (float)(WeaponTimeBase + 0.2);
			}

			return;
		}

		Player.WeaponVolume = NormalGunVolume;
		Player.WeaponFlash = NormalGunFlash;

		Clip--;

		Player.Effects |= Effects.MuzzleFlash;
		Player.SetAnimation( PlayerAnim.Attack1 );

		if ( !ClientSide && _laser is not null && FireState != 0 )
		{
			_laser.Effects |= Effects.NoDraw;
			_laser.Suspend( 0.6f );
		}

		MakeVectors( Player.ViewAngle + Player.PunchAngle );

		var source = Player.GetGunPosition();
		var aiming = Player.GetAutoaimVector( Player.Autoaim10Degrees );
		var spread = FireState != 0 ? 0.001f : 0.1f;

		var direction = Player.FireBulletsPlayer( 1, source, aiming, new Vector3( spread, spread, spread ), 8192f, Bullet.PlayerEagle, 0, 0, Player, Player.RandomSeed );

		PlaybackEvent( EventFlags.NotHost, Player, _fireEagle, 0f, Vector3.Zero, Vector3.Zero, direction.x, direction.y, 0, 0, Clip == 0 ? 1 : 0, 0 );

		NextPrimaryAttack = NextSecondaryAttack = GetNextAttackDelay( FireState != 0 ? 0.5f : 0.22f );

		if ( Clip == 0 && Player.AmmoSlot( PrimaryAmmoType ) <= 0 )
			Player.SetSuitUpdate( "!HEV_AMO0", false, 0 );

		TimeWeaponIdle = WeaponTimeBase + Util.SharedRandomFloat( (uint)Player.RandomSeed, 10f, 15f );

		if ( !ClientSide )
			UpdateLaser();
	}

	public override void SecondaryAttack()
	{
		if ( ClientSide )
		{
			NextSecondaryAttack = (float)(WeaponTimeBase + 0.5);
			return;
		}

		if ( FireState != 0 )
		{
			FireState = 0;

			if ( _laser is not null )
			{
				_laser.Remove();
				_laser = null;
				Sound.Emit( Player, SoundChannel.Weapon, "weapons/desert_eagle_sight2.wav", 1f, Server.AttenuationNormal );
			}
		}
		else
		{
			FireState = 1;
		}

		NextSecondaryAttack = (float)(WeaponTimeBase + 0.5);
	}

	public override void Reload()
	{
		if ( Player.AmmoSlot( PrimaryAmmoType ) <= 0 )
			return;

		if ( DefaultReload( MaxClipSize, Clip != 0 ? AnimReload : AnimReloadNoShot, 1.5f ) )
		{
			if ( !ClientSide && InReload && _laser is not null && FireState != 0 )
			{
				_laser.Effects |= Effects.NoDraw;
				_laser.Suspend( 1.6f );
				NextSecondaryAttack = (float)(WeaponTimeBase + 1.5);
			}

			TimeWeaponIdle = WeaponTimeBase + Util.SharedRandomFloat( (uint)Player.RandomSeed, 10f, 15f );
		}
	}

	private void UpdateLaser()
	{
		if ( InReload )
			return;

		if ( FireState == 0 || !_spotVisible )
			return;

		if ( _laser is null )
		{
			_laser = EagleLaser.CreateSpot( Server );
			Sound.Emit( Player, SoundChannel.Weapon, "weapons/desert_eagle_sight.wav", 1f, Server.AttenuationNormal );
		}

		MakeVectors( Player.ViewAngle );

		var source = Player.GetGunPosition();
		var end = source + (Globals.Forward * 8192f);
		var trace = Util.TraceLine( source, end, DontIgnoreMonsters, Player );

		Server.SetOrigin( _laser, trace.EndPos );
	}
}

[LinkEntityToClass( "ammo_eagleclip" )]
public class EagleAmmo : BasePlayerAmmo
{
	private const int Give = 7;

	public override void Spawn()
	{
		Precache();
		SetModel( "models/w_9mmclip.mdl" );
		base.Spawn();
	}

	public override void Precache()
	{
		PrecacheModel( "models/w_9mmclip.mdl" );
		PrecacheSound( "items/9mmclip1.wav" );
	}

	public override bool AddAmmo( BaseEntity other )
	{
		if ( other.GiveAmmo( Give, "357", Eagle.MaxCarry357 ) == -1 )
			return false;

		Sound.Emit( this, SoundChannel.Item, "items/9mmclip1.wav", 1f, Server.AttenuationNormal );
		return true;
	}
}
