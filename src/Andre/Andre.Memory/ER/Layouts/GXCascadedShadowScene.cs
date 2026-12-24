using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXCascadedShadowScene", Vtable = 0x2F27B78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B80)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public GXShadowMap GXShadowMap;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x910)] public ulong Unk_910;
    [FieldOffset(0xA78)] public uint Unk_A78;
    [FieldOffset(0xA88)] public uint Unk_A88;
    [FieldOffset(0xA98)] public uint Unk_A98;
    [FieldOffset(0xBE0)] public Vector4 Unk_BE0;
    [FieldOffset(0xBF0)] public Vector4 Unk_BF0;
    [FieldOffset(0xC00)] public Vector4 Unk_C00;
    [FieldOffset(0xC10)] public Vector4 Unk_C10;
    [FieldOffset(0xC20)] public Vector4 Unk_C20;
    [FieldOffset(0xC30)] public Vector4 Unk_C30;
    [FieldOffset(0xC40)] public Vector4 Unk_C40;
    [FieldOffset(0xC50)] public Vector4 Unk_C50;
    [FieldOffset(0xC60)] public Vector4 Unk_C60;
    [FieldOffset(0xD70)] public Vector4 Unk_D70;
    [FieldOffset(0xD80)] public Vector4 Unk_D80;
    [FieldOffset(0xD90)] public Vector4 Unk_D90;
    [FieldOffset(0xDA0)] public Vector4 Unk_DA0;
    [FieldOffset(0xE50)] public Vector4 Unk_E50;
    [FieldOffset(0xE60)] public Vector4 Unk_E60;
    [FieldOffset(0xE70)] public Vector4 Unk_E70;
    [FieldOffset(0xE80)] public Vector4 Unk_E80;
    [FieldOffset(0xE90)] public Vector4 Unk_E90;
    [FieldOffset(0xEA0)] public Vector4 Unk_EA0;
    [FieldOffset(0xEB0)] public Vector4 Unk_EB0;
    [FieldOffset(0xEC0)] public Vector4 Unk_EC0;
    [FieldOffset(0x16F4)] public uint Unk_16F4;
    [FieldOffset(0x1700)] public ulong Unk_1700;
    [FieldOffset(0x1708)] public ulong Unk_1708;
    [FieldOffset(0x2B70)] public ulong Unk_2B70;
    [FieldOffset(0x2B78)] public ulong Unk_2B78;
}
