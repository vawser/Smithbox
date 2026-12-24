using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::BrokenEquipmentLog</summary>
[GameClass("FdpLogMessage::BrokenEquipmentLog", Vtable = 0x292CA68, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct BrokenEquipmentLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;
}
