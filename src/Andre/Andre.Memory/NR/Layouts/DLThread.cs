using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLKR::DLThread. A thread of the engine library</summary>
[GameClass("DLKR::DLThread", Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLThread
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of DLKR::DLThread.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Win32 handle of the thread</summary>
    [FieldOffset(0x8)]
    [Source("constructor 21B01D0 has the thread created into it; the start call 21E51B0 and the wait call 21E5210 take it")]
    public nint ThreadHandle;

    /// <summary>Win32 id of the thread; FFFFFFFF if it could not be made</summary>
    [FieldOffset(0x10)]
    [Source("constructor 21B01D0 stores the result of the thread creation; FFFFFFFF raises Thread creation fault")]
    public uint ThreadId;

    /// <summary>
    /// The object whose work the thread does<br/>
    /// Points to a DLKR::DLRunnable<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("constructor 21B01D0 stores its argument; 21B0550 replaces it")]
    public nint Runnable;

    /// <summary>Lock that is held until the thread is started</summary>
    [FieldOffset(0x28)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint StartLock;

    /// <summary>Signal of the thread for others that wait on it</summary>
    [FieldOffset(0x58)]
    [Source("vtable of an embedded DLKR::DLPlainConditionSignal, whose own fields aren't traced")]
    public nint Signal;

    /// <summary>Allocator of the thread name</summary>
    [FieldOffset(0x70)]
    [Source("destructor 21B0480 frees the name through it when NameCapacity is 16 or more")]
    public nint NameAllocator;

    /// <summary>The thread name if NameCapacity is 15, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x78)]
    [Source("destructor 21B0480 reads it as a pointer when NameCapacity is 16 or more")]
    public fixed byte NameCharacters[16];

    /// <summary>Number of letters in the thread name</summary>
    [FieldOffset(0x88)]
    [Source("destructor 21B0480 clears it when it empties the name")]
    public ulong NameLength;

    /// <summary>Most letters the name buffer can hold; 15 while the name is kept inside</summary>
    [FieldOffset(0x90)]
    [Source("destructor 21B0480 compares it with 16 and sets it back to 15")]
    public ulong NameCapacity;

    /// <summary>True once the thread has been started</summary>
    [FieldOffset(0xB0)]
    [Source("start function 21B05A0 sets it; destructor 21B0480 starts and waits for a thread that never was")]
    public bool IsStarted;
}
