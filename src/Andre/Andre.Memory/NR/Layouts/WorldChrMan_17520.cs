using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17520. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+17520")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct WorldChrMan_17520
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
