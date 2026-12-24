using System.Runtime.InteropServices;

namespace Andre.Memory.DS2;

/// <summary>GXCascadedShadowScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXCascadedShadowScene", Vtable = 0xF59F78)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAF8)]
public unsafe struct GXCascadedShadowScene
{
    [FieldOffset(0x0)]
    public uint Vtable;

    [FieldOffset(0x10)]
    public GXShadowMap GXShadowMap;

    [FieldOffset(0x130)]
    public GXLightViewVolume GXLightViewVolume;

    [FieldOffset(0xAF0)]
    public uint Unk_AF0;

    [FieldOffset(0xAF4)]
    public uint Unk_AF4;
}
