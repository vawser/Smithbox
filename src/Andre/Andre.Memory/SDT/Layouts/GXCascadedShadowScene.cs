using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXCascadedShadowScene", Vtable = 0x32489B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50E0)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public GXShadowMap GXShadowMap;

    [FieldOffset(0x170)]
    public ulong Unk_170;

    [FieldOffset(0x900)]
    public ulong Unk_900;

    [FieldOffset(0x908)]
    public uint Unk_908;

    [FieldOffset(0x918)]
    public uint Unk_918;

    [FieldOffset(0x928)]
    public uint Unk_928;

    [FieldOffset(0x938)]
    public uint Unk_938;

    [FieldOffset(0x948)]
    public uint Unk_948;

    [FieldOffset(0x958)]
    public byte Unk_958;

    [FieldOffset(0x968)]
    public Vector4 Unk_968;

    [FieldOffset(0x978)]
    public Vector4 Unk_978;

    [FieldOffset(0x988)]
    public Vector4 Unk_988;

    [FieldOffset(0x998)]
    public Vector4 Unk_998;

    [FieldOffset(0x9A8)]
    public Vector4 Unk_9A8;

    [FieldOffset(0x9B8)]
    public Vector4 Unk_9B8;

    [FieldOffset(0x9C8)]
    public Vector4 Unk_9C8;

    [FieldOffset(0x9D8)]
    public Vector4 Unk_9D8;

    [FieldOffset(0xA78)]
    public uint Unk_A78;

    [FieldOffset(0xA88)]
    public uint Unk_A88;

    [FieldOffset(0xA98)]
    public uint Unk_A98;

    [FieldOffset(0xDE0)]
    public ulong Unk_DE0;

    [FieldOffset(0xDF0)]
    public ulong Unk_DF0;

    [FieldOffset(0xE00)]
    public ulong Unk_E00;

    [FieldOffset(0xE17)]
    public uint Unk_E17;

    [FieldOffset(0xE20)]
    public Vector4 Unk_E20;

    [FieldOffset(0xE30)]
    public Vector4 Unk_E30;

    [FieldOffset(0xE40)]
    public Vector4 Unk_E40;

    [FieldOffset(0xE50)]
    public Vector4 Unk_E50;

    [FieldOffset(0xE60)]
    public Vector4 Unk_E60;

    [FieldOffset(0xE70)]
    public Vector4 Unk_E70;

    [FieldOffset(0xE80)]
    public Vector4 Unk_E80;

    [FieldOffset(0xE90)]
    public Vector4 Unk_E90;

    [FieldOffset(0x27C0)]
    public uint Unk_27C0;

    [FieldOffset(0x27C8)]
    public ulong Unk_27C8;

    [FieldOffset(0x27D0)]
    public ulong Unk_27D0;

    /// <summary>vtable of an embedded DLKR::DLPlainSpinLock, whose own fields aren't traced</summary>
    [FieldOffset(0x27D8)]
    public nint DLPlainSpinLock;

    [FieldOffset(0x50D0)]
    public ulong Unk_50D0;

    [FieldOffset(0x50D8)]
    public ulong Unk_50D8;
}
