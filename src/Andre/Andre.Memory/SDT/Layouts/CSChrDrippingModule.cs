using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSChrDrippingModule. Drips from the character's body</summary>
[GameClass("NS_SPRJ::CSChrDrippingModule", Vtable = 0x2A81CD0, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSChrDrippingModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>SpEffectVfxParam row to take over in the next update; -1 none.</summary>
    [FieldOffset(0x10)]
    [Source("B96FC0 stores it; B96FD0 reads the row and sets -1")]
    public int RequestedVfxId;

    /// <summary>SpEffectVfxParam row that gives the decals.</summary>
    [FieldOffset(0x14)]
    [Source("debug text \"Special effect VFX id\" (B96E80)")]
    public int SpEffectVfxId;

    /// <summary>First decal of the drips.</summary>
    [FieldOffset(0x18)]
    [Source("B96FD0 reads SpEffectVfxParam.decalId1")]
    public int DecalId1;

    /// <summary>Second decal of the drips.</summary>
    [FieldOffset(0x1C)]
    [Source("B96FD0 reads SpEffectVfxParam.decalId2")]
    public int DecalId2;
}
