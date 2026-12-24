using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MoWwiseManImp</summary>
[GameClass("CS::MoWwiseManImp", Vtable = 0x2BCA5C8, Size = 0xD90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD90)]
public unsafe struct MoWwiseMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x290)] public byte Unk_290;
    [FieldOffset(0x2A0)] public MOListenerObject MOListenerObject;
    [FieldOffset(0x2F0)] public Vector4 Unk_2F0;
    [FieldOffset(0x320)] public uint Unk_320;
    [FieldOffset(0x324)] public float Unk_324;
    [FieldOffset(0x328)] public float Unk_328;
    [FieldOffset(0x330)] public float Unk_330;
    [FieldOffset(0x340)] public ulong Unk_340;
    [FieldOffset(0x348)] public ulong Unk_348;
    [FieldOffset(0x354)] public uint Unk_354;
    [FieldOffset(0x358)] public uint Unk_358;
    [FieldOffset(0x660)] public uint Unk_660;
    [FieldOffset(0x664)] public uint Unk_664;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x668)] public nint DLPlainLightMutex;
    [FieldOffset(0xB68)] public uint Unk_B68;
    [FieldOffset(0xB6C)] public uint Unk_B6C;
    [FieldOffset(0xB78)] public uint Unk_B78;
    [FieldOffset(0xB80)] public uint Unk_B80;
    [FieldOffset(0xB84)] public uint Unk_B84;
    [FieldOffset(0xB88)] public uint Unk_B88;
    [FieldOffset(0xB8C)] public uint Unk_B8C;
    [FieldOffset(0xB90)] public uint Unk_B90;
    [FieldOffset(0xB94)] public uint Unk_B94;
    [FieldOffset(0xB98)] public ulong Unk_B98;
    [FieldOffset(0xBA0)] public ulong Unk_BA0;
    [FieldOffset(0xBC0)] public ulong Unk_BC0;
    [FieldOffset(0xD70)] public ulong Unk_D70;
    [FieldOffset(0xD78)] public ulong Unk_D78;
}
