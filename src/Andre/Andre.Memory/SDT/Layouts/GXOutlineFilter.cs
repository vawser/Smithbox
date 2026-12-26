using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXOutlineFilter</summary>
[GameClass("GXBS::GXOutlineFilter", Vtable = 0x32503A8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXOutlineFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("13CB60 makes it (3ADC30); 264620 draws with it")]
    public OutlineFilterCore* Core;
}
