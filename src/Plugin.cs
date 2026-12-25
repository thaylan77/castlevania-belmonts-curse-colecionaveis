using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using System.Security.Cryptography;
using UnityEngine;

namespace MapAssist;

[BepInPlugin(Id, "Colecionáveis PT-BR", BuildInfo.Version)]
[BepInIncompatibility("ollieatkinson.mapassist")]
public sealed class Plugin : BasePlugin
{
    public const string Id = "belmont.colecionaveis.ptbr";
    internal static ManualLogSource Logger = null!;
    internal static MarkerCatalog Catalog = null!;
    internal static ConfigEntry<bool> Enabled = null!;
    internal static ConfigEntry<bool> Health = null!;
    internal static ConfigEntry<bool> Mana = null!;
    internal static ConfigEntry<bool> Secrets = null!;
    internal static ConfigEntry<bool> HideCollected = null!;
    internal static ConfigEntry<bool> ShowUnexplored = null!;
    internal static ConfigEntry<bool> PanelExpanded = null!;
    internal static ConfigEntry<int> IconSize = null!;
    internal static ConfigEntry<bool> PanelVisible = null!;
    internal static ConfigEntry<bool> HoverLabels = null!;

    internal static ConfigEntry<bool> RoomBell = null!;
    internal static ConfigEntry<float> BellVolume = null!;
    internal static ConfigEntry<bool> Unverified = null!;

    public override void Load()
    {
        Logger = Log;
        Hotkeys.Bind(Config);
        Enabled = Config.Bind("Markers", "Enabled", true, "Mostrar os marcadores no mapa. O atalho fica em Hotkeys.");
        Categories.Bind(Config);
        Health = Categories.Settings[MarkerKind.Health];
        Mana = Categories.Settings[MarkerKind.Mana];
        Secrets = Categories.Settings[MarkerKind.Secret];
        RoomBell = Config.Bind("Notifications", "FirstVisitBell", true, "Tocar um sino na primeira visita a uma sala com itens pendentes nas categorias ligadas.");
        BellVolume = Config.Bind("Notifications", "BellVolume", 0.25f, new ConfigDescription("Volume do sino, independente do volume do jogo.", new AcceptableValueRange<float>(0f, 1f)));
        Unverified = Config.Bind("Filters", "ShowUnverified", false, "Incluir locais aproximados, cuja conclusão pode não ser detectada.");
        HideCollected = Config.Bind("Filters", "HideCollected", true, "Esconder o que já foi coletado ou descoberto.");
        ShowUnexplored = Config.Bind("Filters", "ShowUnexplored", true, "Incluir salas ainda não exploradas.");
        PanelVisible = Config.Bind("Display", "ShowControls", true, "Mostrar o painel no mapa. Os atalhos funcionam mesmo com ele escondido.");
        HoverLabels = Config.Bind("Display", "MarkerTooltips", true, "Mostrar o nome do marcador ao passar o cursor.");
        PanelExpanded = Config.Bind("Display", "FiltersExpanded", false, "Abrir o painel completo. O atalho fica em Hotkeys (padrão F4).");
        IconSize = Config.Bind("Display", "IconSize", 40, new ConfigDescription("Tamanho dos ícones, em pixels a 1080p.", new AcceptableValueRange<int>(12, 80)));
        using var stream = typeof(Plugin).Assembly.GetManifestResourceStream("MapAssist.markers.json")
            ?? throw new InvalidDataException("Marker catalog is missing.");
        Catalog = MarkerCatalog.Load(stream);
        LogBuildDiagnostics();
        var harmony = new Harmony(Id);
        // A storefront or game update may change one API without breaking the others.
        // Install each hook independently rather than aborting the entire plugin.
        foreach (var patch in new[] { typeof(MapOpened), typeof(MapClosed), typeof(PickupActivated),
            typeof(ResetTransientPickups), typeof(MapMenuClosed), typeof(MapStartsClosing), typeof(MapUiDisabled),
            typeof(RoomEntered), typeof(LoreRead), typeof(ExplorationZoneEntered), typeof(SecretDiscovered) })
            TryEnable($"{patch.Name} hook", () => harmony.CreateClassProcessor(patch).Patch());
        TryEnable("map overlay", () => AddComponent<MapOverlay>());
        TryEnable("room tracking and first-visit bell", () => AddComponent<RoomObserver>());
        Log.LogInfo($"Colecionáveis PT-BR {BuildInfo.Version} loaded: {Catalog.Markers.Count} mapped locations across {Catalog.Areas.Count} areas; menu shortcut: {Hotkeys.Label(Hotkeys.Menu)}.");
    }

    private void LogBuildDiagnostics()
    {
        try
        {
            Log.LogInfo($"Game version: {Application.version}.");
            using var assembly = File.OpenRead(Path.Combine(Paths.GameRootPath, "GameAssembly.dll"));
            using var sha256 = SHA256.Create();
            var hash = Convert.ToHexString(sha256.ComputeHash(assembly));
            Log.LogInfo($"GameAssembly.dll SHA-256: {hash}.");
            if (!hash.Equals(Catalog.GameAssemblySha256, StringComparison.OrdinalIgnoreCase))
                Log.LogWarning($"GameAssembly.dll differs from the marker catalog reference ({Catalog.GameAssemblySha256}). Continuing with available features; storefront builds can have different hashes. Include this log when reporting compatibility problems.");
        }
        catch (Exception e) { Log.LogWarning($"Could not read game build diagnostics; continuing with available features: {e.Message}"); }
    }

    private void TryEnable(string feature, Action enable)
    {
        try { enable(); }
        catch (Exception e) { Log.LogWarning($"Could not enable {feature}; continuing with other features: {e}"); }
    }
}

[HarmonyPatch(typeof(UIMapLevelManager), nameof(UIMapLevelManager.OnOpenLevelMapCompleted))]
internal static class MapOpened
{
    private static void Postfix(UIMapLevelManager __instance)
    {
        try { MapOverlay.Instance?.Attach(__instance.GetCurrentlyOpenedLevelMap(), __instance); }
        catch (Exception e) { Plugin.Logger.LogError($"Could not display map markers: {e}"); }
    }
}

[HarmonyPatch(typeof(UIMapLevelManager), nameof(UIMapLevelManager.OnCloseLevelMapCompleted))]
internal static class MapClosed
{
    private static void Postfix() => MapOverlay.Instance?.Detach();
}

[HarmonyPatch(typeof(ActivableEntity), nameof(ActivableEntity.ActivateInternal))]
internal static class PickupActivated
{
    private static void Postfix(ActivableEntity __instance)
    {
        try
        {
            if (!__instance.IsActivated()) return;
            var savable = __instance.GetComponent<SavableEntityBase>();
            if (!savable || !Plugin.Catalog.SaveIds.Contains(savable.guid)) return;
            var room = __instance.GetComponentInParent<MotherBase.RoomDesigner.RoomInstance>();
            if (room) SaveState.Record(room.worldRoomData.id, savable.guid, true);
        }
        catch (Exception e) { Plugin.Logger.LogWarning($"Could not refresh a collected heart marker: {e.Message}"); }
    }
}

[HarmonyPatch(typeof(MainCharacterSpawnLogic), nameof(MainCharacterSpawnLogic.Initialize))]
internal static class ResetTransientPickups
{
    private static void Prefix() { MapOverlay.Instance?.Detach(); SaveState.Reset(); RoomObserver.Instance?.Reset(); }
}

// Close at the start of UI teardown, rather than waiting for an animation or
// scene-unload completion callback that travel may bypass.
[HarmonyPatch(typeof(UIMapManager), nameof(UIMapManager.OnMapClosed))]
internal static class MapMenuClosed
{
    private static void Prefix() => MapOverlay.Instance?.Detach();
}

[HarmonyPatch(typeof(UIMapLevelManager), nameof(UIMapLevelManager.CloseLevelMap))]
internal static class MapStartsClosing
{
    private static void Prefix() => MapOverlay.Instance?.Detach();
}

[HarmonyPatch(typeof(UIMapLevelManager), nameof(UIMapLevelManager.OnDisable))]
internal static class MapUiDisabled
{
    private static void Prefix() => MapOverlay.Instance?.Detach();
}
