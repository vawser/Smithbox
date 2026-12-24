using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E610. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldChrManImp+1E610")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct WorldChrMan_1E610
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;
}
