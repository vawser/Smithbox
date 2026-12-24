using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXScreenSpaceShadowImpl</summary>
[GameClass("GXSR::GXScreenSpaceShadowImpl", Vtable = 0x3251280, Size = 0x170)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x170)]
public unsafe struct GXScreenSpaceShadowImpl
{
    [FieldOffset(0x0)] public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXFlverShaderReloadListener, whose own fields aren't traced</summary>
    [FieldOffset(0x8)] public nint GXFlverShaderReloadListener;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB0)] public byte Unk_B0;
    [FieldOffset(0x120)] public Vector4 Unk_120;
}
