using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSLODBillboardTexProjectionOperator</summary>
[GameClass("GXSR::GXSLODBillboardTexProjectionOperator", Vtable = 0x305C778, Size = 0x1E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1E0)]
public unsafe struct GXSLODBillboardTexProjectionOperator
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded GXSR::GXSLODItem, whose own fields aren't traced</summary>
    [FieldOffset(0x10)]
    public nint GXSLODItem;

    [FieldOffset(0x68)]
    [Source("list allocator")]
    public nint ViewportsAllocator;

    /// <summary>List of the viewports, one per capture.</summary>
    [FieldOffset(0x70)]
    [Source("1C75B10 adds a viewport of 18h bytes with depth 0 to 1 for each tile")]
    public nint ViewportsBegin;

    [FieldOffset(0x78)]
    [Source("1C76660 adds at the end")]
    public nint ViewportsEnd;

    [FieldOffset(0x80)]
    [Source("1C76660 grows the list when ViewportsEnd reaches it")]
    public nint ViewportsCapacityEnd;

    [FieldOffset(0x88)]
    [Source("list allocator")]
    public nint RotationsAllocator;

    /// <summary>List of one matrix per capture.</summary>
    [FieldOffset(0x90)]
    [Source("1C75B10 turns each capture angle into a matrix and adds it")]
    public nint RotationsBegin;

    [FieldOffset(0x98)]
    [Source("1C75B10 adds at the end")]
    public nint RotationsEnd;

    [FieldOffset(0xA0)]
    [Source("1C75B10 grows the list when RotationsEnd reaches it")]
    public nint RotationsCapacityEnd;

    [FieldOffset(0xA8)]
    public GXSLODBillboardResource* GXSLODBillboardResource;

    [FieldOffset(0xF0)]
    public GXSLODBillboardResource* GXSLODBillboardResource_F0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 1B6B030.</summary>
    [FieldOffset(0x100)]
    public ulong Unk_100;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x108)]
    public ulong Unk_108;

    /// <summary>Billboard textures being made.</summary>
    [FieldOffset(0x160)]
    [Source("first argument of 1C75AB0; 1C75B10 reads its layout")]
    public GXSLODBillboardResource* TargetResource;

    /// <summary>Second set of billboard textures.</summary>
    [FieldOffset(0x168)]
    [Source("second argument of 1C75AB0; 1C762B0 copies it to F8")]
    public GXSLODBillboardResource* SecondResource;

    /// <summary>Not named yet. Seen: passed as rcx to 1C73580; passed as rcx to 1C733E0; passed as rcx to 1C73570.</summary>
    [FieldOffset(0x170)]
    public ulong Unk_170;

    /// <summary>Half the size of the model as seen in one capture.</summary>
    [FieldOffset(0x190)]
    [Source("1C75EF0 takes the largest extent of the turned bounds and halves it, then multiplies it by the tile count")]
    public Vector2 HalfSize;

    /// <summary>Current size of the capture targets in pixels.</summary>
    [FieldOffset(0x198)]
    [Source("1C757A0 compares it with the wanted size and rebuilds the item projector's targets when it differs")]
    public fixed int TargetSize[2];

    /// <summary>Current size of the final texture targets in pixels.</summary>
    [FieldOffset(0x1A0)]
    [Source("1C757A0 compares it and rebuilds the texture updater's targets when it differs")]
    public fixed int UpdaterTargetSize[2];

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to BC0ED0.</summary>
    [FieldOffset(0x1C0)]
    public ulong Unk_1C0;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;
}
