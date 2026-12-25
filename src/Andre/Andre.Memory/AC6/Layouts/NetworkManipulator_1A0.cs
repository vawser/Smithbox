using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::NetworkManipulator points to at 0x1A0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::NetworkManipulator+1A0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct NetworkManipulator_1A0
{
    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x54)]
    public uint Unk_54;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x60)]
    public uint Unk_60;

    /// <summary>Not named yet. Seen: subss CS::NetworkManipulator+27C.</summary>
    [FieldOffset(0x64)]
    public float Unk_64;
}
