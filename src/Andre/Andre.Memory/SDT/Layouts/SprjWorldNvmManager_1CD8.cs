using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjWorldNvmManagerImp points to at 0x1CD8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjWorldNvmManagerImp+1CD8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x248)]
public unsafe struct SprjWorldNvmManager_1CD8
{
    [FieldOffset(0x20)]
    public Vector4 Unk_20;

    [FieldOffset(0x30)]
    public Vector4 Unk_30;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public byte Unk_88;

    [FieldOffset(0x90)]
    public uint Unk_90;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x1F8)]
    public uint Unk_1F8;

    [FieldOffset(0x214)]
    public byte Unk_214;

    [FieldOffset(0x215)]
    public byte Unk_215;

    [FieldOffset(0x216)]
    public byte Unk_216;

    [FieldOffset(0x217)]
    public byte Unk_217;

    [FieldOffset(0x244)]
    public float Unk_244;
}
