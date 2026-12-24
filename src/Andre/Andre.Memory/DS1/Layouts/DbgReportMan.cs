using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::DbgReportManImp</summary>
[GameClass("NS_FRPG::DbgReportManImp", Vtable = 0xD6BE3C, Size = 0x8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct DbgReportMan
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x4)]
    public uint Unk_4;
}
