using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Wispbound.Common.Config;

// The host's choice: these change how the world plays for everyone.
public class WispboundWorldConfig : ModConfig
{
	public override ConfigScope Mode => ConfigScope.ServerSide;

	// Expert and Master worlds only.
	[DefaultValue(true)]
	public bool HostileWorld;
}
