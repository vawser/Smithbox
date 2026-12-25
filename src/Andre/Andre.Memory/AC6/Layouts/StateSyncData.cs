using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PadManipulator points to at 0x1D8. It has no vtable, so the game doesn't tell its name. Small message about a change of state</summary>
[GameClass("CS::PadManipulator+1D8", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct StateSyncData
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>State that was sent last</summary>
    [FieldOffset(0x8)]
    [Source("7205F0 compares it with a number at 278 of the character's data module, stores that and sends it")]
    public ushort State;
}
