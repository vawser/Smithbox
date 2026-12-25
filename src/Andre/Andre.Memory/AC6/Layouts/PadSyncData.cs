using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::PadManipulator points to at 0x1D0. It has no vtable, so the game doesn't tell its name. Regular message with the state of the character for other players</summary>
[GameClass("CS::PadManipulator+1D0", Size = 0x40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct PadSyncData
{
    /// <summary>Not named yet. Seen: passed as xmm1 to 2AD1880.</summary>
    [FieldOffset(0xC)]
    public float Unk_C;

    /// <summary>Not named yet. Seen: passed as xmm2 to 2AD1880.</summary>
    [FieldOffset(0x10)]
    public float Unk_10;

    /// <summary>Not named yet. Seen: passed as xmm3 to 2AD1880.</summary>
    [FieldOffset(0x14)]
    public float Unk_14;

    /// <summary>Two angles, a full turn in 16 bits each; 8000h is the angle 0</summary>
    [FieldOffset(0x18)]
    [Source("954CB0 divides two angles by a full turn, adds a half and stores each in 16 bits, the first in the high half")]
    public uint PackedAngles;

    /// <summary>Clock of the sender, in seconds</summary>
    [FieldOffset(0x1C)]
    [Source("955160 stores PadSyncClock here")]
    public float Time;

    /// <summary>Not named yet. Seen: points to an object: reads its +18 (UInt64).</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: copied to another object.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;
}
