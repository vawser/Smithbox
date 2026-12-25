using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::MoveMapStep points to at 0x118. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MoveMapStep+118")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct MoveMapStep_118
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::MoveMapStep+118.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
