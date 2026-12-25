using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSBudgetMonitorImpl. Its size isn't known: the struct ends at the last field found. Debug display of how much of each memory and drawing budget is used</summary>
[GameClass("CS::CSBudgetMonitorImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x41)]
public unsafe struct CSBudgetMonitorImpl
{
    /// <summary>The budget entries, 8 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("166AFF0 goes from it to EntriesEnd")]
    public nint EntriesBegin;

    /// <summary>End of the entries in EntriesBegin</summary>
    [FieldOffset(0x18)]
    [Source("the same functions stop at it; seen in 166AFF0")]
    public nint EntriesEnd;

    /// <summary>Group of budgets on the screen; -1 for none, 5 for those that run out</summary>
    [FieldOffset(0x2C)]
    [Source("166AFF0 draws nothing at -1")]
    public int ShownGroup;

    /// <summary>Left edge of the display, in pixels</summary>
    [FieldOffset(0x30)]
    [Source("166AFF0 passes it to 1669DD0, which draws the line and the text of each entry from it to the right")]
    public float DrawX;

    /// <summary>Top edge of the display, in pixels</summary>
    [FieldOffset(0x34)]
    [Source("166AFF0 passes it to 1669DD0, which draws the first entry there")]
    public float DrawY;

    [FieldOffset(0x40)]
    public byte Unk_40;
}
