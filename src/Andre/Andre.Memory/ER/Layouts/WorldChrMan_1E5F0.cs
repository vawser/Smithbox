using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E5F0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+1E5F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1148)]
public unsafe struct WorldChrMan_1E5F0
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x1008)] public ulong Unk_1008;
    [FieldOffset(0x1010)] public DLNonCopyable DLNonCopyable;
}
