using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace LittleAddons;

// the .458 direct thread mount only takes the Hybrid 46. mods that clone that suppressor get added by WTT to every
// slot that takes it (at PostLoad), ours included, so the filter is set again after them
[Injectable(TypePriority = OnLoadOrder.PostLoad + 1)]
public class Socom458DtmFilter(
    TemplateTable templateTable,
    ISptLogger<Socom458DtmFilter> logger
) : IOnLoad
{
    private static readonly MongoId Dtm458 = new("005d9c181c562974c744781b");
    private static readonly MongoId Hybrid46 = new("59bffbb386f77435b379b9c2");

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var filter = templateTable.Items.TryGetValue(Dtm458, out var mount)
            ? mount.Properties?.Slots?.FirstOrDefault(slot => slot.Name == "mod_muzzle")?.Properties?.Filters?.FirstOrDefault()
            : null;
        if (filter?.Filter == null)
        {
            logger.Warning("[LittleAddons] .458 SOCOM direct thread mount: muzzle slot not found, its suppressors were not checked.");
            return Task.CompletedTask;
        }

        // new set, the old one may be shared with other items
        filter.Filter = new HashSet<MongoId> { Hybrid46 };
        return Task.CompletedTask;
    }
}
