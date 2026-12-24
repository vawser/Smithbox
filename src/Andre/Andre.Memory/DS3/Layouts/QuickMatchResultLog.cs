using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::QuickMatchResultLog</summary>
[GameClass("FdpLogMessage::QuickMatchResultLog", Vtable = 0x292D558, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct QuickMatchResultLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x48)]
    public uint Unk_48;
}
