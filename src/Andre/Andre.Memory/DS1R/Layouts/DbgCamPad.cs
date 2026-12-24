using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::DbgCamPad</summary>
[GameClass("NS_FRPG::DbgCamPad", Vtable = 0x12DE4E0, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DbgCamPad
{
    [FieldOffset(0x0)]
    public BasePad Base;
}
