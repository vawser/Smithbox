using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldSceneDrawParamManagerImp</summary>
[GameClass("CS::CSWorldSceneDrawParamManagerImp", Vtable = 0x2C81B88, Size = 0x340)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x340)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public CSFD4SceneDrawParam CSFD4SceneDrawParam;
    [FieldOffset(0x308)] public ulong Unk_308;
    [FieldOffset(0x310)] public uint Unk_310;
    [FieldOffset(0x314)] public uint Unk_314;
    [FieldOffset(0x318)] public uint Unk_318;
    [FieldOffset(0x31C)] public byte Unk_31C;
    [FieldOffset(0x31D)] public byte Unk_31D;
    [FieldOffset(0x31E)] public byte Unk_31E;
    [FieldOffset(0x320)] public uint Unk_320;
    [FieldOffset(0x324)] public float Unk_324;
    [FieldOffset(0x328)] public uint Unk_328;
}
