using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSGparamRepositoryImp. Holds the loaded graphics parameter files (GPARAM)</summary>
[GameClass("CS::CSGparamRepositoryImp", Vtable = 0x3A839B0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSGparamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Allocator of the map</summary>
    [FieldOffset(0x78)]
    [Source("constructor 13215A0 makes a map here")]
    public nint MapAllocator;

    /// <summary>Head node of a map of files that are held until the end</summary>
    [FieldOffset(0x80)]
    [Source("destructor 13217C0 walks the map from it and gives the file of each entry back to the file manager")]
    public nint MapHead;

    /// <summary>Number of entries in the map</summary>
    [FieldOffset(0x88)]
    [Source("destructor 13217C0 clears it with the map")]
    public ulong MapCount;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x90)]
    [Source("1321C70 looks a file up in it with 323A720; destructor 13217C0 takes the table down with 323A920")]
    public FD4ResCapHashHolder ResCaps;
}
