using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::IGXTexture</summary>
[GameClass("GXBS::IGXTexture", Vtable = 0x3A881E8, Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct IGXTexture
{
    [FieldOffset(0x0)]
    public GXShaderResourceView Base;
}
