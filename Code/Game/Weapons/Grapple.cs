using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "weapon_grapple" )]
public class Grapple : BasePlayerWeapon
{
	public const int WeaponId = 16;
	public const int WeaponWeight = 21;

	private const int AnimBreathe = 0;
	private const int AnimLongIdle = 1;
	private const int AnimShortIdle = 2;
	private const int AnimCough = 3;
	private const int AnimDown = 4;
	private const int AnimUp = 5;
	private const int AnimFire = 6;
	private const int AnimFireWaiting = 7;
	private const int AnimFireReached = 8;
	private const int AnimFireTravel = 9;
	private const int AnimFireRelease = 10;

	[Save( FieldType.Boolean )]
	private bool _latched;
	[Save( FieldType.PositionVector )]
	private Vector3 _targetPos;
	[Save( FieldType.Boolean )]
	private bool _missed;
	[Save( FieldType.ClassPtr )]
	private Beam _beam;

	public override int ItemSlot => 1;

	public override bool UseDecrement => true;

	public override void Spawn()
	{
		ClassName = "weapon_grapple";
		Precache();

		Id = WeaponId;
		SetModel( "models/w_bgrap.mdl" );
		Clip = -1;

		FallInit();
	}

	public override void Precache()
	{
		PrecacheModel( "models/v_bgrap.mdl" );
		PrecacheModel( "models/w_bgrap.mdl" );
		PrecacheModel( "models/p_bgrap.mdl" );
		PrecacheModel( "sprites/tongue.spr" );

		PrecacheSound( "weapons/bgrapple_release.wav" );
		PrecacheSound( "weapons/bgrapple_impact.wav" );
		PrecacheSound( "weapons/bgrapple_fire.wav" );
		PrecacheSound( "weapons/bgrapple_cough.wav" );
		PrecacheSound( "weapons/bgrapple_pull.wav" );
		PrecacheSound( "weapons/bgrapple_wait.wav" );
		PrecacheSound( "weapons/alienweap_draw.wav" );
		PrecacheSound( "barnacle/bcl_chew1.wav" );
		PrecacheSound( "barnacle/bcl_chew2.wav" );
		PrecacheSound( "barnacle/bcl_chew3.wav" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		Id = WeaponId;

		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = null,
			MaxAmmo1 = -1,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = NoClip,
			Slot = 0,
			Position = 3,
			Flags = 0,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy() => DefaultDeploy( "models/v_bgrap.mdl", "models/p_bgrap.mdl", AnimUp, "gauss", 0 );

	public override void Holster( int skipLocal = 0 )
	{
		if ( _latched )
			EndAttack();

		if ( !ClientSide )
		{
			Player.NextAttack = (float)(WeaponTimeBase + 0.5);
			SendWeaponAnim( AnimDown );
		}
	}

	public override void WeaponIdle()
	{
		ResetEmptySound();

		if ( _latched || _missed )
			EndAttack();

		if ( TimeWeaponIdle > WeaponTimeBase )
			return;

		var random = Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 1f );
		int anim;

		if ( random <= 0.5f )
		{
			anim = AnimLongIdle;
			TimeWeaponIdle = WeaponTimeBase + 10f;
		}
		else if ( random > 0.95f )
		{
			anim = AnimCough;
			TimeWeaponIdle = WeaponTimeBase + 4.6f;

			if ( ClientSide )
				ClientWeapons.PlaySound( "weapons/bgrapple_cough.wav", 1f );
			else
				Sound.Emit( Player, SoundChannel.Static, "weapons/bgrapple_cough.wav", 1f, Server.AttenuationNormal );
		}
		else
		{
			anim = AnimBreathe;
			TimeWeaponIdle = WeaponTimeBase + 2.566f;
		}

		SendWeaponAnim( anim );
	}

	private void EndAttack()
	{
		_latched = false;
		_missed = false;

		if ( !ClientSide )
		{
			if ( _beam is not null )
			{
				_beam.Remove();
				_beam = null;
			}

			Sound.Emit( Player, SoundChannel.Static, "weapons/bgrapple_release.wav", 0.98f, Server.AttenuationNormal );
			Sound.Stop( Player, SoundChannel.Static, "weapons/bgrapple_pull.wav" );
		}

		SendWeaponAnim( AnimFireReached );
		TimeWeaponIdle = WeaponTimeBase;
		NextPrimaryAttack = NextSecondaryAttack = WeaponTimeBase + 1f;

		if ( !ClientSide && Player.IsAlive )
		{
			Player.SetAnimation( PlayerAnim.Idle );
			Player.MoveType = MoveType.Walk;
		}
	}

	public override void SecondaryAttack()
	{
		if ( _latched )
			EndAttack();
		else if ( !ClientSide )
			Player.MoveType = MoveType.Walk;
	}

	public override void PrimaryAttack()
	{
		if ( _missed )
		{
			TimeWeaponIdle = WeaponTimeBase + 0.1f;
			return;
		}

		if ( ClientSide )
		{
			if ( !_latched )
			{
				SendWeaponAnim( AnimFire );
				PlaybackSound( "weapons/bgrapple_fire.wav" );
				_latched = true;
			}

			NextPrimaryAttack = WeaponTimeBase + 0.01f;
			NextSecondaryAttack = WeaponTimeBase + 1f;
			TimeWeaponIdle = WeaponTimeBase + 0.1f;
			return;
		}

		if ( _latched )
		{
			var delta = _targetPos - (Player.Origin + Player.ViewOffset);
			var velocity = Player.Velocity + delta;
			var length = MathLib.Length( velocity );

			if ( length > 450f )
				velocity = velocity * (450f / length);

			Player.Velocity = velocity;
			Player.MoveType = MoveType.Fly;
			Player.EntityFlags |= EntityFlags.ImmuneLava;

			if ( _beam is not null )
			{
				_beam.PointsInit( Player.Origin + Player.ViewOffset, _targetPos );
				_beam.SetEndPos( _targetPos );
			}
		}
		else
		{
			SendWeaponAnim( AnimFire );
			MakeVectors( Player.ViewAngle + Player.PunchAngle );

			var source = Player.GetGunPosition();
			var end = source + (Globals.Forward * 2048f);
			var trace = Util.TraceLine( source, end, DontIgnoreMonsters, Player );

			PlaybackSound( "weapons/bgrapple_fire.wav" );

			if ( trace.Fraction < 1f && !trace.StartSolid && trace.Fraction > 0f )
			{
				_latched = true;
				_targetPos = trace.EndPos;

				_beam = Beam.BeamCreate( Server, "sprites/tongue.spr", 16 );
				_beam.PointsInit( source, _targetPos );
				_beam.SetColor( 255, 255, 255 );
				_beam.SetBrightness( 100 );
				_beam.RenderAmt = 100f;
			}
			else
			{
				_missed = true;
				TimeWeaponIdle = WeaponTimeBase + 0.1f;
				NextPrimaryAttack = WeaponTimeBase + 0.1f;
				return;
			}
		}

		NextPrimaryAttack = WeaponTimeBase + 0.01f;
		NextSecondaryAttack = WeaponTimeBase + 1f;
		TimeWeaponIdle = WeaponTimeBase + 0.1f;
	}

	private void PlaybackSound( string sample )
	{
		if ( ClientSide )
			ClientWeapons.PlaySound( sample, 0.98f );
		else
			Sound.Emit( Player, SoundChannel.Weapon, sample, 0.98f, Server.AttenuationNormal );
	}
}
