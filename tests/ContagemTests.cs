using MapAssist;

internal static class ContagemTests
{
    internal static void Run(MarkerCatalog catalog, Action<bool, string> check)
    {
        var none = ProgressTotals.Compute(catalog.Markers, _ => CollectionState.Uncollected);
        check(none.Collectibles == new Tally(354, 0, 354), $"Total de colecionáveis: {none.Collectibles}");
        check(none.Exploration == new Tally(237, 0, 237), $"Total de exploração: {none.Exploration}");
        check(none.Untracked == 110, $"Sem rastreamento: {none.Untracked}");
        check(none.ByKind(MarkerKind.Arcana).Total == 13 && none.ByKind(MarkerKind.Clue).Total == 39
            && none.ByKind(MarkerKind.Keepsake).Total == 5, "Item com dois locais deve contar uma vez.");
        check(Categories().Sum(k => none.ByKind(k).Total) == 354 + 237, "As categorias devem somar os totais.");

        var all = ProgressTotals.Compute(catalog.Markers, m => m.State == "unknown" ? CollectionState.Unknown : CollectionState.Collected);
        check(all.Collectibles == new Tally(0, 0, 354) && all.Exploration == new Tally(0, 0, 237),
            "Com tudo coletado os totais devem chegar a zero.");

        var unread = ProgressTotals.Compute(catalog.Markers, _ => CollectionState.Unknown);
        check(unread.Collectibles == new Tally(0, 354, 354), "Estado ilegível não é faltando nem coletado.");

        // Coletar um item único reduz em 1 o jogo, a área e a categoria.
        var heart = catalog.Markers.First(m => m.Category == MarkerKind.Health);
        var one = ProgressTotals.Compute(catalog.Markers, m => m == heart ? CollectionState.Collected : CollectionState.Uncollected);
        check(one.Collectibles.Missing == 353 && one.ByKind(MarkerKind.Health).Missing == 23, "O total do jogo deve cair em 1.");
        check(one.CollectiblesIn(heart.World).Missing == none.CollectiblesIn(heart.World).Missing - 1, "A área deve cair em 1.");
        var other = catalog.Markers.First(m => m.World != heart.World).World;
        check(one.CollectiblesIn(other) == none.CollectiblesIn(other), "Outra área não pode mudar.");

        // Mesmo item em dois locais.
        PickupMarker Item(string id, string world) => new() { Id = id, World = world, Kind = "arcana", State = "item", ItemId = "X" };
        var a = Item("a", "A"); var b = Item("b", "B");
        var both = ProgressTotals.Compute(new[] { a, b }, _ => CollectionState.Uncollected);
        check(both.Collectibles.Total == 1 && both.CollectiblesIn("A").Total == 1 && both.CollectiblesIn("B").Total == 1,
            "Conta uma vez no jogo e aparece em cada área.");
        var got = ProgressTotals.Compute(new[] { a, b }, m => m == a ? CollectionState.Collected : CollectionState.Unknown);
        check(got.Collectibles == new Tally(0, 0, 1), "Um local confirmado basta.");
        var mixed = ProgressTotals.Compute(new[] { a, b }, m => m == a ? CollectionState.Uncollected : CollectionState.Unknown);
        check(mixed.Collectibles == new Tally(0, 1, 1), "Leitura parcial fica não confirmada.");
        check(none.CollectiblesIn("inexistente") == default, "Área desconhecida é vazia.");

        // Ao trocar de área, o inventário em memória pode perder armas que já estão no save.
        var weapons = catalog.Markers.Where(m => m.Category == MarkerKind.Weapon).ToList();
        var saved = weapons.Select(m => m.ItemId).Append("").ToArray();
        var owned = new HashSet<string>();
        check(MarkerRules.OwnedItems(owned, new string?[] { "WeaponFistTier4", null, "Nova" }, saved) == 24
            && weapons.All(m => owned.Contains(m.ItemId)), "Arma gravada no save deve contar como pega.");
        check(owned.Contains("Nova") && !owned.Contains(""), "Item novo ainda não salvo também conta; vazio não.");
        check(MarkerRules.OwnedItems(owned, new string?[] { "A" }, null) == 0 && owned.SetEquals(new[] { "A" }),
            "Cada leitura substitui a anterior.");

        foreach (var world in catalog.Markers.Select(m => m.World).Distinct())
            check(Textos.Area(world) != world, $"Área sem nome em português: {world}");
        foreach (var name in catalog.Markers.Where(m => m.State != "item" && m.Category is not (MarkerKind.Health or MarkerKind.Mana
            or MarkerKind.Experience or MarkerKind.Upgrade)).Select(m => m.Name.Trim()).Distinct())
            check(name.Length == 0 || Textos.TryMarkerName(name, out _), $"Marcador sem tradução: {name}");
        foreach (var kind in Categories())
            check(Textos.Plural(kind).Length > 0 && Textos.Singular(kind) != "Marcador", $"Categoria sem tradução: {kind}");
        check(Textos.Summary(null) == "—", "Sem save o painel mostra traço, não zero.");
        check(Textos.Summary(new Tally(3, 0, 10)) == "3 de 10", "Formato do total.");
        check(Textos.Summary(new Tally(3, 2, 10)) == "3 de 10  (+2 não confirmados)", "Formato com não confirmados.");
    }

    private static MarkerKind[] Categories() => Enum.GetValues<MarkerKind>();
}
