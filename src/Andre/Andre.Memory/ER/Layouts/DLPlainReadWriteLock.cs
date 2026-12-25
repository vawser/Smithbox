using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>DLKR::DLPlainReadWriteLock. Lock that many readers or one writer can hold</summary>
[GameClass("DLKR::DLPlainReadWriteLock", Vtable = 0x30B9FF0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct DLPlainReadWriteLock
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Windows event that is taken while the lock is held</summary>
    [FieldOffset(0x8)]
    [Source("1F0F040 makes it as a signalled event; the writer 1F0F1B0 and the first reader 1F0F500 take it, 1F0F3B0 and 1F0F580 set it again")]
    public nint AccessEvent;

    /// <summary>Windows mutex that lets one writer in</summary>
    [FieldOffset(0x10)]
    [Source("1F0F040 makes it; 1F0F1B0 takes it before AccessEvent, 1F0F3B0 releases it")]
    public nint WriterMutex;

    /// <summary>Windows mutex that guards the count of readers</summary>
    [FieldOffset(0x18)]
    [Source("1F0F040 makes it; 1F0F500 and 1F0F580 hold it while they change LastReaderIndex")]
    public nint ReaderMutex;

    /// <summary>Number of readers minus one, so -1 for none</summary>
    [FieldOffset(0x20)]
    [Source("1F0F500 adds one and takes AccessEvent when it becomes 0; 1F0F580 takes one off and gives the event back below 0")]
    public int LastReaderIndex;
}
