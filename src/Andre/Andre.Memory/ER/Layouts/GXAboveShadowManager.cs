using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXAboveShadowManager</summary>
[GameClass("GXSR::GXAboveShadowManager", Vtable = 0x2F116C0, Size = 0x2CE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2CE0)]
public unsafe struct GXAboveShadowManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("inferred: the constructor 1A16190 stores its argument, like the other shadow scenes")]
    public nint Allocator;

    [FieldOffset(0x20)]
    public GXCascadedShadowScene GXCascadedShadowScene;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x2CD0)]
    public ulong Unk_2CD0;
}
