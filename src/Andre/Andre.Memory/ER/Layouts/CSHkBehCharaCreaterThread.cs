using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSHkBehCharaCreaterThread. Sets up the behaviors of characters on a thread of its own</summary>
[GameClass("CS::CSHkBehCharaCreaterThread", Vtable = 0x2B8D888, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSHkBehCharaCreaterThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Characters waiting to be set up</summary>
    [FieldOffset(0x8)]
    [Source("C14980 creates it, 3008h bytes; C14FA0 adds to it under the lock at +90")]
    public CharaRequestQueue* Queue;

    /// <summary>Thread that sets up the characters</summary>
    [FieldOffset(0x88)]
    [Source("C14980 creates it with the name CSChrBackInitialize")]
    public DLThread* Thread;
}
