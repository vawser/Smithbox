using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSR::GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXCascadedShadowScene", Vtable = 0x3D5D0D0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10F0)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public GXShadowMap GXShadowMap;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x170)]
    public GXLightViewVolume GXLightViewVolume;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0x470)]
    public nint GXTestVolume;

    [FieldOffset(0x570)]
    public GXShadowMapTestVolume GXShadowMapTestVolume;

    [FieldOffset(0x650)]
    public GXShadowMapTestVolume GXShadowMapTestVolume_650;

    [FieldOffset(0x730)]
    public GXShadowMapTestVolume GXShadowMapTestVolume_730;

    /// <summary>vtable of an embedded GXBS::GXTestVolume, whose own fields aren't traced</summary>
    [FieldOffset(0x810)]
    public nint GXTestVolume_810;

    [FieldOffset(0xA30)]
    public ulong Unk_A30;

    [FieldOffset(0xA38)]
    public ulong Unk_A38;

    [FieldOffset(0xC09)]
    public byte Unk_C09;

    [FieldOffset(0xC28)]
    public DLLifecycleAdapter_DLPlainSpinLock DLLifecycleAdapter_DLPlainSpinLock;
}
