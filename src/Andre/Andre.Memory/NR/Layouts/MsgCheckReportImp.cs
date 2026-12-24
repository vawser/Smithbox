using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MsgCheckReportImp</summary>
[GameClass("CS::MsgCheckReportImp", Vtable = 0x2CD95C0, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct MsgCheckReportImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
