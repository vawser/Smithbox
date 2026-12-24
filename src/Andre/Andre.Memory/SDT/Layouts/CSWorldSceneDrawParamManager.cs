using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSWorldSceneDrawParamManagerImp</summary>
[GameClass("NS_SPRJ::CSWorldSceneDrawParamManagerImp", Vtable = 0x2B42A28, Size = 0x238)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x238)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public SprjFD4SceneDrawParam SceneDrawParam;

    [FieldOffset(0x230)]
    public float Unk_230;
}
