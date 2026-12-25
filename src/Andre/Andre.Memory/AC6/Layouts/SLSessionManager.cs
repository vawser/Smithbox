using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>SaveLoad2::SLSessionManager. Runs save and load sessions on a thread of its own, one after another</summary>
[GameClass("SaveLoad2::SLSessionManager", Vtable = 0x419A5F8, Size = 0x80)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct SLSessionManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2EFD090.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to the result of 2EFCF70; set to 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Place of the running session in the queue at 8</summary>
    [FieldOffset(0x28)]
    [Source("2EFC710 raises it when a session is over")]
    public ulong FirstSession;

    /// <summary>Number of sessions waiting or running</summary>
    [FieldOffset(0x30)]
    [Source("2EFC710 runs the first session while it is not 0 and lowers it at the end of each")]
    public ulong SessionCount;

    /// <summary>Number the next session gets</summary>
    [FieldOffset(0x38)]
    [Source("2EFC130 gives it to a new session and raises it")]
    public int NextSessionId;

    /// <summary>True once the thread was started</summary>
    [FieldOffset(0x3C)]
    [Source("2EFC2F0 sets it after 2EFC900 has started the thread and does nothing when it is already set; 2EFC1D0 ends the thread only when it is set")]
    public bool IsRunning;

    /// <summary>The thread the sessions run on</summary>
    [FieldOffset(0x40)]
    [Source("2EFC900 makes it under the name SLSession")]
    public DLThread* Thread;

    /// <summary>The function of the thread and the signal that wakes it</summary>
    [FieldOffset(0x48)]
    [Source("2EFC900 makes it for the thread; 2EFC130 wakes it with 2F05AA0 after it added a session")]
    public SLSessionRunnable* Runnable;

    /// <summary>Lock of the queue of sessions</summary>
    [FieldOffset(0x50)]
    [Source("2EFC130, 2EFC710 and 2EFBFA0 take it around the queue")]
    public DLPlainLightMutex Lock;
}
