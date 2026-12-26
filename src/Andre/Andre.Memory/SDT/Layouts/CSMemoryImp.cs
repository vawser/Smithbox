using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMemoryImp. Makes and lists the memory heaps of the game</summary>
[GameClass("NS_SPRJ::CSMemoryImp", Vtable = 0x2BBAC70, Size = 0x2B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct CSMemoryImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The heaps by name, such as MAIN, GFX, GFXTEMP, INGAME, TEMP and CORERES</summary>
    [FieldOffset(0x8)]
    [Source("513830: every heap made is added under its name")]
    public HeapNameMap* HeapsByName;

    /// <summary>Allocator for the lists of the manager itself</summary>
    [FieldOffset(0x10)]
    [Source("513830: the maps and heap entries are allocated with it; registered as FD4Engine.MemMan")]
    public nint OwnAllocator;

    /// <summary>Debug menu with the heaps</summary>
    [FieldOffset(0x18)]
    [Source("2623BF0 stores the debug menu ヒープ情報; 2622EB0 adds an item per heap")]
    public nint HeapMenu;

    /// <summary>List of the entries that are heaps</summary>
    [FieldOffset(0x20)]
    [Source("2622EB0 adds each new entry that has a heap, 2622DD0 removes it")]
    public HeapEntryList* Heaps;

    /// <summary>Number of items in HeapMenu</summary>
    [FieldOffset(0x28)]
    [Source("2622EB0 raises it with every item it adds to HeapMenu; 2623BF0 sets it to the size of Heaps")]
    public int HeapMenuCount;

    /// <summary>Debug menu with the allocators</summary>
    [FieldOffset(0x30)]
    [Source("2623BF0 stores the debug menu アロケータ情報")]
    public nint AllocatorMenu;

    /// <summary>List of the entries that have an allocator</summary>
    [FieldOffset(0x38)]
    [Source("2622EB0 adds each new entry that has an allocator, 2622DD0 removes it")]
    public AllocatorEntryList* Allocators;

    /// <summary>Number of items for allocators in the debug menu</summary>
    [FieldOffset(0x40)]
    [Source("2622EB0 raises it with every item for an allocator")]
    public int AllocatorMenuCount;

    /// <summary>Entry of Allocators that is drawn on the screen for debugging; -1 for none</summary>
    [FieldOffset(0x48)]
    [Source("2623FB0 draws the entry of Allocators with this number; starts at -1")]
    public int ShownAllocator;

    /// <summary>Id given to the last heap made, counted from 1</summary>
    [FieldOffset(0x50)]
    [Source("513830: raised for every heap made and written to its entry")]
    public uint LastHeapId;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x260)]
    public ulong Unk_260;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x278)]
    public ulong Unk_278;

    /// <summary>Kind of the detailed memory dump of the debug menu</summary>
    [FieldOffset(0x29C)]
    [Source("2623BF0 makes the menu item タイプ of the memory dump for it; set to 4")]
    public int DumpType;

    /// <summary>True if the detailed memory dump of the debug menu covers everything</summary>
    [FieldOffset(0x2A0)]
    [Source("2623BF0 makes the menu item 全体か (all of it?) of the memory dump for it; set to 0")]
    public bool DumpsWhole;

    /// <summary>Option of the detailed memory dump of the debug menu</summary>
    [FieldOffset(0x2A4)]
    [Source("2623BF0 makes the menu item オプション of the memory dump for it; set to 6")]
    public int DumpOption;

    /// <summary>Not named yet. Seen: set to the result of 19FD860; set to 0.</summary>
    [FieldOffset(0x2B0)]
    public byte Unk_2B0;
}
