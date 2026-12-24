using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>GXSG::GXSgEntity</summary>
[GameClass("GXSG::GXSgEntity", Vtable = 0x2947908, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct GXSgEntity
{
    [FieldOffset(0x0)]
    public GXSgDrawable Base;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public GXFfxSceneCtrl* GXFfxSceneCtrl;
}
