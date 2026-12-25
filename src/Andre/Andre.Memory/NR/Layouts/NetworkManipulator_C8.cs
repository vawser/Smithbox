using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::NetworkManipulator points to at 0xC8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::NetworkManipulator+C8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA)]
public unsafe struct NetworkManipulator_C8
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64); points to an object: reads its +20 (UInt32).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ushort Unk_8;
}
