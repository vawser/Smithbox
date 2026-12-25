using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSgCompositeScene</summary>
[GameClass("GXSR::GXSgCompositeScene", Vtable = 0x2F10AE0, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXSgCompositeScene
{
    [FieldOffset(0x0)]
    public GXSgCompositeSceneBase Base;

    [FieldOffset(0x130)]
    [Source("1A0DDC0 stores its second argument; 1A0F970, 1A0FA70 and 1A0FAA0 call functions of the rendering system on it")]
    public GXRenderingSystem* RenderingSystem;

    [FieldOffset(0x138)]
    public GXDrawSceneManager* GXDrawSceneManager;
}
