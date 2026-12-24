using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldSceneDrawParamManagerImp</summary>
[GameClass("CS::CSWorldSceneDrawParamManagerImp", Vtable = 0x2B5A4A0, Size = 0x2F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F8)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public CSFD4SceneDrawParam CSFD4SceneDrawParam;

    [FieldOffset(0x2C8)]
    public uint Unk_2C8;

    [FieldOffset(0x2CC)]
    public uint Unk_2CC;

    [FieldOffset(0x2D0)]
    public ulong Unk_2D0;

    [FieldOffset(0x2D8)]
    public uint Unk_2D8;

    [FieldOffset(0x2DC)]
    public ulong Unk_2DC;

    [FieldOffset(0x2E4)]
    public byte Unk_2E4;

    [FieldOffset(0x2E5)]
    public byte Unk_2E5;

    [FieldOffset(0x2E6)]
    public byte Unk_2E6;

    [FieldOffset(0x2E8)]
    public uint Unk_2E8;

    [FieldOffset(0x2EC)]
    public float Unk_2EC;
}
