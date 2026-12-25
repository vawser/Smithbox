using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSLODBillboardTexProjectionOperator. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSLODBillboardTexProjectionOperator")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1D0)]
public unsafe struct GXSLODBillboardTexProjectionOperator
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x68)]
    [Source("list allocator")]
    public nint ViewportsAllocator;

    /// <summary>List of the viewports, one per capture.</summary>
    [FieldOffset(0x70)]
    [Source("25537A0 adds a viewport of 18h bytes with depth 0 to 1 for each tile")]
    public nint ViewportsBegin;

    [FieldOffset(0x78)]
    [Source("2554330 adds at the end")]
    public nint ViewportsEnd;

    [FieldOffset(0x80)]
    [Source("2554330 grows the list when ViewportsEnd reaches it")]
    public nint ViewportsCapacityEnd;

    [FieldOffset(0x88)]
    [Source("list allocator")]
    public nint RotationsAllocator;

    /// <summary>List of one matrix per capture.</summary>
    [FieldOffset(0x90)]
    [Source("25537A0 turns each capture angle into a matrix and adds it")]
    public nint RotationsBegin;

    [FieldOffset(0x98)]
    [Source("25537A0 adds at the end")]
    public nint RotationsEnd;

    [FieldOffset(0xA0)]
    [Source("25537A0 grows the list when RotationsEnd reaches it")]
    public nint RotationsCapacityEnd;

    [FieldOffset(0xA8)]
    public GXSLODBillboardResource* GXSLODBillboardResource;

    [FieldOffset(0xF0)]
    public GXSLODBillboardResource* GXSLODBillboardResource_F0;

    [FieldOffset(0xF8)]
    public GXSLODBillboardResource* GXSLODBillboardResource_F8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 25292F0.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Billboard textures being made.</summary>
    [FieldOffset(0x160)]
    [Source("first argument of 25536A0; 25537A0 reads its layout")]
    public GXSLODBillboardResource* TargetResource;

    /// <summary>Second set of billboard textures.</summary>
    [FieldOffset(0x168)]
    [Source("second argument of 25536A0; 2553F80 copies it to F8")]
    public GXSLODBillboardResource* SecondResource;

    [FieldOffset(0x170)]
    [Source("25535B0 stores the projector of the data maker; 2552DC0 changes the size of its targets")]
    public GXSLODItemProjector* ItemProjector;

    /// <summary>Half the size of the model as seen in one capture.</summary>
    [FieldOffset(0x190)]
    [Source("2553B70 takes the largest width or height of the bounds over all turned views and halves it")]
    public Vector2 HalfSize;

    /// <summary>Current size of the capture targets in pixels.</summary>
    [FieldOffset(0x198)]
    [Source("2552DC0 compares it with the wanted size and rebuilds the item projector's targets when it differs")]
    public fixed int TargetSize[2];

    /// <summary>Current size of the final texture targets in pixels.</summary>
    [FieldOffset(0x1A0)]
    [Source("2552DC0 compares it and rebuilds the texture updater's targets when it differs")]
    public fixed int UpdaterTargetSize[2];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;
}
