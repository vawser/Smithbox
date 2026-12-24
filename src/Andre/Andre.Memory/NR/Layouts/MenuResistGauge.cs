using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuResistGauge. Its size isn't known: the struct ends at the last field found. Gauges of the status build-up shown on the HUD</summary>
[GameClass("CS::MenuResistGauge", Vtable = 0x2C3B980)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct MenuResistGauge
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First gauge that is shown, a linked list</summary>
    [FieldOffset(0x8)]
    [Source("the destructor puts its entries back into FreeGauges (7E09E0)")]
    public nint ActiveGauges;

    /// <summary>First unused gauge, a linked list</summary>
    [FieldOffset(0x10)]
    [Source("the constructor links all 7 entries of 0x28 bytes here (7E0930)")]
    public nint FreeGauges;

    /// <summary>Memory of all gauges</summary>
    [FieldOffset(0x18)]
    [Source("0x118 bytes allocated in the constructor (7E098D), freed in the destructor")]
    public nint GaugePool;
}
