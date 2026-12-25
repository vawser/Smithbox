using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x378. It has no vtable, so the game doesn't tell its name. Characters that this one is pushing against, so that it can walk through spirit ashes after a while</summary>
[GameClass("CS::ChrIns+378")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct ChrPassThroughList
{
    /// <summary>Memory the entries come from.</summary>
    [FieldOffset(0x0)]
    [Source("4D1620 takes the entries from it")]
    public nint Allocator;

    /// <summary>List of the characters in the way, each with the time left before it can be walked through.</summary>
    [FieldOffset(0x8)]
    [Source("std::list head; 4D1620 looks for the other character in it, 4D18B0 counts the entries down")]
    public nint ListHead;

    /// <summary>Number of characters in the list.</summary>
    [FieldOffset(0x10)]
    [Source("std::list count; 4D1620 adds 1, 4D18B0 takes 1 off")]
    public ulong Count;
}
