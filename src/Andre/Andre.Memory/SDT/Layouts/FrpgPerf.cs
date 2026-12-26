using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FrpgPerf. Stopwatch for a part of the frame</summary>
[GameClass("NS_SPRJ::FrpgPerf", Vtable = 0x2A09CA8, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct FrpgPerf
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Time measured in all, in timer ticks</summary>
    [FieldOffset(0x8)]
    [Source("96B160 subtracts CurrentTicks from it at the start and 96B180 clears it")]
    public long TotalTicks;

    /// <summary>Time added during the running measurement, in timer ticks</summary>
    [FieldOffset(0x18)]
    [Source("96B160 clears it at the start; 96B3A0 adds time to it only while the measurement runs")]
    public long CurrentTicks;

    /// <summary>Number of measurements</summary>
    [FieldOffset(0x20)]
    [Source("96B300 raises it at each end of a measurement")]
    public int CallCount;

    /// <summary>Number of measurements that are running; not 0 between begin and end</summary>
    [FieldOffset(0x24)]
    [Source("96B160 raises it, 96B300 lowers it; assertion text IsBegin() in 96B180")]
    public int BeginDepth;
}
