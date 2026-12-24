using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSGparamRepositoryImp. Holds the loaded graphics parameter files (GPARAM)</summary>
[GameClass("CS::CSGparamRepositoryImp", Vtable = 0x2B75878, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct CSGparamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x78)]
    [Source("map header constructed here")]
    public nint MapAllocator;

    /// <summary>Head node of a map kept beside the table of files</summary>
    [FieldOffset(0x80)]
    [Source("head node of the map, made here")]
    public nint MapHead;

    /// <summary>Number of entries in the map</summary>
    [FieldOffset(0x88)]
    [Source("cleared with the map")]
    public ulong MapCount;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x90)]
    [Source("constructed here as a resource table; look-up and release go through it")]
    public FD4ResCapHashHolder ResCaps;
}
