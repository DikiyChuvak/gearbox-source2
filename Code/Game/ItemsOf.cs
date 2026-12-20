using GoldSrc;

namespace HalfLife;

[LinkEntityToClass( "item_generic" )]
public class GenericItem : BaseAnimating
{
	[Save( FieldType.String )]
	private string _sequenceName;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "sequencename" )
		{
			_sequenceName = Server.AllocString( value );
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Precache()
	{
		Server.PrecacheModel( ModelName );
	}

	public override void Spawn()
	{
		Solid = Solid.Not;
		MoveType = MoveType.None;
		Effects = 0;
		Frame = 0f;

		Precache();
		SetModel( ModelName );

		if ( _sequenceName is not null )
		{
			SetThink( StartItem );
			NextThink = (float)(Server.Globals.Time + 0.1);
		}

		if ( (SpawnFlags & 1) != 0 )
		{
			if ( Server.DropToFloor( this ) == 0 )
			{
				Util.Alert( AlertType.Error, $"Item {ClassName} fell out of level at {Origin.x:F6},{Origin.y:F6},{Origin.z:F6}" );
				Remove();
			}
		}
	}

	private void StartItem()
	{
		Effects = 0;
		Sequence = LookupSequence( _sequenceName );
		Frame = 0f;
		ResetSequenceInfo();

		SetThink( AnimateThink );
		NextThink = (float)(Server.Globals.Time + 0.1);
	}

	private void AnimateThink()
	{
		DispatchAnimEvents();
		StudioFrameAdvance();

		if ( SequenceFinished && !SequenceLoops )
		{
			Frame = 0f;
			ResetSequenceInfo();
		}

		NextThink = (float)(Server.Globals.Time + 0.1);
	}

	public override void Use( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		SetThink( SubRemove );
		NextThink = (float)(Server.Globals.Time + 0.1);
	}
}

[LinkEntityToClass( "item_nuclearbombtimer" )]
public class NuclearBombTimer : BaseEntity
{
	[Save( FieldType.Boolean )]
	public bool PlayBombSound;
	[Save( FieldType.Boolean )]
	public bool BombSoundPlaying;

	public override ObjectCaps ObjectCaps => ObjectCaps.DontSave;

	public override void Precache()
	{
		Server.PrecacheModel( "models/nuke_timer.mdl" );
		Server.PrecacheSound( "common/nuke_ticking.wav" );
	}

	public override void Spawn()
	{
		Precache();

		SetModel( "models/nuke_timer.mdl" );
		Solid = Solid.Not;
		SetSize( new Vector3( -16f, -16f, 0f ), new Vector3( 16f, 16f, 32f ) );
		MoveType = MoveType.None;
		SetOrigin( Origin );

		if ( Server.DropToFloor( this ) == 0 )
		{
			Util.Alert( AlertType.Error, $"Nuclear Bomb Timer fell out of level at {Origin.x:F6},{Origin.y:F6},{Origin.z:F6}" );
			Remove();
		}
		else
		{
			Skin = 0;
			PlayBombSound = true;
			BombSoundPlaying = true;
		}
	}

	private void TimerThink()
	{
		Skin = Skin <= 1 ? Skin + 1 : 0;

		if ( PlayBombSound )
		{
			Server.EmitSound( this, SoundChannel.Body, "common/nuke_ticking.wav", 0.75f, Server.AttenuationIdle );
			BombSoundPlaying = true;
		}

		NextThink = (float)(Server.Globals.Time + 0.1);
	}

	public void SetTimer( bool on )
	{
		if ( on )
		{
			SetThink( TimerThink );
			NextThink = (float)(Server.Globals.Time + 0.5);
			PlayBombSound = true;
		}
		else
		{
			SetThink( null );
			NextThink = 0f;
			Skin = 3;

			if ( BombSoundPlaying )
			{
				Server.StopSound( this, SoundChannel.Body, "common/nuke_ticking.wav" );
				BombSoundPlaying = false;
			}
		}
	}
}

[LinkEntityToClass( "item_nuclearbombbutton" )]
public class NuclearBombButton : BaseEntity
{
	public override ObjectCaps ObjectCaps => ObjectCaps.DontSave;

	public override void Precache() => Server.PrecacheModel( "models/nuke_button.mdl" );

	public override void Spawn()
	{
		Precache();

		SetModel( "models/nuke_button.mdl" );
		Solid = Solid.Not;
		SetSize( new Vector3( -16f, -16f, 0f ), new Vector3( 16f, 16f, 32f ) );
		MoveType = MoveType.None;
		SetOrigin( Origin );

		if ( Server.DropToFloor( this ) == 0 )
		{
			Util.Alert( AlertType.Error, $"Nuclear Bomb Button fell out of level at {Origin.x:F6},{Origin.y:F6},{Origin.z:F6}" );
			Remove();
		}
		else
		{
			Skin = 0;
		}
	}

	public void SetButton( bool on ) => Skin = on ? 1 : 0;
}

[LinkEntityToClass( "item_nuclearbomb" )]
public class NuclearBomb : BaseToggle
{
	[Save( FieldType.ClassPtr )]
	private NuclearBombTimer _timer;
	[Save( FieldType.ClassPtr )]
	private NuclearBombButton _button;
	[Save( FieldType.Boolean )]
	private bool _on;
	[Save( FieldType.Time )]
	private float _lastPush;
	[Save( FieldType.Integer )]
	private int _pushCount;

	public override ObjectCaps ObjectCaps => base.ObjectCaps | ObjectCaps.ImpulseUse;

	public override bool KeyValue( string key, string value )
	{
		if ( key == "initialstate" )
		{
			_on = Util.Atoi( value ) != 0;
			return true;
		}

		return base.KeyValue( key, value );
	}

	public override void Precache()
	{
		Server.PrecacheModel( "models/nuke_case.mdl" );
		Server.PrecacheModel( "models/nuke_timer.mdl" );
		Server.PrecacheModel( "models/nuke_button.mdl" );
		Server.PrecacheSound( "buttons/button4.wav" );
		Server.PrecacheSound( "buttons/button6.wav" );
	}

	public override void Spawn()
	{
		Precache();

		SetModel( "models/nuke_case.mdl" );
		Solid = Solid.BBox;
		SetOrigin( Origin );
		SetSize( new Vector3( -16f, -16f, 0f ), new Vector3( 16f, 16f, 32f ) );
		MoveType = MoveType.None;

		if ( Server.DropToFloor( this ) == 0 )
		{
			Util.Alert( AlertType.Error, $"Nuclear Bomb fell out of level at {Origin.x:F6},{Origin.y:F6},{Origin.z:F6}" );
			Remove();
			return;
		}

		_pushCount = 0;
		_lastPush = Server.Globals.Time;

		_timer = Create( "item_nuclearbombtimer", Origin, Angles, null ) as NuclearBombTimer;
		_timer?.SetTimer( _on );

		_button = Create( "item_nuclearbombbutton", Origin, Angles, null ) as NuclearBombButton;
		_button?.SetButton( _on );
	}

	public override void Use( BaseEntity activator, BaseEntity caller, UseType useType, float value )
	{
		if ( (Wait != -1f || _pushCount <= 0) && Wait <= Server.Globals.Time - _lastPush && ShouldToggle( useType, _on ) )
		{
			if ( _on )
			{
				_on = false;
				Sound.Emit( this, SoundChannel.Voice, "buttons/button4.wav", 1f, Server.AttenuationNormal );
			}
			else
			{
				_on = true;
				Sound.Emit( this, SoundChannel.Voice, "buttons/button6.wav", 1f, Server.AttenuationNormal );
			}

			UseTargets( activator, UseType.Toggle, 0f );
			_button?.SetButton( _on );
			_timer?.SetTimer( _on );

			if ( _timer is null || !_timer.BombSoundPlaying )
			{
				_pushCount++;
				_lastPush = Server.Globals.Time;
			}
		}
	}
}
