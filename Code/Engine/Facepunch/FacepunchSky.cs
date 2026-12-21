using System;
using System.Text.Json.Nodes;
using GoldSrcMount;

namespace GoldSrc.Facepunch;

public static class FacepunchSky
{
	private const string CubeDirectory = "goldsrcsky";
	private const string ModelDirectory = "goldsrcskybox";
	private const string SkyDirectory = "gfx/env";

	private static readonly string[] CubeSides = ["rt", "lf", "bk", "ft", "up", "dn"];
	private static readonly string[] TextureSides = ["rt", "bk", "lf", "ft", "up", "dn"];

	private static string _name;
	private static Sandbox.Model _model;
	private static SceneFile _scene;
	private static List<Material> _materials;

	public static void Clear()
	{
		_name = null;
		_model = null;
		_scene = null;
		_materials = null;
	}

	public static SceneFile Load( string name )
	{
		if ( name == _name && _scene is not null )
			return _scene;

		if ( string.IsNullOrWhiteSpace( name ) )
			return null;

		if ( LoadFromTextures( name, out var scene ) )
		{
			_name = name;

			return _scene = scene;
		}

		if ( LoadCube( name ) is not { } cube )
			return null;

		_materials = [];
		_model = SkyModel.Create( $"{ModelDirectory}/{name}.vmdl", side => ReadSide( cube, side ), _materials );
		_name = name;

		return _scene = CreateScene( _model );
	}

	private static bool LoadFromTextures( string name, out SceneFile scene )
	{
		scene = null;

		var sides = new Dictionary<string, (byte[] Pixels, int Width, int Height)>( StringComparer.OrdinalIgnoreCase );

		foreach ( var side in TextureSides )
		{
			if ( Server.LoadMountFile( $"{SkyDirectory}/{name}{side}.tga" ) is not { } data )
				return false;

			var decoded = TgaTextureLoader.Decode( data );

			if ( decoded.Pixels is null || decoded.Width <= 1 || decoded.Height <= 1 )
				return false;

			sides[side] = decoded;
		}

		var materials = new List<Material>();
		var model = SkyModel.Create( $"{ModelDirectory}/{name}.vmdl", side => sides.GetValueOrDefault( side ), materials );

		if ( materials.Count == 0 )
			return false;

		_materials = materials;
		_model = model;
		scene = CreateScene( model );

		return true;
	}

	private static Texture LoadCube( string name )
	{
		return Material.Load( $"{CubeDirectory}/{name}.vmat" ) is { } material
			&& material.GetTexture( "g_tSkyTexture" ) is { IsError: false, Width: > 1 } cube
				? cube
				: null;
	}

	private static SceneFile CreateScene( Sandbox.Model model )
	{
		return new SceneFile
		{
			Id = Guid.NewGuid(),
			GameObjects =
			[
				new JsonObject
				{
					["__guid"] = Guid.NewGuid(),
					["Name"] = "sky",
					["Enabled"] = true,
					["Components"] = new JsonArray( new JsonObject
					{
						["__type"] = "Sandbox.ModelRenderer",
						["__guid"] = Guid.NewGuid(),
						["Model"] = model.Name
					} )
				}
			]
		};
	}

	private static (byte[] Pixels, int Width, int Height) ReadSide( Texture cube, string side )
	{
		var size = cube.Width;
		var last = size - 1;
		var face = new byte[size * size * 4];
		var pixels = new byte[face.Length];

		cube.GetPixels( (0, 0, size, size), Array.IndexOf( CubeSides, side ), 0, face.AsSpan(), ImageFormat.RGBA8888 );

		for ( var y = 0; y < size; y++ )
		{
			for ( var x = 0; x < size; x++ )
			{
				var (sourceX, sourceY) = side switch
				{
					"lf" => (last - y, last - x),
					"bk" => (x, last - y),
					"ft" => (last - x, y),
					_ => (y, x)
				};

				face.AsSpan( ((y * size) + x) * 4, 4 ).CopyTo( pixels.AsSpan( ((sourceY * size) + sourceX) * 4, 4 ) );
			}
		}

		return (pixels, size, size);
	}
}
