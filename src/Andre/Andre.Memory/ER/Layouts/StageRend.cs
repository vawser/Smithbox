using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::StageRend</summary>
[GameClass("CS::StageRend", Vtable = 0x2BA4820, Size = 0x7A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7A0)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public nint Unk_10;
    [FieldOffset(0x18)] public nint Unk_18;
    [FieldOffset(0x20)] public nint Unk_20;
    [FieldOffset(0x28)] public CSPersCam* PersCam;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x30)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;

    /// <summary>Points to a GXSG::GXVisbTester</summary>
    [FieldOffset(0x58)] public nint GXVisbTester;
    [FieldOffset(0x60)] public GXViewVolume GXViewVolume;
    [FieldOffset(0x2D0)] public Vector4 Unk_2D0;
    [FieldOffset(0x380)] public ulong Unk_380;
    [FieldOffset(0x388)] public nint Unk_388;
    [FieldOffset(0x390)] public ulong Unk_390;
    [FieldOffset(0x398)] public ulong Unk_398;
    [FieldOffset(0x3A0)] public CSFD4SceneDrawParam CSFD4SceneDrawParam;
    [FieldOffset(0x628)] public CSSgCullingStrategy SgCullingStrategy;
    [FieldOffset(0x638)] public uint Unk_638;
    [FieldOffset(0x63C)] public uint Unk_63C;
    [FieldOffset(0x640)] public ulong Unk_640;
    [FieldOffset(0x660)] public byte Unk_660;
    [FieldOffset(0x664)] public float Unk_664;
    [FieldOffset(0x668)] public byte Unk_668;
    [FieldOffset(0x669)] public byte Unk_669;
    [FieldOffset(0x670)] public ulong Unk_670;
    [FieldOffset(0x678)] public ulong Unk_678;
    [FieldOffset(0x680)] public byte Unk_680;
    [FieldOffset(0x6A4)] public Vector4 Unk_6A4;
    [FieldOffset(0x6D0)] public uint Unk_6D0;
    [FieldOffset(0x6E3)] public byte Unk_6E3;
    [FieldOffset(0x6E5)] public byte Unk_6E5;
    [FieldOffset(0x6E8)] public nint Unk_6E8;
    [FieldOffset(0x6F0)] public byte Unk_6F0;
    [FieldOffset(0x6F2)] public byte Unk_6F2;
    [FieldOffset(0x6F3)] public byte Unk_6F3;
    [FieldOffset(0x6F4)] public float Unk_6F4;
    [FieldOffset(0x6F8)] public float Unk_6F8;
    [FieldOffset(0x6FC)] public float Unk_6FC;
    [FieldOffset(0x704)] public float Unk_704;
    [FieldOffset(0x70C)] public float Unk_70C;
    [FieldOffset(0x710)] public float Unk_710;
    [FieldOffset(0x714)] public float Unk_714;
    [FieldOffset(0x720)] public nint Unk_720;
    [FieldOffset(0x728)] public nint Unk_728;

    /// <summary>Points to a CS::CSGrassAllocator</summary>
    [FieldOffset(0x730)] public nint GrassAllocator;

    /// <summary>Points to a Gsv::GsvGizmoManager</summary>
    [FieldOffset(0x738)] public nint GsvGizmoManager;
    [FieldOffset(0x740)] public nint Unk_740;
    [FieldOffset(0x778)] public ulong Unk_778;
    [FieldOffset(0x780)] public byte Unk_780;
    [FieldOffset(0x781)] public byte Unk_781;
    [FieldOffset(0x784)] public float Unk_784;
    [FieldOffset(0x788)] public byte Unk_788;
    [FieldOffset(0x78C)] public ulong Unk_78C;
    [FieldOffset(0x794)] public float Unk_794;
}
