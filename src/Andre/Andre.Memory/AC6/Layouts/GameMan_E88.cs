using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameMan points to at 0xE88. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::GameMan+E88")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GameMan_E88
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::GameMan+E88.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
