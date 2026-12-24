using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SoloParamRepositoryImp</summary>
[GameClass("NS_SPRJ::SoloParamRepositoryImp", Vtable = 0x2B9AB48, Size = 0x26C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x26C8)]
public unsafe struct SoloParamRepository
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded NS_SPRJ::CSWepReinforceTree, whose own fields aren't traced</summary>
    [FieldOffset(0x26B0)]
    public nint WepReinforceTree;
}
