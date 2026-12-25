using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXFFX::GXFfxManager</summary>
[GameClass("GXFFX::GXFfxManager", Vtable = 0x3FE0AA0, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXFfxManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Scene control the manager belongs to</summary>
    [FieldOffset(0x20)]
    [Source("constructor 26D06D0 stores its argument, the scene control that creates the manager (269F0E0)")]
    public GXFfxSceneCtrl* SceneControl;

    /// <summary>Scene control given to the adapters of the manager</summary>
    [FieldOffset(0x28)]
    [Source("26D09F0 hands it to each new adapter (26E0910)")]
    public GXFfxSceneCtrl* AdapterSceneControl;
}
