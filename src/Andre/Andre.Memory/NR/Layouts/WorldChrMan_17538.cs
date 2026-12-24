using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17538. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+17538")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD58)]
public unsafe struct WorldChrMan_17538
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x808)] public ulong Unk_808;
    [FieldOffset(0xC18)] public ulong Unk_C18;
    [FieldOffset(0xC20)] public DLNonCopyable DLNonCopyable;
}
