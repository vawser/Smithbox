using System.Globalization;
using System.Text.RegularExpressions;

namespace Andre.Saves.ER;

/// <summary>
/// Where each event flag is in a save. Flags are kept in blocks of 1000 (flag ID / 1000), and only some blocks have a place:
/// a flag of another block doesn't exist for the game, reads as off and can't be set.
/// </summary>
/// <remarks>
/// Port of the game's own registration (5D3B20 in 2.7.2.0). It depends on the four eventflagalloclist files, which a mod can
/// change, and on a table in the game's program.
/// </remarks>
public sealed partial class EventFlagMap
{
    /// <summary>Places for blocks in a save</summary>
    public const int PlaceCount = 14667;
    public const int FlagsPerBlock = 1000;
    public const int BytesPerBlock = FlagsPerBlock / 8;

    /// <summary>Places from here on are given out by the allocation lists, nine for each line</summary>
    const int FirstListedPlace = 11067;

    // Which last digits of a block ID have a place: for the tiles of the open world, and for each line of the lists
    static readonly int[] TileDigits = [0, 2, 4, 5, 7, 8, 9];
    static readonly int[] ListedDigits = [0, 1, 2, 3, 4, 5, 7, 8, 9];

    readonly record struct ListedMap(int Index, int Area, int Block, int Region, int Digit);
    readonly record struct Tile(int Type, int Digit, int X, int Y);

    static readonly Lazy<EventFlagMap> VanillaMap = new(() => new EventFlagMap([Resource()]));

    readonly List<ListedMap> listed = [];
    readonly Dictionary<Tile, Tile> placeGivers = [];   // m61 tile, and the m60 tile whose places it uses
    readonly HashSet<Tile> withoutPlaces = [];
    readonly SortedDictionary<int, int> places = [];
    readonly int[] blocks = new int[PlaceCount];

    /// <summary>The flags of the unmodified game</summary>
    public static EventFlagMap Vanilla => VanillaMap.Value;

    /// <summary>
    /// The flags of a mod with allocation lists of its own: the text of the files in event/eventflag, decompressed. All four are
    /// needed, also those the mod doesn't change.
    /// </summary>
    /// <exception cref="InvalidDataException">One of the texts isn't an allocation list</exception>
    public static EventFlagMap FromAllocLists(string legacymap, string openmap, string legacymapDlc02, string openmapDlc02)
    {
        string[] lists = [legacymap, openmap, legacymapDlc02, openmapDlc02];
        foreach (var list in lists)
            if (!ListLine().IsMatch(list))
                throw new InvalidDataException("This isn't the text of an eventflagalloclist file.");

        var tiles = Resource().Split('\n').Where(l => l.StartsWith("tile ", StringComparison.Ordinal));
        return new EventFlagMap([.. lists, string.Join('\n', tiles)]);
    }

    EventFlagMap(IEnumerable<string> texts)
    {
        foreach (var text in texts)
            Read(text);

        Array.Fill(blocks, -1);
        Register();
    }

    /// <summary>The blocks that are saved, in order. A block's flags are its ID times 1000, up to 999 more.</summary>
    public IReadOnlyCollection<int> Blocks => places.Keys;

    /// <summary>Whether the flag is saved. Flag 0 isn't a flag.</summary>
    public bool IsSaved(uint flag) => flag != 0 && PlaceOf(flag) >= 0;

    /// <summary>The place of the flag's block, -1 when it isn't saved</summary>
    public int PlaceOf(uint flag) => places.GetValueOrDefault((int)(flag / FlagsPerBlock), -1);

    /// <summary>The block at a place, -1 when none uses it</summary>
    public int BlockAt(int place) => blocks[place];

    void Read(string text)
    {
        foreach (var line in text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.StartsWith("tile ", StringComparison.Ordinal))
            {
                int[] n = [.. line[5..].Split(',').Select(v => int.Parse(v, CultureInfo.InvariantCulture))];
                var tile = new Tile(n[0], n[1], n[2], n[3]);
                withoutPlaces.Add(tile);
                if (n.Length == 8)
                    placeGivers.TryAdd(new Tile(n[4], n[5], n[6], n[7]), tile);
            }
            else if (ListLine().Match(line) is { Success: true } match)
            {
                int Number(int group) => int.Parse(match.Groups[group].ValueSpan, CultureInfo.InvariantCulture);
                listed.Add(new ListedMap(Number(1), Number(2), Number(3), Number(4), Number(5)));
            }
        }
    }

    // 5D3B20
    void Register()
    {
        for (int k = 0; k < 10; k++)
            AddLegacy(0, 0, k);
        for (int block = 6; block <= 9; block++)
            for (int k = 0; k < 10; k++)
                AddLegacy(0, block, k);
        for (int block = 10; block <= 99; block++)
            AddLegacy(0, block, 0);

        for (int x = 24; x <= 62; x++)
            for (int y = 25; y <= 64; y++)
                AddTile(new Tile(1, 0, x, y), TileDigits);
        AddTile(new Tile(1, 0, 99, 0), TileDigits);

        foreach (var tile in placeGivers.Keys)
            if (tile is { Type: 2, Digit: 0 })
                AddTile(tile, TileDigits);

        foreach (var map in listed)
        {
            int type = map.Area switch { 60 or 80 => 1, 61 => 2, _ => 0 };
            if (type != 0)
                AddTile(new Tile(type, map.Digit, map.Block, map.Region), ListedDigits);
            else if (map.Area is < 50 or > 88)
                foreach (var k in ListedDigits)
                    AddLegacy(map.Area, map.Block, k);
        }
    }

    void AddLegacy(int area, int block, int k) => Add((area * 100 + block) * 10 + k, LegacyPlace(area, block, k));

    void AddTile(Tile tile, int[] digits)
    {
        foreach (var k in digits)
            Add((((tile.Type * 10 + tile.Digit) * 100 + tile.X) * 100 + tile.Y) * 10 + k, TilePlace(tile, k));
    }

    // The first registration counts
    void Add(int block, int place)
    {
        if (place is >= 0 and < PlaceCount && places.TryAdd(block, place) && blocks[place] < 0)
            blocks[place] = block;
    }

    // 5D4B90
    int LegacyPlace(int area, int block, int k) => (area, block) switch
    {
        (0, 0) => k,
        (0, >= 6 and <= 9) => (block - 5) * 10 + k,
        (0, >= 10) => k == 0 ? block + 40 : -1,
        (>= 90, _) => -1,       // kept in memory only
        _ => ListedPlace(area, block, 0, 0, k),
    };

    // 5D4CC0
    int TilePlace(Tile tile, int k) =>
        placeGivers.TryGetValue(tile, out var giver) ? OwnPlace(giver, k)
        : withoutPlaces.Contains(tile) ? -1
        : OwnPlace(tile, k);

    // 5D4D80
    int OwnPlace(Tile tile, int k)
    {
        if (tile.Type == 2)
            return ListedPlace(61, tile.X, tile.Y, tile.Digit, k);

        int position = Array.IndexOf(TileDigits, k);
        if (tile is { Digit: 0, X: >= 24 and <= 62, Y: >= 25 and <= 64 })
            return position < 0 ? -1 : (tile.X * 40 - 965 + tile.Y) * 7 + position;

        if (listed.Exists(m => (m.Area, m.Block, m.Region, m.Digit) == (60, tile.X, tile.Y, tile.Digit)))
            return ListedPlace(60, tile.X, tile.Y, tile.Digit, k);

        return tile is { Digit: 0, X: 99, Y: 0 } && position >= 0 ? 1580 * 7 + position : -1;
    }

    int ListedPlace(int area, int block, int region, int digit, int k)
    {
        int line = listed.FindIndex(m => (m.Area, m.Block, m.Region, m.Digit) == (area, block, region, digit));
        int position = Array.IndexOf(ListedDigits, k);
        return line < 0 || position < 0 ? -1 : FirstListedPlace + listed[line].Index * ListedDigits.Length + position;
    }

    static string Resource()
    {
        using var stream = typeof(EventFlagMap).Assembly.GetManifestResourceStream("Andre.Saves.ER.EventFlagBlocks.txt")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    [GeneratedRegex(@"^(\d+),m(\d\d)_(\d\d)_(\d\d)_\d\d,(\d+)\s*$", RegexOptions.Multiline)]
    private static partial Regex ListLine();
}
