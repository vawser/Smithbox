using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::IGXTexture</summary>
[GameClass("GXBS::IGXTexture", Vtable = 0x2C94BB0, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct IGXTexture
{
    [FieldOffset(0x0)]
    public GXShaderResourceView Base;
}
