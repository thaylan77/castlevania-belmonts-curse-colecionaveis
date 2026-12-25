using Object = UnityEngine.Object;

namespace MapAssist;

/// <summary>Nomes oficiais dos itens, no idioma escolhido no jogo.</summary>
internal static class ItemNames
{
    private static readonly Dictionary<string, string?> cache = new(StringComparer.Ordinal);
    private static ItemsManager? manager;
    private static bool warned;

    // O idioma pode mudar entre uma abertura do mapa e outra.
    internal static void Reset() { cache.Clear(); manager = null; }

    internal static string? Get(string itemId)
    {
        if (cache.TryGetValue(itemId, out var known)) return known;
        string? name = null;
        try
        {
            if (!manager) manager = Object.FindObjectOfType<ItemsManager>(true);
            if (!manager) return null;
            var item = manager!.FindItem(itemId);
            if (item && item.itemDisplayName != null && !item.itemDisplayName.IsEmpty) name = item.itemDisplayName.GetLocalizedString();
        }
        catch (Exception e)
        {
            if (!warned) Plugin.Logger.LogWarning($"Nome oficial indisponível ({itemId}); usando o do catálogo: {e.Message}");
            warned = true;
        }
        return cache[itemId] = name;
    }
}
