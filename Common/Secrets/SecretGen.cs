using System.Collections.Generic;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.ModLoader;
using Wispbound.Common.Config;
using Terraria.WorldBuilding;

namespace Wispbound.Common.Secrets;

public class SecretGen : ModSystem
{
	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight) {
		if (!WispboundWorldConfig.Now.WorldSecrets) return;
		tasks.Add(new PassLegacy("Wispbound Secrets", (progress, _) => {
			WellBuilder.Build();
			GateBuilder.Build();
			WaterfallRoom.Build();
		}));
	}
}
