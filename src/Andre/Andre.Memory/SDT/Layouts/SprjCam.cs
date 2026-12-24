using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjCam. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjCam", Vtable = 0x29DF280)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SprjCam
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    [FieldOffset(0x40)]
    public Vector4 Unk_40;
}
