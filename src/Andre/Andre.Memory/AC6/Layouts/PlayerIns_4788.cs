using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerIns points to at 0x4788. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PlayerIns+4788")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct PlayerIns_4788
{
    /// <summary>Not named yet. Seen: points to an object: reads its +130 (UInt8); tested for 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
