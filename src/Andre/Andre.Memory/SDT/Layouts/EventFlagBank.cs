using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjEventFlagManImp points to at 0x28. It has no vtable, so the game doesn't tell its name. One full set of event flags.</summary>
[GameClass("NS_SPRJ::SprjEventFlagManImp+28", Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct EventFlagBank
{
    /// <summary>Flag groups for IDs with 0 as eighth digit; nine more entries of pointer, count and size follow.</summary>
    [FieldOffset(0x0)]
    [Source("6C3E60 takes the entry of 0x18 bytes at (flag ID / 10000000) % 10")]
    public EventFlagGroup* Groups;

    /// <summary>Number of entries in Groups.</summary>
    [FieldOffset(0x8)]
    [Source("6C4EA0")]
    public int GroupCount;

    /// <summary>Size of the flag memory of these groups in bytes.</summary>
    [FieldOffset(0x10)]
    [Source("6C4EA0")]
    public long GroupsSize;

    /// <summary>Size of the bank's flag memory in bytes.</summary>
    [FieldOffset(0xF0)]
    [Source("6C4EA0")]
    public long WordsSize;
}
