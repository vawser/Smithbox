using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSHkAiGraph. Coarse graph of a navmesh, used to search long paths.</summary>
[GameClass("CS::CSHkAiGraph", Vtable = 0x3AA8C88, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct CSHkAiGraph
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Section that the graph belongs to.</summary>
    [FieldOffset(0x8)]
    [Source("13DF2B0 stores its argument, the section that 13E3B70 makes the graph for")]
    public CSHkAiSection* Section;

    /// <summary>Graph as loaded from the navmesh file.</summary>
    [FieldOffset(0x10)]
    [Source("13DF2B0 stores it and gives it to the Havok instance")]
    public nint GraphData;

    /// <summary>
    /// The graph as Havok searches it.<br/>
    /// Points to a hkaiDirectedGraphInstance<br/>
    /// </summary>
    [FieldOffset(0x18)]
    [Source("13DF2B0 makes it")]
    public nint GraphInstance;
}
