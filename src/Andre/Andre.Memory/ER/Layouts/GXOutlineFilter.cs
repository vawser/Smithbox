using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXOutlineFilter</summary>
[GameClass("GXBS::GXOutlineFilter", Vtable = 0x304B568, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct GXOutlineFilter
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public nint Unk_8;
}
