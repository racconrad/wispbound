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
		int index = tasks.FindIndex(t => t.Name.Equals("Final Cleanup"));
		tasks.Insert(index < 0 ? tasks.Count : index, new PassLegacy("Wispbound Secrets", (progress, _) => {
			WellSite.Begin();
			WellBuilder.Build();
			GateBuilder.Build();
			WaterfallRoom.Build();
		}));
	}
}
