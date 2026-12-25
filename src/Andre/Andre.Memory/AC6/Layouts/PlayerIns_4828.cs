using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerIns points to at 0x4828. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PlayerIns+4828")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct PlayerIns_4828
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
