using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::CreateBloodMessageLog</summary>
[GameClass("FdpLogMessage::CreateBloodMessageLog", Vtable = 0x292D408, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CreateBloodMessageLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    public MessageLite* MessageLite;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x50)]
    public uint Unk_50;
}
