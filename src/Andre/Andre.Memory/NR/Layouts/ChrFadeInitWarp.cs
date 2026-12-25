using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17510. It has no vtable, so the game doesn't tell its name. Characters that fade out, move back to their start position and fade in</summary>
[GameClass("CS::WorldChrManImp+17510")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct ChrFadeInitWarp
{
    /// <summary>Memory source of Chrs</summary>
    [FieldOffset(0x0)]
    [Source("first member of the map 4CFE70 adds to")]
    public nint ChrsAllocator;

    /// <summary>Head node of the map; each entry has the fade times, the step and a timer</summary>
    [FieldOffset(0x8)]
    [Source("4D0F30 puts a new entry in, 4CFC30 takes one out")]
    public nint Chrs;

    /// <summary>Number of characters in Chrs</summary>
    [FieldOffset(0x10)]
    [Source("4D0F30 adds 1 for each new entry")]
    public long ChrCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint DLNonCopyable;
}
