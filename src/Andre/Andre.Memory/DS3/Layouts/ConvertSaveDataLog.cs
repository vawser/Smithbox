using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::ConvertSaveDataLog</summary>
[GameClass("FdpLogMessage::ConvertSaveDataLog", Vtable = 0x292D638, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ConvertSaveDataLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;
}
