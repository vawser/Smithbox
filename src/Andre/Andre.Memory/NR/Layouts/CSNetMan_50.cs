using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSNetManImp points to at 0x50. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSNetManImp+50")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8B)]
public unsafe struct CSNetMan_50
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x89)] public byte Unk_89;
    [FieldOffset(0x8A)] public byte Unk_8A;
}
