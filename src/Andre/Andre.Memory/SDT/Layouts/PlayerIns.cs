using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::PlayerIns</summary>
[GameClass("NS_SPRJ::PlayerIns", Vtable = 0x2A2B338, Size = 0x2290)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2290)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x0)]
    public ChrIns Base;

    [FieldOffset(0x2000)]
    public ulong Unk_2000;

    [FieldOffset(0x2010)]
    public ulong Unk_2010;

    /// <summary>Points to a NS_SPRJ::NetAIManipulator</summary>
    [FieldOffset(0x2018)]
    public nint NetAIManipulator;

    [FieldOffset(0x2020)]
    public PlayerSessionHolder PlayerSessionHolder;

    [FieldOffset(0x2048)]
    public uint Unk_2048;

    /// <summary>Points to a NS_SPRJ::ReplayRecorder</summary>
    [FieldOffset(0x2050)]
    public nint ReplayRecorder;

    /// <summary>Points to a NS_SPRJ::ReplayRecorder</summary>
    [FieldOffset(0x2058)]
    public nint ReplayRecorder_2058;

    [FieldOffset(0x2060)]
    public byte Unk_2060;

    [FieldOffset(0x2068)]
    public float Unk_2068;

    [FieldOffset(0x206C)]
    public float Unk_206C;

    [FieldOffset(0x2070)]
    public float Unk_2070;

    [FieldOffset(0x2074)]
    public float Unk_2074;

    [FieldOffset(0x2078)]
    public byte Unk_2078;

    [FieldOffset(0x2080)]
    public ulong Unk_2080;

    [FieldOffset(0x2088)]
    public ulong Unk_2088;

    [FieldOffset(0x2090)]
    public ulong Unk_2090;

    [FieldOffset(0x2098)]
    public ulong Unk_2098;

    [FieldOffset(0x20A0)]
    public ulong Unk_20A0;

    [FieldOffset(0x20B0)]
    public nint Unk_20B0;

    /// <summary>Points to a NS_SPRJ::RingEquipCtrl</summary>
    [FieldOffset(0x20B8)]
    public nint RingEquipCtrl;

    /// <summary>Points to a NS_SPRJ::WepEquipCtrl</summary>
    [FieldOffset(0x20C0)]
    public nint WepEquipCtrl;

    /// <summary>Points to a NS_SPRJ::ProEquipCtrl</summary>
    [FieldOffset(0x20C8)]
    public nint ProEquipCtrl;

    /// <summary>Points to a NS_SPRJ::NPCSpEffectEquipCtrl</summary>
    [FieldOffset(0x20D0)]
    public nint NPCSpEffectEquipCtrl;

    /// <summary>Points to a NS_SPRJ::HardModeSpEffectEquipCtrl</summary>
    [FieldOffset(0x20D8)]
    public nint HardModeSpEffectEquipCtrl;

    /// <summary>Points to a NS_SPRJ::PlayerAttackGrowthSpEffectCtrl</summary>
    [FieldOffset(0x20E0)]
    public nint PlayerAttackGrowthSpEffectCtrl;

    [FieldOffset(0x20E8)]
    public byte Unk_20E8;

    [FieldOffset(0x20F0)]
    public ulong Unk_20F0;

    [FieldOffset(0x20F8)]
    public uint Unk_20F8;

    [FieldOffset(0x20FC)]
    public float Unk_20FC;

    [FieldOffset(0x2100)]
    public float Unk_2100;

    /// <summary>Points to a NS_SPRJ::FdpChrFaceAnimModule</summary>
    [FieldOffset(0x2108)]
    public nint ChrFaceAnimModule;

    [FieldOffset(0x2110)]
    public ulong Unk_2110;

    [FieldOffset(0x2118)]
    public ulong Unk_2118;

    [FieldOffset(0x2120)]
    public uint Unk_2120;

    [FieldOffset(0x2128)]
    public float Unk_2128;

    [FieldOffset(0x212C)]
    public float Unk_212C;

    [FieldOffset(0x2130)]
    public float Unk_2130;

    [FieldOffset(0x2138)]
    public float Unk_2138;

    [FieldOffset(0x213C)]
    public byte Unk_213C;

    [FieldOffset(0x213D)]
    public byte Unk_213D;

    [FieldOffset(0x2140)]
    public ChrAsm* ChrAsm;

    /// <summary>Points to a NS_SPRJ::ChrAsmModelRes</summary>
    [FieldOffset(0x2148)]
    public nint ChrAsmModelRes;

    /// <summary>Points to a NS_SPRJ::ChrAsmModel</summary>
    [FieldOffset(0x2150)]
    public nint ChrAsmModel;

    [FieldOffset(0x2158)]
    public nint Unk_2158;

    /// <summary>Points to a NS_SPRJ::MdlObjIdxTrans</summary>
    [FieldOffset(0x2160)]
    public nint MdlObjIdxTrans;

    /// <summary>vtable of an embedded NS_SPRJ::ChrBodyScale, whose own fields aren't traced</summary>
    [FieldOffset(0x2168)]
    public nint ChrBodyScale;

    [FieldOffset(0x2170)]
    public float Unk_2170;

    [FieldOffset(0x2174)]
    public float Unk_2174;

    [FieldOffset(0x2178)]
    public float Unk_2178;

    [FieldOffset(0x217C)]
    public float Unk_217C;

    [FieldOffset(0x2180)]
    public float Unk_2180;

    [FieldOffset(0x2184)]
    public float Unk_2184;

    [FieldOffset(0x2188)]
    public float Unk_2188;

    [FieldOffset(0x2190)]
    public byte Unk_2190;

    [FieldOffset(0x2198)]
    public DbgMenuChrAsm* DbgMenuChrAsm;

    [FieldOffset(0x21A0)]
    public float Unk_21A0;

    [FieldOffset(0x21B8)]
    public float Unk_21B8;

    [FieldOffset(0x21BC)]
    public float Unk_21BC;

    [FieldOffset(0x21C0)]
    public uint Unk_21C0;

    [FieldOffset(0x21C4)]
    public byte Unk_21C4;

    [FieldOffset(0x21C8)]
    public uint Unk_21C8;

    [FieldOffset(0x21D0)]
    public Vector4 Unk_21D0;

    [FieldOffset(0x21E4)]
    public byte Unk_21E4;

    [FieldOffset(0x21EC)]
    public uint Unk_21EC;

    [FieldOffset(0x21F0)]
    public uint Unk_21F0;

    [FieldOffset(0x21F8)]
    public ulong Unk_21F8;

    [FieldOffset(0x2200)]
    public byte Unk_2200;

    [FieldOffset(0x2208)]
    public FD4Time FD4Time;

    [FieldOffset(0x2218)]
    public byte Unk_2218;

    [FieldOffset(0x221C)]
    public uint Unk_221C;

    [FieldOffset(0x2220)]
    public byte Unk_2220;

    [FieldOffset(0x2240)]
    public PlayerIns* Unk_2240;

    [FieldOffset(0x2248)]
    public byte Unk_2248;

    [FieldOffset(0x2250)]
    public byte Unk_2250;

    /// <summary>Points to a NS_SPRJ::CSBloodMessageCreater</summary>
    [FieldOffset(0x2258)]
    public nint BloodMessageCreater;

    [FieldOffset(0x2264)]
    public byte Unk_2264;

    [FieldOffset(0x2265)]
    public byte Unk_2265;

    [FieldOffset(0x2266)]
    public byte Unk_2266;

    [FieldOffset(0x2267)]
    public byte Unk_2267;

    [FieldOffset(0x2268)]
    public byte Unk_2268;

    [FieldOffset(0x226C)]
    public uint Unk_226C;

    [FieldOffset(0x2270)]
    public float Unk_2270;

    [FieldOffset(0x2274)]
    public float Unk_2274;

    [FieldOffset(0x2278)]
    public uint Unk_2278;
}
