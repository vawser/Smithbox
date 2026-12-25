using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXAboveShadowManager</summary>
[GameClass("GXSR::GXAboveShadowManager", Vtable = 0x3E40558, Size = 0x2D00)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2D00)]
public unsafe struct GXAboveShadowManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("inferred: the constructor 22FD290 stores its argument, like the other shadow scenes")]
    public nint Allocator;

    /// <summary>The shadow scene that draws the shadow map seen from above.</summary>
    [FieldOffset(0x20)]
    [Source("the constructor 22FD290 builds it with 23EF590, the constructor of GXCascadedShadowScene; 23205C0 moves it with the world only when its IsCreated is set")]
    public GXCascadedShadowScene ShadowScene;

    /// <summary>Not named yet. Seen: copied to GXSR::GXAboveShadowManager+2CE0; set to 101h.</summary>
    [FieldOffset(0x2CE2)]
    public ushort Unk_2CE2;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x2CF8)]
    public ulong Unk_2CF8;
}
