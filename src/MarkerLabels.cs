namespace MapAssist;

internal static class MarkerLabels
{
    internal static string Completion(PickupMarker marker, CollectionState state) => state switch
    {
        CollectionState.Collected => "Já coletado",
        CollectionState.Unknown when marker.State == "unknown" => "Conclusão não rastreada",
        CollectionState.Unknown when marker.State == "observed" => "Leia para marcar como encontrado",
        CollectionState.Unknown => "Conclusão não confirmada",
        _ => ""
    };

    /// <param name="official">Nome do item no idioma do jogo, quando disponível.</param>
    internal static string Title(PickupMarker marker, IReadOnlyDictionary<string, ItemDefinition> items, Func<string, string?>? official = null)
    {
        if (marker.Category is MarkerKind.Health or MarkerKind.Mana or MarkerKind.Experience) return Textos.Singular(marker.Category);
        if (marker.Category == MarkerKind.Upgrade)
            return marker.Symbol switch { "attack" => "Livro de ataque", "defence" => "Livro de defesa", _ => "Melhoria permanente" };
        if (marker.ItemId.Length > 0 && official?.Invoke(marker.ItemId) is { } name && Readable(name)) return name.Trim();
        if (Textos.TryMarkerName(marker.Name.Trim(), out var translated)) return translated;
        if (Readable(marker.Name)) return marker.Name.Trim();
        if (items.TryGetValue(marker.ItemId, out var item) && Readable(item.Name)) return item.Name.Trim();
        return Textos.Singular(marker.Category);
    }

    private static bool Readable(string value) => !string.IsNullOrWhiteSpace(value)
        && !value.Contains('_') && !value.Contains("(Clone)", StringComparison.Ordinal)
        && !value.Equals("Lorem Ipsum", StringComparison.OrdinalIgnoreCase);
}
