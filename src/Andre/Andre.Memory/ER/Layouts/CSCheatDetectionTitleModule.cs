using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSCheatDetectionTitleModule. Its size isn't known: the struct ends at the last field found. The cheat detection's own thread.</summary>
[GameClass("CS::CSCheatDetectionTitleModule", Vtable = 0x2BCF938)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSCheatDetectionTitleModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The thread that runs the checks.</summary>
    [FieldOffset(0x8)]
    [Source("DDF6C0 creates it as \"CSCheatDetectionTitleModule::Thread\"")]
    public DLThread* Thread;

    /// <summary>Number of updates of the module.</summary>
    [FieldOffset(0x10)]
    [Source("DDFFC0 adds 1 on every app update, Run DDFB50 compares it with its previous value")]
    public int UpdateCount;

    /// <summary>Value of the counter at the last round of the thread.</summary>
    [FieldOffset(0x14)]
    [Source("Run DDFB50 copies 10 into it each round")]
    public int PreviousUpdateCount;
}
