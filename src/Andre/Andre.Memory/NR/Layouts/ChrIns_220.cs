using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x220. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::ChrIns+220")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ChrIns_220
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x28)] public ulong Unk_28;
}
