using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::FixOrderJobSequence. Its size isn't known: the struct ends at the last field found. Runs menu jobs one after the other</summary>
[GameClass("CS::FixOrderJobSequence")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct FixOrderJobSequence
{
    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public float Unk_14;

    /// <summary>Number of jobs</summary>
    [FieldOffset(0x60)]
    [Source("constructor D5BBE0 clears it; the clean-up of the same list in D43B40 goes through as many pointers of 8 bytes in front of it")]
    public ulong JobCount;
}
