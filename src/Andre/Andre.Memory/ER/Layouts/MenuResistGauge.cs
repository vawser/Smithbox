using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuResistGauge. Its size isn't known: the struct ends at the last field found. Gauges of the status build-up shown on the HUD</summary>
[GameClass("CS::MenuResistGauge", Vtable = 0x2AA3420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct MenuResistGauge
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First gauge that is shown, a linked list</summary>
    [FieldOffset(0x8)]
    [Source("list the HUD reads; all entries go back to FreeGauges (77BA60)")]
    public nint ActiveGauges;

    /// <summary>First unused gauge, a linked list</summary>
    [FieldOffset(0x10)]
    [Source("receives the entries of ActiveGauges (77BA60)")]
    public nint FreeGauges;

    /// <summary>Memory of all gauges</summary>
    [FieldOffset(0x18)]
    [Source("allocated in the constructor and freed in the destructor")]
    public nint GaugePool;
}
