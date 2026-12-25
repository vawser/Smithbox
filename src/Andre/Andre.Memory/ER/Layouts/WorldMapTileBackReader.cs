using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldMapTileBackReader</summary>
[GameClass("CS::WorldMapTileBackReader", Vtable = 0x2ADCC80, Size = 0xD8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD8)]
public unsafe struct WorldMapTileBackReader
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of map tiles in use, at most 8</summary>
    [FieldOffset(0xD0)]
    [Source("8834E0 fills up to 8 places of 18h bytes and stores the number here")]
    public ulong TileCount;
}
