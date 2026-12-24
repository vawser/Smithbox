using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>NS_FRPG::DefaultPad</summary>
[GameClass("NS_FRPG::DefaultPad", Vtable = 0x12DDB28, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DefaultPad
{
    [FieldOffset(0x0)]
    public BasePad Base;
}
