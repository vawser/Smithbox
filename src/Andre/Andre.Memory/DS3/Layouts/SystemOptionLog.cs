using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::SystemOptionLog</summary>
[GameClass("FdpLogMessage::SystemOptionLog", Vtable = 0x292D788, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SystemOptionLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x3C)]
    public uint Unk_3C;
}
