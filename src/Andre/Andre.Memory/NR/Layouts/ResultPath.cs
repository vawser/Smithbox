using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ResultTrackData points to at 0x1F10. It has no vtable, so the game doesn't tell its name. Path one player walked.</summary>
[GameClass("CS::ResultTrackData+1F10", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct ResultPath
{
    /// <summary>Number of steps.</summary>
    [FieldOffset(0x0)]
    [Source("BEC340 counts it up to the limit of the player")]
    public ushort StepCount;

    /// <summary>First step of the path.</summary>
    [FieldOffset(0x8)]
    [Source("BEC340 writes 10h bytes: time in milliseconds, direction in degrees, position on the map")]
    public nint Steps;
}
