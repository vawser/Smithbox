using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLKR::DLThread. A thread of the engine library</summary>
[GameClass("DLKR::DLThread", Vtable = 0x2DD4A80, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct DLThread
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Win32 handle of the thread</summary>
    [FieldOffset(0x8)]
    [Source("1A66760 makes the thread and stores its handle here")]
    public nint ThreadHandle;

    /// <summary>Win32 id of the thread; 0 if it could not be made</summary>
    [FieldOffset(0x10)]
    [Source("1A3C560 stores the result of the creation; FFFFFFFF raises Thread creation fault")]
    public uint ThreadId;

    /// <summary>
    /// The object whose work the thread does<br/>
    /// Points to a DLKR::DLRunnable<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("1A3C560 stores its argument")]
    public nint Runnable;

    /// <summary>Lock that is held until the thread is started, and around the list of messages</summary>
    [FieldOffset(0x30)]
    [Source("1A3C560 takes it and it is held until the thread is started; 1A3C360 takes it to put a message in the list")]
    public DLPlainLightMutex StartLock;

    /// <summary>Wakes the thread when a message arrives</summary>
    [FieldOffset(0x60)]
    [Source("1A3C360 sets it after a message was put in the list at A8")]
    public DLPlainConditionSignal MessageSignal;

    /// <summary>Allocator of the thread name</summary>
    [FieldOffset(0x78)]
    [Source("1A3C560 constructs the name here")]
    public nint NameAllocator;

    /// <summary>The thread name if NameCapacity is 15, else a pointer to it in the first 8 bytes</summary>
    [FieldOffset(0x80)]
    [Source("1A3C560 reads it as a pointer when NameCapacity is 16 or more")]
    public fixed byte NameCharacters[16];

    /// <summary>Number of letters in the thread name</summary>
    [FieldOffset(0x90)]
    [Source("1A3C560 sets it to 0 before the name is assigned")]
    public ulong NameLength;

    /// <summary>Most letters the name buffer can hold; 15 while the name is kept inside</summary>
    [FieldOffset(0x98)]
    [Source("1A3C560 sets it to 15")]
    public ulong NameCapacity;

    /// <summary>Character encoding of the thread name</summary>
    [FieldOffset(0xA0)]
    [Source("1A3C560 writes 3, in the place of the encoding of a string")]
    public byte NameEncoding;

    /// <summary>Newest message sent to the thread</summary>
    [FieldOffset(0xA8)]
    [Source("1A3C360 links a new message in front of it; it points to itself while the list is empty")]
    public nint FirstMessage;

    /// <summary>Oldest message sent to the thread</summary>
    [FieldOffset(0xB0)]
    [Source("1A3C4E0 takes the messages from here until the list is empty")]
    public nint LastMessage;

    /// <summary>True once the thread has been started</summary>
    [FieldOffset(0xB8)]
    [Source("1A3C560 clears it; 1A3C860 tests it and starts a thread that never was")]
    public bool IsStarted;
}
