using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSCheatDetectionTitleModule. Its size isn't known: the struct ends at the last field found. The cheat detection's own thread.</summary>
[GameClass("CS::CSCheatDetectionTitleModule")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSCheatDetectionTitleModule
{
    /// <summary>Number of updates of the module.</summary>
    [FieldOffset(0x10)]
    [Source("166DBB0 adds 1 on every app update, Run 166D760 compares it with its previous value")]
    public int UpdateCount;

    /// <summary>Value of the counter at the last round of the thread.</summary>
    [FieldOffset(0x14)]
    [Source("Run 166D760 copies UpdateCount into it each round")]
    public int PreviousUpdateCount;
}
