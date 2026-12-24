using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::SaleItemLog_Sale_item_info_list</summary>
[GameClass("FdpLogMessage::SaleItemLog_Sale_item_info_list", Vtable = 0x292CF38, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct SaleItemLog_Sale_item_info_list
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
