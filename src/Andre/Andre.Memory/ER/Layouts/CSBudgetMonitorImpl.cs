using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBudgetMonitorImpl. Its size isn't known: the struct ends at the last field found. Debug display of how much of each memory and drawing budget is used</summary>
[GameClass("CS::CSBudgetMonitorImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x404)]
public unsafe struct CSBudgetMonitorImpl
{
    /// <summary>The budget entries, 8 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("DD3B30 looks an entry up by its id at 8; DD3C30 updates them all")]
    public nint EntriesBegin;

    /// <summary>End of the entries in EntriesBegin</summary>
    [FieldOffset(0x18)]
    [Source("DD3B30, DD39E0 and DD3C30 stop at it")]
    public nint EntriesEnd;

    /// <summary>True if the budgets are measured</summary>
    [FieldOffset(0x28)]
    [Source("DD3C30 measures nothing while it is not set")]
    public bool IsEnabled;

    /// <summary>Group of budgets on the screen; -1 for none, 5 for those that are nearly used up</summary>
    [FieldOffset(0x2C)]
    [Source("DD39E0 and DD3C30 test it for -1; DD30F0 lets 5 show the entries of any group, among them those that passed 0.9 of their budget in DD2FC0")]
    public int ShownGroup;

    /// <summary>Left edge of the display, in pixels</summary>
    [FieldOffset(0x30)]
    [Source("DD39E0 passes it to DD27B0, which draws the line and the text of each entry from it to the right")]
    public float DrawX;

    /// <summary>Top edge of the display, in pixels</summary>
    [FieldOffset(0x34)]
    [Source("DD39E0 passes it to DD27B0, which draws the first entry there")]
    public float DrawY;

    [FieldOffset(0x40)]
    public byte Unk_40;

    /// <summary>Not named yet. Seen: bit argument rdx tested.</summary>
    [FieldOffset(0x400)]
    public uint Unk_400;
}
