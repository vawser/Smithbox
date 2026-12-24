using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSCheatDetectionTitleModule. The thread of the cheat detection</summary>
[GameClass("CS::CSCheatDetectionTitleModule", Vtable = 0x2CBB148, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSCheatDetectionTitleModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The thread that runs the checks.</summary>
    [FieldOffset(0x8)]
    [Source("F25680 creates it as \"CSCheatDetectionTitleModule::Thread\"")]
    public DLThread* Thread;

    /// <summary>Number of updates of the module.</summary>
    [FieldOffset(0x10)]
    [Source("F25EA0 adds 1 on every app update, Run F25AE0 compares it with its previous value")]
    public int UpdateCount;

    /// <summary>Value of the counter at the last round of the thread.</summary>
    [FieldOffset(0x14)]
    [Source("Run F25AE0 copies 10 into it each round")]
    public int PreviousUpdateCount;
}
