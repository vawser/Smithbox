using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::QuickMatchEndLog</summary>
[GameClass("FdpLogMessage::QuickMatchEndLog", Vtable = 0x292D5C8, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct QuickMatchEndLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;
}
