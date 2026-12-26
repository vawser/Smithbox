using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSG::GXSgCompositeSceneBase</summary>
[GameClass("GXSG::GXSgCompositeSceneBase", Vtable = 0x32630A8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct GXSgCompositeSceneBase
{
    [FieldOffset(0x0)]
    public GXSgObject Base;

    [FieldOffset(0x18)]
    [Source("first member of the list ScenesBegin")]
    public nint ScenesAllocator;

    /// <summary>Scenes that are drawn together.</summary>
    [FieldOffset(0x20)]
    [Source("379670 looks a scene up before adding it; 379710 picks one by index")]
    public nint ScenesBegin;

    [FieldOffset(0x28)]
    [Source("379670 adds at the end")]
    public nint ScenesEnd;

    [FieldOffset(0x30)]
    [Source("379670 grows the list when ScenesEnd reaches it")]
    public nint ScenesCapacityEnd;

    [FieldOffset(0x38)]
    [Source("378F10 stores the scene context given by 1FB280; 379250 draws with it")]
    public GXSceneContext* SceneContext;

    [FieldOffset(0x40)]
    [Source("1FB280 gives the GXWorld through 378F10, which adds a reference to it")]
    public GXSgObject* World;

    /// <summary>Not named yet. Seen: passed as rcx to 19DD420; set to argument rdx; tested for 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Not named yet. Seen: set to argument rdx; set to 1.</summary>
    [FieldOffset(0xE0)]
    public ulong Unk_E0;
}
