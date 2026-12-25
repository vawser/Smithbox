using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXTextureBase</summary>
[GameClass("GXBS::GXTextureBase", Vtable = 0x3E53AF0, Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct GXTextureBase
{
    [FieldOffset(0x0)]
    public IGXTexture Base;
}
