using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXAboveShadowManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXAboveShadowManager", Vtable = 0x324AAC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5210)]
public unsafe struct GXAboveShadowManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    [FieldOffset(0x5208)]
    public ulong Unk_5208;
}
