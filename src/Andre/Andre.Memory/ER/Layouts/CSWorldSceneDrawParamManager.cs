using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldSceneDrawParamManagerImp</summary>
[GameClass("CS::CSWorldSceneDrawParamManagerImp", Vtable = 0x2B5A4A0, Size = 0x2F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F8)]
public unsafe struct CSWorldSceneDrawParamManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x40)] public CSFD4SceneDrawParam CSFD4SceneDrawParam;
}
