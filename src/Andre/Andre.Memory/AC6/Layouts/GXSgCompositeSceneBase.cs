using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSG::GXSgCompositeSceneBase</summary>
[GameClass("GXSG::GXSgCompositeSceneBase", Vtable = 0x3F8DB58, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXSgCompositeSceneBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    [Source("25243B0 frees the list with it")]
    public nint SceneAllocator;

    /// <summary>List of the scenes drawn together.</summary>
    [FieldOffset(0x20)]
    [Source("2524640 adds a scene unless it is already listed")]
    public nint ScenesBegin;

    [FieldOffset(0x28)]
    [Source("2524640 adds at the end")]
    public nint ScenesEnd;

    [FieldOffset(0x30)]
    [Source("2524640 grows the list when ScenesEnd reaches it")]
    public nint ScenesCapacityEnd;

    [FieldOffset(0x38)]
    [Source("2524260 stores the scene context given by 22EFB70; 2524790 draws with it")]
    public GXSceneContext* SceneContext;

    /// <summary>Points to a GXSG::GXSgObject</summary>
    [FieldOffset(0x40)]
    [Source("22EFB70 gives the GXWorld through 2524260, which adds a reference to it")]
    public nint World;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to argument rdx; set to 1.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;
}
