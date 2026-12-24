using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjSfxImp points to at 0xF0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjSfxImp+F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x490)]
public unsafe struct SprjSfx_F0
{
    [FieldOffset(0x431)]
    public byte Unk_431;

    [FieldOffset(0x434)]
    public uint Unk_434;

    [FieldOffset(0x438)]
    public float Unk_438;

    [FieldOffset(0x43C)]
    public float Unk_43C;

    [FieldOffset(0x440)]
    public float Unk_440;

    [FieldOffset(0x480)]
    public Vector4 Unk_480;
}
