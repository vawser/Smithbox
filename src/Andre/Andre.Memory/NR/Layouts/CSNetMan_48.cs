using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x120)]
public unsafe struct CSNetMan_48
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x79)] public byte Unk_79;
    [FieldOffset(0x7A)] public byte Unk_7A;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0x11C)] public uint Unk_11C;
}
