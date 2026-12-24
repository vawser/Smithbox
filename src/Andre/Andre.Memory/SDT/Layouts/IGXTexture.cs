using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::IGXTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::IGXTexture", Vtable = 0x2B5C5B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct IGXTexture
{
    [FieldOffset(0x0)]
    public GXShaderResourceView Base;
}
