using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What GXRT::GXRayTracingSystem points to at 0x48. It has no vtable, so the game doesn't tell its name. Builds the ray tracing pipeline and compiles hit groups while the game runs.</summary>
[GameClass("GXRT::GXRayTracingSystem+48", Size = 0xE0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct GXRtPSOBuilder
{
    [FieldOffset(0x0)]
    [Source("1E07FC0 allocates everything with it")]
    public nint Allocator;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x8)]
    public nint DLNonCopyable;

    /// <summary>Description of the pipeline without the hit groups that were compiled later.</summary>
    [FieldOffset(0x38)]
    [Source("1E07FC0 copies the first description it is given; every new pipeline starts from it")]
    public nint BasePipelineDescription;

    /// <summary>Description of the small pipeline that holds a single hit group.</summary>
    [FieldOffset(0x40)]
    [Source("1E07FC0 copies the second description; 1E7E400 starts from it to compile one hit group")]
    public nint HitGroupPipelineDescription;

    [FieldOffset(0x48)]
    [Source("1E07FC0 copies BasePipelineDescription; 1E08B20 adds each finished hit group and builds StateObject from it")]
    public nint PipelineDescription;

    [FieldOffset(0x50)]
    [Source("1E07FC0 keeps the one 1C1A960 gives it")]
    public nint LocalRootSignature;

    [FieldOffset(0x58)]
    [Source("list allocator, 1E07100")]
    public nint HitGroupDescsAllocator;

    /// <summary>Descriptions of the hit groups that can be compiled.</summary>
    [FieldOffset(0x60)]
    [Source("1E07FC0 copies the hit group descriptions of 1C1A960 into the list and prepares a compile for each")]
    public nint HitGroupDescsBegin;

    [FieldOffset(0x68)]
    [Source("1E07FC0 walks the list to it")]
    public nint HitGroupDescsEnd;

    [FieldOffset(0x70)]
    [Source("1E07100")]
    public nint HitGroupDescsCapacityEnd;

    /// <summary>Not named yet. Seen: passed as rcx to 215CDB0; passed as rcx to 212CF50; tested for 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>The finished ray tracing pipeline.</summary>
    [FieldOffset(0x80)]
    [Source("1E07FC0 and 1E08B20 create it from PipelineDescription; 1E08B20 gives the old one to the delayed release")]
    public nint StateObject;

    [FieldOffset(0x88)]
    [Source("list allocator")]
    public nint HitGroupsAllocator;

    /// <summary>List of the hit groups with their compile state.</summary>
    [FieldOffset(0x90)]
    [Source("1E07FC0 adds the object it makes for each description")]
    public nint HitGroupsBegin;

    [FieldOffset(0x98)]
    [Source("1E07FC0 adds at the end")]
    public nint HitGroupsEnd;

    [FieldOffset(0xA0)]
    [Source("1E07FC0 grows the list when HitGroupsEnd reaches it")]
    public nint HitGroupsCapacityEnd;

    [FieldOffset(0xA8)]
    [Source("map allocator")]
    public nint HitGroupsByNameAllocator;

    /// <summary>Map from an export name to its hit group.</summary>
    [FieldOffset(0xB0)]
    [Source("1E07FC0 adds each hit group under its export names; 1E08900 looks one up")]
    public nint HitGroupsByNameHead;

    [FieldOffset(0xB8)]
    [Source("set to 0 with the map, 1E07CB0")]
    public ulong HitGroupsByNameCount;

    [FieldOffset(0xC0)]
    [Source("list allocator")]
    public nint QueuedHitGroupsAllocator;

    /// <summary>Hit groups waiting to be compiled.</summary>
    [FieldOffset(0xC8)]
    [Source("1E08900 adds a hit group that is needed; 1E08B20 compiles them all and empties the list")]
    public nint QueuedHitGroupsBegin;

    [FieldOffset(0xD0)]
    [Source("1E08900 adds at the end")]
    public nint QueuedHitGroupsEnd;

    [FieldOffset(0xD8)]
    [Source("1E08900 grows the list when QueuedHitGroupsEnd reaches it")]
    public nint QueuedHitGroupsCapacityEnd;
}
