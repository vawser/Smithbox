using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PlayerGameData points to at 0x1350. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::PlayerGameData+1350")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct PlayerGameData_1350
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::PlayerGameData+1350.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
