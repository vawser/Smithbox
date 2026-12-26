using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgHeatMapSetting. Colours a heat map is drawn with, for development</summary>
[GameClass("NS_SPRJ::CSDbgHeatMapSetting", Vtable = 0x2BB0DE8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSDbgHeatMapSetting
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of the memory at GradesBegin</summary>
    [FieldOffset(0x8)]
    [Source("113D0E0 lists them as grades with a colour in the debug menu, 113DDB0 picks one by its number at 14")]
    public nint GradesAllocator;

    /// <summary>The grades, 18 bytes each (hex): the colour first, the radius at 10 and the number of hits it starts from at 14</summary>
    [FieldOffset(0x10)]
    [Source("113D0E0 lists them as grades with a colour in the debug menu, 113DDB0 picks one by its number at 14")]
    public nint GradesBegin;

    /// <summary>End of the used entries at GradesBegin</summary>
    [FieldOffset(0x18)]
    [Source("113D0E0 lists them as grades with a colour in the debug menu, 113DDB0 picks one by its number at 14")]
    public nint GradesEnd;

    /// <summary>End of the memory at GradesBegin</summary>
    [FieldOffset(0x20)]
    [Source("113D0E0 lists them as grades with a colour in the debug menu, 113DDB0 picks one by its number at 14")]
    public nint GradesCapacityEnd;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 178690.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: compared with 8; set to 7.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Number of hits that are drawn as one metre</summary>
    [FieldOffset(0x58)]
    [Source("113DDB0 divides 1 by it for the length of a line; debug menu text Point per Meter in 113D0E0; set to 100")]
    public int PointsPerMeter;
}
