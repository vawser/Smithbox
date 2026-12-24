using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::StrengthenWeaponLog</summary>
[GameClass("FdpLogMessage::StrengthenWeaponLog", Vtable = 0x292D168, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct StrengthenWeaponLog
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
