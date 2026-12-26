namespace Andre.Saves.NR;

/// <summary>
/// Where event flags are in a save. Flags are kept in blocks of 1000 (flag ID / 1000). Some blocks always have the same place.
/// The maps of an expedition get their places when it starts, by the order of the maps in its pattern, so their flags can't be
/// found by ID from the save alone.
/// </summary>
/// <remarks>
/// Port of the game's own registration (5E8440 in 1.3.3.0), with the maps of legacymap.eventflagalloclist, which a mod can change.
/// </remarks>
public static class EventFlagPlaces
{
    /// <summary>Places for blocks in a save</summary>
    public const int PlaceCount = 1785;
    public const int FlagsPerBlock = 1000;
    public const int BytesPerBlock = FlagsPerBlock / 8;

    /// <summary>First of the places for open world tiles of the expedition</summary>
    public const int FirstTilePlace = 50;

    /// <summary>First of the places for the maps in the allocation list</summary>
    public const int FirstListedPlace = 162;

    /// <summary>First of the places for the other maps of the expedition</summary>
    public const int FirstPatternPlace = 612;
    const int FirstTestMapPlace = 1764;

    // Area and block of the maps in the allocation list, in its order, and the last digits of a block ID that have a place
    static readonly (int Area, int Block)[] ListedMaps = [(10, 0), (19, 0), (11, 0), (18, 0), (12, 0), (16, 0), (16, 10), (16, 11)];
    static readonly int[] ListedDigits = [0, 1, 2, 3, 4, 5, 7, 8, 9];

    static readonly SortedDictionary<int, int> Places = Register();

    /// <summary>The blocks with a fixed place, in order. A block's flags are its ID times 1000, up to 999 more.</summary>
    public static IReadOnlyCollection<int> Blocks => Places.Keys;

    /// <summary>Whether the flag has a fixed place. Flag 0 isn't a flag.</summary>
    public static bool IsSaved(uint flag) => flag != 0 && PlaceOf(flag) >= 0;

    /// <summary>The place of the flag's block, -1 when it has no fixed one</summary>
    public static int PlaceOf(uint flag) => Places.GetValueOrDefault((int)(flag / FlagsPerBlock), -1);

    static SortedDictionary<int, int> Register()
    {
        var places = new SortedDictionary<int, int>();
        for (int block = 0; block < 10; block++)
            places[block] = block;
        for (int block = 60; block < 100; block++)
            places[block] = block - 50;
        for (int i = 0; i < ListedMaps.Length; i++)
            for (int k = 0; k < ListedDigits.Length; k++)
                places[(ListedMaps[i].Area * 100 + ListedMaps[i].Block) * 10 + ListedDigits[k]] = FirstListedPlace + i * ListedDigits.Length + k;
        for (int i = FirstTestMapPlace; i < PlaceCount; i++)
            places[1009 + (i - FirstTestMapPlace) * 10] = i;
        return places;
    }
}
