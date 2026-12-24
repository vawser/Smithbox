using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgNetManImp</summary>
[GameClass("NS_SPRJ::FrpgNetManImp", Vtable = 0x27AB270, Size = 0xC40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC40)]
public unsafe struct FrpgNetMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0xB)]
    public byte Unk_B;

    /// <summary>vtable of an embedded NS_SPRJ::EzChildStep&lt;NS_SPRJ::FrpgNetSysStep&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint EzChildStep_FrpgNetSysStep;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorSFMT Rand_forDLRandomGenerator_DLRandomGeneratorSFMT;

    [FieldOffset(0xA20)]
    public uint Unk_A20;

    [FieldOffset(0xA24)]
    public uint Unk_A24;

    [FieldOffset(0xA28)]
    public byte Unk_A28;

    [FieldOffset(0xA29)]
    public byte Unk_A29;

    [FieldOffset(0xA2A)]
    public byte Unk_A2A;

    [FieldOffset(0xA2B)]
    public byte Unk_A2B;

    [FieldOffset(0xA2D)]
    public byte Unk_A2D;

    [FieldOffset(0xA2F)]
    public byte Unk_A2F;

    [FieldOffset(0xA30)]
    public uint Unk_A30;

    [FieldOffset(0xA3D)]
    public uint Unk_A3D;

    [FieldOffset(0xA41)]
    public byte Unk_A41;

    [FieldOffset(0xA42)]
    public byte Unk_A42;

    [FieldOffset(0xA43)]
    public byte Unk_A43;

    [FieldOffset(0xA44)]
    public byte Unk_A44;

    [FieldOffset(0xA58)]
    public ulong Unk_A58;

    [FieldOffset(0xA60)]
    public ulong Unk_A60;

    [FieldOffset(0xA6C)]
    public uint Unk_A6C;

    [FieldOffset(0xA70)]
    public uint Unk_A70;

    [FieldOffset(0xA74)]
    public float Unk_A74;

    [FieldOffset(0xA78)]
    public float Unk_A78;

    [FieldOffset(0xA7C)]
    public float Unk_A7C;

    [FieldOffset(0xA8C)]
    public uint Unk_A8C;

    [FieldOffset(0xA90)]
    public int Unk_A90;

    [FieldOffset(0xA94)]
    public uint Unk_A94;

    [FieldOffset(0xB90)]
    public FrpgNetSosDb* NetSosDb;

    [FieldOffset(0xB98)]
    public FrpgNetWanderingGhostDb* NetWanderingGhostDb;

    [FieldOffset(0xBA0)]
    public FrpgNetBloodMessageDb* NetBloodMessageDb;

    [FieldOffset(0xBA8)]
    public FrpgNetBloodStainDb* NetBloodStainDb;

    [FieldOffset(0xBB0)]
    public FrpgNetBonfireDb* NetBonfireDb;

    [FieldOffset(0xBB8)]
    public FrpgNetSpiritualStatueDb* NetSpiritualStatueDb;

    [FieldOffset(0xBC0)]
    public FrpgNetEventMeddleDb* NetEventMeddleDb;

    [FieldOffset(0xBC8)]
    public FrpgNetResonanceMagicDb* NetResonanceMagicDb;

    [FieldOffset(0xBD0)]
    public FrpgNetRankingDb* NetRankingDb;

    [FieldOffset(0xBD8)]
    public FrpgNetMan_BD8* Unk_BD8;

    [FieldOffset(0xBE0)]
    public FrpgNetMan_BE0* Unk_BE0;

    [FieldOffset(0xBE8)]
    public FrpgNetMan_BE8* Unk_BE8;

    /// <summary>Points to a NS_SPRJ::CSNetPenaltyManager</summary>
    [FieldOffset(0xBF0)]
    public nint NetPenaltyManager;

    [FieldOffset(0xBF8)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    [FieldOffset(0xC28)]
    public ulong Unk_C28;
}
