using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSgCompositeScene</summary>
[GameClass("GXSR::GXSgCompositeScene", Vtable = 0x3248150, Size = 0x100)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x100)]
public unsafe struct GXSgCompositeScene
{
    [FieldOffset(0x0)]
    public GXSgCompositeSceneBase Base;

    [FieldOffset(0xF0)]
    [Source("1FB280 stores its second argument; 1FB430 and 1FB450 call functions of the rendering system on it")]
    public GXRenderingSystem* RenderingSystem;

    [FieldOffset(0xF8)]
    [Source("1FB280 gets it from the rendering system through 15B6D0; 1FB4C0 returns it")]
    public GXDrawSceneManager* DrawSceneManager;
}
