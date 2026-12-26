using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSHkBehCharaCreaterThread. Sets up the behaviors of characters on a thread of its own</summary>
[GameClass("NS_SPRJ::CSHkBehCharaCreaterThread", Vtable = 0x2B71A38, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehCharaCreaterThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Characters waiting to have their behavior set up</summary>
    [FieldOffset(0x8)]
    [Source("FEA6E0 puts a character in, FEA760 takes one out")]
    public CharaRequestQueue* Queue;

    /// <summary>vtable of an embedded hkMemoryAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint hkMemoryAllocator;

    /// <summary>Thread that sets up the characters</summary>
    [FieldOffset(0x88)]
    [Source("FEA0B0 creates it with the name CSChrBackInitialize")]
    public DLThread* Thread;

    /// <summary>Lock of the queue</summary>
    [FieldOffset(0x90)]
    [Source("FEA6E0 and FEA760 hold it while they use Queue")]
    public DLPlainSpinLock QueueLock;
}
