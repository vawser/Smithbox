using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17598. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+17598")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct WorldChrMan_17598
{
    [FieldOffset(0x0)] public ulong Unk_0;
}
