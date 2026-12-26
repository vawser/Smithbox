using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::BloodMessageInsMan. Makes and lists messages on the ground of one kind</summary>
[GameClass("NS_SPRJ::BloodMessageInsMan", Vtable = 0x29ADAA8, Size = 0x88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x88)]
public unsafe struct BloodMessageInsMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>0 messages placed by the player, 1 messages that come from the server or the map</summary>
    [FieldOffset(0x8)]
    [Source("the debug menu 7594E0 names it with it: own for 0, delivered for 1; 759890 makes other messages for 1")]
    public int Kind;

    /// <summary>First message of the chain</summary>
    [FieldOffset(0x10)]
    [Source("759890 adds a new message at the end of the chain; 759C50 walks and frees it")]
    public BloodMessageIns* MessagesHead;

    /// <summary>Highest value MaxMessages can have</summary>
    [FieldOffset(0x18)]
    [Source("debug text in 7594E0 says highest value of the largest number; 80h at the start")]
    public int MaxMessagesUpperLimit;

    /// <summary>Lowest value MaxMessages can have</summary>
    [FieldOffset(0x1C)]
    [Source("debug text in 7594E0 says lowest value of the largest number; 70h at the start")]
    public int MaxMessagesLowerLimit;

    /// <summary>Largest number of messages of this kind</summary>
    [FieldOffset(0x20)]
    [Source("debug text in 7594E0 says largest number of entries; 80h at the start")]
    public int MaxMessages;

    /// <summary>Shows the ghost of a message</summary>
    [FieldOffset(0x28)]
    [Source("constructor 7591C0 makes it with BF2100; 759C50 stops it when the message of the ghost goes")]
    public CSDisplayGhost* Ghost;

    /// <summary>Message whose ghost is shown; null for none</summary>
    [FieldOffset(0x30)]
    [Source("759C50 and 759E00 end the ghost when the message they free is this one")]
    public BloodMessageIns* GhostMessage;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: compared with -1; set to -1.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x50)]
    public ulong Unk_50;

    /// <summary>Handle of a character that belongs to a message; FFFFFFFF for none</summary>
    [FieldOffset(0x70)]
    [Source("759C50 looks the character up with it when the message of MessageChrMessageId goes, and removes it")]
    public uint MessageChrHandle;

    /// <summary>ID of the message that MessageChrHandle belongs to</summary>
    [FieldOffset(0x78)]
    [Source("759C50 and 759E00 compare the ID of the message they free with it")]
    public ulong MessageChrMessageId;

    /// <summary>State of a request about a message; 0 for none</summary>
    [FieldOffset(0x80)]
    [Source("75E4A0 gives it to the menus; 759460 sets 0 unless it is 3; 75F1F0 only cancels at 2")]
    public int RequestState;

    /// <summary>inferred: the running request is to be given up</summary>
    [FieldOffset(0x84)]
    [Source("75F1F0 sets it with 759880 while RequestState is 2")]
    public bool IsCancelRequested;
}
