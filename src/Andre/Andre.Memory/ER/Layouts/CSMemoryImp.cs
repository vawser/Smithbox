using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMemoryImp. Makes and lists the memory heaps of the game</summary>
[GameClass("CS::CSMemoryImp", Vtable = 0x2BE32B8, Size = 0x2B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct CSMemoryImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The heaps by name, such as MAIN, GFX, GFXTEMP, INGAME, TEMP and CORERES</summary>
    [FieldOffset(0x8)]
    [Source("every heap made is added under its name")]
    public HeapNameMap* HeapsByName;

    /// <summary>Allocator for the lists of the manager itself</summary>
    [FieldOffset(0x10)]
    [Source("the maps and heap entries are allocated with it; registered as FD4Engine.MemMan")]
    public nint OwnAllocator;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes; tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public nint Unk_20;

    /// <summary>Not named yet. Seen: set to a new object of 20h bytes; set to 0.</summary>
    [FieldOffset(0x38)]
    public nint Unk_38;

    /// <summary>Id given to the last heap made, counted from 1</summary>
    [FieldOffset(0x50)]
    [Source("raised for every heap made and written to its entry")]
    public uint LastHeapId;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x260)]
    public ulong Unk_260;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x2B0)]
    public byte Unk_2B0;
}
