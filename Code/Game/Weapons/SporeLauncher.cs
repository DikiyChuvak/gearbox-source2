using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "spore" )]
public class Spore : BaseEntity
{
	public const int TypeRocket = 0;
	public const int TypeGrenade = 1;

	[Save( FieldType.Integer )]
	private int _sporeType;
	[Save( FieldType.Time )]
	private float _igniteTime;
	[Save( FieldType.Boolean )]
	private bool _isAI;
	[Save( FieldType.Boolean )]
	private bool _puked;
	[Save( FieldType.Time )]
	private float _soundDelay;

	public static Spore Create( Vector3 origin, Vector3 anglesOrVelocity, BaseEntity owner, int type, bool isAI = false, bool puked = false )
	{
		var spore = owner.Server.CreateEntity<Spore>();

		spore.SetOrigin( origin );
		spore._sporeType = type;

		if ( isAI )
		{
			spore.Velocity = anglesOrVelocity;
			spore.Angles = MathLib.VectorAngles( anglesOrVelocity );
		}
		else
		{
			spore.Angles = anglesOrVelocity;
		}

		spore._isAI = isAI;
		spore._puked = puked;

		spore.Spawn();

		spore.Owner = owner;
		spore.ClassName = "spore";

		return spore;
	}

	public override void Precache()
	{
		PrecacheModel( "models/spore.mdl" );
		PrecacheModel( "sprites/glow01.spr" );
		PrecacheModel( "sprites/spore_exp_01.spr" );
		PrecacheModel( "sprites/spore_exp_c_01.spr" );
		PrecacheModel( "sprites/tinyspit.spr" );

		PrecacheSound( "weapons/splauncher_impact.wav" );
		PrecacheSound( "weapons/splauncher_bounce.wav" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = _sporeType == TypeGrenade ? MoveType.Bounce : MoveType.Fly;
		Solid = Solid.BBox;

		SetModel( "models/spore.mdl" );
		SetSize( Vector3.Zero, Vector3.Zero );
		SetOrigin( Origin );

		SetThink( FlyThink );

		if ( _sporeType == TypeGrenade )
		{
			SetTouch( BounceTouch );

			if ( !_puked )
				Angles = Angles with { x = Angles.x - (Server.RandomLong( -5, 5 ) + 30) };
		}
		else
		{
			SetTouch( RocketTouch );
		}

		MakeVectors( Angles );

		if ( !_isAI )
		{
			if ( _sporeType != TypeGrenade )
				Velocity = Globals.Forward * 1200f;

			Gravity = 1f;
		}
		else
		{
			Gravity = 0.5f;
			Friction = 0.7f;
		}

		Damage = HalfLifeDll.SkillData.PlrDmgSpore;
		_igniteTime = Globals.Time;

		NextThink = (float)(Globals.Time + 0.01);
	}

	private void IgniteThink()
	{
		SetThink( null );
		SetTouch( null );

		Sound.Emit( this, SoundChannel.Weapon, "weapons/splauncher_impact.wav", 1f, Server.AttenuationNormal );

		var owner = Owner as BaseEntity;
		Combat.RadiusDamage( Origin, this, owner, Damage, 200f, ClassNone, DamageBlast | DamageAlwaysGib );

		SetThink( SubRemove );
		NextThink = Globals.Time;
	}

	private void FlyThink()
	{
		var delay = _isAI ? 4f : 2f;

		if ( _sporeType != TypeGrenade || Globals.Time <= _igniteTime + delay )
		{
			NextThink = (float)(Globals.Time + 0.03);
		}
		else
		{
			SetThink( IgniteThink );
		}
	}

	private void RocketTouch( BaseEntity other )
	{
		if ( other.DamageMode != DamageNo )
			other.TakeDamage( this, Owner as BaseEntity, HalfLifeDll.SkillData.PlrDmgSpore, DamageGeneric );

		IgniteThink();
	}

	private void BounceTouch( BaseEntity other )
	{
		if ( other.DamageMode == DamageNo )
		{
			if ( other != Owner )
			{
				if ( Globals.Time > _soundDelay )
				{
					SoundEnt.InsertSound( WorldSound.Danger, Origin, (int)(Damage / 0.4f), 0.3f );
					_soundDelay = (float)(Globals.Time + 1.0);
				}

				if ( (EntityFlags & EntityFlags.OnGround) == EntityFlags.OnGround )
				{
					Velocity *= 0.5f;
				}
				else
				{
					Sound.EmitDyn( this, SoundChannel.Voice, "weapons/splauncher_bounce.wav", 0.25f, Server.AttenuationNormal, 0, Server.PitchNormal );
				}
			}
		}
		else
		{
			other.TakeDamage( this, Owner as BaseEntity, HalfLifeDll.SkillData.PlrDmgSpore, DamageGeneric );
			IgniteThink();
		}
	}
}

[LinkEntityToClass( "weapon_sporelauncher" )]
public class SporeLauncher : BasePlayerWeapon
{
	public const int WeaponId = 22;
	public const int WeaponWeight = 20;
	public const int MaxClipSize = 5;
	public const int DefaultGive = 5;
	public const int MaxCarrySpores = 20;

	private const int AnimIdle = 0;
	private const int AnimFidget = 1;
	private const int AnimReloadReach = 2;
	private const int AnimReload = 3;
	private const int AnimAim = 4;
	private const int AnimFire = 5;
	private const int AnimHolster = 6;
	private const int AnimDraw = 7;
	private const int AnimIdle2 = 8;

	private const int ReloadNone = 0;
	private const int ReloadEffects = 1;
	private const int ReloadOne = 2;

	private int _fireSpore;
	[Save( FieldType.Integer )]
	private int _reloadState;
	[Save( FieldType.Time )]
	private float _nextReload;

	public override int ItemSlot => 4;

	public override bool UseDecrement => true;

	public override bool ShouldWeaponIdle => true;

	public override void Spawn()
	{
		ClassName = "weapon_sporelauncher";
		Precache();

		Id = WeaponId;
		SetModel( "models/w_spore_launcher.mdl" );
		DefaultAmmo = DefaultGive;

		FallInit();

		Sequence = 0;
		AnimTime = Globals.Time;
		FrameRate = 1f;
	}

	public override void Precache()
	{
		PrecacheModel( "models/w_spore_launcher.mdl" );
		PrecacheModel( "models/v_spore_launcher.mdl" );
		PrecacheModel( "models/p_spore_launcher.mdl" );

		PrecacheSound( "weapons/splauncher_fire.wav" );
		PrecacheSound( "weapons/splauncher_altfire.wav" );
		PrecacheSound( "weapons/splauncher_bounce.wav" );
		PrecacheSound( "weapons/splauncher_reload.wav" );
		PrecacheSound( "weapons/splauncher_pet.wav" );

		if ( !ClientSide )
			Util.PrecacheOther( "spore" );

		_fireSpore = PrecacheEvent( 1, "events/spore.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		Id = WeaponId;

		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = "spores",
			MaxAmmo1 = MaxCarrySpores,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = MaxClipSize,
			Slot = 6,
			Position = 0,
			Flags = 0,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy() => DefaultDeploy( "models/v_spore_launcher.mdl", "models/p_spore_launcher.mdl", AnimDraw, "rpg", 0 );

	public override void Holster( int skipLocal = 0 )
	{
		_reloadState = ReloadNone;
		InSpecialReload = 0;

		if ( !ClientSide )
		{
			Player.NextAttack = (float)(WeaponTimeBase + 0.5);
			SendWeaponAnim( AnimHolster );
		}
	}

	public override void WeaponIdle()
	{
		ResetEmptySound();
		Player.GetAutoaimVector( Player.Autoaim10Degrees );

		if ( TimeWeaponIdle >= WeaponTimeBase )
			return;

		if ( Clip == 0 && _reloadState == ReloadNone && Player.AmmoSlot( PrimaryAmmoType ) != 0 )
		{
			Reload();
		}
		else if ( _reloadState != ReloadNone )
		{
			if ( Clip != MaxClipSize && Player.AmmoSlot( PrimaryAmmoType ) != 0 )
			{
				Reload();
			}
			else
			{
				SendWeaponAnim( AnimAim );
				_reloadState = ReloadNone;
				InSpecialReload = 0;
				TimeWeaponIdle = WeaponTimeBase + 0.83f;
			}
		}
		else
		{
			var random = Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 1f );
			int anim;

			if ( random <= 0.75f )
			{
				anim = AnimIdle;
				TimeWeaponIdle = WeaponTimeBase + 2f;
			}
			else if ( random <= 0.95f )
			{
				anim = AnimIdle2;
				TimeWeaponIdle = WeaponTimeBase + 4f;
			}
			else
			{
				anim = AnimFidget;
				TimeWeaponIdle = WeaponTimeBase + 4f;

				if ( ClientSide )
					ClientWeapons.PlaySound( "weapons/splauncher_pet.wav", 0.7f );
				else
					Sound.Emit( Player, SoundChannel.Item, "weapons/splauncher_pet.wav", 0.7f, Server.AttenuationNormal );
			}

			SendWeaponAnim( anim );
		}
	}

	private void FireSpore( int type )
	{
		if ( Clip != 0 )
		{
			Player.WeaponVolume = LoudGunVolume;
			Player.WeaponFlash = BrightGunFlash;

			if ( !ClientSide )
			{
				Player.SetAnimation( PlayerAnim.Attack1 );

				var aimAngles = Player.ViewAngle + Player.PunchAngle;
				MakeVectors( aimAngles );

				var source = Player.GetGunPosition() + (Globals.Forward * 16f) + (Globals.Right * 8f) + (Globals.Up * -8f);
				var aim = Player.GetAutoaimVector( Player.Autoaim10Degrees );

				if ( type == Spore.TypeRocket )
				{
					var spore = Spore.Create( source, aimAngles + aim, Player, Spore.TypeRocket );
					MakeVectors( aimAngles + aim );
					spore.Velocity += Vector3.Dot( spore.Velocity, Globals.Forward ) * Globals.Forward;
				}
				else
				{
					MakeVectors( aimAngles );
					var spore = Spore.Create( source, aimAngles + aim, Player, Spore.TypeGrenade );
					spore.Velocity = Player.Velocity + (Globals.Forward * 800f);
				}
			}

			PlaybackEvent( EventFlags.NotHost, Player, _fireSpore, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, type, 0, 0, 0 );
			Clip--;
		}

		NextPrimaryAttack = NextSecondaryAttack = TimeWeaponIdle = WeaponTimeBase + 0.5f;
		_reloadState = ReloadNone;
		InSpecialReload = 0;
	}

	public override void PrimaryAttack() => FireSpore( Spore.TypeRocket );

	public override void SecondaryAttack() => FireSpore( Spore.TypeGrenade );

	public override void Reload()
	{
		if ( Player.AmmoSlot( PrimaryAmmoType ) <= 0 || Clip == MaxClipSize || NextPrimaryAttack > WeaponTimeBase )
			return;

		if ( _reloadState == ReloadNone )
		{
			SendWeaponAnim( AnimReloadReach );
			_reloadState = ReloadEffects;
			InSpecialReload = 1;
			Player.NextAttack = WeaponTimeBase + 0.66f;
			TimeWeaponIdle = WeaponTimeBase + 0.66f;
			NextPrimaryAttack = WeaponTimeBase + 0.66f;
			NextSecondaryAttack = WeaponTimeBase + 0.66f;
		}
		else if ( _reloadState == ReloadEffects )
		{
			if ( TimeWeaponIdle > WeaponTimeBase )
				return;

			_reloadState = ReloadOne;
			InSpecialReload = 2;

			if ( !ClientSide )
				Sound.Emit( Player, SoundChannel.Item, "weapons/splauncher_reload.wav", 0.7f, Server.AttenuationNormal );

			SendWeaponAnim( AnimReload );
			_nextReload = WeaponTimeBase + 1f;
			TimeWeaponIdle = WeaponTimeBase + 1f;
		}
		else
		{
			if ( !ClientSide )
			{
				Clip += 1;
				Player.SetAmmoSlot( PrimaryAmmoType, Player.AmmoSlot( PrimaryAmmoType ) - 1 );
			}

			_reloadState = ReloadEffects;
			InSpecialReload = 1;
		}
	}
}

[LinkEntityToClass( "ammo_spore" )]
public class SporeAmmo : BasePlayerAmmo
{
	public override void Precache()
	{
		PrecacheModel( "models/spore_ammo.mdl" );
		PrecacheSound( "weapons/spore_ammo.wav" );
	}

	public override void Spawn()
	{
		Precache();
		SetModel( "models/spore_ammo.mdl" );
		base.Spawn();
	}

	public override bool AddAmmo( BaseEntity other )
	{
		if ( other.GiveAmmo( 1, "spores", SporeLauncher.MaxCarrySpores ) == -1 )
			return false;

		Sound.Emit( this, SoundChannel.Item, "weapons/spore_ammo.wav", 1f, Server.AttenuationNormal );
		return true;
	}
}
