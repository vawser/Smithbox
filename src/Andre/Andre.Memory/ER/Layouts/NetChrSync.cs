using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E5E0. It has no vtable, so the game doesn't tell its name. Keeps enemies alike between the players of a session</summary>
[GameClass("CS::WorldChrManImp+1E5E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1478)]
public unsafe struct NetChrSync
{
    /// <summary>List of the maps that make up the world</summary>
    [FieldOffset(0x0)]
    [Source("4DFFC6 and 4E057C compare the set index with its BlockCount to find the end of the map block sets")]
    public WorldInfo* WorldInfo;

    /// <summary>Number of character sets that can be synchronised</summary>
    [FieldOffset(0x8)]
    [Source("constructor sets it to the block count plus 5, 4DF090 rejects a set index at or above it")]
    public int SetCount;

    /// <summary>First of 197 pointers to the synchronisation of each character set</summary>
    [FieldOffset(0x10)]
    [Source("function 4DF090 stores a CS::NetChrSetSync or CS::NetOpenFieldChrSetSync here by set index")]
    public nint SetSyncs;

    /// <summary>Number of character sets being synchronised</summary>
    [FieldOffset(0x638)]
    [Source("function 4DF090 adds one when a set is registered and takes one off when it is removed")]
    public int ActiveSetCount;

    /// <summary>First of the sets being synchronised, each with its set index</summary>
    [FieldOffset(0x640)]
    [Source("4DF090 adds a set and its index here and moves the last one into the gap when one is removed; 4E1BA0 goes through ActiveSetCount of them")]
    public nint ActiveSets;

    [FieldOffset(0x648)]
    public uint Unk_648;

    /// <summary>Memory for one packet</summary>
    [FieldOffset(0x1290)]
    [Source("functions 4DFD00 and 4DFAC0 write and read packets in it")]
    public nint PacketBuffer;

    /// <summary>Size of PacketBuffer in bytes</summary>
    [FieldOffset(0x1298)]
    [Source("constructor takes the largest of the packet sizes")]
    public int PacketBufferSize;

    /// <summary>Memory source of StateSendQueue</summary>
    [FieldOffset(0x12A0)]
    [Source("4DCCB0 makes an entry of the list with it")]
    public nint StateSendQueueAllocator;

    /// <summary>For each player, the maps whose character states they still have to be sent</summary>
    [FieldOffset(0x12A8)]
    [Source("4DDF10 adds a map to the list of a player, 4E1340 sends the characters of it with packet 37h")]
    public nint StateSendQueue;

    /// <summary>Players in StateSendQueue</summary>
    [FieldOffset(0x12B0)]
    [Source("4E1340 does nothing at 0 and takes one off for a finished player")]
    public long StateSendQueueCount;

    /// <summary>Memory source of ReceivedStates</summary>
    [FieldOffset(0x12B8)]
    [Source("4E0F50 makes an entry of the list with it")]
    public nint ReceivedStatesAllocator;

    /// <summary>Character states received from other players, kept until their map is loaded</summary>
    [FieldOffset(0x12C0)]
    [Source("4E0F50 stores each packet 37h here and applies those whose map is loaded")]
    public nint ReceivedStates;

    /// <summary>Packets in ReceivedStates</summary>
    [FieldOffset(0x12C8)]
    [Source("4E0F50 adds one for each packet")]
    public long ReceivedStatesCount;

    /// <summary>Bytes of character states sent ahead of the allowed rate</summary>
    [FieldOffset(0x12D0)]
    [Source("4E1340 adds what it sent, lowers it with time and sends nothing while it is above 0")]
    public float StateSendBacklog;

    /// <summary>Memory source of SpEffectSendQueue</summary>
    [FieldOffset(0x12D8)]
    [Source("4DCCB0 makes an entry of the list with it")]
    public nint SpEffectSendQueueAllocator;

    /// <summary>For each player, the maps whose characters' SpEffects they still have to be sent</summary>
    [FieldOffset(0x12E0)]
    [Source("4DE2A0 adds a map to the list of a player, 4E3AE0 sends the SpEffects of its characters (4DBD10) with packet 5Eh")]
    public nint SpEffectSendQueue;

    /// <summary>Players in SpEffectSendQueue</summary>
    [FieldOffset(0x12E8)]
    [Source("4E3AE0 does nothing at 0 and takes one off for a finished player")]
    public long SpEffectSendQueueCount;

    /// <summary>Memory source of ReceivedSpEffects</summary>
    [FieldOffset(0x12F0)]
    [Source("4E36A0 makes an entry of the list with it")]
    public nint ReceivedSpEffectsAllocator;

    /// <summary>SpEffects of characters received from other players, kept until their map is loaded</summary>
    [FieldOffset(0x12F8)]
    [Source("4E36A0 stores each packet 5Eh here and applies those whose map is loaded")]
    public nint ReceivedSpEffects;

    /// <summary>Packets in ReceivedSpEffects</summary>
    [FieldOffset(0x1300)]
    [Source("4E36A0 adds one for each packet and takes one off for each it used")]
    public long ReceivedSpEffectsCount;

    /// <summary>Bytes of SpEffects sent ahead of the allowed rate</summary>
    [FieldOffset(0x1308)]
    [Source("4E3AE0 adds what it sent, lowers it with time and sends nothing while it is above 0")]
    public float SpEffectSendBacklog;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4E4CB0.</summary>
    [FieldOffset(0x1310)]
    public ulong Unk_1310;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x1318)]
    public ulong Unk_1318;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4DCB20.</summary>
    [FieldOffset(0x1328)]
    public ulong Unk_1328;

    /// <summary>Not named yet. Seen: compared with ; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x1330)]
    public ulong Unk_1330;

    /// <summary>Not named yet. Seen: passed as rdx to 4DC360; dec; set to 0.</summary>
    [FieldOffset(0x1338)]
    public ulong Unk_1338;

    /// <summary>Memory source of PendingMapStates</summary>
    [FieldOffset(0x1340)]
    [Source("4DF450 makes an entry of the list with it")]
    public nint PendingMapStatesAllocator;

    /// <summary>Character states received before their map was loaded</summary>
    [FieldOffset(0x1348)]
    [Source("4DF450 stores states that came for a map not loaded yet, 4DE580 applies them once it is loaded and 4DEA50 drops them when it is unloaded")]
    public nint PendingMapStates;

    /// <summary>Entries in PendingMapStates</summary>
    [FieldOffset(0x1350)]
    [Source("4DF450 adds one, 4DE580 and 4DEA50 take one off")]
    public long PendingMapStatesCount;

    /// <summary>Memory source of NearestPlayerLists</summary>
    [FieldOffset(0x1368)]
    [Source("4E1830 makes an entry of the list with it")]
    public nint NearestPlayerListsAllocator;

    /// <summary>For each player, the enemies that player should control</summary>
    [FieldOffset(0x1370)]
    [Source("4E05F0 adds each enemy to the list of the player that 509150 picks for it; 4E3120 passes them on")]
    public nint NearestPlayerLists;

    /// <summary>Players in NearestPlayerLists</summary>
    [FieldOffset(0x1378)]
    [Source("4E3120 takes one off when it drops a player")]
    public long NearestPlayerListsCount;

    /// <summary>Memory source of ControlLists</summary>
    [FieldOffset(0x1390)]
    [Source("4E1700 makes an entry of the list with it")]
    public nint ControlListsAllocator;

    /// <summary>For each player, the enemies whose control goes to that player</summary>
    [FieldOffset(0x1398)]
    [Source("4E2FF0 fills it from packet 16h; 4E1BA0 marks the enemies of the local player as its own and sends each other player its list with packet 17h")]
    public nint ControlLists;

    /// <summary>Players in ControlLists</summary>
    [FieldOffset(0x13A0)]
    [Source("4E1700 adds one for a new player")]
    public long ControlListsCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x13B8)]
    public ulong Unk_13B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x13C0)]
    public ulong Unk_13C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4E4E10.</summary>
    [FieldOffset(0x13E8)]
    public ulong Unk_13E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); copied to another object.</summary>
    [FieldOffset(0x13F0)]
    public ulong Unk_13F0;

    /// <summary>Memory source of TargetChanges</summary>
    [FieldOffset(0x1400)]
    [Source("4E4E10 makes an entry of the list with it")]
    public nint TargetChangesAllocator;

    /// <summary>Characters whose targets changed and are to be sent</summary>
    [FieldOffset(0x1408)]
    [Source("3CEC10 adds a character when one of its two targets differs from the last one stored")]
    public nint TargetChanges;

    /// <summary>Characters in TargetChanges</summary>
    [FieldOffset(0x1410)]
    [Source("4E4E10 adds one for each entry")]
    public long TargetChangesCount;

    /// <summary>Character set whose enemies are sent next</summary>
    [FieldOffset(0x1418)]
    [Source("function 4E0220 goes on from this set in the next frame")]
    public int SendSetIndex;

    /// <summary>Slot in that set to be sent next</summary>
    [FieldOffset(0x141C)]
    [Source("function 4E0220 goes on from this slot in the next frame")]
    public int SendSlotIndex;

    /// <summary>A round of sending every enemy is running</summary>
    [FieldOffset(0x1420)]
    [Source("function 4E0220 sets it at the start of a round and clears it after the last set")]
    public bool IsSending;

    /// <summary>Character set whose activation states are sent next</summary>
    [FieldOffset(0x1424)]
    [Source("function 4DFD00 goes on from this set when it sends packet 3")]
    public int ActivationSetIndex;

    /// <summary>Slot in that set whose activation state is sent next</summary>
    [FieldOffset(0x1428)]
    [Source("function 4DFD00 hands it to 4D9A90, which writes one byte for each character")]
    public int ActivationSlotIndex;

    /// <summary>A round of sending activation states is running</summary>
    [FieldOffset(0x142C)]
    [Source("function 4DFD00 clears it after the last set")]
    public bool IsSendingActivation;

    /// <summary>Most characters handled in one go; default 32</summary>
    [FieldOffset(0x1430)]
    [Source("constructor sets 32; 4E0220 and 4DFD00 stop at it")]
    public int MaxChrsPerSend;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1438)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x1470)]
    public nint DLNonCopyable_1470;
}
