using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace LittleAddons;

[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
public class Glock20MuzzleFilter(
    TemplateTable templateTable,
    ISptLogger<Glock20MuzzleFilter> logger
) : IOnLoad
{
    // Lone Wolf AlphaWolf threaded barrel, 406mm threaded barrel
    private static readonly MongoId[] ThreadedBarrels =
    [
        new("046f1d8ac8d58158db355513"),
        new("2d55786a23a66ce846de871f"),
    ];

    private static readonly MongoId OmegaPistonMount = new("5fc4b97bab884124df0cd5e3");
    private static readonly MongoId OilFilterSuppressor = new("6766bdb3e654a22d0549ec85");

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var allowed = new List<MongoId> { OmegaPistonMount };
        if (templateTable.Items.ContainsKey(OilFilterSuppressor))
        {
            allowed.Add(OilFilterSuppressor);
        }

        foreach (var barrelId in ThreadedBarrels)
        {
            var filter = templateTable.Items.TryGetValue(barrelId, out var barrel)
                ? barrel.Properties?.Slots?.FirstOrDefault(slot => slot.Name == "mod_muzzle")?.Properties?.Filters?.FirstOrDefault()
                : null;
            if (filter?.Filter == null)
            {
                logger.Warning($"[LittleAddons] Glock 20 barrel {barrelId}: muzzle slot not found, its muzzle devices were not checked.");
                continue;
            }

            // new set, the old one may be shared with other items
            filter.Filter = new HashSet<MongoId>(allowed);
        }

        return Task.CompletedTask;
    }
}
