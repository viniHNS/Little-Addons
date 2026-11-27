using System.Reflection;
using System.Text.Json;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Server;
using Path = System.IO.Path;

namespace LittleAddons;

// config.json, read once. no file = defaults
[Injectable(InjectionType.Singleton)]
public class ModConfigLoader(ISptLogger<ModConfigLoader> logger, ModHelper modHelper)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private ModConfig? _config;

    public ModConfig Config => _config ??= Load();

    private ModConfig Load()
    {
        var path = Path.Combine(modHelper.GetAbsolutePathToModFolder(Assembly.GetExecutingAssembly()), "config.json");
        if (!File.Exists(path))
        {
            return new ModConfig();
        }

        try
        {
            return JsonSerializer.Deserialize<ModConfig>(File.ReadAllText(path), JsonOptions) ?? new ModConfig();
        }
        catch (Exception ex)
        {
            logger.Error($"[LittleAddons] Failed to load {path}, using defaults: {ex.Message}");
            return new ModConfig();
        }
    }
}

// the items the mod adds have no switch here, a profile that owns one would break
public class ModConfig
{
    // logs what each tweak changed
    public bool Debug { get; set; }

    public bool Vector9x19FireRate { get; set; } = true;

    public int Vector9x19Rpm { get; set; } = 1100;

    // RSh-12, both Chiappa Rhino and the MTs-255-12
    public bool RevolversNoDoubleActionPenalty { get; set; } = true;

    public bool RpdMuzzleDevices { get; set; } = true;

    public bool PkmMuzzleDevices { get; set; } = true;

    public bool KedrMuzzleDevices { get; set; } = true;

    public bool AlphaDogSights { get; set; } = true;

    // stack size per caliber, a caliber left out keeps its own
    public Dictionary<string, int> AmmoStackSizes { get; set; } = new();
}
