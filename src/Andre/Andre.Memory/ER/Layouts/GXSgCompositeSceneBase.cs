using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgCompositeSceneBase. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgCompositeSceneBase", Vtable = 0x303AEA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x128)]
public unsafe struct GXSgCompositeSceneBase
{
    [FieldOffset(0x0)]
    public GXSgScene Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x120)]
    public ulong Unk_120;
}
