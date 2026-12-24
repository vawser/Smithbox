using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventFlagManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventFlagManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct EventFlagMan
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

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

    [FieldOffset(0x78)]
    [Source("event flag viewer trace: 0 is the normal layout")]
    public int LayoutMode;

    [FieldOffset(0x7C)]
    public byte Unk_7C;

    /// <summary>The next event reset leaves the temporary event flags as they are.</summary>
    [FieldOffset(0x7D)]
    [Source("5D2E90 skips the flag reset when set, then clears it")]
    public bool KeepFlagsOnNextReset;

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

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Head of the list of flag changes that wait to be sent.</summary>
    [FieldOffset(0xC8)]
    [Source("5D3410 adds the flags that it sets, 5D3140 takes them out")]
    public nint ChangedFlagsHead;

    [FieldOffset(0xD0)]
    [Source("list size beside its head")]
    public long ChangedFlagCount;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Head of the list of flag changes to apply later.</summary>
    [FieldOffset(0xE0)]
    [Source("SetupDmyMultiNetworkEventFlagInfo fills it, ApplyDmyMultiNetworkEventFlagInfo sets the flags")]
    public nint DmyMultiNetworkFlagsHead;

    [FieldOffset(0xE8)]
    [Source("list size beside its head")]
    public long DmyMultiNetworkFlagCount;

    [FieldOffset(0x150)]
    public ulong Unk_150;

    /// <summary>Head of the map of flag blocks used in place of the save's while in another player's world.</summary>
    [FieldOffset(0x158)]
    [Source("error text names its blocks as made for the network")]
    public nint NetworkFlagsHead;

    [FieldOffset(0x160)]
    [Source("map size beside its head")]
    public long NetworkFlagGroupCount;

    [FieldOffset(0x168)]
    public ulong Unk_168;

    /// <summary>Head of the map of flag blocks for the NPC world of the host.</summary>
    [FieldOffset(0x170)]
    [Source("error text names its blocks as made for the NPC world of the host")]
    public nint HostNpcWorldFlagsHead;

    [FieldOffset(0x178)]
    [Source("map size beside its head")]
    public long HostNpcWorldFlagGroupCount;

    [FieldOffset(0x180)]
    public ulong Unk_180;

    /// <summary>Head of the map of flag blocks of the test maps (areas 90 to 99).</summary>
    [FieldOffset(0x188)]
    [Source("error text names its blocks as made for test maps")]
    public nint TestMapFlagsHead;

    [FieldOffset(0x190)]
    [Source("map size beside its head")]
    public long TestMapFlagGroupCount;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;

    [FieldOffset(0x200)]
    public ulong Unk_200;

    [FieldOffset(0x210)]
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;

    [FieldOffset(0x228)]
    public ulong Unk_228;

    [FieldOffset(0x230)]
    public ulong Unk_230;
}
