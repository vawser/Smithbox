using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSgCompositeScene. A scene made of several scenes that are drawn together.</summary>
[GameClass("GXSR::GXSgCompositeScene", Vtable = 0x3E3E7E0, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXSgCompositeScene
{
    [FieldOffset(0x0)]
    public GXSgCompositeSceneBase Base;

    [FieldOffset(0x130)]
    [Source("constructor 22EFB70 stores the rendering system and gets DrawSceneManager from it with 22E4EA0")]
    public GXRenderingSystem* RenderingSystem;

    /// <summary>The draw manager this scene borrowed.</summary>
    [FieldOffset(0x138)]
    [Source("22EFEE0 gives it back to the rendering system's free list through 22EACB0")]
    public GXDrawSceneManager* DrawSceneManager;
}
