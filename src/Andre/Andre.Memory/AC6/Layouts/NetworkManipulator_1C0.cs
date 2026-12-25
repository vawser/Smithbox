using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::NetworkManipulator points to at 0x1C0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::NetworkManipulator+1C0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct NetworkManipulator_1C0
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public float Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    [FieldOffset(0x18)]
    public float Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;
}
