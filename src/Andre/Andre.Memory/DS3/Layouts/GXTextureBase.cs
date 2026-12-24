using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXBS::GXTextureBase</summary>
[GameClass("GXBS::GXTextureBase", Vtable = 0x3D52B48, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXTextureBase
{
    [FieldOffset(0x0)]
    public GXNonAtomicReferenceCountObject Base;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    /// <summary>vtable of an embedded GXBS::IGXRenderTarget, whose own fields aren't traced</summary>
    [FieldOffset(0x70)]
    public nint IGXRenderTarget;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
