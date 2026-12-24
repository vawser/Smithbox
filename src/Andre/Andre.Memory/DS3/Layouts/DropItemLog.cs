using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::DropItemLog</summary>
[GameClass("FdpLogMessage::DropItemLog", Vtable = 0x292CDE8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct DropItemLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public uint Unk_48;
}
