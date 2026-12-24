using System.Runtime.InteropServices;

namespace Andre.Memory.DS2S;

/// <summary>GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXCascadedShadowScene", Vtable = 0x11E0218)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB18)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public GXShadowMap GXShadowMap;

    [FieldOffset(0x150)]
    public GXLightViewVolume GXLightViewVolume;

    [FieldOffset(0xB10)]
    public ulong Unk_B10;
}
