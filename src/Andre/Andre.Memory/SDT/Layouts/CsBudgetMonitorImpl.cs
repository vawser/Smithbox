using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CsBudgetMonitorImpl. Its size isn't known: the struct ends at the last field found. Debug display of how much of each memory and drawing budget is used</summary>
[GameClass("NS_SPRJ::CsBudgetMonitorImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x74)]
public unsafe struct CsBudgetMonitorImpl
{
    /// <summary>Allocator of the entries</summary>
    [FieldOffset(0x0)]
    [Source("112E9C0 allocates each entry with it")]
    public nint Allocator;

    /// <summary>Allocator of the memory at EntriesBegin</summary>
    [FieldOffset(0x8)]
    [Source("112E9C0 looks an entry up by its id and adds new ones, 112E700 frees them all")]
    public nint EntriesAllocator;

    /// <summary>The budget entries, 8 bytes each: pointers to entries of D8 bytes, with their id at 8 and group at C</summary>
    [FieldOffset(0x10)]
    [Source("112E9C0 looks an entry up by its id and adds new ones, 112E700 frees them all")]
    public nint EntriesBegin;

    /// <summary>End of the used entries at EntriesBegin</summary>
    [FieldOffset(0x18)]
    [Source("112E9C0 looks an entry up by its id and adds new ones, 112E700 frees them all")]
    public nint EntriesEnd;

    /// <summary>End of the memory at EntriesBegin</summary>
    [FieldOffset(0x20)]
    [Source("112E9C0 looks an entry up by its id and adds new ones, 112E700 frees them all")]
    public nint EntriesCapacityEnd;

    /// <summary>True if the budgets are measured</summary>
    [FieldOffset(0x28)]
    [Source("112EF20 and 1133FB0 measure nothing while it is not set")]
    public bool IsEnabled;

    /// <summary>Group of budgets on the screen: 0 to 4 a group, 5 all that are nearly used up, 6 none</summary>
    [FieldOffset(0x2C)]
    [Source("112EC30 tests the bit of this number in the entry's group mask; 112DD00 lets 5 show the entries of any group that passed 0.9 of their budget; 112EB20 draws nothing at 6")]
    public int ShownGroup;

    /// <summary>Left edge of the display, in pixels</summary>
    [FieldOffset(0x30)]
    [Source("112EB20 passes it to the drawing of each entry; 112F680 moves it with the pad in the menu item MoveMode")]
    public float DrawX;

    /// <summary>Top edge of the display, in pixels</summary>
    [FieldOffset(0x34)]
    [Source("112EB20 passes it to the drawing of each entry; 112F680 moves it with the pad in the menu item MoveMode")]
    public float DrawY;

    /// <summary>Not named yet. Seen: passed as r9 to 112CE90.</summary>
    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x70)]
    public uint Unk_70;
}
