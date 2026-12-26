using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::WorldChrManImp points to at 0x630. It has no vtable, so the game doesn't tell its name. Keeps enemies alike between the players of a network session; it does nothing without one</summary>
[GameClass("NS_SPRJ::WorldChrManImp+630")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x69B8)]
public unsafe struct NetChrSync
{
    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x0)]
    [Source("constructor A1A100 stores it and takes the number of sets from its +18")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of character sets that can be synchronised</summary>
    [FieldOffset(0x8)]
    [Source("constructor A1A100 fills it, A1BB50 rejects a set index at or above it")]
    public int SetCount;

    /// <summary>First pointer to the synchronisation of each character set; the others follow, one for each set index</summary>
    [FieldOffset(0x10)]
    [Source("A1BB50 stores a NetChrSetSync here by set index, A1B550 indexes it with the upper bits of an enemy's number")]
    public nint SetSyncs;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Number of character sets being synchronised</summary>
    [FieldOffset(0x128)]
    [Source("A1BB50 adds one when a set is registered and takes one off when it is removed")]
    public int ActiveSetCount;

    /// <summary>First of the sets being synchronised, each followed by its set index</summary>
    [FieldOffset(0x130)]
    [Source("A1BB50 adds the pointer and its set index here, 16 bytes each")]
    public nint ActiveSets;

    /// <summary>Set index of the first entry of ActiveSets</summary>
    [FieldOffset(0x138)]
    [Source("A1BB50 stores the set index next to the pointer and searches for it when a set is removed")]
    public int ActiveSetIndex;

    /// <summary>Memory source of ControlLists</summary>
    [FieldOffset(0x360)]
    [Source("A1D7E0 makes an entry of the list with it")]
    public nint ControlListsAllocator;

    /// <summary>For each player, the enemies whose control goes to that player</summary>
    [FieldOffset(0x368)]
    [Source("A1D7E0 finds or adds a player's entry, A1CED0 fills it from packet 16h; A1DD00 marks the local player's enemies and sends each other player its list with packet 17h")]
    public nint ControlLists;

    /// <summary>Players in ControlLists</summary>
    [FieldOffset(0x370)]
    [Source("A1D7E0 adds one for a new player")]
    public long ControlListsCount;

    /// <summary>Memory source of WantedChrs</summary>
    [FieldOffset(0x378)]
    [Source("constructor A1A100 stores the allocator in front of the vector")]
    public nint WantedChrsAllocator;

    /// <summary>Start of the handles of the enemies this player's game should control</summary>
    [FieldOffset(0x380)]
    [Source("A1CED0 sends the handles between +380 and +388 with packet 16h and gives them to the own entry of ControlLists as the host")]
    public nint WantedChrsBegin;

    /// <summary>End of WantedChrs</summary>
    [FieldOffset(0x388)]
    [Source("A1CED0 goes up to it")]
    public nint WantedChrsEnd;

    /// <summary>End of the memory reserved for WantedChrs</summary>
    [FieldOffset(0x390)]
    [Source("constructor A1A100 clears it with the vector")]
    public nint WantedChrsCapacityEnd;

    /// <summary>Seconds between two sendings of ControlLists by the host; default 3</summary>
    [FieldOffset(0x398)]
    [Source("constructor A1A100 sets 3; A1DD00 starts +39C with it")]
    public float ControlListsSendInterval;

    /// <summary>Seconds until ControlLists are sent again</summary>
    [FieldOffset(0x39C)]
    [Source("A1D2D0 counts it down; A1DD00 sends the lists at 0")]
    public float ControlListsSendTimer;

    /// <summary>Seconds between two sendings of WantedChrs to the host; default 5</summary>
    [FieldOffset(0x3A0)]
    [Source("constructor A1A100 sets 5; A1CED0 starts +3A4 with it")]
    public float WantedChrsSendInterval;

    /// <summary>Seconds until WantedChrs are sent again</summary>
    [FieldOffset(0x3A4)]
    [Source("A1D2D0 counts it down; A1CED0 sends the handles at 0")]
    public float WantedChrsSendTimer;

    /// <summary>Character set whose positions are sent</summary>
    [FieldOffset(0x3A8)]
    [Source("A1D2D0 stores the current character set and starts over when it changes; A1C100 sends from it")]
    public int PositionSetIndex;

    /// <summary>Next enemy of the set whose position is looked at</summary>
    [FieldOffset(0x3AC)]
    [Source("A1C100 goes on from it and sets it back to 0 at the end of the set")]
    public int PositionNextChr;

    /// <summary>The positions of the set are being sent</summary>
    [FieldOffset(0x3B0)]
    [Source("A1D2D0 sets it when +3B8 ran out, A1C100 clears it at the end of the set")]
    public bool IsSendingPositions;

    /// <summary>Seconds between two rounds of positions; default 0.25</summary>
    [FieldOffset(0x3B4)]
    [Source("constructor A1A100 sets 0.25; A1D2D0 starts +3B8 with it")]
    public float PositionSendInterval;

    /// <summary>Seconds until the next round of positions</summary>
    [FieldOffset(0x3B8)]
    [Source("A1D2D0 counts it down")]
    public float PositionSendTimer;

    /// <summary>Most enemies in one packet 4h; default 8</summary>
    [FieldOffset(0x3BC)]
    [Source("constructor A1A100 sets 8; A1C100 takes it up to 8")]
    public int MaxPositionsPerMessage;

    /// <summary>Memory source of JoinedPlayers</summary>
    [FieldOffset(0x3F0)]
    [Source("A1AC70 makes an entry of the list with it")]
    public nint JoinedPlayersAllocator;

    /// <summary>Players who still have to be sent the first state of each enemy</summary>
    [FieldOffset(0x3F8)]
    [Source("A1AC70 adds the player that joined, the current character set and a place in it; A1E140 as the host sends that player packet 29h for one enemy of the set in each update")]
    public nint JoinedPlayers;

    /// <summary>Entries in JoinedPlayers</summary>
    [FieldOffset(0x400)]
    [Source("A1AC70 adds one, A1E140 takes one off when the set is done")]
    public long JoinedPlayersCount;

    /// <summary>Memory source of SpEffectReceivers</summary>
    [FieldOffset(0x408)]
    [Source("A1AD80 makes an entry of the list with it")]
    public nint SpEffectReceiversAllocator;

    /// <summary>Players who still have to be sent the special effects of each enemy</summary>
    [FieldOffset(0x410)]
    [Source("A1AD80 adds a player, the current character set and a place in it; A1E9F0 as the host sends that player the special effects of one enemy of the set in each update, with packet 37h")]
    public nint SpEffectReceivers;

    /// <summary>Entries in SpEffectReceivers</summary>
    [FieldOffset(0x418)]
    [Source("A1AD80 adds one, A1E9F0 takes one off when the set is done")]
    public long SpEffectReceiversCount;

    /// <summary>First states of enemies were sent or received in this update</summary>
    [FieldOffset(0x420)]
    [Source("A1D2D0 clears it at each update and A1E140 sets it when it sends or takes a packet 29h; 7E54F0 then records the targets of an enemy even if they didn't change")]
    public bool HasExchangedStates;

    /// <summary>Memory source of BehaviorChanges</summary>
    [FieldOffset(0x5C78)]
    [Source("A1B550 makes an entry of the list with it")]
    public nint BehaviorChangesAllocator;

    /// <summary>Enemies whose behaviour states changed and are to be sent</summary>
    [FieldOffset(0x5C80)]
    [Source("7E54F0 copies an enemy's changed behaviour states and A1B550 adds its number; A1B320 sends them with packet 46h")]
    public nint BehaviorChanges;

    /// <summary>Enemies in BehaviorChanges</summary>
    [FieldOffset(0x5C88)]
    [Source("A1B550 adds one for each entry")]
    public long BehaviorChangesCount;

    /// <summary>Memory source of TargetChanges</summary>
    [FieldOffset(0x6990)]
    [Source("A1B9F0 makes an entry of the list with it")]
    public nint TargetChangesAllocator;

    /// <summary>Enemies whose targets changed and are to be sent</summary>
    [FieldOffset(0x6998)]
    [Source("7E54F0 copies an enemy's two targets when they changed and A1B9F0 adds its number; A1DAC0 sends them with packet 47h")]
    public nint TargetChanges;

    /// <summary>Enemies in TargetChanges</summary>
    [FieldOffset(0x69A0)]
    [Source("A1B9F0 adds one for each entry")]
    public long TargetChangesCount;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x69B0)]
    public nint DLNonCopyable;
}
