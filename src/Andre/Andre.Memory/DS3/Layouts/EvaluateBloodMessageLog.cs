using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::EvaluateBloodMessageLog</summary>
[GameClass("FdpLogMessage::EvaluateBloodMessageLog", Vtable = 0x292D478, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct EvaluateBloodMessageLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x44)]
    public uint Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x50)]
    public MessageLite* MessageLite;

    [FieldOffset(0x5C)]
    public uint Unk_5C;
}
