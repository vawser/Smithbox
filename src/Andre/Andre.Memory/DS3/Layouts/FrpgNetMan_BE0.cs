using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::FrpgNetManImp points to at 0xBE0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::FrpgNetManImp+BE0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA4)]
public unsafe struct FrpgNetMan_BE0
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x58)]
    public byte Unk_58;

    [FieldOffset(0x5C)]
    public ulong Unk_5C;

    [FieldOffset(0x64)]
    public uint Unk_64;

    [FieldOffset(0x68)]
    public uint Unk_68;

    [FieldOffset(0x6C)]
    public ulong Unk_6C;

    [FieldOffset(0x74)]
    public ulong Unk_74;

    [FieldOffset(0x7C)]
    public byte Unk_7C;

    [FieldOffset(0xA0)]
    public float Unk_A0;
}
