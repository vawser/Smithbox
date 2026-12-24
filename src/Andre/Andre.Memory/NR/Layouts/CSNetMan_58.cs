using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x58. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+58")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9C)]
public unsafe struct CSNetMan_58
{
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x98)] public uint Unk_98;
}
