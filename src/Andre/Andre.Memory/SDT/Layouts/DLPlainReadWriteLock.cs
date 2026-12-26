using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLKR::DLPlainReadWriteLock. Lock that many readers or one writer can hold</summary>
[GameClass("DLKR::DLPlainReadWriteLock", Vtable = 0x2DD5B20, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct DLPlainReadWriteLock
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Windows object that is taken while the lock is held</summary>
    [FieldOffset(0x8)]
    [Source("constructor 1A5DFE0 makes it; the writer 1A5E210 and the first reader 1A5E3A0 take it, 1A5E350 sets it again")]
    public nint AccessEvent;

    /// <summary>Windows mutex that lets one writer in</summary>
    [FieldOffset(0x10)]
    [Source("constructor 1A5DFE0 makes it; 1A5E210 takes it before AccessEvent, 1A5E350 releases it")]
    public nint WriterMutex;

    /// <summary>Windows mutex that guards the count of readers</summary>
    [FieldOffset(0x18)]
    [Source("constructor 1A5DFE0 makes it; 1A5E3A0 holds it while it changes LastReaderIndex")]
    public nint ReaderMutex;

    /// <summary>Number of readers minus one, so -1 for none</summary>
    [FieldOffset(0x20)]
    [Source("1A5E3A0 adds one and takes AccessEvent when it becomes 0; -1 at the start")]
    public int LastReaderIndex;
}
