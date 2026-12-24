using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjBulletManagerImp points to at 0x70. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjBulletManagerImp+70")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjBulletManager_70
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public Vector4 Unk_10;

    [FieldOffset(0x20)]
    public float Unk_20;

    [FieldOffset(0x24)]
    public float Unk_24;

    [FieldOffset(0x28)]
    public byte Unk_28;

    [FieldOffset(0x29)]
    public byte Unk_29;

    [FieldOffset(0x2C)]
    public float Unk_2C;
}
