using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSChrDrippingModule. Drips from the character's body</summary>
[GameClass("CS::CSChrDrippingModule", Vtable = 0x2A3C708, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrDrippingModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>SpEffectVfxParam row that gives the decals of the drips.</summary>
    [FieldOffset(0x10)]
    [Source("function 44DAD0 sets it, 44DAE0 looks SpEffectVfxParam's decal IDs up with it")]
    public int SpEffectVfxId;
}
