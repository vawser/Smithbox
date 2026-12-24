using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::SystemOptionLog_Network_setting</summary>
[GameClass("FdpLogMessage::SystemOptionLog_Network_setting", Vtable = 0x292D718, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SystemOptionLog_Network_setting
{
    [FieldOffset(0x0)]
    public MessageLite Base;
}
