using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::DropItemLog_Throw_away_item_list</summary>
[GameClass("FdpLogMessage::DropItemLog_Throw_away_item_list", Vtable = 0x292CD78, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct DropItemLog_Throw_away_item_list
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x44)]
    public uint Unk_44;
}
