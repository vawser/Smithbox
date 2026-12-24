using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjFlipperImp</summary>
[GameClass("NS_SPRJ::SprjFlipperImp", Vtable = 0x29B43A0, Size = 0x368)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x368)]
public unsafe struct SprjFlipperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public byte Unk_14;

    [FieldOffset(0x268)]
    public float Unk_268;

    [FieldOffset(0x26C)]
    public float Unk_26C;

    [FieldOffset(0x2BC)]
    public float Unk_2BC;
}
