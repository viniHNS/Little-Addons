using System.Reflection;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;

namespace LittleAddons;

// runs right after WTT-CommonLib (Preload) so the items exist before the profiles load.
// the ammo comes from Lots of Ammo (Preload + 1), only its trader offers are here
[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public class LittleAddonsLoader(
    WTTServerCommonLib.WTTServerCommonLib wttCommon,
    ISptLogger<LittleAddonsLoader> logger) : IOnLoad
{
    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var assembly = Assembly.GetExecutingAssembly();

        await wttCommon.CustomBuffService.CreateCustomBuffs(assembly);
        await wttCommon.CustomItemServiceExtended.CreateCustomItems(assembly);
        // default builds, their names and the assembled guns on the traders
        await wttCommon.CustomWeaponPresetService.CreateCustomWeaponPresets(assembly);
        await wttCommon.CustomLocaleService.CreateCustomLocales(assembly);
        await wttCommon.CustomAssortSchemeService.CreateCustomAssortSchemes(assembly);

        logger.Success("[LittleAddons] Rusty Bucket, XT-15 \"Juggernaut\", ASh-12 oversized suppressor and 30-round magazine, Desert Eagle 356mm barrel and 15-round magazine, the Colt .50 Beowulf rifle, the .458 SOCOM rifles and the Glock 20 10mm pistol with their parts and magazines loaded.");
    }
}
