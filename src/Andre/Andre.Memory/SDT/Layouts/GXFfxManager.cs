using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXFFX::GXFfxManager</summary>
[GameClass("GXFFX::GXFfxManager", Vtable = 0x32725E8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXFfxManager
{
    [FieldOffset(0x0)]
    public FXManagerWrapper Base;

    /// <summary>Scene control the manager belongs to</summary>
    [FieldOffset(0x20)]
    [Source("3ED4B0 stores the scene control; 4562A0 gives it to the new adapters")]
    public GXFfxSceneCtrl* SceneControl;
}
