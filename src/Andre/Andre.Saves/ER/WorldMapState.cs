using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>Bounds of what is revealed of a map, in units of the map picture</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 0x20)]
public struct SavedMapBounds
{
    public Vector2 Min;
    public Vector2 Max;
    public bool IsUsed;
}

/// <summary>A beacon or marker the player set on the world map</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedMapMarker
{
    /// <summary>Goes up with each one that is set; -1 for an empty place</summary>
    public int Order;

    /// <summary>In units of the map picture</summary>
    public Vector2 Position;

    /// <summary>Which of the maps it is on</summary>
    public byte Map;

    /// <summary>Icon of a marker; 1 for beacons</summary>
    public byte Icon;
    public short Unk_E;

    public readonly bool IsEmpty => Order == -1;
}

/// <summary>A grace the player bookmarked in the list of the world map</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedMapBookmark
{
    /// <summary>Goes up with each one that is set; -1 for an empty place</summary>
    public int Order;

    /// <summary>ID of the entry in the list of graces, probably a BonfireWarpParam row; -1 for none</summary>
    public int GraceId;
    public long Unk_8;

    public readonly bool IsEmpty => Order == -1;
}

/// <summary>What the world map keeps: beacons, markers, bookmarks and what was revealed of it</summary>
public sealed class WorldMapState
{
    /// <summary>The map is a grid of this many cells each way, 256 units of the map picture wide</summary>
    public const int GridSize = 41;

    const int ChunkType = 1;
    const int BeaconCount = 10, MarkerCount = 100, BookmarkCount = 100, GridBytes = (GridSize * GridSize + 7) / 8;
    const int Beacons_ = 0x100, Markers_ = 0x1A0, Grids_ = 0x7E0;

    readonly SaveEntry entry;
    readonly int start, bookmarks;

    WorldMapState(SaveEntry entry, SavedChunk chunk)
    {
        // Older versions have one grid, and room for something else after it
        (int size, bookmarks, GridCount) = chunk.Version >= 2 ? (0xFDC, 0x988, 2) : (0xF10, 0x8D0, 1);
        if (chunk.Content.Length != size)
            throw new InvalidDataException($"{entry.Name} has a world map of an unknown version ({chunk.Version}, 0x{chunk.Content.Length:X} bytes).");

        this.entry = entry;
        start = chunk.Content.Offset;
        Version = chunk.Version;
    }

    internal static WorldMapState? Open(SaveEntry entry, SavedRange menu) =>
        SavedChunk.Read(entry, menu).Find(chunk => chunk.Type == ChunkType) is { } chunk ? new WorldMapState(entry, chunk) : null;

    public int Version { get; }

    public Span<SavedMapBounds> RevealedBounds => entry.Many<SavedMapBounds>(start, 8);

    /// <summary>Beacons, seen in the world as pillars of light. There is room for 10, but the game sets no more than 5.</summary>
    public Span<SavedMapMarker> Beacons => entry.Many<SavedMapMarker>(start + Beacons_, BeaconCount);

    /// <summary>Markers with an icon, only seen on the map</summary>
    public Span<SavedMapMarker> Markers => entry.Many<SavedMapMarker>(start + Markers_, MarkerCount);

    /// <summary>Bookmarked graces</summary>
    public Span<SavedMapBookmark> Bookmarks => entry.Many<SavedMapBookmark>(start + bookmarks, BookmarkCount);

    /// <summary>Number of grids: 2, or 1 in saves from before the expansion</summary>
    public int GridCount { get; }

    /// <summary>
    /// Whether a cell of the map was revealed by being near it. The parts outside of the land are revealed from the start. Map fragments
    /// aren't in here: they are event flags (62010 and others).
    /// </summary>
    /// <param name="grid">0, or 1 for the second grid</param>
    /// <param name="x">0 to 40, from the left</param>
    /// <param name="y">0 to 40, from the bottom: the opposite of <see cref="SavedMapMarker.Position"/></param>
    public bool IsRevealed(int grid, int x, int y)
    {
        var (offset, mask) = Cell(grid, x, y);
        return (entry.Read<byte>(offset) & mask) != 0;
    }

    public void SetRevealed(int grid, int x, int y, bool revealed)
    {
        var (offset, mask) = Cell(grid, x, y);
        ref byte cells = ref entry.At<byte>(offset);
        cells = (byte)(revealed ? cells | mask : cells & ~mask);
    }

    (int Offset, int Mask) Cell(int grid, int x, int y)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)grid, (uint)GridCount, nameof(grid));
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)x, (uint)GridSize, nameof(x));
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual((uint)y, (uint)GridSize, nameof(y));
        int cell = y * GridSize + x;
        return (start + Grids_ + grid * GridBytes + cell / 8, 1 << (cell % 8));
    }
}

partial class CharacterSlot
{
    WorldMapState? worldMap;

    /// <summary>Beacons, markers and bookmarks of the world map; null when the slot has none</summary>
    /// <exception cref="InvalidDataException">The part is damaged, or from an unknown version</exception>
    public WorldMapState? WorldMap => worldMap ??= WorldMapState.Open(entry, menu);
}
