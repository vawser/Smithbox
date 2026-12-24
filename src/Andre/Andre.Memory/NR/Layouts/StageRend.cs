using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::StageRend</summary>
[GameClass("CS::StageRend", Vtable = 0x2CA4D60, Size = 0x7C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7C0)]
public unsafe struct StageRend
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public nint Unk_10;
    [FieldOffset(0x18)] public nint Unk_18;
    [FieldOffset(0x20)] public nint Unk_20;
    [FieldOffset(0x28)] public nint Unk_28;
    [FieldOffset(0x30)] public FD4Time FD4Time;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public nint Unk_48;
    [FieldOffset(0x50)] public nint Unk_50;

    /// <summary>Points to a GXBS::GXDrawItem</summary>
    [FieldOffset(0x58)] public nint GXDrawItem;
    [FieldOffset(0xE0)] public Vector4 Unk_E0;
    [FieldOffset(0x1B0)] public float Unk_1B0;
    [FieldOffset(0x380)] public ulong Unk_380;
    [FieldOffset(0x388)] public nint Unk_388;
    [FieldOffset(0x390)] public ulong Unk_390;
    [FieldOffset(0x398)] public ulong Unk_398;
    [FieldOffset(0x3A0)] public CSFD4SceneDrawParam CSFD4SceneDrawParam;
    [FieldOffset(0x678)] public CSSgCullingStrategy SgCullingStrategy;
    [FieldOffset(0x688)] public uint Unk_688;
    [FieldOffset(0x68C)] public uint Unk_68C;
    [FieldOffset(0x690)] public ulong Unk_690;
    [FieldOffset(0x698)] public byte Unk_698;
    [FieldOffset(0x6B4)] public byte Unk_6B4;
    [FieldOffset(0x6B8)] public float Unk_6B8;
    [FieldOffset(0x6BC)] public byte Unk_6BC;
    [FieldOffset(0x6C0)] public ulong Unk_6C0;
    [FieldOffset(0x6C8)] public ulong Unk_6C8;
    [FieldOffset(0x6D0)] public byte Unk_6D0;
    [FieldOffset(0x704)] public uint Unk_704;
    [FieldOffset(0x708)] public uint Unk_708;
    [FieldOffset(0x70C)] public uint Unk_70C;
    [FieldOffset(0x710)] public uint Unk_710;
    [FieldOffset(0x719)] public byte Unk_719;
    [FieldOffset(0x720)] public nint Unk_720;
    [FieldOffset(0x728)] public byte Unk_728;
    [FieldOffset(0x729)] public byte Unk_729;
    [FieldOffset(0x72A)] public byte Unk_72A;
    [FieldOffset(0x72B)] public byte Unk_72B;
    [FieldOffset(0x72C)] public float Unk_72C;
    [FieldOffset(0x730)] public float Unk_730;
    [FieldOffset(0x734)] public float Unk_734;
    [FieldOffset(0x738)] public float Unk_738;
    [FieldOffset(0x73C)] public float Unk_73C;
    [FieldOffset(0x744)] public float Unk_744;
    [FieldOffset(0x748)] public float Unk_748;
    [FieldOffset(0x758)] public nint Unk_758;
    [FieldOffset(0x760)] public nint Unk_760;
    [FieldOffset(0x768)] public nint Unk_768;

    /// <summary>Points to a Gsv::GsvGizmoManager</summary>
    [FieldOffset(0x770)] public nint GsvGizmoManager;
    [FieldOffset(0x778)] public nint Unk_778;
    [FieldOffset(0x780)] public float Unk_780;
    [FieldOffset(0x784)] public float Unk_784;
    [FieldOffset(0x788)] public float Unk_788;
    [FieldOffset(0x78C)] public float Unk_78C;
    [FieldOffset(0x790)] public float Unk_790;
    [FieldOffset(0x794)] public float Unk_794;
    [FieldOffset(0x798)] public float Unk_798;
    [FieldOffset(0x79C)] public float Unk_79C;
    [FieldOffset(0x7A0)] public float Unk_7A0;
    [FieldOffset(0x7A4)] public float Unk_7A4;
    [FieldOffset(0x7A8)] public float Unk_7A8;
    [FieldOffset(0x7B0)] public ulong Unk_7B0;
    [FieldOffset(0x7B8)] public byte Unk_7B8;
    [FieldOffset(0x7B9)] public byte Unk_7B9;
    [FieldOffset(0x7BC)] public uint Unk_7BC;
}
