using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::GameMan points to at 0xDC0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::GameMan+DC0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct GameMan_DC0
{
    /// <summary>Not named yet. Seen: passed as rcx to E1D770; tested for 0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;
}
