using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::MoveMapStep points to at 0x2B0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MoveMapStep+2B0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct MoveMapStep_2B0
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
