using BepInEx.Configuration;

namespace MapAssist;

internal static class Categories
{
    // Itens primeiro (10), depois exploração (6): a ordem define as abas do painel.
    internal static readonly (MarkerKind Kind, string Label)[] All = Enum.GetValues<MarkerKind>()
        .OrderBy(k => ProgressTotals.IsCollectible(k) ? 0 : 1).Select(k => (k, Textos.Plural(k))).ToArray();
    internal static readonly Dictionary<MarkerKind, ConfigEntry<bool>> Settings = new();
    internal static void Bind(ConfigFile config)
    {
        foreach (var entry in All)
        {
            var key = entry.Kind switch { MarkerKind.Health => "HealthHearts", MarkerKind.Mana => "ManaHearts",
                MarkerKind.Secret => "SecretAreas", _ => entry.Kind.ToString() };
            Settings[entry.Kind] = config.Bind("Markers", key, ProgressTotals.IsCollectible(entry.Kind),
                $"Mostrar no mapa: {entry.Label.ToLowerInvariant()}.");
        }
    }
    internal static bool Enabled(MarkerKind kind) => Settings[kind].Value;
}
