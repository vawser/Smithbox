using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::WorldChrManImp points to at 0x17530. It has no vtable, so the game doesn't tell its name. Keeps enemies alike between the players of a session</summary>
[GameClass("CS::WorldChrManImp+17530")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE38)]
public unsafe struct NetChrSync
{
    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x0)]
    [Source("constructor 4E8690 stores it and takes the block count at +120 for SetCount")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of character sets that can be synchronised</summary>
    [FieldOffset(0x8)]
    [Source("constructor sets it to the block count plus 5, 4EAA70 rejects a set index at or above it")]
    public int SetCount;

    /// <summary>First of 133 pointers to the synchronisation of each character set</summary>
    [FieldOffset(0x10)]
    [Source("function 4EAA70 stores a CS::NetChrSetSync or CS::NetOpenFieldChrSetSync here by set index")]
    public nint SetSyncs;

    /// <summary>Number of character sets being synchronised</summary>
    [FieldOffset(0x438)]
    [Source("function 4EAA70 adds one when a set is registered and takes one off when it is removed")]
    public int ActiveSetCount;

    /// <summary>First of the sets being synchronised, each with its set index</summary>
    [FieldOffset(0x440)]
    [Source("4EAA70 adds a set and its index here and moves the last one into the gap when one is removed")]
    public nint ActiveSets;

    [FieldOffset(0x448)]
    public uint Unk_448;

    /// <summary>Memory for one packet</summary>
    [FieldOffset(0xC90)]
    [Source("same use as in ER, function 4E91E0")]
    public nint PacketBuffer;

    /// <summary>Size of PacketBuffer in bytes</summary>
    [FieldOffset(0xC98)]
    [Source("constructor takes the largest of the packet sizes")]
    public int PacketBufferSize;

    /// <summary>Memory source of StateSendQueue</summary>
    [FieldOffset(0xCA0)]
    [Source("4E84E0 makes an entry of the list with it")]
    public nint StateSendQueueAllocator;

    /// <summary>For each player, the maps whose character states they still have to be sent</summary>
    [FieldOffset(0xCA8)]
    [Source("4E97F0 adds a map to the list of a player")]
    public nint StateSendQueue;

    /// <summary>Players in StateSendQueue</summary>
    [FieldOffset(0xCB0)]
    [Source("4E84E0 adds one for a new player")]
    public long StateSendQueueCount;

    /// <summary>Memory source of ReceivedStates</summary>
    [FieldOffset(0xCB8)]
    [Source("4EC560 makes an entry of the list with it")]
    public nint ReceivedStatesAllocator;

    /// <summary>Character states received from other players, kept until their map is loaded</summary>
    [FieldOffset(0xCC0)]
    [Source("4EC560 stores each packet 37h here and applies those whose map is loaded")]
    public nint ReceivedStates;

    /// <summary>Packets in ReceivedStates</summary>
    [FieldOffset(0xCC8)]
    [Source("4EC560 adds one for each packet")]
    public long ReceivedStatesCount;

    /// <summary>Memory source of SpEffectSendQueue</summary>
    [FieldOffset(0xCD8)]
    [Source("4E84E0 makes an entry of the list with it")]
    public nint SpEffectSendQueueAllocator;

    /// <summary>For each player, the maps whose characters' SpEffects they still have to be sent</summary>
    [FieldOffset(0xCE0)]
    [Source("4E9940 adds a map to the list of a player, as 4DE2A0 does in ER")]
    public nint SpEffectSendQueue;

    /// <summary>Players in SpEffectSendQueue</summary>
    [FieldOffset(0xCE8)]
    [Source("4E84E0 adds one for a new player")]
    public long SpEffectSendQueueCount;

    /// <summary>Memory source of ReceivedSpEffects</summary>
    [FieldOffset(0xCF0)]
    [Source("4EE240 makes an entry of the list with it")]
    public nint ReceivedSpEffectsAllocator;

    /// <summary>SpEffects of characters received from other players, kept until their map is loaded</summary>
    [FieldOffset(0xCF8)]
    [Source("4EE240 stores each packet 5Eh here and applies those whose map is loaded")]
    public nint ReceivedSpEffects;

    /// <summary>Packets in ReceivedSpEffects</summary>
    [FieldOffset(0xD00)]
    [Source("4EE240 adds one for each packet and takes one off for each it used")]
    public long ReceivedSpEffectsCount;

    /// <summary>Memory source of PendingMapStates</summary>
    [FieldOffset(0xD10)]
    [Source("4EF440 makes an entry of the list with it")]
    public nint PendingMapStatesAllocator;

    /// <summary>Character states received before their map was loaded</summary>
    [FieldOffset(0xD18)]
    [Source("4EAE30 stores states that came for a map not loaded yet, 4E9B70 applies them once it is loaded and 4EA3C0 drops them when it is unloaded")]
    public nint PendingMapStates;

    /// <summary>Entries in PendingMapStates</summary>
    [FieldOffset(0xD20)]
    [Source("4EF440 adds one, 4E9B70 takes one off")]
    public long PendingMapStatesCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xD38)]
    public ulong Unk_D38;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0xD40)]
    public ulong Unk_D40;

    /// <summary>Not named yet. Seen: passed as rcx to 4E04A0; tested for 0; set to 0.</summary>
    [FieldOffset(0xD50)]
    public ulong Unk_D50;

    /// <summary>Memory source of ControlLists</summary>
    [FieldOffset(0xD68)]
    [Source("4ECC70 makes an entry of the list with it")]
    public nint ControlListsAllocator;

    /// <summary>For each player, the enemies whose control goes to that player</summary>
    [FieldOffset(0xD70)]
    [Source("4ECC70 finds or adds the player's entry, as 4E1700 does in ER")]
    public nint ControlLists;

    /// <summary>Players in ControlLists</summary>
    [FieldOffset(0xD78)]
    [Source("4ECC70 adds one for a new player")]
    public long ControlListsCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xDF8)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0xE30)]
    public nint DLNonCopyable_E30;
}
