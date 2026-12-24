using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSG::GXSgScene. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSG::GXSgScene", Vtable = 0x2F10A30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct GXSgScene
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
