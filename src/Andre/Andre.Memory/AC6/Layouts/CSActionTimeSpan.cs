using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSChrActionTimeActModule points to at 0x3C. It has no vtable, so the game doesn't tell its name. A time span of an animation whose events were run</summary>
[GameClass("CS::CSChrActionTimeActModule+3C", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSActionTimeSpan
{
    /// <summary>Number of the animation.</summary>
    [FieldOffset(0x0)]
    [Source("772400 stores the number of the animation")]
    public int AnimId;

    /// <summary>Start of the time span in seconds.</summary>
    [FieldOffset(0x4)]
    [Source("772400 stores the time the animation had before the update")]
    public float StartTime;

    /// <summary>End of the time span in seconds.</summary>
    [FieldOffset(0x8)]
    [Source("772400 stores the new time of the animation")]
    public float EndTime;

    /// <summary>Length of the animation in seconds.</summary>
    [FieldOffset(0xC)]
    [Source("772400 stores the length of the animation")]
    public float Length;
}
