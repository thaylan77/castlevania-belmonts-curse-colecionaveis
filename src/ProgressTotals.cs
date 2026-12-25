namespace MapAssist;

/// <summary>Quantos faltam, quantos não puderam ser lidos e quantos existem.</summary>
internal readonly record struct Tally(int Missing, int Unconfirmed, int Total);

/// <summary>
/// Totais do jogo inteiro, por área e por categoria. Não depende do mapa aberto nem dos filtros.
/// </summary>
internal sealed class ProgressTotals
{
    private readonly Dictionary<MarkerKind, Tally> game = new();
    private readonly Dictionary<(string World, MarkerKind Kind), Tally> areas = new();

    /// <summary>Marcadores sem sinal de conclusão no jogo; ficam fora de todos os totais.</summary>
    internal int Untracked { get; private set; }
    internal Tally Collectibles => Sum(game, true);
    internal Tally Exploration => Sum(game, false);
    internal Tally CollectiblesIn(string world) => Sum(InArea(world), true);
    internal Tally ExplorationIn(string world) => Sum(InArea(world), false);
    internal Tally ByKind(MarkerKind kind) => game.GetValueOrDefault(kind);
    internal Tally ByKind(string world, MarkerKind kind) => areas.GetValueOrDefault((world, kind));

    internal static bool IsCollectible(MarkerKind kind) => kind is not (MarkerKind.Challenge or MarkerKind.Objective
        or MarkerKind.Puzzle or MarkerKind.Lore or MarkerKind.Secret or MarkerKind.Wall);

    internal static ProgressTotals Compute(IEnumerable<PickupMarker> markers, Func<PickupMarker, CollectionState> read)
    {
        var totals = new ProgressTotals();
        var tracked = new List<(PickupMarker Marker, CollectionState State)>();
        foreach (var marker in markers)
        {
            if (marker.State == "unknown") totals.Untracked++;
            else tracked.Add((marker, read(marker)));
        }
        // O mesmo item pode estar disponível em mais de um local: conta uma vez,
        // e pegá-lo em qualquer um deles conclui todos.
        foreach (var target in tracked.GroupBy(t => Key(t.Marker)))
        {
            var state = Combine(target.Select(t => t.State));
            var kind = target.First().Marker.Category;
            totals.game[kind] = Add(totals.game.GetValueOrDefault(kind), state);
            foreach (var world in target.Select(t => t.Marker.World).Distinct())
                totals.areas[(world, kind)] = Add(totals.areas.GetValueOrDefault((world, kind)), state);
        }
        return totals;
    }

    private static string Key(PickupMarker marker)
        => marker.State == "item" && marker.ItemId.Length > 0 ? "item:" + marker.ItemId : "marker:" + marker.Id;

    private static CollectionState Combine(IEnumerable<CollectionState> states)
    {
        var result = CollectionState.Uncollected;
        foreach (var state in states)
        {
            if (state == CollectionState.Collected) return state;
            if (state == CollectionState.Unknown) result = state;
        }
        return result;
    }

    private static Tally Add(Tally tally, CollectionState state) => new(
        tally.Missing + (state == CollectionState.Uncollected ? 1 : 0),
        tally.Unconfirmed + (state == CollectionState.Unknown ? 1 : 0), tally.Total + 1);

    private IEnumerable<KeyValuePair<MarkerKind, Tally>> InArea(string world)
        => areas.Where(a => a.Key.World == world).Select(a => KeyValuePair.Create(a.Key.Kind, a.Value));

    private static Tally Sum(IEnumerable<KeyValuePair<MarkerKind, Tally>> source, bool collectibles)
    {
        var sum = default(Tally);
        foreach (var (kind, tally) in source)
            if (IsCollectible(kind) == collectibles)
                sum = new(sum.Missing + tally.Missing, sum.Unconfirmed + tally.Unconfirmed, sum.Total + tally.Total);
        return sum;
    }
}
