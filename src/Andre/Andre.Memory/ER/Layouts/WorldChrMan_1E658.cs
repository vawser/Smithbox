using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E658. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+1E658")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct WorldChrMan_1E658
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
