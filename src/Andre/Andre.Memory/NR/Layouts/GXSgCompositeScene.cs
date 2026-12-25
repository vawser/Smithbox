using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSgCompositeScene. Its size isn't known: the struct ends at the last field found. A scene made of several scenes that are drawn together.</summary>
[GameClass("GXSR::GXSgCompositeScene")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXSgCompositeScene
{
    [FieldOffset(0x18)]
    [Source("1D41D80 frees the list with it")]
    public nint SceneAllocator;

    /// <summary>List of the scenes drawn together.</summary>
    [FieldOffset(0x20)]
    [Source("1D41F40 adds a scene unless it is already listed")]
    public nint ScenesBegin;

    [FieldOffset(0x28)]
    [Source("1D41F40 adds at the end")]
    public nint ScenesEnd;

    [FieldOffset(0x30)]
    [Source("1D41F40 grows the list when ScenesEnd reaches it")]
    public nint ScenesCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 215CDB0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Points to a GXSG::GXSgObject</summary>
    [FieldOffset(0x40)]
    [Source("1D42370 stores it with a reference and hands it to every scene of the list, like Elden Ring's 1B672E0; 1D41D80 releases it")]
    public nint World;

    /// <summary>Not named yet. Seen: passed as rcx to 215CDB0; tested for 0; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x130)]
    [Source("1BAEA50 passes it to 1BAC140, a function of the rendering system")]
    public GXRenderingSystem* RenderingSystem;

    /// <summary>The draw manager this scene borrowed.</summary>
    [FieldOffset(0x138)]
    [Source("1BAEA50 gives it back to the rendering system's free list through 1BAC140")]
    public GXDrawSceneManager* DrawSceneManager;
}
