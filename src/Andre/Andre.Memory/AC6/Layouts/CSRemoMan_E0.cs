using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSRemoMan points to at 0xE0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSRemoMan+E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSRemoMan_E0
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSRemoMan+E0.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
