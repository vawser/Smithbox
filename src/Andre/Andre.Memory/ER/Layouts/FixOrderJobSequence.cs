using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FixOrderJobSequence. Runs menu jobs one after the other</summary>
[GameClass("CS::FixOrderJobSequence", Vtable = 0x2AADEE8, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct FixOrderJobSequence
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    /// <summary>Index of the job that runs now</summary>
    [FieldOffset(0x10)]
    [Source("index of the job that is run; raised when a job succeeds")]
    public int CurrentJob;

    /// <summary>Number of jobs</summary>
    [FieldOffset(0x60)]
    [Source("the sequence is over when CurrentJob reaches it")]
    public ulong JobCount;
}
