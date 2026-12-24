using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXAboveShadowManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXAboveShadowManager", Vtable = 0x2F116C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2CD8)]
public unsafe struct GXAboveShadowManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    [FieldOffset(0x2CD0)]
    public ulong Unk_2CD0;
}
