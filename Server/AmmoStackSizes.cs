using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace LittleAddons;

// stack size of our rounds per caliber, from config.json. they are custom items, so mods that change the game's
// ammo stacks usually skip them. PostLoad + 1 so every custom item is already in the database
[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
public class AmmoStackSizes(
    TemplateTable templateTable,
    ModConfigLoader configLoader,
    ISptLogger<AmmoStackSizes> logger
) : IOnLoad
{
    // caliber name in config.json -> its rounds
    private static readonly Dictionary<string, string[]> Calibers = new(StringComparer.OrdinalIgnoreCase)
    {
        // FMJ, HP, Hydra-Shok JHP, FTX, Xtreme Penetrator, AP, Canister
        [".50 Beowulf"] =
        [
            "6643eb33e6a42c5684471906", "6642b6b15d80dec030dafa7a", "6643ea180814e77a3a18db58", "0cd973a3253f183b1c0b42bf",
            "5472cda055fbde487e98e491", "fc7c51363636fe14217914ed", "c12322bf716a13dac69a45d7",
        ],

        // FMJ, HP, SP, MFX, Controlled Fracturing, Xtreme Penetrator
        [".458 SOCOM"] =
        [
            "8db573eed8c91a46b9bed038", "a11c63c7684f4ab34ce64a6c", "2aafbab46b6f3d4f3af86059", "8e786e929266b687d3d128fc",
            "05ab1a70728b08fb84aa00fd", "c5c8f1df6359264c06c380d4",
        ],

        // FMJ, XTP JHP, Xtreme Penetrator, AP
        ["10mm Auto"] =
        [
            "e8f5463abdd2b4543ad8d06b", "56379d5cf94c8205b6310193", "2cd7fe765b5c4c3d0c658dc0", "e3f78a76321aaa8a7523cd92",
        ],
    };

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var config = configLoader.Config;
        var changed = 0;

        foreach (var (caliber, size) in config.AmmoStackSizes)
        {
            if (!Calibers.TryGetValue(caliber.Trim(), out var rounds))
            {
                logger.Warning($"[LittleAddons] ammoStackSizes: \"{caliber}\" is not one of the calibers of this mod ({string.Join(", ", Calibers.Keys)}), ignored.");
                continue;
            }

            if (size < 1)
            {
                logger.Warning($"[LittleAddons] ammoStackSizes: \"{caliber}\" needs a stack size of 1 or more, ignored.");
                continue;
            }

            foreach (var id in rounds)
            {
                if (!templateTable.Items.TryGetValue(new MongoId(id), out var item) || item.Properties == null)
                {
                    logger.Warning($"[LittleAddons] ammoStackSizes: round {id} ({caliber}) was not found in the database. Is Lots of Ammo loaded?");
                    continue;
                }

                var before = item.Properties.StackMaxSize;
                if (before == size)
                {
                    continue;
                }

                item.Properties.StackMaxSize = size;
                changed++;

                if (config.Debug)
                {
                    logger.Info($"[LittleAddons] {caliber} round {id}: stack size {before} -> {size}");
                }
            }
        }

        if (changed > 0)
        {
            logger.Info($"[LittleAddons] Ammo stack size changed for {changed} round(s) from config.json.");
        }

        return Task.CompletedTask;
    }
}
