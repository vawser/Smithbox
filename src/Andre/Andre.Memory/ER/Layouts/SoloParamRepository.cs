using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::SoloParamRepositoryImp</summary>
[GameClass("CS::SoloParamRepositoryImp", Vtable = 0x2BBA778, Size = 0x37C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x37C8)]
public unsafe struct SoloParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    [FieldOffset(0xB30)]
    public uint Unk_B30;

    [FieldOffset(0xB38)]
    public ulong Unk_B38;

    [FieldOffset(0xC98)]
    public uint Unk_C98;

    [FieldOffset(0xCA0)]
    public ulong Unk_CA0;

    [FieldOffset(0x22D0)]
    public uint Unk_22D0;

    [FieldOffset(0x22D8)]
    public ulong Unk_22D8;

    [FieldOffset(0x2630)]
    public uint Unk_2630;

    [FieldOffset(0x2638)]
    public ulong Unk_2638;

    [FieldOffset(0x2678)]
    public uint Unk_2678;

    [FieldOffset(0x2680)]
    public ulong Unk_2680;

    [FieldOffset(0x3680)]
    public uint Unk_3680;

    [FieldOffset(0x3688)]
    public ulong Unk_3688;

    [FieldOffset(0x3728)]
    public ulong Unk_3728;

    [FieldOffset(0x3730)]
    public ulong Unk_3730;

    [FieldOffset(0x3738)]
    public ulong Unk_3738;

    [FieldOffset(0x3740)]
    public ulong Unk_3740;

    [FieldOffset(0x3748)]
    public ulong Unk_3748;

    [FieldOffset(0x3750)]
    public ulong Unk_3750;

    [FieldOffset(0x3758)]
    public ulong Unk_3758;

    [FieldOffset(0x3760)]
    public ulong Unk_3760;

    [FieldOffset(0x3768)]
    public ulong Unk_3768;

    [FieldOffset(0x3770)]
    public ulong Unk_3770;

    [FieldOffset(0x3780)]
    public ulong Unk_3780;

    [FieldOffset(0x3788)]
    public ulong Unk_3788;

    [FieldOffset(0x3798)]
    [Source("allocator of the map built from ChrEquipModelParam")]
    public DLAllocator* EquipModelMapAllocator;

    /// <summary>Look-up from an equipment model to its ChrEquipModelParam row.</summary>
    [FieldOffset(0x37A0)]
    [Source("built when ChrEquipModelParam is loaded; key made of model type, gender type and model ID")]
    public nint EquipModelMap;

    [FieldOffset(0x37A8)]
    [Source("size of that map")]
    public long EquipModelMapCount;

    [FieldOffset(0x37B0)]
    public ulong Unk_37B0;

    [FieldOffset(0x37B8)]
    public ulong Unk_37B8;
}
