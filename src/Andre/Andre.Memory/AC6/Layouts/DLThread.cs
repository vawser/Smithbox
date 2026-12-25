using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>DLKR::DLThread. A thread of the engine library</summary>
[GameClass("DLKR::DLThread", Vtable = 0x4045AD0, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Handle of the thread</summary>
    [FieldOffset(0x8)]
    [Source("295CA60 has the thread made at this place by 29B0BF0; 295CE90 passes it to the start call")]
    public nint ThreadHandle;

    /// <summary>Windows id of the thread</summary>
    [FieldOffset(0x10)]
    [Source("295CA60 stores the result of the thread creation; FFFFFFFF raises Thread creation fault")]
    public uint ThreadId;

    /// <summary>
    /// The work the thread runs<br/>
    /// Points to a DLKR::DLRunnable<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("constructor 295CA60 stores its argument; 295CE40 replaces it")]
    public nint Runnable;

    /// <summary>Held until the thread is started</summary>
    [FieldOffset(0x28)]
    [Source("constructor 295CA60 takes it, 295CE90 gives it back when the thread is started")]
    public DLPlainLightMutex StartLock;

    /// <summary>Signal of the thread</summary>
    [FieldOffset(0x58)]
    [Source("inferred: 295CA60 constructs it here as a condition signal")]
    public DLPlainConditionSignal Signal;

    /// <summary>Allocator of the name</summary>
    [FieldOffset(0x70)]
    [Source("constructor 295CA60 makes a string here with the name of the thread, unnamed without one")]
    public nint NameAllocator;

    /// <summary>The thread name if NameCapacity is 15, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x78)]
    [Source("read as a pointer when NameCapacity is 16 or more; seen in 295CA60 and 295CBF0")]
    public fixed byte NameCharacters[16];

    /// <summary>Number of letters in the thread name</summary>
    [FieldOffset(0x88)]
    [Source("set on assignment; seen in 295CA60 and 295CBF0")]
    public ulong NameLength;

    /// <summary>Most letters the name buffer can hold; 15 while the name is kept inside</summary>
    [FieldOffset(0x90)]
    [Source("set to 15 by the constructor; seen in 295CA60 and 295CBF0")]
    public ulong NameCapacity;

    /// <summary>Character encoding of the thread name</summary>
    [FieldOffset(0x98)]
    [Source("constructor writes 3, in the place of the encoding of a string; seen in 295CA60 and 295CBF0")]
    public byte NameEncoding;

    /// <summary>Not named yet. Seen: set to a pointer to DLKR::DLThread+A0; sub 30h.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>True once the thread was started</summary>
    [FieldOffset(0xB0)]
    [Source("the start function 295CE90 sets it; constructor 295CA60 clears it")]
    public bool IsStarted;
}
