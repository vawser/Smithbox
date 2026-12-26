using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SoloParamRepositoryImp</summary>
[GameClass("NS_SPRJ::SoloParamRepositoryImp", Vtable = 0x2B9AB48, Size = 0x26C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x26C8)]
public unsafe struct SoloParamRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded params: one slot for each kind of param, with a count and the files loaded for it.</summary>
    [FieldOffset(0x70)]
    [Source("10CE1D0 adds a file to one of 136 slots of 72 bytes: a count and up to 8 pointers; 10CE250 takes it out; 10BF630 looks a row up in slot 3")]
    public fixed byte ParamSlots[9792];

    /// <summary>Which weapon each weapon was reinforced from.</summary>
    [FieldOffset(0x26B0)]
    [Source("vtable of an embedded NS_SPRJ::CSWepReinforceTree, whose own fields aren't traced")]
    public nint WeaponReinforceTree;
}
