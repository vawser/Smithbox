using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLThread. A thread of the engine library</summary>
[GameClass("DLKR::DLThread", Vtable = 0x30B7E80, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct DLThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Win32 handle of the thread</summary>
    [FieldOffset(0x8)]
    [Source("result of the thread creation; passed to the Win32 start, priority and wait calls")]
    public nint ThreadHandle;

    /// <summary>Win32 id of the thread; 0 if it could not be made</summary>
    [FieldOffset(0x10)]
    [Source("written by the thread creation; FFFFFFFF raises Thread creation fault")]
    public uint ThreadId;

    /// <summary>
    /// The object whose work the thread does<br/>
    /// Points to a DLKR::DLRunnable<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("constructor argument")]
    public nint Runnable;

    /// <summary>Lock that is held until the thread is started</summary>
    [FieldOffset(0x28)]
    [Source("held from the constructor until the thread is started")]
    public DLPlainLightMutex StartLock;

    /// <summary>Signal of the thread for others that wait on it</summary>
    [FieldOffset(0x58)]
    [Source("inferred: constructed here as a condition signal")]
    public DLPlainConditionSignal Signal;

    /// <summary>Allocator of the thread name</summary>
    [FieldOffset(0x70)]
    [Source("frees the name when it is longer than 15 letters")]
    public nint NameAllocator;

    /// <summary>The thread name if NameCapacity is 15, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x78)]
    [Source("read as a pointer when NameCapacity is 16 or more")]
    public fixed byte NameCharacters[16];

    /// <summary>Number of letters in the thread name</summary>
    [FieldOffset(0x88)]
    [Source("set on assignment")]
    public ulong NameLength;

    /// <summary>Most letters the name buffer can hold; 15 while the name is kept inside</summary>
    [FieldOffset(0x90)]
    [Source("set to 15 by the constructor")]
    public ulong NameCapacity;

    /// <summary>Character encoding of the thread name</summary>
    [FieldOffset(0x98)]
    [Source("constructor writes 3, in the place of the encoding of a string")]
    public byte NameEncoding;

    /// <summary>Not named yet. Seen: set to a pointer to DLKR::DLThread+A0; sub 30h.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>True once the thread has been started</summary>
    [FieldOffset(0xB0)]
    [Source("set by the start function; the destructor starts and waits for a thread that never was")]
    public bool IsStarted;
}
