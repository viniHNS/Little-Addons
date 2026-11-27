using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace LittleAddons;

// tweaks carried over from Make Tarkov Great Again, each behind a switch in config.json
[Injectable(TypePriority = OnLoadOrder.Preload + 3)]
public class WeaponTweaks(
    TemplateTable templateTable,
    ModConfigLoader configLoader,
    ISptLogger<WeaponTweaks> logger
) : IOnLoad
{
    private const string Vector9x19 = "5fc3f2d5900b1d5091531e57";
    private const string AlphaDogSuppressor = "5a33a8ebc4a282000c5a950d";
    private const string PkmBarrel = "646371faf2404ab67905c8e9";
    private const string KedrThreadedAdapter = "57f3c7e024597738ea4ba286";

    // RSh-12, Chiappa Rhino 200DS 9x19, Chiappa Rhino 50DS .357, MTs-255-12
    private static readonly string[] Revolvers =
    [
        "633ec7c2a6918cb895019c6c", "624c2e8614da335f1e034d8c", "61a4c8884f95bc3b2c5dc96f", "60db29ce99594040e04c4a27",
    ];

    // 520mm and sawed-off 350mm barrels
    private static readonly string[] RpdBarrels = ["6513eff1e06849f06c0957d4", "65266fd43341ed9aa903dd56"];

    private static readonly string[] RpdMuzzles =
    [
        "59d64fc686f774171b243fe2", "5a0d716f1526d8000d26b1e2", "5f633f68f5750b524b45f112", "5c878ebb2e2216001219d48a",
        "59e61eb386f77440d64f5daf", "59e8a00d86f7742ad93b569c", "5a9ea27ca2750c00137fa672", "5cc9ad73d7f00c000e2579d4",
        "5c7951452e221644f31bfd5c", "615d8e9867085e45ef1409c6", "5a0abb6e1526d8000a025282", "59bffc1f86f77435b128b872",
        "593d489686f7745c6255d58a", "5a0d63621526d8dba31fe3bf", "5a9fbacda2750c00141e080f", "64942bfc6ee699f6890dff95",
    ];

    private static readonly string[] PkmMuzzles =
    [
        "5c471bfc2e221602b21d4e17", "5bbdb83fd4351e44f824c44b", "5bc5a351d4351e003477a414", "5bc5a35cd4351e450201232f",
        "5cf79389d7f00c10941a0c4d", "5cf79599d7f00c10875d9212", "5cf67a1bd7f00c06585fb6f3", "5b86a0e586f7745b600ccb23",
    ];

    private static readonly string[] KedrMuzzles =
    [
        "5a7ad0c451dfba0013379712", "5a7037338dc32e000d46d257", "5a70366c8dc32e001207fb06", "5a705e128dc32e000d46d258",
        "5a7ad1fb51dfba0013379715", "5a6b585a8dc32e5a9c28b4f1", "5a6b592c8dc32e00094b97bf", "5a6b59a08dc32e000b452fb7",
        "5c7e8fab2e22165df16b889b", "5a33a8ebc4a282000c5a950d", "5c6165902e22160010261b28", "5a32a064c4a28200741e22de",
    ];

    private static readonly string[] AlphaDogSights =
    [
        "57ac965c24597706be5f975c", "57aca93d2459771f2c7e26db", "544a3f024bdc2d1d388b4568", "544a3a774bdc2d3a388b4567",
        "5d2dc3e548f035404a1a4798", "57adff4f24597737f373b6e6", "5c0517910db83400232ffee5", "591c4efa86f7741030027726",
        "570fd79bd2720bc7458b4583", "570fd6c2d2720bc6458b457f", "558022b54bdc2dac148b458d", "5c07dd120db834001c39092d",
        "5c0a2cec0db834001b7ce47d", "58491f3324597764bc48fa02", "584924ec24597768f12ae244", "5b30b0dc5acfc400153b7124",
        "6165ac8c290d254f5e6b2f6c", "60a23797a37c940de7062d02", "5d2da1e948f035477b1ce2ba", "5c0505e00db834001b735073",
        "609a63b6e2ff132951242d09", "584984812459776a704a82a6", "59f9d81586f7744c7506ee62", "570fd721d2720bc5458b4596",
        "57ae0171245977343c27bfcf", "5dfe6104585a0c3e995c7b82", "544a3d0a4bdc2d1b388b4567", "5d1b5e94d7ad1a2b865a96b0",
        "609bab8b455afd752b2e6138", "58d39d3d86f77445bb794ae7", "616554fe50224f204c1da2aa", "5c7d55f52e221644f31bff6a",
        "616584766ef05c2ce828ef57", "5b3b6dc75acfc47a8773fb1e", "615d8d878004cc50514c3233", "5b2389515acfc4771e1be0c0",
        "577d128124597739d65d0e56", "618b9643526131765025ab35", "618bab21526131765025ab3f", "5c86592b2e2216000e69e77c",
        "5a37ca54c4a282000d72296a", "5d0a29fed7ad1a002769ad08", "5c064c400db834001d23f468", "58d2664f86f7747fec5834f6",
        "57c69dd424597774c03b7bbc", "5b3b99265acfc4704b4a1afb", "5aa66a9be5b5b0214e506e89", "5aa66c72e5b5b00016327c93",
        "5c1cdd302e221602b3137250", "61714b2467085e45ef140b2c", "6171407e50224f204c1da3c5", "61713cc4d8e3106d9806c109",
        "5b31163c5acfc400153b71cb", "5a33b652c4a28232996e407c", "5a33b2c9c4a282000c5a9511", "59db7eed86f77461f8380365",
        "5a1ead28fcdbcb001912fa9f", "5dff77c759400025ea5150cf", "626bb8532c923541184624b4", "62811f461d5df4475f46a332",
        "63fc449f5bd61c6cf3784a88", "6477772ea8a38bb2050ed4db", "6478641c19d732620e045e17", "64785e7c19d732620e045e15",
        "65392f611406374f82152ba5", "653931da5db71d30ab1d6296", "655f13e0a246670fb0373245", "6567e751a715f85433025998",
        "6761759e7ee06333f108bf86", "67641a851b2899700609901a",
    ];

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var config = configLoader.Config;

        if (config.Vector9x19FireRate)
        {
            if (templateTable.Items.TryGetValue(Vector9x19, out var vector) && vector.Properties != null)
            {
                vector.Properties.BFirerate = config.Vector9x19Rpm;
                Debug($"Vector 9x19 fire rate set to {config.Vector9x19Rpm} RPM.");
            }
            else
            {
                logger.Error($"[LittleAddons] KRISS Vector 9x19 ({Vector9x19}) not found, fire rate not changed.");
            }
        }

        if (config.RevolversNoDoubleActionPenalty)
        {
            foreach (var id in Revolvers)
            {
                if (templateTable.Items.TryGetValue(id, out var revolver) && revolver.Properties != null)
                {
                    revolver.Properties.DoubleActionAccuracyPenalty = 0;
                }
                else
                {
                    logger.Error($"[LittleAddons] Revolver {id} not found, double action penalty not removed.");
                }
            }

            Debug("Double action accuracy penalty removed from the RSh-12, both Chiappa Rhino and the MTs-255-12.");
        }

        if (config.RpdMuzzleDevices)
        {
            foreach (var id in RpdBarrels)
            {
                AddToSlot(id, "mod_muzzle", RpdMuzzles, "RPD barrel");
            }
        }

        if (config.PkmMuzzleDevices)
        {
            AddToSlot(PkmBarrel, "mod_muzzle", PkmMuzzles, "PKM barrel");
        }

        if (config.KedrMuzzleDevices)
        {
            AddToSlot(KedrThreadedAdapter, "mod_muzzle", KedrMuzzles, "Kedr-B threaded adapter");
        }

        if (config.AlphaDogSights)
        {
            AddToSlot(AlphaDogSuppressor, "mod_scope", AlphaDogSights, "Alpha Dog suppressor");
        }

        return Task.CompletedTask;
    }

    private void AddToSlot(string itemId, string slotName, string[] extra, string label)
    {
        var filter = templateTable.Items.TryGetValue(itemId, out var item)
            ? item.Properties?.Slots?.FirstOrDefault(slot => slot.Name == slotName)?.Properties?.Filters?.FirstOrDefault()
            : null;
        if (filter?.Filter == null)
        {
            logger.Error($"[LittleAddons] {label} ({itemId}): slot {slotName} not found, nothing added.");
            return;
        }

        var before = filter.Filter.Count;
        // new set, the old one may be shared with other items. only items that exist are added
        var merged = new HashSet<MongoId>(filter.Filter);
        foreach (var id in extra)
        {
            if (templateTable.Items.ContainsKey(id))
            {
                merged.Add(id);
            }
        }

        filter.Filter = merged;
        Debug($"{label} ({itemId}): {slotName} takes {merged.Count - before} more item(s), {merged.Count} in all.");
    }

    private void Debug(string message)
    {
        if (configLoader.Config.Debug)
        {
            logger.Info($"[LittleAddons] {message}");
        }
    }
}
