using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::PlayerIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::PlayerIns", Vtable = 0xD8A5D4)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6CA)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    [FieldOffset(0x3C7)]
    public byte Unk_3C7;

    [FieldOffset(0x410)]
    public uint Unk_410;

    [FieldOffset(0x414)]
    public uint Unk_414;

    [FieldOffset(0x418)]
    public uint Unk_418;

    [FieldOffset(0x41C)]
    public uint Unk_41C;

    [FieldOffset(0x444)]
    public uint Unk_444;

    /// <summary>Points to a NS_FRPG::ReplayRecorder</summary>
    [FieldOffset(0x5E0)]
    public uint ReplayRecorder;

    [FieldOffset(0x5E4)]
    public byte Unk_5E4;

    [FieldOffset(0x5EC)]
    public float Unk_5EC;

    [FieldOffset(0x5F0)]
    public float Unk_5F0;

    [FieldOffset(0x5F4)]
    public uint Unk_5F4;

    [FieldOffset(0x5F8)]
    public uint Unk_5F8;

    [FieldOffset(0x5FC)]
    public uint Unk_5FC;

    [FieldOffset(0x600)]
    public uint Unk_600;

    [FieldOffset(0x604)]
    public byte Unk_604;

    [FieldOffset(0x608)]
    public float Unk_608;

    [FieldOffset(0x60C)]
    public uint Unk_60C;

    [FieldOffset(0x610)]
    public uint Unk_610;

    /// <summary>Points to a NS_FRPG::RingEquipCtrl</summary>
    [FieldOffset(0x614)]
    public uint RingEquipCtrl;

    /// <summary>Points to a NS_FRPG::WepEquipCtrl</summary>
    [FieldOffset(0x618)]
    public uint WepEquipCtrl;

    /// <summary>Points to a NS_FRPG::ProEquipCtrl</summary>
    [FieldOffset(0x61C)]
    public uint ProEquipCtrl;

    /// <summary>Points to a NS_FRPG::NPCSpEffectEquipCtrl</summary>
    [FieldOffset(0x620)]
    public uint NPCSpEffectEquipCtrl;

    [FieldOffset(0x624)]
    public uint Unk_624;

    [FieldOffset(0x628)]
    public uint Unk_628;

    [FieldOffset(0x62C)]
    public uint Unk_62C;

    [FieldOffset(0x630)]
    public uint Unk_630;

    [FieldOffset(0x634)]
    public uint Unk_634;

    [FieldOffset(0x638)]
    public uint Unk_638;

    [FieldOffset(0x63C)]
    public uint Unk_63C;

    [FieldOffset(0x648)]
    public float Unk_648;

    [FieldOffset(0x64C)]
    public byte Unk_64C;

    [FieldOffset(0x64D)]
    public byte Unk_64D;

    [FieldOffset(0x650)]
    public uint Unk_650;

    /// <summary>Points to a NS_FRPG::ChrAsmModelRes</summary>
    [FieldOffset(0x654)]
    public uint ChrAsmModelRes;

    /// <summary>Points to a NS_FRPG::ChrAsmModel</summary>
    [FieldOffset(0x658)]
    public uint ChrAsmModel;

    /// <summary>vtable of an embedded NS_FRPG::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x65C)]
    public uint ChrBodyScale;

    /// <summary>vtable of an embedded NS_FRPG::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x660)]
    public uint ChrBodyScale_660;

    /// <summary>Points to a NS_FRPG::ChrTaeAnimEvent</summary>
    [FieldOffset(0x678)]
    public uint ChrTaeAnimEvent;

    [FieldOffset(0x67C)]
    public float Unk_67C;

    [FieldOffset(0x690)]
    public float Unk_690;

    [FieldOffset(0x694)]
    public float Unk_694;

    [FieldOffset(0x698)]
    public uint Unk_698;

    [FieldOffset(0x69D)]
    public byte Unk_69D;

    [FieldOffset(0x6A0)]
    public uint Unk_6A0;

    [FieldOffset(0x6B0)]
    public uint Unk_6B0;

    [FieldOffset(0x6B8)]
    public uint Unk_6B8;

    [FieldOffset(0x6C4)]
    public byte Unk_6C4;

    [FieldOffset(0x6C5)]
    public byte Unk_6C5;

    [FieldOffset(0x6C6)]
    public byte Unk_6C6;

    [FieldOffset(0x6C7)]
    public byte Unk_6C7;

    [FieldOffset(0x6C8)]
    public byte Unk_6C8;

    [FieldOffset(0x6C9)]
    public byte Unk_6C9;
}
