using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSWorldSceneDrawParamManagerImp</summary>
[GameClass("NS_SPRJ::CSWorldSceneDrawParamManagerImp", Vtable = 0x29442A0, Size = 0x1D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D8)]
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

    /// <summary>vtable of an embedded NS_SPRJ::SprjFD4SceneDrawParam, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint SceneDrawParam;

    [FieldOffset(0x1D0)]
    public float Unk_1D0;
}
