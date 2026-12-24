using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::PurchaseItemLog_Purchase_item_info_list</summary>
[GameClass("FdpLogMessage::PurchaseItemLog_Purchase_item_info_list", Vtable = 0x292CBB8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct PurchaseItemLog_Purchase_item_info_list
{
    [FieldOffset(0x0)]
    public MessageLite Base;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x48)]
    public uint Unk_48;
}
