using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x68. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+68")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6D)]
public unsafe struct CSNetMan_68
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x6C)] public byte Unk_6C;
}
