using System;

namespace GoldSrc;

partial class Client
{
	private const float NightVisionRadius = 600f;

	[ConVar( "r_newflashlight", ConVarFlags.Saved )]
	public static float NewFlashlight { get; set; } = 1f;

	private void FlashlightOff()
	{
	}

	private void UpdateNightVision( Vector3 origin )
	{
		var light = _playerLight is { Key: 1 } ? _playerLight : AllocDlight( 1 );

		light.R = 150;
		light.G = 255;
		light.B = 150;
		light.Radius = NightVisionRadius;
		light.Origin = origin;

		_playerLight = light;
		light.Die = (float)(ClientTime + 0.2);
	}
}
