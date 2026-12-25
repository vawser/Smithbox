using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::SoloParamRepositoryImp</summary>
[GameClass("CS::SoloParamRepositoryImp", Vtable = 0x2CB1E08, Size = 0x4910)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4910)]
public unsafe struct SoloParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded params: one slot for each kind of param, with the files loaded for it.</summary>
    [FieldOffset(0x80)]
    [Source("E9E680: 254 slots of 48h bytes, a count and up to 8 pointers")]
    public fixed byte ParamSlots[18288];

    /// <summary>Which weapon becomes which when it is reinforced.</summary>
    [FieldOffset(0x47F0)]
    [Source("vtable of an embedded CS::CSWepReinforceTree, whose own fields aren't traced")]
    public nint WeaponReinforceTree;

    [FieldOffset(0x4808)]
    [Source("first member of the vector at 4810")]
    public nint BuddyStoneIndexAllocator;

    /// <summary>First entry of a sorted list from a statue's entity ID to its BuddyStoneParam row.</summary>
    [FieldOffset(0x4810)]
    [Source("E9E910 fills it from the second value of BuddyStoneParam and sorts it")]
    public nint BuddyStoneIndexBegin;

    [FieldOffset(0x4818)]
    [Source("end of the vector that starts at BuddyStoneIndexBegin")]
    public nint BuddyStoneIndexEnd;

    [FieldOffset(0x4820)]
    [Source("vector end of storage")]
    public nint BuddyStoneIndexCapacityEnd;

    [FieldOffset(0x4828)]
    [Source("first member of the vector at 4830")]
    public nint BonfireWarpIndexAllocator;

    /// <summary>First entry of a sorted list from a Site of Grace's entity ID to its BonfireWarpParam row.</summary>
    [FieldOffset(0x4830)]
    [Source("E9E910 fills it from BonfireWarpParam.bonfireEntityId, E9E850 searches it")]
    public nint BonfireWarpIndexBegin;

    [FieldOffset(0x4838)]
    [Source("end of the vector that starts at BonfireWarpIndexBegin")]
    public nint BonfireWarpIndexEnd;

    [FieldOffset(0x4840)]
    [Source("vector end of storage")]
    public nint BonfireWarpIndexCapacityEnd;

    [FieldOffset(0x4848)]
    [Source("first member of the map at 4850")]
    public nint WeatherAssetMapAllocator;

    /// <summary>Rows of WeatherAssetReplaceParam grouped by the map they are for.</summary>
    [FieldOffset(0x4850)]
    [Source("E9F810 fills it, E9E4A0 looks a map up for EA5200")]
    public nint WeatherAssetMap;

    [FieldOffset(0x4858)]
    [Source("element count of the map at WeatherAssetMap")]
    public long WeatherAssetCount;

    [FieldOffset(0x4860)]
    [Source("first member of the map at 4868")]
    public nint MutationEnemyMapAllocator;

    /// <summary>Rows of ChaosMatchingMutationEnemyTableParam grouped by their first value.</summary>
    [FieldOffset(0x4868)]
    [Source("E9F400 fills it from the first byte of the rows, 6B7A00 reads it")]
    public nint MutationEnemyMap;

    [FieldOffset(0x4870)]
    [Source("element count of the map at MutationEnemyMap")]
    public long MutationEnemyCount;

    [FieldOffset(0x4878)]
    [Source("first member of the map at 4880")]
    public nint MutationCategoryMapAllocator;

    /// <summary>Rows of ChaosMatchingMutationCategoryParam grouped by their group number.</summary>
    [FieldOffset(0x4880)]
    [Source("E9F240 fills it, 6B7A00 reads it")]
    public nint MutationCategoryMap;

    [FieldOffset(0x4888)]
    [Source("element count of the map at MutationCategoryMap")]
    public long MutationCategoryCount;

    [FieldOffset(0x4890)]
    [Source("first member of the vector at 4898")]
    public nint MutationGroupsAllocator;

    /// <summary>First group number in use, 4 bytes each.</summary>
    [FieldOffset(0x4898)]
    [Source("E9F240 adds each group number of ChaosMatchingMutationCategoryParam once, 6B7A00 goes through them")]
    public nint MutationGroupsBegin;

    [FieldOffset(0x48A0)]
    [Source("end of the vector that starts at MutationGroupsBegin")]
    public nint MutationGroupsEnd;

    [FieldOffset(0x48A8)]
    [Source("vector end of storage")]
    public nint MutationGroupsCapacityEnd;

    [FieldOffset(0x48B0)]
    [Source("first member of the map at 48B8")]
    public nint WeatherAssetSetWeightsAllocator;

    /// <summary>Map from the number of an asset set in WeatherAssetReplaceParam to its weight in the random pick.</summary>
    [FieldOffset(0x48B8)]
    [Source("E9F810 fills it from the rows without a weather that have a weight above 0; 68FB80 picks a set at random, using the values of E9E7A0 as weights; EA5200 then uses only the rows of that set")]
    public nint WeatherAssetSetWeights;

    [FieldOffset(0x48C0)]
    [Source("element count of the map at WeatherAssetSetWeights")]
    public long WeatherAssetSetWeightCount;

    [FieldOffset(0x48C8)]
    [Source("first member of the map at 48D0")]
    public nint PermanentBuffMapAllocator;

    /// <summary>Map from a SpEffect ID to its PermanentBuffParam row.</summary>
    [FieldOffset(0x48D0)]
    [Source("E9F6B0 fills it, E9E710 searches it for E7F010 and EA0CA0")]
    public nint PermanentBuffMap;

    [FieldOffset(0x48D8)]
    [Source("element count of the map at PermanentBuffMap")]
    public long PermanentBuffCount;

    [FieldOffset(0x48E0)]
    [Source("first member of the map at 48E8")]
    public nint GoodsKind11MapAllocator;

    /// <summary>Map from EquipParamGoods.vagrantItemLotId to the row ID, for goods of type 11.</summary>
    [FieldOffset(0x48E8)]
    [Source("E9F550 adds the row ID of goods with goodsType 11 by their vagrantItemLotId, when that is 0 or more")]
    public nint GoodsKind11Map;

    [FieldOffset(0x48F0)]
    [Source("element count of the map at GoodsKind11Map")]
    public long GoodsKind11Count;

    [FieldOffset(0x48F8)]
    [Source("first member of the map at 4900")]
    public nint AttachEffectTableMapAllocator;

    /// <summary>Rows of AttachEffectTableParam grouped by their effect.</summary>
    [FieldOffset(0x4900)]
    [Source("E9F0E0 fills it from AttachEffectTableParam.attachEffectId, 5CE41A8 searches it for 6C14A0")]
    public nint AttachEffectTableMap;

    [FieldOffset(0x4908)]
    [Source("element count of the map at AttachEffectTableMap")]
    public long AttachEffectTableCount;
}
