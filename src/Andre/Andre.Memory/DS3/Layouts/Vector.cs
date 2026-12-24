using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::Vector</summary>
[GameClass("FdpLogMessage::Vector", Vtable = 0x292C7C8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct Vector
{
    [FieldOffset(0x0)]
    public MessageLite Base;
}
