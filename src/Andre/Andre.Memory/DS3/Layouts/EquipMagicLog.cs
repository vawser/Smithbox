using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::EquipMagicLog</summary>
[GameClass("FdpLogMessage::EquipMagicLog", Vtable = 0x292D2B8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct EquipMagicLog
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>vtable of an embedded FSProtobufExtension::ToStringSettings, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint ToStringSettings;
}
