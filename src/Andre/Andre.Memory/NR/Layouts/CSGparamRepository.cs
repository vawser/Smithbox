using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGparamRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded graphics parameter files (GPARAM)</summary>
[GameClass("CS::CSGparamRepositoryImp", Vtable = 0x2C92238)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSGparamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x78)]
    [Source("first word of the map that constructor CA0D50 makes here through CA0C60")]
    public nint MapAllocator;

    /// <summary>Head node of a second map of files, which are released with the repository</summary>
    [FieldOffset(0x80)]
    [Source("destructor CA0F20 walks the map from it and gives the file at 28 of each node back to the file manager")]
    public nint MapHead;

    /// <summary>Number of entries in the map</summary>
    [FieldOffset(0x88)]
    [Source("destructor CA0F20 clears it when it empties the map")]
    public ulong MapCount;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x90)]
    [Source("constructor CA0D50 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
