using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXAboveShadowManager</summary>
[GameClass("GXSR::GXAboveShadowManager", Vtable = 0x324AAC8, Size = 0x5210)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x5210)]
public unsafe struct GXAboveShadowManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("the constructor 2273B0 stores its argument and hands the same one to 201E60, which keeps it as ShadowScene.Allocator")]
    public nint Allocator;

    [FieldOffset(0x20)]
    [Source("2273B0 constructs it; label \"Shadow Map\" in 2275F0")]
    public GXCascadedShadowScene ShadowScene;

    /// <summary>Size of the near shadow map around the camera, in metres.</summary>
    [FieldOffset(0x5198)]
    [Source("label \"Narrow Shadow Range(m)\" in 2275F0; starts at 10")]
    public float NarrowRange;

    /// <summary>Size of the far shadow map around the camera, in metres.</summary>
    [FieldOffset(0x519C)]
    [Source("label \"Broad Shadow Range(m)\" in 2275F0; starts at 100; 227500 keeps it at NarrowRange or more")]
    public float BroadRange;

    /// <summary>The other side of the models throws the shadow.</summary>
    [FieldOffset(0x51D0)]
    [Source("label \"Shadow Model Cull Flip\" in 2275F0")]
    public bool FlipsModelCull;

    [FieldOffset(0x5200)]
    [Source("label \"Update Narrow Shadow\" in 2275F0; starts on")]
    public bool UpdatesNarrow;

    [FieldOffset(0x5201)]
    [Source("label \"Update Broad  Shadow\" in 2275F0; starts on")]
    public bool UpdatesBroad;

    /// <summary>Not named yet. Seen: passed as rcx to 123500; tested for 0; set to 0.</summary>
    [FieldOffset(0x5208)]
    public ulong Unk_5208;
}
