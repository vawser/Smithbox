using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXFFX::GXFfxManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXFfxManager
{
    /// <summary>Not named yet. Seen: passed as rcx to 235A080.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as rdx to 1ED0B30.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Scene control the manager belongs to</summary>
    [FieldOffset(0x28)]
    [Source("1EC1840 hands it to each new adapter (1ED0B30)")]
    public GXFfxSceneCtrl* SceneControl;
}
