using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::WorldInfo. Its size isn't known: the struct ends at the last field found. Areas and blocks of the maps the game knows about</summary>
[GameClass("CS::WorldInfo", Vtable = 0x2C311F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct WorldInfo
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of legacy map areas.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 5CEB1EC sets 0; 682F70 loops over the array after it")]
    public int AreaCount;

    /// <summary>Array of legacy map areas.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 5CEB1EC points it at the 20 places at +140; entries of 0x50 bytes, function 682F70")]
    public nint Areas;

    /// <summary>Number of open world areas.</summary>
    [FieldOffset(0x18)]
    [Source("63D850 loops over the array after it")]
    public int GridAreaCount;

    /// <summary>Array of open world areas.</summary>
    [FieldOffset(0x20)]
    [Source("entries of 0xE0 bytes, function 63D850")]
    public nint GridAreas;

    /// <summary>Number of areas of both kinds.</summary>
    [FieldOffset(0x28)]
    [Source("683000 loops over the pointer array after it")]
    public int AllAreaCount;

    /// <summary>Number of map blocks.</summary>
    [FieldOffset(0x120)]
    [Source("7707F0 and 6E50705 take the number of map blocks from it")]
    public int BlockCount;

    /// <summary>Array of map blocks.</summary>
    [FieldOffset(0x128)]
    [Source("entries of 0xF0 bytes, function 7707F0")]
    public nint Blocks;
}
