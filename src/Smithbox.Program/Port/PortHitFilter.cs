namespace StudioCore.Port;

/// <summary>
/// A collision part's hit filter (MSB HitFilterID) in ER (Game Port.md §5.7): the source part's, when ER's own maps use
/// that ID, else ER's normal solid collision (8). The IDs ER's collision parts use (PortHarness hitfilters, 4,737
/// parts): 8, 9, 11, 13, 15, 16, 17, 19, 20, 21, 22, 23, 24, 29. Every port copied a template part and so gave
/// every collision 8, losing the source's water, enemy-blocking and other trigger collisions.
/// </summary>
public sealed class PortHitFilter
{
    public static readonly IReadOnlySet<byte> ErIds = new HashSet<byte> { 8, 9, 11, 13, 15, 16, 17, 19, 20, 21, 22, 23, 24, 29 };

    private readonly SortedDictionary<byte, int> Kept = new();
    private readonly SortedDictionary<byte, int> Replaced = new();

    /// <summary>The ER hit filter of a source part's.</summary>
    public byte ToEr(byte source)
    {
        if (ErIds.Contains(source))
        {
            Kept[source] = Kept.GetValueOrDefault(source) + 1;
            return source;
        }
        Replaced[source] = Replaced.GetValueOrDefault(source) + 1;
        return 8;
    }

    /// <summary>For the port's log: the IDs kept, and those ER has no collision of (set to 8).</summary>
    public string Summary() =>
        $"hit filters kept: {(Kept.Count == 0 ? "none" : string.Join(", ", Kept.Select(k => $"{k.Key} x{k.Value}")))}"
        + (Replaced.Count == 0 ? "" : $"; set to 8 (no ER collision uses them): {string.Join(", ", Replaced.Select(k => $"{k.Key} x{k.Value}"))}");
}
