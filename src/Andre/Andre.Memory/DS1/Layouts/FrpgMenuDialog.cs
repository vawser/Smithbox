using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::FrpgMenuDialog</summary>
[GameClass("NS_FRPG::FrpgMenuDialog", Vtable = 0xDCDFD4, Size = 0xF4)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF4)]
public unsafe struct FrpgMenuDialog
{
    [FieldOffset(0x0)]
    public MenuShapeHost Base;
}
