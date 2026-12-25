using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSChrDrippingModule. Drips from the character's body</summary>
[GameClass("CS::CSChrDrippingModule", Vtable = 0x3817350, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrDrippingModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>SpEffectVfxParam row that gives the decals of the drips.</summary>
    [FieldOffset(0x10)]
    [Source("88D980 looks the SpEffectVfxParam row up with it and reads decalId1 and decalId2")]
    public int SpEffectVfxId;
}
