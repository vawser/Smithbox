using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E540. It has no vtable, so the game doesn't tell its name. Characters that fade out, move back to their start position and fade in</summary>
[GameClass("CS::WorldChrManImp+1E540")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct ChrFadeInitWarp
{
    /// <summary>Memory source of Chrs</summary>
    [FieldOffset(0x0)]
    [Source("first member of the map 302BB0 adds to")]
    public nint ChrsAllocator;

    /// <summary>Head node of the map; each entry has the fade times, the step and a timer</summary>
    [FieldOffset(0x8)]
    [Source("302BB0 adds and 301B50 looks up an entry by character handle, 4C72F0 updates them")]
    public nint Chrs;

    /// <summary>Number of characters in Chrs</summary>
    [FieldOffset(0x10)]
    [Source("size beside the map head")]
    public long ChrCount;
}
