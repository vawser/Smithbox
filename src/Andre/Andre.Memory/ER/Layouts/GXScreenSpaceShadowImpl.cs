using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXScreenSpaceShadowImpl</summary>
[GameClass("GXSR::GXScreenSpaceShadowImpl", Vtable = 0x304C3E8, Size = 0x180)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x180)]
public unsafe struct GXScreenSpaceShadowImpl
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXFlverShaderReloadListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)] public nint GXFlverShaderReloadListener;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xC0)] public byte Unk_C0;
    [FieldOffset(0x130)] public Vector4 Unk_130;
}
