using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>FdpLogMessage::RepairEquipmentLog_Repair_equipment_info_list</summary>
[GameClass("FdpLogMessage::RepairEquipmentLog_Repair_equipment_info_list", Vtable = 0x292D1D8, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct RepairEquipmentLog_Repair_equipment_info_list
{
    [FieldOffset(0x0)]
    public MessageLite Base;
}
