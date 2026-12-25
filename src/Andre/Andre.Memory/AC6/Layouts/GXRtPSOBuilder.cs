using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXRT::GXRayTracingSystem points to at 0x48. It has no vtable, so the game doesn't tell its name. Builds the ray tracing pipeline and compiles hit groups while the game runs.</summary>
[GameClass("GXRT::GXRayTracingSystem+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct GXRtPSOBuilder
{
    [FieldOffset(0x0)]
    [Source("2499D10 allocates everything with it")]
    public nint Allocator;

    [FieldOffset(0x8)]
    [Source("249A150 and 249A3A0 hold it (293CF80) while they change the queue")]
    public DLPlainLightMutex QueueLock;

    /// <summary>Description of the pipeline without the hit groups that were compiled later.</summary>
    [FieldOffset(0x38)]
    [Source("2499D10 copies the first description it is given; every new pipeline starts from it")]
    public nint BasePipelineDescription;

    /// <summary>Description of the small pipeline that holds a single hit group.</summary>
    [FieldOffset(0x40)]
    [Source("2499D10 copies the second description; 265DFD0 starts from it to compile one hit group")]
    public nint HitGroupPipelineDescription;

    [FieldOffset(0x48)]
    [Source("2499D10 copies BasePipelineDescription; 249A3A0 adds each finished hit group and builds StateObject from it")]
    public nint PipelineDescription;

    [FieldOffset(0x50)]
    [Source("2499D10 keeps the one 22CD510 gives it")]
    public nint LocalRootSignature;

    [FieldOffset(0x58)]
    [Source("list allocator, 24996B0")]
    public nint HitGroupDescsAllocator;

    /// <summary>Descriptions of the hit groups that can be compiled.</summary>
    [FieldOffset(0x60)]
    [Source("2499D10 copies the hit group descriptions of 22CD510 into the list and prepares a compile for each")]
    public nint HitGroupDescsBegin;

    [FieldOffset(0x68)]
    [Source("2499D10 walks the list to it")]
    public nint HitGroupDescsEnd;

    [FieldOffset(0x70)]
    [Source("24996B0")]
    public nint HitGroupDescsCapacityEnd;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 28FEF50; tested for 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>The finished ray tracing pipeline.</summary>
    [FieldOffset(0x80)]
    [Source("2499D10 and 249A3A0 create it from PipelineDescription; 249A3A0 gives the old one to the delayed release")]
    public nint StateObject;

    [FieldOffset(0x88)]
    [Source("list allocator")]
    public nint HitGroupsAllocator;

    /// <summary>List of the hit groups with their compile state.</summary>
    [FieldOffset(0x90)]
    [Source("2499D10 adds the object it makes for each description")]
    public nint HitGroupsBegin;

    [FieldOffset(0x98)]
    [Source("2499D10 adds at the end")]
    public nint HitGroupsEnd;

    [FieldOffset(0xA0)]
    [Source("2499D10 grows the list when HitGroupsEnd reaches it")]
    public nint HitGroupsCapacityEnd;

    [FieldOffset(0xA8)]
    [Source("map allocator")]
    public nint HitGroupsByNameAllocator;

    /// <summary>Map from an export name to its hit group.</summary>
    [FieldOffset(0xB0)]
    [Source("2499D10 adds each hit group under its export names; 249A150 looks one up")]
    public nint HitGroupsByNameHead;

    [FieldOffset(0xB8)]
    [Source("set to 0 with the map, 24998B0")]
    public ulong HitGroupsByNameCount;

    [FieldOffset(0xC0)]
    [Source("list allocator")]
    public nint QueuedHitGroupsAllocator;

    /// <summary>Hit groups waiting to be compiled.</summary>
    [FieldOffset(0xC8)]
    [Source("249A150 adds a hit group that is needed; 249A3A0 compiles them all and empties the list")]
    public nint QueuedHitGroupsBegin;

    [FieldOffset(0xD0)]
    [Source("249A150 adds at the end")]
    public nint QueuedHitGroupsEnd;

    [FieldOffset(0xD8)]
    [Source("249A150 grows the list when QueuedHitGroupsEnd reaches it")]
    public nint QueuedHitGroupsCapacityEnd;
}
