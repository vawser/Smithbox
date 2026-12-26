using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSSpEffectAccumulateFire. What one SpEffect does with an accumulator gauge of the character it is on</summary>
[GameClass("NS_SPRJ::CSSpEffectAccumulateFire", Vtable = 0x2A71EF8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SpEffectGaugeInput
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Character whose gauge is filled</summary>
    [FieldOffset(0x8)]
    [Source("B27390 stores its second argument; B27480 takes the gauges from this character")]
    public ChrIns* Character;

    /// <summary>Character that gave the effect</summary>
    [FieldOffset(0x10)]
    [Source("B27390 stores its third argument, the giver of the effect (9F8320)")]
    public ChrIns* Applier;

    /// <summary>SpEffectParam.accumuOverVal: fires the "over" effect once the gauge reaches this, -1 for none</summary>
    [FieldOffset(0x18)]
    [Source("B27390 reads SpEffectParam; B27480 fires OverSpEffectId once the gauge reaches it")]
    public int OverValue;

    /// <summary>SpEffect applied when the gauge goes over, -1 for none</summary>
    [FieldOffset(0x1C)]
    [Source("B27480 hands it to the gauges")]
    public int OverSpEffectId;

    /// <summary>SpEffectParam.accumuUnderVal: fires the "under" effect while the gauge is lower, -1 for none</summary>
    [FieldOffset(0x20)]
    [Source("B27480 fires UnderSpEffectId when the gauge is below it")]
    public int UnderValue;

    /// <summary>SpEffect applied when the gauge is below, -1 for none</summary>
    [FieldOffset(0x24)]
    [Source("B27480 hands it to the gauges")]
    public int UnderSpEffectId;

    /// <summary>Which gauge the effect fills: 0 to 9 for state info 305 to 314</summary>
    [FieldOffset(0x28)]
    [Source("B27390 stores state info minus 305")]
    public int GaugeIndex;
}
