using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgNetManImp</summary>
[GameClass("NS_SPRJ::FrpgNetManImp", Vtable = 0x29B3958, Size = 0xC40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC40)]
public unsafe struct FrpgNetMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public byte Unk_10;

    [FieldOffset(0x13)]
    public byte Unk_13;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::FrpgNetSysStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x18)]
    public nint EzChildStep_FrpgNetSysStep;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>vtable of an embedded NS_SPRJ::CSSetFinishHelper&lt;NS_SPRJ::FrpgNetSysStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x30)]
    public nint SetFinishHelper_FrpgNetSysStep;

    [FieldOffset(0x40)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT Rand_forDLRandomGenerator_DLRandomGeneratorSFMT;

    [FieldOffset(0xA30)]
    public uint Unk_A30;

    [FieldOffset(0xA34)]
    public uint Unk_A34;

    [FieldOffset(0xA38)]
    public byte Unk_A38;

    [FieldOffset(0xA39)]
    public byte Unk_A39;

    [FieldOffset(0xA3A)]
    public byte Unk_A3A;

    [FieldOffset(0xA3D)]
    public byte Unk_A3D;

    [FieldOffset(0xA3F)]
    public byte Unk_A3F;

    [FieldOffset(0xA40)]
    public uint Unk_A40;

    [FieldOffset(0xA4D)]
    public byte Unk_A4D;

    [FieldOffset(0xA4E)]
    public byte Unk_A4E;

    [FieldOffset(0xA4F)]
    public byte Unk_A4F;

    [FieldOffset(0xA50)]
    public uint Unk_A50;

    [FieldOffset(0xA68)]
    public ulong Unk_A68;

    [FieldOffset(0xA70)]
    public ulong Unk_A70;

    [FieldOffset(0xA78)]
    public uint Unk_A78;

    [FieldOffset(0xA7C)]
    public uint Unk_A7C;

    [FieldOffset(0xA80)]
    public uint Unk_A80;

    [FieldOffset(0xA84)]
    public float Unk_A84;

    [FieldOffset(0xA88)]
    public float Unk_A88;

    [FieldOffset(0xA8C)]
    public float Unk_A8C;

    [FieldOffset(0xA90)]
    public float Unk_A90;

    [FieldOffset(0xA9C)]
    public uint Unk_A9C;

    [FieldOffset(0xAA0)]
    public int Unk_AA0;

    [FieldOffset(0xAA4)]
    public uint Unk_AA4;

    [FieldOffset(0xBA0)]
    public FrpgNetSosDb* NetSosDb;

    [FieldOffset(0xBA8)]
    public FrpgNetWanderingGhostDb* NetWanderingGhostDb;

    [FieldOffset(0xBB0)]
    public FrpgNetBloodMessageDb* NetBloodMessageDb;

    [FieldOffset(0xBB8)]
    public FrpgNetBloodStainDb* NetBloodStainDb;

    [FieldOffset(0xBC0)]
    public FrpgNetBonfireDb* NetBonfireDb;

    [FieldOffset(0xBC8)]
    public FrpgNetSpiritualStatueDb* NetSpiritualStatueDb;

    [FieldOffset(0xBD0)]
    public FrpgNetEventMeddleDb* NetEventMeddleDb;

    [FieldOffset(0xBD8)]
    public FrpgNetResonanceMagicDb* NetResonanceMagicDb;

    [FieldOffset(0xBE0)]
    public FrpgNetRankingDb* NetRankingDb;

    /// <summary>Points to a NS_SPRJ::CSNetPenaltyManager</summary>
    [FieldOffset(0xC00)]
    public nint NetPenaltyManager;

    [FieldOffset(0xC08)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;
}
