using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSEventFlagMan. Stores the event flags in blocks, each found by the leading digits of the flag ID.</summary>
[GameClass("CS::CSEventFlagMan", Size = 0x1C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1C0)]
public unsafe struct CSEventFlagMan
{
    [FieldOffset(0x8)]
    [Source("B07A50 allocates further blocks from it")]
    public nint BlockHeap;

    /// <summary>How many leading digits of a flag ID say its block.</summary>
    [FieldOffset(0x10)]
    [Source("base constructor 5A0EFCB stores its argument, the constructor AD6BB0 passes 7")]
    public int BlockDigits;

    /// <summary>10 to the power of BlockDigits.</summary>
    [FieldOffset(0x14)]
    [Source("B071F0 works out 10 to the power of BlockDigits")]
    public int BlockModulo;

    /// <summary>How many of the last digits of a flag ID say the flag in the block.</summary>
    [FieldOffset(0x18)]
    [Source("B071F0 stores its argument, the constructor AD6BB0 passes 3")]
    public int FlagDigits;

    /// <summary>Number of flags in one block.</summary>
    [FieldOffset(0x1C)]
    [Source("B071F0 works out 10 to the power of FlagDigits; B07DA0 and B08620 divide a flag ID by it: the quotient is the block, the rest the flag in it")]
    public int FlagsPerBlock;

    /// <summary>Size of one block of flags in bytes.</summary>
    [FieldOffset(0x20)]
    [Source("B07950 multiplies the slot by it")]
    public int BytesPerBlock;

    /// <summary>Number of blocks that Buffer has room for.</summary>
    [FieldOffset(0x24)]
    [Source("B07950 refuses a slot that is not below it")]
    public int SlotCount;

    /// <summary>Memory of the flag blocks.</summary>
    [FieldOffset(0x28)]
    [Source("B07950 adds slot times BytesPerBlock to it")]
    public nint Buffer;

    [FieldOffset(0x30)]
    [Source("map allocator beside BlockTreeHead")]
    public nint BlockTreeAllocator;

    /// <summary>Head of the map from block number to where its flags lie.</summary>
    [FieldOffset(0x38)]
    [Source("B07F60 looks a block up in it")]
    public nint BlockTreeHead;

    [FieldOffset(0x48)]
    [Source("list allocator")]
    public nint ExtraBlocksAllocator;

    /// <summary>Head of the list of blocks that do not lie in Buffer.</summary>
    [FieldOffset(0x50)]
    [Source("B07A50 adds each block that it allocates outside Buffer")]
    public nint ExtraBlocksHead;

    [FieldOffset(0x58)]
    [Source("list size beside its head")]
    public long ExtraBlockCount;

    /// <summary>A flag was changed since this was last cleared.</summary>
    [FieldOffset(0x60)]
    [Source("B08500 sets it when a flag gets another value, B07620, B07770 and the other functions that write blocks set it as well; B076A0 clears it")]
    public bool HasChangedFlags;

    /// <summary>Whether the flag blocks of a network session are in use: 0 no, 1 yes; 2 is also possible.</summary>
    [FieldOffset(0x70)]
    [Source("AD8190 stores its argument; 1 copies the session blocks into place through AD7EB0, 0 undoes it through AD9060")]
    public int SessionBlockMode;

    /// <summary>The next reset of the flags leaves the temporary groups alone.</summary>
    [FieldOffset(0x74)]
    [Source("AD8190 sets it when SessionBlockMode is or becomes 1 and clears it otherwise; AD8660 then does not clear the flag groups that it otherwise clears")]
    public bool KeepFlagsOnNextReset;

    [FieldOffset(0x78)]
    [Source("map allocator")]
    public nint SessionBlocksAllocator;

    /// <summary>Head of the map of flag blocks used only during a network session.</summary>
    [FieldOffset(0x80)]
    [Source("AD7800 adds ten flag groups for a network session, AD7E30 removes them")]
    public nint SessionBlocksHead;

    [FieldOffset(0x88)]
    [Source("map size beside its head")]
    public long SessionBlockCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to ADAD40.</summary>
    [FieldOffset(0x90)]
    public ulong Unk_90;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to ADAD40.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Copies of the flags as they were when the mission started, used by a retry.</summary>
    [FieldOffset(0xA8)]
    [Source("AD75D0 copies flag groups 0 to 9 without 5 when the mission's map loads, AD7460 restores them for the retry entries of the menu")]
    public fixed long SavedFlagGroups[10];

    /// <summary>Mission that SavedFlagGroups belongs to.</summary>
    [FieldOffset(0xF8)]
    [Source("AD75D0 stores the mission, AD7460 restores only when it is the same one")]
    public int SavedFlagsMissionId;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x100)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to ADB200.</summary>
    [FieldOffset(0x110)]
    public ulong Unk_110;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to ADB200.</summary>
    [FieldOffset(0x118)]
    public ulong Unk_118;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to ADB6C0.</summary>
    [FieldOffset(0x138)]
    public ulong Unk_138;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to ADB6C0.</summary>
    [FieldOffset(0x140)]
    public ulong Unk_140;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to ADB6C0.</summary>
    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to ADB6C0.</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to ADB6C0.</summary>
    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to ADB6C0.</summary>
    [FieldOffset(0x170)]
    public ulong Unk_170;
}
