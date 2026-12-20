using System;
using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "info_displacer_earth_target" )]
public class InfoDisplacerEarthTarget : PointEntity
{
}

[LinkEntityToClass( "info_displacer_xen_target" )]
public class InfoDisplacerXenTarget : PointEntity
{
}

[LinkEntityToClass( "trigger_xen_return" )]
public class TriggerXenReturn : BaseTrigger
{
	public override void Spawn()
	{
		InitTrigger();
		SetTouch( ReturnTouch );
		SetUse( null );
	}

	private void ReturnTouch( BaseEntity other )
	{
		if ( other is not Player player )
			return;

		BaseEntity target = null;
		var bestDist = 8192f;
		BaseEntity next = null;

		while ( (next = Util.FindEntityByClassname( next, "info_displacer_earth_target" )) is not null )
		{
			var dist = MathLib.Length( player.DisplacerReturn - next.Origin );

			if ( dist < bestDist )
			{
				target = next;
				bestDist = dist;
			}
		}

		if ( target is not null )
		{
			var dest = target.Origin;
			dest.z = (float)(dest.z - player.Mins.z + 1f);

			Server.SetOrigin( player, dest );
			player.Angles = target.Angles;
			player.ViewAngle = target.Angles;
			player.FixAngle = 1;
			player.BaseVelocity = Vector3.Zero;
			player.Velocity = Vector3.Zero;
			player.Gravity = 1f;
			Sound.Emit( player, SoundChannel.Weapon, "weapons/displacer_self.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
		}
	}
}

[LinkEntityToClass( "displacer_ball" )]
public class DisplacerBall : BaseEntity
{
	private static readonly HashSet<string> DisplaceTargets = new( StringComparer.OrdinalIgnoreCase )
	{
		"monster_bloater", "monster_snark", "monster_shockroach", "monster_rat", "monster_alien_babyvoltigore",
		"monster_babycrab", "monster_cockroach", "monster_flyer_flock", "monster_headcrab", "monster_leech",
		"monster_alien_controller", "monster_alien_slave", "monster_barney", "monster_bullchicken",
		"monster_cleansuit_scientist", "monster_houndeye", "monster_human_assassin", "monster_human_grunt",
		"monster_human_grunt_ally", "monster_human_medic_ally", "monster_human_torch_ally",
		"monster_male_assassin", "monster_otis", "monster_pitdrone", "monster_scientist", "monster_zombie",
		"monster_zombie_barney", "monster_zombie_soldier", "monster_alien_grunt", "monster_alien_voltigore",
		"monster_assassin_repel", "monster_grunt_ally_repel", "monster_gonome", "monster_grunt_repel",
		"monster_ichthyosaur", "monster_shocktrooper"
	};

	[Save( FieldType.EHandle )]
	private BaseEntity _displacedTarget;
	[Save( FieldType.Boolean )]
	private bool _fizzle;

	public static DisplacerBall Create( Vector3 origin, Vector3 angles, BaseEntity owner, bool fizzle = false )
	{
		var server = owner.Server;
		var ball = server.CreateEntity<DisplacerBall>();

		ball.ClassName = "displacer_ball";
		ball.SetOrigin( origin );
		ball.Angles = angles with { x = -angles.x };
		MakeStaticVectors( angles, out var forward, out _, out _ );
		ball.Velocity = forward * 500f;
		ball.Owner = owner;
		ball._fizzle = fizzle;

		ball.Spawn();
		return ball;
	}

	private static void MakeStaticVectors( Vector3 angles, out Vector3 forward, out Vector3 right, out Vector3 up )
	{
		var g = new GlobalVars();
		g.MakeVectors( angles );
		forward = g.Forward;
		right = g.Right;
		up = g.Up;
	}

	public override void Precache()
	{
		PrecacheModel( "sprites/exit1.spr" );
		PrecacheModel( "sprites/lgtning.spr" );
		PrecacheModel( "sprites/disp_ring.spr" );
		PrecacheSound( "weapons/displacer_impact.wav" );
		PrecacheSound( "weapons/displacer_teleport.wav" );
	}

	public override void Spawn()
	{
		Precache();

		MoveType = MoveType.Fly;
		Solid = Solid.BBox;

		SetModel( "sprites/exit1.spr" );
		SetOrigin( Origin );
		SetSize( Vector3.Zero, Vector3.Zero );

		RenderMode = RenderMode.TransAdd;
		RenderAmt = 255f;
		Scale = 0.75f;

		SetTouch( BallTouch );
		SetThink( FlyThink );
		NextThink = (float)(Globals.Time + 0.2);
	}

	public override int Classify() => ClassNone;

	private void FlyThink()
	{
		NextThink = (float)(Globals.Time + 0.05);

		if ( _fizzle && Globals.Time > LTime + 0.05f )
		{
			FizzleThink();
			return;
		}
	}

	private void BallTouch( BaseEntity other )
	{
		if ( _fizzle )
		{
			FizzleThink();
			return;
		}

		Velocity = Vector3.Zero;
		SetTouch( null );
		SetThink( null );

		if ( other is Player player )
		{
			var spot = HalfLifeDll.GameRules.GetPlayerSpawnSpot( player );

			player.EntityFlags = EntityFlags.Client;
			player.LastFallVelocity = 0f;
			player.Sequence = player.LookupActivity( (int)Activity.Idle );
			player.Origin = spot.Origin + new Vector3( 0f, 0f, 37f );
			player.Velocity = Vector3.Zero;
		}

		if ( other is not null && !other.IsPlayer && other.IsAlive && DisplaceTargets.Contains( other.ClassName ) )
		{
			_displacedTarget = other;
			other.Killed( this, GibNever );
		}

		BaseVelocity = Vector3.Zero;
		Velocity = Vector3.Zero;
		Solid = Solid.Not;
		SetOrigin( Origin );

		// Brief delay then finish the effect.
		SetThink( KillThink );
		NextThink = (float)(Globals.Time + 0.2);
	}

	private void KillThink()
	{
		if ( _displacedTarget is not null && _displacedTarget.IsAlive )
		{
			_displacedTarget.SetThink( _displacedTarget.SubRemove );
			_displacedTarget.NextThink = (float)(Globals.Time + 0.1);
		}

		SetThink( ExplodeThink );
		NextThink = (float)(Globals.Time + 0.2);
	}

	private void FizzleThink()
	{
		var owner = Owner as BaseEntity;
		Owner = null;

		Combat.RadiusDamage( Origin, this, owner, HalfLifeDll.SkillData.PlrDmgDisplacerOther, 128f, ClassNone, DamageBlast | DamageAlwaysGib );
		Sound.Emit( this, SoundChannel.Weapon, "weapons/displacer_impact.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
		Remove();
	}

	private void ExplodeThink()
	{
		var owner = Owner as BaseEntity;
		Owner = null;

		Combat.RadiusDamage( Origin, this, owner, HalfLifeDll.SkillData.PlrDmgDisplacerOther, HalfLifeDll.SkillData.PlrRadiusDisplacer, ClassNone, DamageBlast | DamageAlwaysGib );
		Sound.Emit( this, SoundChannel.Weapon, "weapons/displacer_teleport.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
		Remove();
	}
}

[LinkEntityToClass( "weapon_displacer" )]
public class Displacer : BasePlayerWeapon
{
	public const int WeaponId = 20;
	public const int WeaponWeight = 10;
	public const int DefaultGive = 40;
	public const int MaxCarryUranium = 100;
	public const int PrimaryCost = 20;
	public const int SecondaryCost = 60;

	private const int AnimIdle1 = 0;
	private const int AnimIdle2 = 1;
	private const int AnimSpinup = 2;
	private const int AnimSpin = 3;
	private const int AnimFire = 4;
	private const int AnimDraw = 5;
	private const int AnimHolster = 6;

	private const int ModeStarted = 0;
	private const int ModeSpinningUp = 1;
	private const int ModeSpinning = 2;
	private const int ModeFired = 3;

	private int _fireEvent;
	[Save( FieldType.Time )]
	private float _startTime;
	[Save( FieldType.Boolean )]
	private bool _altFire;
	[Save( FieldType.Integer )]
	private int _mode;

	public override int ItemSlot => 4;

	public override bool UseDecrement => true;

	public override void Spawn()
	{
		ClassName = "weapon_displacer";
		Precache();

		Id = WeaponId;
		SetModel( "models/w_displacer.mdl" );
		DefaultAmmo = DefaultGive;

		FallInit();
	}

	public override void Precache()
	{
		PrecacheModel( "models/v_displacer.mdl" );
		PrecacheModel( "models/w_displacer.mdl" );
		PrecacheModel( "models/p_displacer.mdl" );
		PrecacheModel( "sprites/shockwave.spr" );

		PrecacheSound( "weapons/displacer_fire.wav" );
		PrecacheSound( "weapons/displacer_self.wav" );
		PrecacheSound( "weapons/displacer_spin.wav" );
		PrecacheSound( "weapons/displacer_spin2.wav" );
		PrecacheSound( "buttons/button11.wav" );

		if ( !ClientSide )
			Util.PrecacheOther( "displacer_ball" );

		_fireEvent = PrecacheEvent( 1, "events/displacer.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		Id = WeaponId;

		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = "uranium",
			MaxAmmo1 = MaxCarryUranium,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = NoClip,
			Slot = 5,
			Position = 1,
			Flags = 0,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy() => DefaultDeploy( "models/v_displacer.mdl", "models/p_displacer.mdl", AnimDraw, "egon", 0 );

	public override void Holster( int skipLocal = 0 )
	{
		InReload = false;
		SetThink( null );

		if ( ClientSide )
			return;

		Sound.Stop( Player, SoundChannel.Weapon, "weapons/displacer_spin.wav" );

		if ( _mode is ModeStarted or ModeSpinningUp )
			Player.SetAmmoSlot( PrimaryAmmoType, Player.AmmoSlot( PrimaryAmmoType ) - (_altFire ? SecondaryCost : PrimaryCost) );

		Player.NextAttack = (float)(WeaponTimeBase + 1f);
		TimeWeaponIdle = WeaponTimeBase + Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 5f );
		SendWeaponAnim( AnimHolster );
	}

	public override void WeaponIdle()
	{
		ResetEmptySound();
		Player.GetAutoaimVector( Player.Autoaim10Degrees );

		if ( TimeWeaponIdle > WeaponTimeBase )
			return;

		var random = Server.RandomFloat( 0f, 1f );
		SendWeaponAnim( random <= 0.5f ? AnimIdle1 : AnimIdle2 );
		TimeWeaponIdle = WeaponTimeBase + 3f;
	}

	public override void PrimaryAttack()
	{
		if ( ClientSide )
		{
			NextPrimaryAttack = NextSecondaryAttack = TimeWeaponIdle = WeaponTimeBase + 2.5f;
			SendWeaponAnim( AnimSpinup );
			PlaybackEvent( EventFlags.NotHost, Player, _fireEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, ModeSpinningUp, 0, 0, 0 );
			return;
		}

		if ( Player.AmmoSlot( PrimaryAmmoType ) >= PrimaryCost )
		{
			_altFire = false;
			_mode = ModeStarted;
			SetThink( SpinupThink );
			NextThink = Globals.Time;
			Sound.Emit( Player, SoundChannel.Weapon, "weapons/displacer_spin.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
			NextPrimaryAttack = NextSecondaryAttack = TimeWeaponIdle = WeaponTimeBase + 2.5f;
		}
		else
		{
			Sound.Emit( Player, SoundChannel.Weapon, "buttons/button11.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
			NextPrimaryAttack = NextSecondaryAttack = WeaponTimeBase + 0.5f;
		}
	}

	public override void SecondaryAttack()
	{
		if ( ClientSide )
		{
			NextPrimaryAttack = NextSecondaryAttack = TimeWeaponIdle = WeaponTimeBase + 1.5f;
			SendWeaponAnim( AnimSpinup );
			PlaybackEvent( EventFlags.NotHost, Player, _fireEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, ModeSpinningUp, 0, 0, 0 );
			return;
		}

		if ( Player.AmmoSlot( PrimaryAmmoType ) >= SecondaryCost )
		{
			_altFire = true;
			_mode = ModeStarted;
			SetThink( AltSpinupThink );
			NextThink = Globals.Time;
			Sound.Emit( Player, SoundChannel.Weapon, "weapons/displacer_spin2.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
			NextPrimaryAttack = NextSecondaryAttack = TimeWeaponIdle = WeaponTimeBase + 1.5f;
		}
		else
		{
			Sound.Emit( Player, SoundChannel.Weapon, "buttons/button11.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
			NextPrimaryAttack = NextSecondaryAttack = WeaponTimeBase + 0.5f;
		}
	}

	public override void Reload()
	{
	}

	private void SpinupCommon( bool alt )
	{
		if ( _mode == ModeStarted )
		{
			SendWeaponAnim( AnimSpinup );
			_mode = ModeSpinningUp;
			PlaybackEvent( EventFlags.NotHost, Player, _fireEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, _mode, 0, 0, 0 );
			_startTime = Globals.Time;
		}

		if ( _mode <= ModeSpinningUp && Globals.Time > _startTime + 0.9f )
		{
			_mode = ModeSpinning;
			SetThink( alt ? AltFireThink : FireThink );
			NextThink = (float)(Globals.Time + 0.1);
		}

		NextThink = (float)(Globals.Time + 0.1);
	}

	private void SpinupThink() => SpinupCommon( false );

	private void AltSpinupThink() => SpinupCommon( true );

	private void FireThink()
	{
		var ammoType = PrimaryAmmoType;

		Player.SetAmmoSlot( ammoType, Player.AmmoSlot( ammoType ) - PrimaryCost );

		Player.WeaponVolume = LoudGunVolume;
		Player.WeaponFlash = BrightGunFlash;

		SendWeaponAnim( AnimFire );
		Player.SetAnimation( PlayerAnim.Attack1 );
		Player.Effects |= Effects.MuzzleFlash;

		Sound.Emit( this, SoundChannel.Weapon, "weapons/displacer_fire.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );

		var aimAngles = Player.ViewAngle + Player.PunchAngle;
		MakeVectors( aimAngles );

		var source = Player.GetGunPosition();
		DisplacerBall.Create( source, aimAngles, Player );

		if ( Player.AmmoSlot( ammoType ) == 0 )
			Player.SetSuitUpdate( "!HEV_AMO0", false, 0 );

		SetThink( null );
	}

	private void AltFireThink()
	{
		Sound.Stop( Player, SoundChannel.Weapon, "weapons/displacer_spin.wav" );

		Player.DisplacerReturn = Player.Origin;

		if ( Player.IsOnRope )
		{
			Player.MoveType = MoveType.Walk;
			Player.Solid = Solid.SlideBox;
			Player.SetOnRopeState( false );
			Player.GetRope()?.DetachObject();
			Player.SetRope( null );
			Player.SetIsClimbing( false );
		}

		var destination = Util.FindEntityByClassname( null, "info_displacer_xen_target" );

		if ( destination is not null )
		{
			var newOrigin = destination.Origin + new Vector3( 0f, 0f, 37f );

			Server.SetOrigin( Player, newOrigin );
			Player.Angles = destination.Angles;
			Player.ViewAngle = destination.Angles;
			Player.FixAngle = 1;
			Player.BaseVelocity = Vector3.Zero;
			Player.Velocity = Vector3.Zero;
			Player.Gravity = 0.6f;

			NextPrimaryAttack = NextSecondaryAttack = WeaponTimeBase + 2f;
			SetThink( null );

			Player.WeaponVolume = LoudGunVolume;
			Player.WeaponFlash = BrightGunFlash;

			PlaybackEvent( EventFlags.NotHost, Player, _fireEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, ModeFired, 0, 1, 0 );
			Sound.Emit( Player, SoundChannel.Weapon, "weapons/displacer_self.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );

			Player.SetAmmoSlot( PrimaryAmmoType, Player.AmmoSlot( PrimaryAmmoType ) - SecondaryCost );

			DisplacerBall.Create( Player.DisplacerReturn, new Vector3( 90f, 0f, 0f ), Player );

			if ( Player.AmmoSlot( PrimaryAmmoType ) <= 0 )
				Player.SetSuitUpdate( "!HEV_AMO0", false, 0 );

			TimeWeaponIdle = WeaponTimeBase;
		}
		else
		{
			Sound.Emit( Player, SoundChannel.Weapon, "buttons/button11.wav", Server.RandomFloat( 0.8f, 0.9f ), Server.AttenuationNormal );
		}
	}
}
