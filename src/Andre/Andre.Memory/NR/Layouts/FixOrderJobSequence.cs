using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::FixOrderJobSequence. Its size isn't known: the struct ends at the last field found. Runs menu jobs one after the other</summary>
[GameClass("CS::FixOrderJobSequence", Vtable = 0x2C3DFE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct FixOrderJobSequence
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    /// <summary>Index of the job that runs now</summary>
    [FieldOffset(0x10)]
    [Source("constructor 80DE40 clears it; 80E270 runs the job at this index and raises it when the job succeeds")]
    public int CurrentJob;

    /// <summary>Number of jobs</summary>
    [FieldOffset(0x60)]
    [Source("80E270 ends the sequence when CurrentJob reaches it")]
    public ulong JobCount;
}
