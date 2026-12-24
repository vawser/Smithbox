using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSSoundImp</summary>
[GameClass("CS::CSSoundImp", Vtable = 0x2BC7E30, Size = 0x440)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x440)]
public unsafe struct CSSound
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x78)] public ulong Unk_78;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xB0)] public nint DLPlainLightMutex;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0xE0)] public nint DLPlainLightMutex_E0;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x110)] public nint DLPlainLightMutex_110;
    [FieldOffset(0x140)] public byte Unk_140;
    [FieldOffset(0x144)] public byte Unk_144;
    [FieldOffset(0x145)] public byte Unk_145;
    [FieldOffset(0x146)] public byte Unk_146;
    [FieldOffset(0x147)] public byte Unk_147;
    [FieldOffset(0x148)] public byte Unk_148;
    [FieldOffset(0x149)] public byte Unk_149;
    [FieldOffset(0x14A)] public byte Unk_14A;
    [FieldOffset(0x14B)] public byte Unk_14B;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x158)] public ulong Unk_158;
    [FieldOffset(0x160)] public ulong Unk_160;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x170)] public ulong Unk_170;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x1B0)] public ulong Unk_1B0;
    [FieldOffset(0x1B8)] public ulong Unk_1B8;
    [FieldOffset(0x1F0)] public ulong Unk_1F0;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
    [FieldOffset(0x208)] public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
    [FieldOffset(0x230)] public ulong Unk_230;
    [FieldOffset(0x238)] public ulong Unk_238;
    [FieldOffset(0x248)] public CSSound_248* Unk_248;
    [FieldOffset(0x250)] public CSSound_250* Unk_250;
    [FieldOffset(0x258)] public MoWwiseSoundObj* MoWwiseSoundObj;
    [FieldOffset(0x260)] public ulong Unk_260;
    [FieldOffset(0x268)] public nint Unk_268;
    [FieldOffset(0x2A0)] public ulong Unk_2A0;
    [FieldOffset(0x2A8)] public ulong Unk_2A8;
    [FieldOffset(0x2B0)] public ulong Unk_2B0;
    [FieldOffset(0x2C0)] public Vector4 Unk_2C0;
    [FieldOffset(0x2D0)] public byte Unk_2D0;
    [FieldOffset(0x2D8)] public ulong Unk_2D8;
    [FieldOffset(0x2E0)] public ulong Unk_2E0;
    [FieldOffset(0x2E8)] public ulong Unk_2E8;
    [FieldOffset(0x2F0)] public ushort Unk_2F0;
    [FieldOffset(0x2F4)] public uint Unk_2F4;
    [FieldOffset(0x2F8)] public float Unk_2F8;
    [FieldOffset(0x300)] public uint Unk_300;
    [FieldOffset(0x308)] public uint Unk_308;
    [FieldOffset(0x30C)] public uint Unk_30C;
    [FieldOffset(0x310)] public byte Unk_310;
    [FieldOffset(0x312)] public byte Unk_312;
    [FieldOffset(0x318)] public byte Unk_318;
    [FieldOffset(0x328)] public CSSound_328* Unk_328;
    [FieldOffset(0x330)] public CSSound_330* Unk_330;
    [FieldOffset(0x338)] public float Unk_338;
    [FieldOffset(0x33C)] public float Unk_33C;
    [FieldOffset(0x340)] public float Unk_340;
    [FieldOffset(0x344)] public float Unk_344;
    [FieldOffset(0x348)] public float Unk_348;
    [FieldOffset(0x34C)] public float Unk_34C;
    [FieldOffset(0x350)] public float Unk_350;
    [FieldOffset(0x354)] public float Unk_354;
    [FieldOffset(0x358)] public ulong Unk_358;
    [FieldOffset(0x360)] public ulong Unk_360;
    [FieldOffset(0x370)] public byte Unk_370;
    [FieldOffset(0x378)] public ulong Unk_378;
    [FieldOffset(0x388)] public ulong Unk_388;

    /// <summary>Points to a CS::CSFD4MoWwiseDbgSoundIdViewer</summary>
    [FieldOffset(0x390)] public nint CSFD4MoWwiseDbgSoundIdViewer;
    [FieldOffset(0x398)] public CSFD4DbgSoundPlayer* CSFD4DbgSoundPlayer;
    [FieldOffset(0x3A0)] public byte Unk_3A0;
    [FieldOffset(0x3A4)] public byte Unk_3A4;
    [FieldOffset(0x3A5)] public byte Unk_3A5;
    [FieldOffset(0x3A6)] public byte Unk_3A6;
    [FieldOffset(0x3A7)] public byte Unk_3A7;
    [FieldOffset(0x3A8)] public byte Unk_3A8;
    [FieldOffset(0x3A9)] public byte Unk_3A9;
    [FieldOffset(0x3F8)] public ulong Unk_3F8;
    [FieldOffset(0x400)] public ulong Unk_400;
    [FieldOffset(0x408)] public ulong Unk_408;
    [FieldOffset(0x435)] public byte Unk_435;
    [FieldOffset(0x436)] public ushort Unk_436;
}
