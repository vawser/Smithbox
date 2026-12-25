using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::NetworkManipulator points to at 0x1A8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::NetworkManipulator+1A8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA)]
public unsafe struct NetworkManipulator_1A8
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: passed as rdx to 82ABB0; copied to another object.</summary>
    [FieldOffset(0x8)]
    public ushort Unk_8;
}
