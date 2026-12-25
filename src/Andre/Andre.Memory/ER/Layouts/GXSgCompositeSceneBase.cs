using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgCompositeSceneBase</summary>
[GameClass("GXSG::GXSgCompositeSceneBase", Vtable = 0x303AEA8, Size = 0x130)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct GXSgCompositeSceneBase
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: copied to GXSG::GXSgCompositeSceneBase+28 ScenesEnd; compared with GXSG::GXSgCompositeSceneBase+28 ScenesEnd; points to a table of 8-byte steps (UInt64).</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    [Source("1B67670 adds at the end")]
    public nint ScenesEnd;

    [FieldOffset(0x30)]
    [Source("1B67670 grows the list when ScenesEnd reaches it")]
    public nint ScenesCapacityEnd;

    [FieldOffset(0x38)]
    [Source("1B672E0 stores the scene context given by 1A0DDC0; 1B677C0 draws with it")]
    public GXSceneContext* SceneContext;

    /// <summary>Points to a GXSG::GXSgObject</summary>
    [FieldOffset(0x40)]
    [Source("1A0DDC0 gives the GXWorld through 1B672E0, which adds a reference to it")]
    public nint World;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to argument rdx; set to 1.</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;
}
