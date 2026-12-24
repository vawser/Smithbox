using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>NS_FRPG::ChrIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_FRPG::ChrIns", Vtable = 0xD8865C)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x3C7)]
public unsafe struct ChrIns
{
    [FieldOffset(0x0)]
    public FieldInsBase Base;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x1C)]
    public uint Unk_1C;

    [FieldOffset(0x20)]
    public uint Unk_20;

    [FieldOffset(0x24)]
    public uint Unk_24;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x2C)]
    public uint Unk_2C;

    [FieldOffset(0x34)]
    public uint Unk_34;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x4C)]
    public uint Unk_4C;

    [FieldOffset(0x54)]
    public uint Unk_54;

    [FieldOffset(0x58)]
    public uint Unk_58;

    [FieldOffset(0x5C)]
    public uint Unk_5C;

    /// <summary>Points to a NS_FRPG::ChrTaeAnimEvent</summary>
    [FieldOffset(0x60)]
    public uint ChrTaeAnimEvent;

    [FieldOffset(0x70)]
    public uint Unk_70;

    [FieldOffset(0x74)]
    public uint Unk_74;

    [FieldOffset(0x78)]
    public uint Unk_78;

    [FieldOffset(0x7C)]
    public DLNonCopyable DLNonCopyable;

    [FieldOffset(0x84)]
    public uint Unk_84;

    [FieldOffset(0xD0)]
    public float Unk_D0;

    [FieldOffset(0xD4)]
    public float Unk_D4;

    [FieldOffset(0xD8)]
    public float Unk_D8;

    [FieldOffset(0xDC)]
    public float Unk_DC;

    [FieldOffset(0xF4)]
    public uint Unk_F4;

    [FieldOffset(0xF8)]
    public uint Unk_F8;

    [FieldOffset(0x124)]
    public uint Unk_124;

    [FieldOffset(0x148)]
    public uint Unk_148;

    [FieldOffset(0x154)]
    public uint Unk_154;

    [FieldOffset(0x158)]
    public float Unk_158;

    [FieldOffset(0x15C)]
    public float Unk_15C;

    [FieldOffset(0x168)]
    public float Unk_168;

    [FieldOffset(0x16C)]
    public float Unk_16C;

    [FieldOffset(0x170)]
    public uint Unk_170;

    [FieldOffset(0x174)]
    public uint Unk_174;

    [FieldOffset(0x17C)]
    public byte Unk_17C;

    [FieldOffset(0x1D4)]
    public uint Unk_1D4;

    [FieldOffset(0x1E0)]
    public uint Unk_1E0;

    [FieldOffset(0x1E4)]
    public uint Unk_1E4;

    [FieldOffset(0x1FD)]
    public byte Unk_1FD;

    [FieldOffset(0x1FE)]
    public byte Unk_1FE;

    [FieldOffset(0x1FF)]
    public byte Unk_1FF;

    [FieldOffset(0x200)]
    public byte Unk_200;

    [FieldOffset(0x201)]
    public byte Unk_201;

    [FieldOffset(0x202)]
    public byte Unk_202;

    [FieldOffset(0x208)]
    public uint Unk_208;

    [FieldOffset(0x20C)]
    public uint Unk_20C;

    /// <summary>Points to a NS_FRPG::NPCSpEffectEquipCtrl</summary>
    [FieldOffset(0x210)]
    public uint NPCSpEffectEquipCtrl;

    [FieldOffset(0x214)]
    public uint Unk_214;

    [FieldOffset(0x218)]
    public byte Unk_218;

    [FieldOffset(0x254)]
    public float Unk_254;

    [FieldOffset(0x258)]
    public float Unk_258;

    [FieldOffset(0x25C)]
    public float Unk_25C;

    [FieldOffset(0x260)]
    public float Unk_260;

    [FieldOffset(0x264)]
    public uint Unk_264;

    [FieldOffset(0x26C)]
    public uint Unk_26C;

    [FieldOffset(0x274)]
    public uint Unk_274;

    [FieldOffset(0x27C)]
    public uint Unk_27C;

    [FieldOffset(0x288)]
    public ushort Unk_288;

    [FieldOffset(0x29C)]
    public uint Unk_29C;

    [FieldOffset(0x2A0)]
    public uint Unk_2A0;

    [FieldOffset(0x2A4)]
    public float Unk_2A4;

    [FieldOffset(0x2A8)]
    public byte Unk_2A8;

    /// <summary>vtable of an embedded NS_FRPG::AttachSysBase&lt;NS_FRPG::CHR_ATTACHSYS_SLOT_UPDATE_ARG&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x2B4)]
    public uint AttachSysBase_CHR_ATTACHSYS_SLOT_UPDATE_ARG;

    [FieldOffset(0x2D4)]
    public uint Unk_2D4;

    [FieldOffset(0x2D8)]
    public uint Unk_2D8;

    [FieldOffset(0x2DC)]
    public uint Unk_2DC;

    [FieldOffset(0x2E0)]
    public int Unk_2E0;

    [FieldOffset(0x2E4)]
    public uint Unk_2E4;

    [FieldOffset(0x2E8)]
    public uint Unk_2E8;

    [FieldOffset(0x300)]
    public uint Unk_300;

    [FieldOffset(0x310)]
    public uint Unk_310;

    [FieldOffset(0x314)]
    public uint Unk_314;

    [FieldOffset(0x318)]
    public uint Unk_318;

    [FieldOffset(0x31C)]
    public uint Unk_31C;

    [FieldOffset(0x320)]
    public float Unk_320;

    [FieldOffset(0x330)]
    public uint Unk_330;

    [FieldOffset(0x33C)]
    public float Unk_33C;

    [FieldOffset(0x348)]
    public uint Unk_348;

    [FieldOffset(0x354)]
    public float Unk_354;

    [FieldOffset(0x358)]
    public byte Unk_358;

    [FieldOffset(0x389)]
    public byte Unk_389;

    [FieldOffset(0x38C)]
    public uint Unk_38C;

    [FieldOffset(0x390)]
    public uint Unk_390;

    [FieldOffset(0x394)]
    public uint Unk_394;

    [FieldOffset(0x39C)]
    public uint Unk_39C;

    [FieldOffset(0x3A0)]
    public uint Unk_3A0;

    [FieldOffset(0x3A4)]
    public uint Unk_3A4;

    [FieldOffset(0x3A8)]
    public uint Unk_3A8;

    [FieldOffset(0x3BC)]
    public uint Unk_3BC;

    [FieldOffset(0x3C4)]
    public byte Unk_3C4;

    [FieldOffset(0x3C5)]
    public byte Unk_3C5;

    [FieldOffset(0x3C6)]
    public byte Unk_3C6;
}
