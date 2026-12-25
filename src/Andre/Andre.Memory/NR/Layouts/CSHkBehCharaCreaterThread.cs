using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehCharaCreaterThread. Sets up the behaviors of characters on a thread of its own</summary>
[GameClass("CS::CSHkBehCharaCreaterThread", Vtable = 0x2C9A998, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehCharaCreaterThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Characters waiting to be set up</summary>
    [FieldOffset(0x8)]
    [Source("D4EEA0 creates it, 3008h bytes; D4F2A0 adds to it under the lock at +90")]
    public CharaRequestQueue* Queue;

    /// <summary>vtable of an embedded hkMemoryAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint hkMemoryAllocator;

    /// <summary>Thread that sets up the characters</summary>
    [FieldOffset(0x88)]
    [Source("D4EEA0 creates it with the name CSChrBackInitialize")]
    public DLThread* Thread;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x90)]
    public nint DLNonCopyable;
}
