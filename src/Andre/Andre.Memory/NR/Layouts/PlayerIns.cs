using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::PlayerIns</summary>
[GameClass("CS::PlayerIns", Vtable = 0x2C307F8, Size = 0x7A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7A0)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)] public ChrIns Base;
    [FieldOffset(0x5A0)] public ulong Unk_5A0;

    /// <summary>Points to a CS::ComManipulator</summary>
    [FieldOffset(0x5A8)] public nint ComManipulator;

    /// <summary>Points to a CS::NetAIManipulator</summary>
    [FieldOffset(0x5B0)] public nint NetAIManipulator;

    /// <summary>vtable of an embedded CS::PlayerSessionHolder, whose own fields aren't traced</summary>
    [FieldOffset(0x5B8)] public nint PlayerSessionHolder;
    [FieldOffset(0x5D0)] public ulong Unk_5D0;
    [FieldOffset(0x5F0)] public nint Unk_5F0;
    [FieldOffset(0x5F8)] public byte Unk_5F8;
    [FieldOffset(0x5FC)] public float Unk_5FC;
    [FieldOffset(0x608)] public ulong Unk_608;

    /// <summary>Points to a CS::FgModel</summary>
    [FieldOffset(0x610)] public nint FgModel;
    [FieldOffset(0x618)] public nint Unk_618;
    [FieldOffset(0x620)] public uint Unk_620;

    /// <summary>Points to a CS::RngSpEffectEquipCtrl</summary>
    [FieldOffset(0x628)] public nint RngSpEffectEquipCtrl;

    /// <summary>Points to a CS::WepSpEffectEquipCtrl</summary>
    [FieldOffset(0x630)] public nint WepSpEffectEquipCtrl;

    /// <summary>Points to a CS::ProSpEffectEquipCtrl</summary>
    [FieldOffset(0x638)] public nint ProSpEffectEquipCtrl;
    [FieldOffset(0x640)] public NpcSpEffectEquipCtrl* NpcSpEffectEquipCtrl;

    /// <summary>Points to a CS::MapStudioSpEffectEquipCtrl</summary>
    [FieldOffset(0x648)] public nint MapStudioSpEffectEquipCtrl;

    /// <summary>Points to a CS::AtqSpEffectEquipCtrl</summary>
    [FieldOffset(0x650)] public nint AtqSpEffectEquipCtrl;
    [FieldOffset(0x658)] public float Unk_658;
    [FieldOffset(0x668)] public ulong Unk_668;
    [FieldOffset(0x670)] public nint Unk_670;
    [FieldOffset(0x678)] public ulong Unk_678;

    /// <summary>Points to a CS::CSChrAsmModelIns</summary>
    [FieldOffset(0x680)] public nint ChrAsmModelIns;

    /// <summary>Points to a CS::CSFD4LocationBodyScaleModifier</summary>
    [FieldOffset(0x6B0)] public nint CSFD4LocationBodyScaleModifier;
    [FieldOffset(0x6B8)] public float Unk_6B8;
    [FieldOffset(0x6E4)] public float Unk_6E4;
    [FieldOffset(0x6E8)] public float Unk_6E8;
    [FieldOffset(0x710)] public byte Unk_710;
    [FieldOffset(0x714)] [Source("state machine 372 救助ポイント取得")] public float RescuePoints;
    [FieldOffset(0x718)] [Source("state machine 373 救助タイマー取得")] public float RescueTimer;
    [FieldOffset(0x71C)] public float Unk_71C;
    [FieldOffset(0x720)] public float Unk_720;
    [FieldOffset(0x728)] public ulong Unk_728;
    [FieldOffset(0x730)] public byte Unk_730;
    [FieldOffset(0x731)] public byte Unk_731;
    [FieldOffset(0x732)] public byte Unk_732;
    [FieldOffset(0x734)] public float Unk_734;
    [FieldOffset(0x738)] public byte Unk_738;
    [FieldOffset(0x740)] public ulong Unk_740;
    [FieldOffset(0x748)] public ulong Unk_748;
    [FieldOffset(0x758)] public byte Unk_758;
    [FieldOffset(0x760)] public ulong Unk_760;
    [FieldOffset(0x770)] public nint Unk_770;
    [FieldOffset(0x794)] public byte Unk_794;
}
