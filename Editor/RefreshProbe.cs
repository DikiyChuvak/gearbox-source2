using System;
using System.IO;
using System.Linq;
using System.Reflection;

public static class RefreshProbe
{
	[EditorEvent.Hotload]
	public static void OnHotload()
	{
		try
		{
			var asm = typeof( Editor.EditorUtility ).Assembly;
			var t = asm.GetType( "Editor.AssetSystem" );
			var m = t.GetMethod( "RegisterFile", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic );
			var root = "/home/miron/Документы/S&box Projects/halflife_opposing_force_enhanced/Assets";
			var files = Directory.GetFiles( Path.Combine( root, "scenes" ), "*.scene", SearchOption.AllDirectories );
			foreach ( var f in files )
			{
				try { m.Invoke( null, [f] ); }
				catch { }
			}
		}
		catch ( Exception e )
		{
			Log.Warning( "REFRESHPROBE fail " + e );
		}
	}

	[ConCmd( "goldsrc_map" )]
	public static void TestMap( string map = "" )
	{
		Log.Info( "GOLDSRC_MAP command: " + map + " client=" + GoldSrc.Client.Current + " server=" + GoldSrc.Server.Current );
		GoldSrc.Host.MapCommand( map );
	}

	[ConCmd( "goldsrc_state" )]
	public static void TestState()
	{
		var own = Sandbox.Mounting.Directory.Get( GoldSrc.Server.OwnMountIdent );
		var ownType = own?.GetType();
		Log.Info( "GOLDSRC_STATE mount=" + GoldSrc.Server.MountIdent
			+ " ownMounted=" + own?.IsMounted
			+ " pathScene=" + GoldSrc.Server.FindMountPath( "maps/ofboot0.bsp", ".scene" )
			+ " pathBsp=" + GoldSrc.Server.GetMountPath( "maps/ofboot0.bsp" )
			+ " pathText=" + GoldSrc.Server.FindMountPath( "liblist.gam" )
			+ " getPathLiblist=" + GoldSrc.Server.GetMountPath( "liblist.gam" )
			+ " liblist=" + GoldSrc.Server.LoadMountText( "liblist.gam" )?.Split( '\n' ).FirstOrDefault() );
		if ( own is not null )
		{
			Log.Info( "GOLDSRC_OWNMETHODS " + string.Join( ",", ownType.GetMethods( BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly ).Select( m => m.Name ) ) );
			Log.Info( "GOLDSRC_BASEMETHODS " + string.Join( ",", ownType.BaseType.GetMethods( BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly ).Select( m => m.Name ) ) );
			Log.Info( "GOLDSRC_DIRMETHODS " + string.Join( ",", typeof( Sandbox.Mounting.Directory ).GetMethods( BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly ).Select( m => m.Name ) ) );
			Log.Info( "GOLDSRC_BASEFIELDS " + string.Join( ",", ownType.BaseType.GetFields( BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly ).Select( f => f.Name + ":" + f.FieldType.Name ) ) );
			var fields = ownType.GetFields( BindingFlags.NonPublic | BindingFlags.Static );
			foreach ( var f in fields )
				Log.Info( "GOLDSRC_FIELD " + f.Name + " = " + (f.GetValue( null ) is Array arr ? string.Join( ",", arr.Cast<object>() ) : f.GetValue( null )) );
			var gd = ownType.GetField( "GameDirs", BindingFlags.NonPublic | BindingFlags.Static )?.GetValue( null ) as string[];
			Log.Info( "GOLDSRC_GAMEDIRS " + (gd is null ? "null" : string.Join( ",", gd )) );
			if ( ownType.GetProperty( "Resources" )?.GetValue( own ) is Array res )
			{
				Log.Info( "GOLDSRC_RES count=" + res.Length );
				foreach ( var r in res )
				{
					if ( r is null ) continue;
					var p = r.GetType().GetProperty( "Path" )?.GetValue( r )?.ToString() ?? "";
					if ( p.Contains( "liblist" ) || p.Contains( "ofboot0" ) || p.Contains( "gearbox_hd/maps/of" ) )
						Log.Info( "GOLDSRC_RESMATCH " + r.GetType().Name + " " + p );
				}
			}
			var fs = ownType.GetProperty( "FileSystem", BindingFlags.NonPublic | BindingFlags.Instance )?.GetValue( own );
			Log.Info( "GOLDSRC_OWNPROP FileSystem=" + fs );
			if ( fs is not null )
			{
				foreach ( var dir in new[] { "gearbox", "gearbox_hd", "valve", "valve_hd", "platform" } )
				{
					try
					{
						var exists = fs.GetType().GetMethod( "DirectoryExists" )?.Invoke( fs, [dir] );
						var find = fs.GetType().GetMethod( "FindFile" )?.Invoke( fs, [dir, "*", true] );
						var count = find is System.Collections.ICollection col ? col.Count : -1;
						var lib = fs.GetType().GetMethod( "FileExists" )?.Invoke( fs, [dir + "/liblist.gam"] );
						Log.Info( $"GOLDSRC_FS {dir}: exists={exists} find={count} liblist={lib}" );
					}
					catch ( Exception e ) { Log.Info( "GOLDSRC_FS err " + e.Message ); }
				}
			}
			if ( ownType.GetProperty( "Resources" )?.GetValue( own ) is Array res2 )
			{
				var counts = new System.Collections.Generic.Dictionary<string, int>();
				var sample = new System.Collections.Generic.List<string>();
				foreach ( var r in res2 )
				{
					if ( r is null ) continue;
					var p = r.GetType().GetProperty( "Path" )?.GetValue( r )?.ToString() ?? "";
					var rest = p.Replace( "mount://opposingforce/", "" );
					var slash = rest.IndexOf( '/' );
					var dirName = slash > 0 ? rest[..slash] : rest;
					counts.TryGetValue( dirName, out var cc );
					counts[dirName] = cc + 1;
					if ( sample.Count < 5 ) sample.Add( p );
				}
				Log.Info( "GOLDSRC_RES total=" + res2.Length + " dirs=" + string.Join( ",", counts.Select( kv => kv.Key + "=" + kv.Value ) ) + " sample=" + string.Join( ";", sample ) );
			}
		}
	}

	[ConCmd( "goldsrc_mount" )]
	public static async void TestMount()
	{
		try
		{
			var dirType = typeof( Sandbox.Mounting.Directory );
			Log.Info( "GOLDSRC_MOUNT trying own; get=" + Sandbox.Mounting.Directory.Get( GoldSrc.Server.OwnMountIdent ) );
			await Sandbox.Mounting.Directory.Mount( GoldSrc.Server.OwnMountIdent );
			Log.Info( "GOLDSRC_MOUNT result=" + Sandbox.Mounting.Directory.Get( GoldSrc.Server.OwnMountIdent )?.IsMounted
				+ " path=" + GoldSrc.Server.FindMountPath( "maps/ofboot0.bsp", ".scene" ) );
		}
		catch ( Exception e )
		{
			Log.Warning( "GOLDSRC_MOUNT fail " + e );
		}
	}

	[ConCmd( "goldsrc_player" )]
	public static void PlayerState()
	{
		try
		{
			var server = GoldSrc.Server.Current;
			var p = HalfLife.Util.FindEntityByClassname( null, "player" ) as HalfLife.Player;
			if ( p is null )
			{
				Log.Info( "GOLDSRC_PLAYER none server=" + server );
				return;
			}
			Log.Info( "GOLDSRC_PLAYER origin=" + p.Origin + " angles=" + p.Angles + " view=" + p.ViewAngle + " flags=" + p.EntityFlags + " flagsint=" + (int)p.EntityFlags + " vel=" + p.Velocity + " active=" + (p.ActiveItem?.ClassName ?? "null") + " health=" + p.Health + " time=" + server.Globals.Time + " map=" + server.Globals.MapName );
		}
		catch ( Exception e )
		{
			Log.Warning( "GOLDSRC_PLAYER fail " + e );
		}
	}


	[ConCmd( "goldsrc_give" )]
	public static void Give( string name = "weapon_eagle" )
	{
		try
		{
			var server = GoldSrc.Server.Current;
			var p = HalfLife.Util.FindEntityByClassname( null, "player" ) as HalfLife.Player;
			if ( p is null || server is null )
			{
				Log.Info( "GOLDSRC_GIVE no player/server" );
				return;
			}
			foreach ( var item in name.Split( ',' ) )
			{
				if ( item.StartsWith( "ammo:" ) )
				{
					var parts = item.Split( ':' );
					var ammoName = parts[1];
					var count = parts.Length > 2 ? int.Parse( parts[2] ) : 50;
					var max = HalfLife.BasePlayerItem.MaxAmmoCarry( ammoName );
					var idx = p.GiveAmmo( count, ammoName, max );
					Log.Info( "GOLDSRC_GIVE ammo " + ammoName + " idx=" + idx + " count=" + count + " inv=" + p.AmmoInventory( idx ) );
				}
				else
				{
					p.GiveNamedItem( GoldSrc.Server.AllocString( item ) );
					Log.Info( "GOLDSRC_GIVE item " + item + " active=" + (p.ActiveItem?.ClassName ?? "null") + " weapons=" + p.Weapons );
				}
			}
		}
		catch ( Exception e )
		{
			Log.Warning( "GOLDSRC_GIVE fail " + e );
		}
	}


	[ConCmd( "goldsrc_binds" )]
	public static void Binds()
	{
		foreach ( var a in new[] { "forward", "back", "left", "right", "moveleft", "moveright", "strafe", "mlook", "klook", "duck", "use", "attack", "attack2" } )
			Log.Info( "GOLDSRC_BIND " + a + " primary='" + (GoldSrc.Keys.GetBind( a ) ?? "null") + "' alt='" + GoldSrc.Keys.GetAlternateBind( a ) + "'" );
	}


	[ConCmd( "goldsrc_keys" )]
	public static void DumpKeys()
	{
		try
		{
			var dll = GoldSrc.ClientDll.Loaded;
			if ( dll is null ) { Log.Info( "GOLDSRC_KEYS no client" ); return; }
			var t = dll.GetType();
			var sb = new System.Text.StringBuilder( "GOLDSRC_KEYS " );
			foreach ( var n in new[] { "_forward", "_back", "_moveLeft", "_moveRight", "_left", "_right", "_strafe", "_mouseLook", "_keyLook", "_duck", "_attack", "_attack2", "_speed", "_up", "_down" } )
			{
				var f = t.GetField( n, BindingFlags.Instance | BindingFlags.NonPublic );
				var kb = f?.GetValue( dll );
				var st = kb?.GetType().GetField( "State" )?.GetValue( kb );
				sb.Append( n ).Append( '=' ).Append( st ).Append( ' ' );
			}
			var ms = t.GetField( "_mouseSideMove", BindingFlags.Instance | BindingFlags.NonPublic )?.GetValue( dll );
			var mf = t.GetField( "_mouseForwardMove", BindingFlags.Instance | BindingFlags.NonPublic )?.GetValue( dll );
			var ang = t.GetField( "_oldAngles", BindingFlags.Instance | BindingFlags.NonPublic )?.GetValue( dll );
			sb.Append( "mouseSide=" ).Append( ms ).Append( " mouseFwd=" ).Append( mf ).Append( " oldAngles=" ).Append( ang );
			sb.Append( " analogLook=" ).Append( Sandbox.Input.AnalogLook );
			Log.Info( sb.ToString() );
		}
		catch ( Exception e ) { Log.Warning( "GOLDSRC_KEYS fail " + e ); }
	}


	[ConCmd( "goldsrc_fire" )]
	public static void Fire( string mode = "primary", string cmd = "" )
	{
		try
		{
			var p = HalfLife.Util.FindEntityByClassname( null, "player" ) as HalfLife.Player;
			if ( p is null || p.ActiveItem is not HalfLife.BasePlayerWeapon w ) { Log.Info( "GOLDSRC_FIRE no weapon" ); return; }
			Log.Info( "GOLDSRC_FIRE " + w.ClassName + " mode=" + mode + " clip=" + w.Clip + " ammo=" + (w.PrimaryAmmoType >= 0 ? p.AmmoSlot( w.PrimaryAmmoType ) : -1 ) );
			if ( mode == "secondary" ) w.SecondaryAttack();
			else if ( mode == "reload" ) w.Reload();
			else if ( mode == "idle" ) w.WeaponIdle();
			else w.PrimaryAttack();
			Log.Info( "GOLDSRC_FIRE done clip=" + w.Clip + " ammo=" + (w.PrimaryAmmoType >= 0 ? p.AmmoSlot( w.PrimaryAmmoType ) : -1 ) );
		}
		catch ( Exception e ) { Log.Warning( "GOLDSRC_FIRE fail " + e ); }
	}

	[ConCmd( "goldsrc_select" )]
	public static void Select( string name )
	{
		try
		{
			var p = HalfLife.Util.FindEntityByClassname( null, "player" ) as HalfLife.Player;
			if ( p is null ) return;
			for ( var i = 0; i < HalfLife.BasePlayerItem.MaxItemTypes; i++ )
			{
				for ( var item = p.PlayerItems[i]; item is not null; item = item.Next )
				{
					if ( item.ClassName == name ) { p.SwitchWeapon( item ); Log.Info( "GOLDSRC_SELECT " + name + " active=" + (p.ActiveItem?.ClassName ?? "null") ); return; }
				}
			}
			Log.Info( "GOLDSRC_SELECT not found " + name );
		}
		catch ( Exception e ) { Log.Warning( "GOLDSRC_SELECT fail " + e ); }
	}


	[ConCmd( "goldsrc_setpos" )]
	public static void SetPos( float x, float y, float z )
	{
		var server = GoldSrc.Server.Current;
		var p = HalfLife.Util.FindEntityByClassname( null, "player" ) as HalfLife.Player;
		if ( p is null || server is null ) { Log.Info( "GOLDSRC_SETPOS no player" ); return; }
		p.Origin = new Vector3( x, y, z );
		p.Velocity = Vector3.Zero;
		server.SetOrigin( p, p.Origin );
		p.Health = 100f;
		Log.Info( "GOLDSRC_SETPOS " + p.Origin );
	}

}
