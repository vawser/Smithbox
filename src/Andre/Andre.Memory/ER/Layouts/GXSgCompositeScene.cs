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
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public GXDrawSceneManager* GXDrawSceneManager;
}
