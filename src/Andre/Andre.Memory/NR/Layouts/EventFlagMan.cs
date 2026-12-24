using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventFlagManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x190)]
public unsafe struct EventFlagMan
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    [Source("event flag viewer trace: 7 digits of a flag ID say its block")]
    public int BlockDigits;

    [FieldOffset(0x14)]
    [Source("event flag viewer trace: 10 to the power of BlockDigits")]
    public int BlockModulo;

    [FieldOffset(0x18)]
    [Source("event flag viewer trace: the last 3 digits say the flag in the block")]
    public int FlagDigits;

    [FieldOffset(0x1C)]
    [Source("event flag viewer trace: 1000")]
    public int FlagsPerBlock;

    [FieldOffset(0x20)]
    [Source("event flag viewer trace: 125")]
    public int BytesPerBlock;

    [FieldOffset(0x24)]
    [Source("event flag viewer trace")]
    public int SlotCount;

    [FieldOffset(0x28)]
    [Source("event flag viewer trace: the flags, BytesPerBlock for each slot, fixed while the game runs")]
    public nint Buffer;

    [FieldOffset(0x38)]
    [Source("event flag viewer trace: head of the map from block to slot")]
    public nint BlockTreeHead;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>How the flag blocks are laid out, 0 is the normal layout.</summary>
    [FieldOffset(0x78)]
    [Source("5E7B70 (SetNetSyncEventFlag) works only when it is 0; 5E8830")]
    public int LayoutMode;

    /// <summary>The next event reset leaves the temporary event flags as they are.</summary>
    [FieldOffset(0x7C)]
    [Source("5E6120 sets it; 5E7920 skips the flag reset when set, then clears it")]
    public bool KeepFlagsOnNextReset;

    /// <summary>Those flags are to be cleared at the next chance.</summary>
    [FieldOffset(0x7D)]
    [Source("5E7460 sets it; 5E7690 then empties flag blocks 7 to 9 and 70 to 99 and clears it")]
    public bool IsClearRequested;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0x90)]
    public ulong Unk_90;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xC0)]
    [Source("list allocator")]
    public nint ChangedFlagsAllocator;

    /// <summary>Head of the list of flag changes that wait to be sent.</summary>
    [FieldOffset(0xC8)]
    [Source("5E7470 adds a flag ID and its new value, 5E80D0 takes them out")]
    public nint ChangedFlagsHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long ChangedFlagCount;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    [FieldOffset(0xE0)]
    public ulong Unk_E0;

    [FieldOffset(0xE8)]
    public ulong Unk_E8;

    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    [FieldOffset(0x100)]
    public ulong Unk_100;

    [FieldOffset(0x108)]
    public ulong Unk_108;

    [FieldOffset(0x110)]
    public ulong Unk_110;

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public ulong Unk_140;

    [FieldOffset(0x148)]
    public ulong Unk_148;

    /// <summary>Flags that came over the network and are not taken over yet, null for none.</summary>
    [FieldOffset(0x150)]
    [Source("5E7CA0 stores a copy of the data, 5E4E10 gives it to 5E9C50 and 5E4F00 frees it")]
    public nint ReceivedFlagData;

    /// <summary>Size of ReceivedFlagData in bytes.</summary>
    [FieldOffset(0x158)]
    [Source("5E7CA0 stores it beside ReceivedFlagData")]
    public int ReceivedFlagDataSize;

    /// <summary>Head of the map from flag group to its block of flags, used in place of the own ones while in an online session.</summary>
    [FieldOffset(0x168)]
    [Source("5E8830 and 5E9C50 use it when LayoutMode is 1 or 2; 5E4F60 adds the blocks to it on the session branch of C2FC30 and 5E5F80 empties it for the own world")]
    public nint NetworkFlagsHead;

    [FieldOffset(0x170)]
    [Source("map size beside its head")]
    public long NetworkFlagGroupCount;

    /// <summary>Head of the map of flag blocks for the test maps (areas 90 to 99). Nothing was found that fills it, so it is empty in the released game.</summary>
    [FieldOffset(0x180)]
    [Source("5E8830 and 5E9C50 use it for the flag groups past the ordinary ones while LayoutMode is 0; 5E6DD0 maps areas 90 to 99 to it")]
    public nint TestMapFlagsHead;

    [FieldOffset(0x188)]
    [Source("map size beside its head; 5E6DD0 and 5E6FA0 do nothing while it is 0")]
    public long TestMapFlagGroupCount;
}
