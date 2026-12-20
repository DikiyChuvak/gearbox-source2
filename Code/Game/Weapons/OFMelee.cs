using GoldSrc;

namespace HalfLife;

public abstract class BaseOfMelee : BasePlayerWeapon
{
	protected const int BodyHitVolume = 128;
	protected const int WallHitVolume = 512;

	protected static readonly Vector3 DuckHullMin = new( -16f, -16f, -18f );
	protected static readonly Vector3 DuckHullMax = new( 16f, 16f, 18f );

	protected int SwingCount;
	protected Trace HitTrace;
	protected int MeleeEvent;

	public override bool UseDecrement => true;

	protected static void FindHullIntersection( Vector3 source, ref Trace trace, Vector3 mins, Vector3 maxs, Edict entity )
	{
		Vector3[] minMaxs = [mins, maxs];

		var distance = 1e6f;
		var hullEnd = source + ((trace.EndPos - source) * 2f);
		var tempTrace = Util.TraceLine( source, hullEnd, DontIgnoreMonsters, entity );

		if ( tempTrace.Fraction < 1f )
		{
			trace = tempTrace;
			return;
		}

		for ( var i = 0; i < 2; i++ )
		{
			for ( var j = 0; j < 2; j++ )
			{
				for ( var k = 0; k < 2; k++ )
				{
					var end = new Vector3( hullEnd.x + minMaxs[i].x, hullEnd.y + minMaxs[j].y, hullEnd.z + minMaxs[k].z );
					tempTrace = Util.TraceLine( source, end, DontIgnoreMonsters, entity );

					if ( tempTrace.Fraction >= 1f )
						continue;

					var thisDistance = MathLib.Length( tempTrace.EndPos - source );

					if ( thisDistance < distance )
					{
						trace = tempTrace;
						distance = thisDistance;
					}
				}
			}
		}
	}

	protected Trace MeleeTrace( out Vector3 end )
	{
		MakeVectors( Player.ViewAngle );

		var source = Player.GetGunPosition();
		end = source + (Globals.Forward * 32f);
		var trace = TraceLine( source, end, DontIgnoreMonsters, Player );

		if ( !ClientSide && trace.Fraction >= 1f )
		{
			trace = Util.TraceHull( source, end, DontIgnoreMonsters, HeadHull, Player );

			if ( trace.Fraction < 1f )
			{
				if ( (trace.Ent ?? World) is not BaseEntity hit || hit.IsBspModel )
					FindHullIntersection( source, ref trace, DuckHullMin, DuckHullMax, Player );

				end = trace.EndPos;
			}
		}

		return trace;
	}

	protected void MeleeImpact( in Trace trace, Vector3 source, Vector3 end, float damage, float halfDamageWindow, string[] missSounds, string[] bodySounds, string[] wallSounds, string eventName, int animHitStart, int animHitCount, int animMiss, int eventParam2 = 0 )
	{
		var entity = (trace.Ent ?? World) as BaseEntity;

		if ( !ClientSide )
		{
			Combat.RagdollImpact( source, trace.EndPos );
			Combat.ClearMultiDamage();

			var dmg = NextPrimaryAttack + halfDamageWindow <= WeaponTimeBase || HalfLifeDll.GameRules.IsMultiplayer() ? damage : damage / 2f;

			ScenePhysicsDamage.MeleeImpact( trace, dmg, Globals.Forward );
			entity.TraceAttack( Player, dmg, Globals.Forward, trace, DamageClub );
			Combat.ApplyMultiDamage( Player, Player );

			var volume = 1f;
			var hitWorld = true;

			if ( entity is not null && entity.Classify() != ClassNone && entity.Classify() != ClassMachine )
			{
				if ( bodySounds.Length > 0 )
					Sound.Emit( Player, SoundChannel.Item, bodySounds[Server.RandomLong( 0, bodySounds.Length - 1 )], 1f, Server.AttenuationNormal );

				Player.WeaponVolume = BodyHitVolume;

				if ( !entity.IsAlive )
					return;

				volume = 0.1f;
				hitWorld = false;
			}

			if ( hitWorld )
			{
				var volumeBar = TextureType.PlaySound( trace, source, source + ((end - source) * 2f), Bullet.PlayerCrowbar );

				if ( HalfLifeDll.GameRules.IsMultiplayer() )
					volumeBar = 1f;

				if ( wallSounds.Length > 0 )
					Sound.EmitDyn( Player, SoundChannel.Item, wallSounds[Server.RandomLong( 0, wallSounds.Length - 1 )], volumeBar, Server.AttenuationNormal, 0, 98 + Server.RandomLong( 0, 3 ) );

				HitTrace = trace;
			}

			Player.WeaponVolume = (int)(volume * WallHitVolume);
		}
	}
}

[LinkEntityToClass( "weapon_pipewrench" )]
public class Pipewrench : BaseOfMelee
{
	public const int WeaponId = 18;
	public const int WeaponWeight = 2;

	private const int AnimIdle1 = 0;
	private const int AnimIdle2 = 1;
	private const int AnimIdle3 = 2;
	private const int AnimDraw = 3;
	private const int AnimHolster = 4;
	private const int AnimAttack1Hit = 5;
	private const int AnimAttack1Miss = 6;
	private const int AnimAttack2Hit = 7;
	private const int AnimAttack2Miss = 8;
	private const int AnimAttack3Hit = 9;
	private const int AnimAttack3Miss = 10;
	private const int AnimBigSwingStart = 11;
	private const int AnimBigSwingHit = 12;
	private const int AnimBigSwingMiss = 13;
	private const int AnimBigSwingIdle = 14;

	private static readonly string[] BodySounds = ["weapons/pwrench_hitbod1.wav", "weapons/pwrench_hitbod2.wav", "weapons/pwrench_hitbod3.wav"];
	private static readonly string[] BigBodySounds = ["weapons/pwrench_big_hitbod1.wav", "weapons/pwrench_big_hitbod2.wav"];
	private static readonly string[] WallSounds = ["weapons/pwrench_hit1.wav", "weapons/pwrench_hit2.wav"];
	private static readonly string[] MissSounds = ["weapons/pwrench_miss1.wav", "weapons/pwrench_miss2.wav"];

	[Save( FieldType.Time )]
	private float _bigSwingStart;
	[Save( FieldType.Integer )]
	private int _swingMode;

	public override int ItemSlot => 1;

	public override void Spawn()
	{
		ClassName = "weapon_pipewrench";
		Precache();

		Id = WeaponId;
		SetModel( "models/w_pipe_wrench.mdl" );
		Clip = -1;

		FallInit();
	}

	public override void Precache()
	{
		PrecacheModel( "models/v_pipe_wrench.mdl" );
		PrecacheModel( "models/w_pipe_wrench.mdl" );
		PrecacheModel( "models/p_pipe_wrench.mdl" );

		PrecacheSound( "weapons/pwrench_big_hitbod1.wav" );
		PrecacheSound( "weapons/pwrench_big_hitbod2.wav" );
		PrecacheSound( "weapons/pwrench_big_miss.wav" );
		PrecacheSound( "weapons/pwrench_hit1.wav" );
		PrecacheSound( "weapons/pwrench_hit2.wav" );
		PrecacheSound( "weapons/pwrench_hitbod1.wav" );
		PrecacheSound( "weapons/pwrench_hitbod2.wav" );
		PrecacheSound( "weapons/pwrench_hitbod3.wav" );
		PrecacheSound( "weapons/pwrench_miss1.wav" );
		PrecacheSound( "weapons/pwrench_miss2.wav" );

		MeleeEvent = PrecacheEvent( 1, "events/pipewrench.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = null,
			MaxAmmo1 = -1,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = NoClip,
			Slot = 0,
			Position = 1,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy() => DefaultDeploy( "models/v_pipe_wrench.mdl", "models/p_pipe_wrench.mdl", AnimDraw, "crowbar" );

	public override void Holster( int skipLocal = 0 )
	{
		_swingMode = 0;
		InSpecialReload = 0;
		SetThink( null );

		if ( !ClientSide )
		{
			Player.NextAttack = (float)(WeaponTimeBase + 0.5);
			SendWeaponAnim( AnimHolster );
		}
	}

	public override void PrimaryAttack()
	{
		if ( _swingMode == 0 && !Swing( true ) )
		{
			SetThink( SwingAgain );
			NextThink = (float)(Globals.Time + 0.1);
		}
	}

	public override void SecondaryAttack()
	{
		if ( _swingMode != 1 )
		{
			SendWeaponAnim( AnimBigSwingStart );
			_bigSwingStart = Globals.Time;
		}

		_swingMode = 1;
		InSpecialReload = 1;
		NextPrimaryAttack = NextSecondaryAttack = GetNextAttackDelay( 0.1f );
		TimeWeaponIdle = WeaponTimeBase + 0.2f;
	}

	private void SwingAgain() => Swing( false );

	private bool Swing( bool first )
	{
		var trace = MeleeTrace( out var end );
		var source = Player.GetGunPosition();

		if ( first )
			PlaybackEvent( EventFlags.NotHost, Player, MeleeEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, 0, 0, 0, trace.Fraction < 1f ? 1 : 0 );

		if ( trace.Fraction >= 1f )
		{
			if ( first )
			{
				SendWeaponAnim( AnimAttack1Miss );
				NextPrimaryAttack = GetNextAttackDelay( 0.75f );
				NextSecondaryAttack = GetNextAttackDelay( 0.75f );
				TimeWeaponIdle = WeaponTimeBase + 1f;
				Player.SetAnimation( PlayerAnim.Attack1 );
			}

			return false;
		}

		switch ( (SwingCount++ % 2) + 1 )
		{
			case 1:
				SendWeaponAnim( AnimAttack2Hit );
				break;
			case 2:
				SendWeaponAnim( AnimAttack3Hit );
				break;
			default:
				SendWeaponAnim( AnimAttack1Hit );
				break;
		}

		Player.SetAnimation( PlayerAnim.Attack1 );

		MeleeImpact( trace, source, end, HalfLifeDll.SkillData.PlrDmgPipewrench, 1f, MissSounds, BodySounds, WallSounds, "events/pipewrench.sc", AnimAttack1Hit, 3, AnimAttack1Miss );

		NextPrimaryAttack = GetNextAttackDelay( 0.5f );
		NextSecondaryAttack = GetNextAttackDelay( 0.5f );
		TimeWeaponIdle = WeaponTimeBase + 1f;

		if ( !ClientSide )
		{
			SetThink( Smack );
			NextThink = (float)(Globals.Time + 0.2);
		}

		return true;
	}

	private void Smack()
	{
		Combat.DecalGunshot( HitTrace, Bullet.PlayerCrowbar );
	}

	private void BigSwing()
	{
		var source = Player.GetGunPosition();
		var trace = MeleeTrace( out var end );

		PlaybackEvent( EventFlags.NotHost, Player, MeleeEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, 0, 0, 1, trace.Fraction < 1f ? 1 : 0 );

		Sound.EmitDyn( this, SoundChannel.Weapon, "weapons/pwrench_big_miss.wav", 1f, Server.AttenuationNormal, 0, 94 + Server.RandomLong( 0, 15 ) );

		if ( trace.Fraction >= 1f )
		{
			SendWeaponAnim( AnimBigSwingMiss );
			Player.SetAnimation( PlayerAnim.Attack1 );
			NextPrimaryAttack = GetNextAttackDelay( 1f );
			NextSecondaryAttack = GetNextAttackDelay( 1f );
			TimeWeaponIdle = WeaponTimeBase + 1f;
			return;
		}

		SendWeaponAnim( AnimBigSwingHit );
		Player.SetAnimation( PlayerAnim.Attack1 );

		var damage = ((Globals.Time - _bigSwingStart) * HalfLifeDll.SkillData.PlrDmgPipewrench) + 25f;

		MeleeImpact( trace, source, end, damage, 1f, MissSounds, BigBodySounds, WallSounds, "events/pipewrench.sc", AnimBigSwingHit, 1, AnimBigSwingMiss, 1 );

		NextPrimaryAttack = GetNextAttackDelay( 1f );
		NextSecondaryAttack = GetNextAttackDelay( 1f );
		TimeWeaponIdle = WeaponTimeBase + 1f;
	}

	public override void WeaponIdle()
	{
		if ( TimeWeaponIdle > WeaponTimeBase )
			return;

		if ( _swingMode == 1 )
		{
			if ( ClientSide || Globals.Time > _bigSwingStart + 1f )
			{
				_swingMode = 2;
				InSpecialReload = 2;
				TimeWeaponIdle = WeaponTimeBase + 1.2f;
				SetThink( BigSwing );
				NextThink = (float)(Globals.Time + 0.1);

				if ( ClientSide )
					BigSwing();
			}

			return;
		}

		_swingMode = 0;
		InSpecialReload = 0;

		var random = Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 1f );
		int anim;

		if ( random <= 0.5f )
		{
			anim = AnimIdle3;
			TimeWeaponIdle = WeaponTimeBase + 3f;
		}
		else if ( random <= 0.9f )
		{
			anim = AnimIdle1;
			TimeWeaponIdle = WeaponTimeBase + 2f;
		}
		else
		{
			anim = AnimIdle2;
			TimeWeaponIdle = WeaponTimeBase + 3f;
		}

		SendWeaponAnim( anim );
	}
}

[LinkEntityToClass( "weapon_knife" )]
public class Knife : BaseOfMelee
{
	public const int WeaponId = 24;
	public const int WeaponWeight = 0;

	private const int AnimIdle1 = 0;
	private const int AnimDraw = 1;
	private const int AnimHolster = 2;
	private const int AnimAttack1 = 3;
	private const int AnimAttack1Miss = 4;
	private const int AnimAttack2 = 5;
	private const int AnimAttack2Hit = 6;
	private const int AnimAttack3 = 7;
	private const int AnimAttack3Hit = 8;
	private const int AnimIdle2 = 9;
	private const int AnimIdle3 = 10;
	private const int AnimCharge = 11;
	private const int AnimStab = 12;

	private static readonly string[] FleshSounds = ["weapons/knife_hit_flesh1.wav", "weapons/knife_hit_flesh2.wav"];
	private static readonly string[] WallSounds = ["weapons/knife_hit_wall1.wav", "weapons/knife_hit_wall2.wav"];

	public override int ItemSlot => 1;

	public override void Spawn()
	{
		ClassName = "weapon_knife";
		Precache();

		Id = WeaponId;
		SetModel( "models/w_knife.mdl" );
		Clip = -1;

		FallInit();
	}

	public override void Precache()
	{
		PrecacheModel( "models/v_knife.mdl" );
		PrecacheModel( "models/w_knife.mdl" );
		PrecacheModel( "models/p_knife.mdl" );

		PrecacheSound( "weapons/knife1.wav" );
		PrecacheSound( "weapons/knife2.wav" );
		PrecacheSound( "weapons/knife3.wav" );
		PrecacheSound( "weapons/knife_hit_flesh1.wav" );
		PrecacheSound( "weapons/knife_hit_flesh2.wav" );
		PrecacheSound( "weapons/knife_hit_wall1.wav" );
		PrecacheSound( "weapons/knife_hit_wall2.wav" );

		MeleeEvent = PrecacheEvent( 1, "events/knife.sc" );
	}

	public override bool GetItemInfo( out ItemInfo info )
	{
		info = new ItemInfo
		{
			Name = ClassName,
			Ammo1 = null,
			MaxAmmo1 = -1,
			Ammo2 = null,
			MaxAmmo2 = -1,
			MaxClip = NoClip,
			Slot = 0,
			Position = 2,
			Id = WeaponId,
			Weight = WeaponWeight
		};

		return true;
	}

	public override bool Deploy() => DefaultDeploy( "models/v_knife.mdl", "models/p_knife.mdl", AnimDraw, "crowbar" );

	public override void Holster( int skipLocal = 0 )
	{
		if ( !ClientSide )
		{
			Player.NextAttack = (float)(WeaponTimeBase + 0.5);
			SendWeaponAnim( AnimHolster );
		}
	}

	public override void PrimaryAttack()
	{
		if ( !Swing( true ) )
		{
			SetThink( SwingAgain );
			NextThink = (float)(Globals.Time + 0.1);
		}
	}

	private void SwingAgain() => Swing( false );

	private bool Swing( bool first )
	{
		var source = Player.GetGunPosition();
		var trace = MeleeTrace( out var end );

		if ( first )
			PlaybackEvent( EventFlags.NotHost, Player, MeleeEvent, 0f, Vector3.Zero, Vector3.Zero, 0f, 0f, 0, 0, 0, 0 );

		if ( trace.Fraction >= 1f )
		{
			if ( first )
			{
				SendWeaponAnim( AnimAttack1Miss );
				NextPrimaryAttack = GetNextAttackDelay( 0.5f );
				Player.SetAnimation( PlayerAnim.Attack1 );
			}

			return false;
		}

		switch ( (SwingCount++ % 2) + 1 )
		{
			case 1:
				SendWeaponAnim( AnimAttack2Hit );
				break;
			case 2:
				SendWeaponAnim( AnimAttack3Hit );
				break;
			default:
				SendWeaponAnim( AnimAttack1 );
				break;
		}

		Player.SetAnimation( PlayerAnim.Attack1 );

		MeleeImpact( trace, source, end, HalfLifeDll.SkillData.PlrDmgKnife, 1f, [], FleshSounds, WallSounds, "events/knife.sc", AnimAttack1, 1, AnimAttack1Miss );

		NextPrimaryAttack = GetNextAttackDelay( 0.25f );

		if ( !ClientSide )
		{
			SetThink( Smack );
			NextThink = (float)(Globals.Time + 0.2);
		}

		return true;
	}

	private void Smack()
	{
		Combat.DecalGunshot( HitTrace, Bullet.PlayerCrowbar );
	}

	public override void WeaponIdle()
	{
		if ( TimeWeaponIdle > WeaponTimeBase )
			return;

		var random = Util.SharedRandomFloat( (uint)Player.RandomSeed, 0f, 1f );
		int anim;

		if ( random <= 0.5f )
		{
			anim = AnimIdle1;
			TimeWeaponIdle = WeaponTimeBase + 5f;
		}
		else if ( random <= 0.9f )
		{
			anim = AnimIdle2;
			TimeWeaponIdle = WeaponTimeBase + 4f;
		}
		else
		{
			anim = AnimIdle3;
			TimeWeaponIdle = WeaponTimeBase + 4f;
		}

		SendWeaponAnim( anim );
	}
}
