using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::DbgMenuPad</summary>
[GameClass("NS_FRPG::DbgMenuPad", Vtable = 0x12DE508, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DbgMenuPad
{
    [FieldOffset(0x0)]
    public BasePad Base;
}
