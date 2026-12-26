using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>FixOrderJobSequence. Runs menu jobs one after the other</summary>
[GameClass("FixOrderJobSequence", Vtable = 0x2B0BB30, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct FixOrderJobSequence
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    /// <summary>Index of the job that runs now</summary>
    [FieldOffset(0x10)]
    [Source("DDF500 runs the job with this index and raises it when the job succeeds")]
    public int CurrentJob;

    /// <summary>Number of jobs</summary>
    [FieldOffset(0x60)]
    [Source("DDF500 stops when CurrentJob reaches it")]
    public ulong JobCount;
}
