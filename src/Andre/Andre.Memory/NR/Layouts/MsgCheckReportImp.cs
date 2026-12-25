using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MsgCheckReportImp. Result of the check of the game's texts, shown on the screen</summary>
[GameClass("CS::MsgCheckReportImp", Vtable = 0x2CD95C0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct MsgCheckReportImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The texts on the screen are being checked.</summary>
    [FieldOffset(0x8)]
    [Source("inferred: the menu windows (78E250) collect their texts for the check only while it is set; nothing sets it")]
    public bool IsCheckActive;

    [FieldOffset(0x10)]
    [Source("first member of the vector at 18")]
    public nint ReportAllocator;

    /// <summary>Lines of the report.</summary>
    [FieldOffset(0x18)]
    [Source("F9C650, which runs at every menu update, goes through the entries and draws them")]
    public nint ReportBegin;

    [FieldOffset(0x20)]
    [Source("end of the vector that starts at ReportBegin")]
    public nint ReportEnd;

    [FieldOffset(0x28)]
    [Source("vector end of storage")]
    public nint ReportCapacityEnd;
}
