using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBudgetMonitorImpl. Its size isn't known: the struct ends at the last field found. Debug display of how much of each memory and drawing budget is used</summary>
[GameClass("CS::CSBudgetMonitorImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x74)]
public unsafe struct CSBudgetMonitorImpl
{
    /// <summary>The budget entries, 8 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("F1A1B0, F1A230 and F1A270 look an entry up by its id at 8; F1A2B0 updates them all")]
    public nint EntriesBegin;

    /// <summary>End of the entries in EntriesBegin</summary>
    [FieldOffset(0x18)]
    [Source("the same functions stop at it")]
    public nint EntriesEnd;

    /// <summary>True if the budgets are measured</summary>
    [FieldOffset(0x28)]
    [Source("F1A2B0 and F385C0 measure nothing while it is not set")]
    public bool IsEnabled;

    /// <summary>Group of budgets on the screen; -1 for none, 5 for those that run out</summary>
    [FieldOffset(0x2C)]
    [Source("F1A170 tests it for -1; F1A180 compares it with the groups of an entry; F190D0 treats 5 as the entries over 0.9 of their budget (F197C0) and those with the mark at 74 clear")]
    public int ShownGroup;

    /// <summary>Left edge of the display, in pixels</summary>
    [FieldOffset(0x30)]
    [Source("F1A060 passes it to F190D0, which draws the line and the text of each entry from it to the right")]
    public float DrawX;

    /// <summary>Top edge of the display, in pixels</summary>
    [FieldOffset(0x34)]
    [Source("F1A060 passes it to F190D0, which draws the first entry there and moves down 18 for each line")]
    public float DrawY;

    /// <summary>Not named yet. Seen: passed as r9 to F190D0.</summary>
    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x70)]
    public uint Unk_70;
}
