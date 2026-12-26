using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjEventFlagManImp points to at 0x20. It has no vtable, so the game doesn't tell its name. Ten blocks of 1000 event flags.</summary>
[GameClass("NS_SPRJ::SprjEventFlagManImp+20", Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct EventFlagGroup
{
    /// <summary>Words of the first 1000 flags; nine more pairs of pointer and size follow.</summary>
    [FieldOffset(0x0)]
    [Source("6C3E60 takes the entry of 0x10 bytes at (flag ID / 1000) % 10; the bit is flag ID % 1000, highest bit of each word first")]
    public nint Words;

    /// <summary>Size of one block in bytes.</summary>
    [FieldOffset(0x8)]
    [Source("6C4EA0 stores 0x80")]
    public long WordsSize;

    /// <summary>Size of the ten blocks together in bytes.</summary>
    [FieldOffset(0xA0)]
    [Source("6C4EA0 stores 0x500")]
    public long GroupSize;
}
