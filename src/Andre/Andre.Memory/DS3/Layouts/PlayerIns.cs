using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::PlayerIns</summary>
[GameClass("NS_SPRJ::PlayerIns", Vtable = 0x2857158, Size = 0x21A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21A0)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    [FieldOffset(0x1FA0)]
    public ulong Unk_1FA0;

    [FieldOffset(0x1FA8)]
    public ulong Unk_1FA8;

    /// <summary>Points to a NS_SPRJ::NetAIManipulator</summary>
    [FieldOffset(0x1FB0)]
    public nint NetAIManipulator;

    [FieldOffset(0x1FB8)]
    public PlayerSessionHolder PlayerSessionHolder;

    [FieldOffset(0x1FD0)]
    public ulong Unk_1FD0;

    [FieldOffset(0x1FE0)]
    public uint Unk_1FE0;

    /// <summary>Points to a NS_SPRJ::ReplayRecorder</summary>
    [FieldOffset(0x1FE8)]
    public nint ReplayRecorder;

    [FieldOffset(0x1FF0)]
    public byte Unk_1FF0;

    [FieldOffset(0x1FF8)]
    public float Unk_1FF8;

    [FieldOffset(0x1FFC)]
    public float Unk_1FFC;

    [FieldOffset(0x2000)]
    public float Unk_2000;

    [FieldOffset(0x2008)]
    public ulong Unk_2008;

    [FieldOffset(0x2010)]
    public ulong Unk_2010;

    [FieldOffset(0x2018)]
    public ulong Unk_2018;

    [FieldOffset(0x2020)]
    public ulong Unk_2020;

    /// <summary>Points to a NS_SPRJ::FgModel</summary>
    [FieldOffset(0x2028)]
    public nint FgModel;

    [FieldOffset(0x2038)]
    public nint Unk_2038;

    /// <summary>Points to a NS_SPRJ::RingEquipCtrl</summary>
    [FieldOffset(0x2040)]
    public nint RingEquipCtrl;

    /// <summary>Points to a NS_SPRJ::WepEquipCtrl</summary>
    [FieldOffset(0x2048)]
    public nint WepEquipCtrl;

    /// <summary>Points to a NS_SPRJ::ProEquipCtrl</summary>
    [FieldOffset(0x2050)]
    public nint ProEquipCtrl;

    /// <summary>Points to a NS_SPRJ::NPCSpEffectEquipCtrl</summary>
    [FieldOffset(0x2058)]
    public nint NPCSpEffectEquipCtrl;

    [FieldOffset(0x2064)]
    public uint Unk_2064;

    [FieldOffset(0x2068)]
    public ulong Unk_2068;

    [FieldOffset(0x2070)]
    public uint Unk_2070;

    [FieldOffset(0x2080)]
    public nint Unk_2080;

    [FieldOffset(0x2088)]
    public ulong Unk_2088;

    [FieldOffset(0x2090)]
    public ulong Unk_2090;

    [FieldOffset(0x2098)]
    public byte Unk_2098;

    [FieldOffset(0x2099)]
    public byte Unk_2099;

    [FieldOffset(0x20A0)]
    public ChrAsm* ChrAsm;

    /// <summary>Points to a NS_SPRJ::ChrAsmModelRes</summary>
    [FieldOffset(0x20A8)]
    public nint ChrAsmModelRes;

    /// <summary>Points to a NS_SPRJ::ChrAsmModel</summary>
    [FieldOffset(0x20B0)]
    public nint ChrAsmModel;

    [FieldOffset(0x20B8)]
    public nint Unk_20B8;

    /// <summary>Points to a NS_SPRJ::MdlObjIdxTrans</summary>
    [FieldOffset(0x20C0)]
    public nint MdlObjIdxTrans;

    [FieldOffset(0x20F0)]
    public byte Unk_20F0;

    [FieldOffset(0x20F8)]
    public ulong Unk_20F8;

    [FieldOffset(0x2100)]
    public float Unk_2100;

    [FieldOffset(0x2118)]
    public uint Unk_2118;

    [FieldOffset(0x211C)]
    public byte Unk_211C;

    [FieldOffset(0x2120)]
    public uint Unk_2120;

    [FieldOffset(0x2130)]
    public Vector4 Unk_2130;

    [FieldOffset(0x2144)]
    public byte Unk_2144;

    [FieldOffset(0x214C)]
    public byte Unk_214C;

    [FieldOffset(0x2150)]
    public uint Unk_2150;

    [FieldOffset(0x2154)]
    public uint Unk_2154;

    [FieldOffset(0x2158)]
    public ulong Unk_2158;

    [FieldOffset(0x2160)]
    public byte Unk_2160;

    [FieldOffset(0x2168)]
    public FD4Time FD4Time;

    [FieldOffset(0x2178)]
    public byte Unk_2178;

    [FieldOffset(0x217C)]
    public uint Unk_217C;

    [FieldOffset(0x2180)]
    public PlayerIns* Unk_2180;

    [FieldOffset(0x2188)]
    public byte Unk_2188;

    [FieldOffset(0x2196)]
    public byte Unk_2196;

    [FieldOffset(0x2197)]
    public byte Unk_2197;

    [FieldOffset(0x2198)]
    public uint Unk_2198;
}
