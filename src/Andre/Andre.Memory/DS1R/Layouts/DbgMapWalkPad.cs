using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::DbgMapWalkPad</summary>
[GameClass("NS_FRPG::DbgMapWalkPad", Vtable = 0x12DE530, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DbgMapWalkPad
{
    [FieldOffset(0x0)]
    public BasePad Base;
}
