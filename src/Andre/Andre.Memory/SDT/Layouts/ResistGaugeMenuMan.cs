using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::ResistGaugeMenuManImpl. Gauges of the status build-up shown on the HUD</summary>
[GameClass("NS_SPRJ::ResistGaugeMenuManImpl", Vtable = 0x29F0AD0, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct ResistGaugeMenuMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First gauge that is shown; the gauges are linked</summary>
    [FieldOffset(0x8)]
    [Source("8BAB60 looks through the list by status and adds a new gauge at the end")]
    public ResistGauge* ActiveGauges;

    /// <summary>First unused gauge</summary>
    [FieldOffset(0x10)]
    [Source("8BAB60 takes a new gauge from it, 8BA7F0 gives all back")]
    public ResistGauge* FreeGauges;

    /// <summary>Memory of all gauges</summary>
    [FieldOffset(0x18)]
    [Source("allocated in the constructor 8B9C90 and freed in the destructor 8B9D30")]
    public nint GaugePool;
}
