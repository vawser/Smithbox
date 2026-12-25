using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SoloParamRepositoryImp</summary>
[GameClass("CS::SoloParamRepositoryImp", Vtable = 0x2BBA778, Size = 0x37C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x37C8)]
public unsafe struct SoloParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded params: one slot for each kind of param, with the files loaded for it.</summary>
    [FieldOffset(0x80)]
    [Source("D50310 and D500F0: 194 slots of 48h bytes, a count and up to 8 pointers")]
    public fixed byte ParamSlots[13968];

    /// <summary>Which weapon becomes which when it is reinforced.</summary>
    [FieldOffset(0x3710)]
    [Source("vtable of an embedded CS::CSWepReinforceTree, whose own fields aren't traced")]
    public nint WeaponReinforceTree;

    [FieldOffset(0x3728)]
    [Source("first member of the vector at 3730")]
    public nint BuddyStoneIndexAllocator;

    /// <summary>First entry of a sorted list from a spirit ash statue's entity ID to its BuddyStoneParam row.</summary>
    [FieldOffset(0x3730)]
    [Source("D50A50 fills it from BuddyStoneParam.talkChrEntityId, D502A0 searches it")]
    public nint BuddyStoneIndexBegin;

    [FieldOffset(0x3738)]
    [Source("end of the vector that starts at BuddyStoneIndexBegin")]
    public nint BuddyStoneIndexEnd;

    [FieldOffset(0x3740)]
    [Source("vector end of storage")]
    public nint BuddyStoneIndexCapacityEnd;

    [FieldOffset(0x3748)]
    [Source("first member of the vector at 3750")]
    public nint BonfireWarpIndexAllocator;

    /// <summary>First entry of a sorted list from a Site of Grace's entity ID to its BonfireWarpParam row.</summary>
    [FieldOffset(0x3750)]
    [Source("D508B0 fills it from BonfireWarpParam.bonfireEntityId, D50230 searches it")]
    public nint BonfireWarpIndexBegin;

    [FieldOffset(0x3758)]
    [Source("end of the vector that starts at BonfireWarpIndexBegin")]
    public nint BonfireWarpIndexEnd;

    [FieldOffset(0x3760)]
    [Source("vector end of storage")]
    public nint BonfireWarpIndexCapacityEnd;

    [FieldOffset(0x3768)]
    [Source("first member of the map at 3770")]
    public nint WeatherAssetMapAllocator;

    /// <summary>Rows of WeatherAssetReplaceParam grouped by the map they are for.</summary>
    [FieldOffset(0x3770)]
    [Source("D511B0 fills it, D4FF00 looks a map up for D552E0")]
    public nint WeatherAssetMap;

    [FieldOffset(0x3778)]
    [Source("element count of the map at WeatherAssetMap")]
    public long WeatherAssetCount;

    [FieldOffset(0x3780)]
    [Source("first member of the map at 3788")]
    public nint DistantViewPartsMapAllocator;

    /// <summary>Rows of LegacyDistantViewPartsReplaceParam grouped by the map they are for.</summary>
    [FieldOffset(0x3788)]
    [Source("D50E40 fills it, D4FD20 looks a map up for D2ED20 and D2F470")]
    public nint DistantViewPartsMap;

    [FieldOffset(0x3790)]
    [Source("element count of the map at DistantViewPartsMap")]
    public long DistantViewPartsCount;

    /// <summary>Points to a DLKR::DLAllocator</summary>
    [FieldOffset(0x3798)]
    [Source("allocator of the map built from ChrEquipModelParam")]
    public nint EquipModelMapAllocator;

    /// <summary>Look-up from an equipment model to its ChrEquipModelParam row.</summary>
    [FieldOffset(0x37A0)]
    [Source("built when ChrEquipModelParam is loaded; key made of model type, gender type and model ID")]
    public nint EquipModelMap;

    [FieldOffset(0x37A8)]
    [Source("size of that map")]
    public long EquipModelMapCount;

    [FieldOffset(0x37B0)]
    [Source("first member of the map at 37B8")]
    public nint PlayRegionMapAllocator;

    /// <summary>Map from a matching area ID to its PlayRegionParam row.</summary>
    [FieldOffset(0x37B8)]
    [Source("D51020 fills it from PlayRegionParam.matchAreaId, D4FEB0 searches it for D33E30")]
    public nint PlayRegionMap;

    [FieldOffset(0x37C0)]
    [Source("element count of the map at PlayRegionMap")]
    public long PlayRegionMapCount;
}
