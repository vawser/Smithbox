using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSNetManImp points to at 0xB0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD1)]
public unsafe struct CSNetMan_B0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x48)] public byte Unk_48;
    [FieldOffset(0x4C)] public ulong Unk_4C;
    [FieldOffset(0x54)] public uint Unk_54;
    [FieldOffset(0x58)] public uint Unk_58;
    [FieldOffset(0x5C)] public byte Unk_5C;
    [FieldOffset(0x90)] public uint Unk_90;
    [FieldOffset(0x94)] public uint Unk_94;
    [FieldOffset(0x98)] public byte Unk_98;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xB8)] public ulong Unk_B8;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xD0)] public byte Unk_D0;
}
