using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuJobQueueRunner. Runs menu jobs one after another</summary>
[GameClass("CS::MenuJobQueueRunner", Vtable = 0x2C3DFD0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct MenuJobQueueRunner
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Menu job that runs now; null when there is none</summary>
    [FieldOffset(0x8)]
    [Source("80CF40 lets go of the job held here; laid out as in CS::MenuWindow, which holds the same job and queue")]
    public nint CurrentJob;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 53F8E0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Jobs that wait for CurrentJob to end</summary>
    [FieldOffset(0x38)]
    [Source("53F8E0 takes jobs out of the queue at 10 until it is 0")]
    public long QueuedJobCount;
}
