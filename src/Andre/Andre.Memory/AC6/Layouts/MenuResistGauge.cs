using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MenuResistGauge. Gauges of the status build-up shown on the HUD</summary>
[GameClass("CS::MenuResistGauge", Vtable = 0x38FEB28, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct MenuResistGauge
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First gauge that is shown, a linked list</summary>
    [FieldOffset(0x8)]
    [Source("D20970 moves every entry of this list to FreeGauges before it frees the pool")]
    public nint ActiveGauges;

    /// <summary>First unused gauge, a linked list</summary>
    [FieldOffset(0x10)]
    [Source("D208F0 links the four entries of GaugePool here, D20970")]
    public nint FreeGauges;

    /// <summary>Memory of all gauges</summary>
    [FieldOffset(0x18)]
    [Source("allocated in the constructor and freed in the destructor")]
    public nint GaugePool;
}
