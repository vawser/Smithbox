using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>HitMtrlConv. Its size isn't known: the struct ends at the last field found. Gives physics the replaced ground material</summary>
[GameClass("HitMtrlConv", Vtable = 0x2C232F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct HitMtrlConv
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The manager with the table</summary>
    [FieldOffset(0x8)]
    [Source("5669F0 reads RainMaterialIds of it")]
    public CSHitMtrlMan* HitMtrlMan;
}
