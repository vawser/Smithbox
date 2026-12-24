using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::FrpgMenuDialog</summary>
[GameClass("NS_FRPG::FrpgMenuDialog", Vtable = 0x13CFE38, Size = 0x218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct FrpgMenuDialog
{
    [FieldOffset(0x0)]
    public EzMenuDialog Base;
}
