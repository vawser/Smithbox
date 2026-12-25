using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldChrManImp points to at 0x1E538. It has no vtable, so the game doesn't tell its name. Summoning of spirit ashes: the stone in range, the summon request and the spirits of each player</summary>
[GameClass("CS::WorldChrManImp+1E538")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct SummonBuddyManager
{
    /// <summary>Memory source of BuddyGroupMap</summary>
    [FieldOffset(0x0)]
    [Source("destructor 4B6BE0 frees the map head with it")]
    public nint BuddyGroupMapAllocator;

    /// <summary>Head node of the map from trigger SpEffect ID to its BuddyParam rows</summary>
    [FieldOffset(0x8)]
    [Source("function 4BD040 fills it with BuddyParam rows by triggerSpEffectId")]
    public nint BuddyGroupMap;

    /// <summary>Number of trigger SpEffects in BuddyGroupMap</summary>
    [FieldOffset(0x10)]
    [Source("function 4BED00 sets it to 0 when it empties the map")]
    public long BuddyGroupCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to E1D770; tested for 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>SpEffect of a summon that hasn't been carried out yet; its last two digits are the upgrade level, -1 when there is none</summary>
    [FieldOffset(0x20)]
    [Source("function 4B8690 stores the summon SpEffect, 4B87B0 creates the spirits, copies it to +24 and sets it to -1")]
    public int RequestedSpEffectId;

    /// <summary>SpEffect of the last summon that was carried out; -1 when there was none</summary>
    [FieldOffset(0x24)]
    [Source("function 4B87B0 copies RequestedSpEffectId here after 4BBEB0 created the spirits")]
    public int SummonedSpEffectId;

    /// <summary>The active spirits should be sent away</summary>
    [FieldOffset(0x28)]
    [Source("function 4B8690 sets it when the active spirit's item is used again")]
    public bool DismissRequest;

    /// <summary>Summoning stone in range of the player; 0 when there is none</summary>
    [FieldOffset(0x38)]
    [Source("functions 4B8130 and 4B71E0 write it; 4B73D0 needs it to allow a summon")]
    public int NearbyStoneId;

    /// <summary>Summoning stone the active spirits were called at; 0 when there is none</summary>
    [FieldOffset(0x3C)]
    [Source("function 4B8690 copies NearbyStoneId when a summon starts, 4B8240 clears it")]
    public int ActiveStoneId;

    /// <summary>Memory source of NearbyStones</summary>
    [FieldOffset(0x40)]
    [Source("4B5180 makes the entry of the list with it, called by 4B8130")]
    public nint NearbyStonesAllocator;

    /// <summary>Head node of the list of summoning stones in range</summary>
    [FieldOffset(0x48)]
    [Source("4B8130 empties the list and adds the stone the player came to when 4BCC80 finds its data")]
    public nint NearbyStones;

    /// <summary>Entries in NearbyStones</summary>
    [FieldOffset(0x50)]
    [Source("4B8130 adds one for each entry")]
    public long NearbyStonesCount;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 4BF1C0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 4BF1C0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Memory source of BuddiesByPlayer</summary>
    [FieldOffset(0x70)]
    [Source("destructor 4B6BE0 frees the head of BuddiesByPlayer with it")]
    public nint BuddiesByPlayerAllocator;

    /// <summary>Head node of the map from player to that player's spirits</summary>
    [FieldOffset(0x78)]
    [Source("functions 4B7240 and 4B8240 search it with the player's number and walk that player's spirits")]
    public nint BuddiesByPlayer;

    /// <summary>Seconds a dismissed spirit stays before it vanishes</summary>
    [FieldOffset(0x8C)]
    [Source("constructor reads GameSystemCommonParam.buddyDisappearDelaySec, 4B8240 copies it to each spirit")]
    public float DisappearDelay;

    /// <summary>World position the spirits appear around</summary>
    [FieldOffset(0xA0)]
    [Source("functions 4B9F50 and 4BA6F0 write the place found, 4BBEB0 adds the BuddyParam offsets")]
    public Vector4 SpawnPosition;

    /// <summary>Direction the spirits face when they appear, in radians</summary>
    [FieldOffset(0xB0)]
    [Source("functions 4B9F50 and 4BA6F0 write it, 4BBEB0 adds BuddyParam.y_angle")]
    public float SpawnYaw;

    /// <summary>Memory source of StoneTargetMap</summary>
    [FieldOffset(0xC8)]
    [Source("4B8030 adds an entry with it, 4B6BE0 frees the head")]
    public nint StoneTargetMapAllocator;

    /// <summary>Head node of the map from a stone's character handle to the check whether its enemies are still alive</summary>
    [FieldOffset(0xD0)]
    [Source("function 4B8030 adds a CS::CSBuddyStoneEliminateTargetCalc for a stone, 4B8740 removes it")]
    public nint StoneTargetMap;

    /// <summary>Spirit ash item used last; -1 when there is none</summary>
    [FieldOffset(0xE0)]
    [Source("item code 42CAD0 stores the goods ID here for goodsType 7 and 8")]
    public int UsedGoodsId;

    /// <summary>Spirit ash item of the active summon; using it again sends the spirits away</summary>
    [FieldOffset(0xE4)]
    [Source("function 4B8690 copies UsedGoodsId when a summon starts; 4B73D0 compares it with the item")]
    public int ActiveGoodsId;

    /// <summary>Decides when a spirit left behind is moved to the player</summary>
    [FieldOffset(0xE8)]
    [Source("constructor 4C0C50 reads the GameSystemCommonParam.buddyWarp values")]
    public nint BuddyWarp;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to 5ABBD40; set to 0.</summary>
    [FieldOffset(0xF0)]
    public ulong Unk_F0;

    /// <summary>Not named yet. Seen: compared with 0; passed as rdx to D602D0; passed as rcx to E1D770.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;
}
