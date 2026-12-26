using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSDbgDistMeasureImp. Its size isn't known: the struct ends at the last field found. Debug tool that measures the distance from a point on the map</summary>
[GameClass("NS_SPRJ::CSDbgDistMeasureImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA7)]
public unsafe struct CSDbgDistMeasureImp
{
    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; copied to another object.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with 10h; set to Fh.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>True while a distance is measured</summary>
    [FieldOffset(0x80)]
    [Source("C1CFC0 sets it when a point was given, C1DFE0 clears it; debug text 距離測定モード")]
    public bool IsMeasuring;

    /// <summary>Point the distance is measured from</summary>
    [FieldOffset(0x90)]
    [Source("C1CFA0 stores the point asked for; C1CFC0 starts the measurement from it")]
    public Vector4 BasePoint;

    /// <summary>Distance between two marks, in metres</summary>
    [FieldOffset(0xA0)]
    [Source("C1D9F0 writes a distance at each multiple of it; debug text 距離表示間隔")]
    public float MarkInterval;

    /// <summary>True to write the distance at regular intervals</summary>
    [FieldOffset(0xA4)]
    [Source("C1D9F0 draws the marks only while it is set; debug text 一定間隔ごとに距離を表示するか")]
    public bool IsShowingMarks;

    /// <summary>True if the tool is on</summary>
    [FieldOffset(0xA5)]
    [Source("C1CFC0 does nothing while it is clear")]
    public bool IsEnabled;

    /// <summary>True until a new measurement has begun</summary>
    [FieldOffset(0xA6)]
    [Source("C1CFA0 sets it with the point; C1CFC0 clears it as it starts")]
    public bool IsStartRequested;
}
