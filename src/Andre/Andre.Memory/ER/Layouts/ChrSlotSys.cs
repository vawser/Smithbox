using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ChrSlotSys</summary>
[GameClass("CS::ChrSlotSys", Vtable = 0x2A43E10, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct ChrSlotSys
{
    [FieldOffset(0x0)]
    public ChrSlotSysBase Base;
}
