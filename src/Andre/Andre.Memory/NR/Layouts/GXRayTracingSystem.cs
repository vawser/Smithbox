using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXRT::GXRayTracingSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRT::GXRayTracingSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct GXRayTracingSystem
{
    /// <summary>Not named yet. Seen: compared with 0; shr 8; tested for 0.</summary>
    [FieldOffset(0x8)]
    public ushort Unk_8;

    [FieldOffset(0x10)]
    public GXShaderContainer* GXShaderContainer;

    /// <summary>Not named yet. Seen: set to the result of 1E01A60; passed as rcx to 1E01B80; tested for 0.</summary>
    [FieldOffset(0x18)]
    public nint Unk_18;

    [FieldOffset(0x20)]
    [Source("1C1A960 puts it in a GXState_GlobalRootSignature")]
    public nint GlobalRootSignature;

    [FieldOffset(0x28)]
    [Source("1C1A960 puts it in a GXState_LocalRootSignature")]
    public nint LocalRootSignature0;

    [FieldOffset(0x30)]
    [Source("1C1AC38 creates it as the second local root signature")]
    public nint LocalRootSignature1;

    [FieldOffset(0x38)]
    [Source("1C1AD3E creates it as the third local root signature")]
    public nint LocalRootSignature2;

    /// <summary>Not named yet. Seen: passed as rcx to 215CDB0; passed as rcx to 212CF50; tested for 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: passed as rcx to 215CDB0; passed as rcx to 1E07A00; passed as rcx to 1E08900.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;

    /// <summary>Work memory for building acceleration structures.</summary>
    [FieldOffset(0x50)]
    [Source("1C1A1E0 creates \"RaytracingScratchBuffer\"")]
    public nint ScratchBuffer;

    /// <summary>Size of ScratchBuffer in bytes.</summary>
    [FieldOffset(0x58)]
    [Source("1C1A1E0 replaces ScratchBuffer when more is needed and stores the size in 1C1A310")]
    public ulong ScratchBufferSize;

    [FieldOffset(0x60)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint ScratchBufferLock;

    [FieldOffset(0x90)]
    [Source("set at the end of 1C1A3E0")]
    public bool IsInitialized;

    [FieldOffset(0x91)]
    [Source("1C19D80 sets it after building the pipeline")]
    public bool IsPipelineCreated;

    /// <summary>Allocator of the parts of the ray tracing pipeline description.</summary>
    [FieldOffset(0xC8)]
    [Source("1DFFAC0 stores it; 1E003A0 allocates a part from it")]
    public nint PipelineAllocator;

    [FieldOffset(0xD0)]
    [Source("list allocator, 1DFFAC0")]
    public nint PipelinePartsAllocator;

    /// <summary>List of the parts of the pipeline description: shaders, hit groups, root signatures and settings.</summary>
    [FieldOffset(0xD8)]
    [Source("1E003A0 adds each part made to the list")]
    public nint PipelinePartsBegin;

    [FieldOffset(0xE0)]
    [Source("1E003A0 adds at the end")]
    public nint PipelinePartsEnd;

    [FieldOffset(0xE8)]
    [Source("1E003A0 grows the list when PipelinePartsEnd reaches it")]
    public nint PipelinePartsCapacityEnd;

    /// <summary>Part with the payload and attribute sizes.</summary>
    [FieldOffset(0x100)]
    [Source("1C1A960 makes it once as GXState_RaytracingShaderConfig and sets its sizes")]
    public nint ShaderConfigPart;

    /// <summary>Part with the greatest recursion depth.</summary>
    [FieldOffset(0x108)]
    [Source("1E003A0 makes it once and sets the recursion depth")]
    public nint PipelineConfigPart;

    /// <summary>Spreads the updates of the models over the frames.</summary>
    [FieldOffset(0x110)]
    [Source("1C74610 raises it and keeps the result in the model item, which adds it to the frame number to choose its update frame")]
    public uint NextModelNumber;

    [FieldOffset(0x118)]
    [Source("1C1C180 builds a top level acceleration structure in it with one instance of DefaultModelBuffer")]
    public nint DefaultSceneBuffer;

    /// <summary>Acceleration structure of a small ball.</summary>
    [FieldOffset(0x120)]
    [Source("1C1C180 builds a bottom level acceleration structure in it from 12 vertices and 60 indices")]
    public nint DefaultModelBuffer;

    [FieldOffset(0x128)]
    [Source("1C1C180 creates it as the shader view of DefaultSceneBuffer")]
    public nint DefaultSceneView;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x130)]
    public byte Unk_130;

    /// <summary>Whether models may be updated only every few frames.</summary>
    [FieldOffset(0x131)]
    [Source("1C75CA0 only considers the interval of 3 frames when it is set")]
    public bool AllowsReducedUpdates;

    [FieldOffset(0x138)]
    [Source("vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced")]
    public nint ModelDataLock;

    [FieldOffset(0x168)]
    [Source("list allocator")]
    public nint ModelDataAllocator;

    /// <summary>Ray tracing data of the loaded models.</summary>
    [FieldOffset(0x170)]
    [Source("1C197B0 and 1C1A6F0 walk the list from it")]
    public nint ModelDataBegin;

    [FieldOffset(0x178)]
    [Source("1C1A6F0 adds at the end")]
    public nint ModelDataEnd;

    [FieldOffset(0x180)]
    [Source("1C1A6F0 grows the list when ModelDataEnd reaches it")]
    public nint ModelDataCapacityEnd;

    /// <summary>Debug: ray tracing ignores the transparent parts of materials.</summary>
    [FieldOffset(0x188)]
    [Source("1C73C50 picks the \"HitGroup_%s_[%s]_[A]\" variant only while it is 0")]
    public bool DisableAlphaHitGroups;

    /// <summary>Debug: updates every model each frame.</summary>
    [FieldOffset(0x18C)]
    [Source("1C75CA0 skips all update intervals when it is set")]
    public bool ForceFullUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x18D)]
    [Source("1C75CA0 then uses the interval of 31 frames for every model")]
    public bool ForceSlowUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x18E)]
    [Source("1C75CA0 then uses the interval of 3 frames")]
    public bool ForceReducedUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x18F)]
    [Source("1C75CA0 skips the interval of 3 frames when it is set")]
    public bool DisableReducedUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x190)]
    [Source("1C75CA0 then builds the acceleration structure anew in place of updating it")]
    public bool ForceRebuild;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x191)]
    [Source("1C75CA0 then does not ask for a rebuild after a number of updates")]
    public bool DisablePeriodicRebuild;

    /// <summary>Acceleration structure builds so far this frame, for three kinds of build.</summary>
    [FieldOffset(0x19C)]
    [Source("1C19CE0 adds to the counter of the kind it is given; callers 1C75CA0, 1E0ABD0 and 1E09AD0 pass 0, 1 and 2")]
    public fixed int BuildCounts[3];

    /// <summary>Acceleration structure builds of the last frame.</summary>
    [FieldOffset(0x1A8)]
    [Source("1C1A550 copies BuildCounts here and clears it every frame")]
    public fixed int LastBuildCounts[3];

    /// <summary>Whether the build counters are kept.</summary>
    [FieldOffset(0x1B4)]
    [Source("1C19CE0 and 1C1A550 do nothing when it is 0")]
    public bool CountsBuilds;

    /// <summary>Number of free ids, 8 at most, under which the graphics card signals that the update of a ray tracing world is done.</summary>
    [FieldOffset(0x1E0)]
    [Source("1C1A620 takes an id and lowers it; 1C1A6B0 gives one back; 1C64520 signals the end of a world update under such an id")]
    public ulong FreeSignalIdCount;

    /// <summary>Debug: menu of the ray tracing system.</summary>
    [FieldOffset(0x1E8)]
    [Source("1C19B00 adds a \"World\" entry to it for each new world")]
    public nint DebugMenu;

    [FieldOffset(0x1F0)]
    [Source("1C19B00 grows the world list from it")]
    public nint WorldAllocator;

    /// <summary>List of the ray tracing worlds.</summary>
    [FieldOffset(0x1F8)]
    [Source("1C19B00 adds each new world")]
    public nint WorldsBegin;

    [FieldOffset(0x200)]
    [Source("1C19B00 adds at the end")]
    public nint WorldsEnd;

    [FieldOffset(0x208)]
    [Source("1C19B00 grows the list when WorldsEnd reaches it")]
    public nint WorldsCapacityEnd;

    [FieldOffset(0x210)]
    [Source("map allocator, 1C19270")]
    public nint WorldMenusAllocator;

    /// <summary>Map from a world to its debug menu.</summary>
    [FieldOffset(0x218)]
    [Source("1C19B00 adds the debug menu of each world")]
    public nint WorldMenusHead;

    [FieldOffset(0x220)]
    [Source("1C19E40 sets it to 0 with the map")]
    public ulong WorldMenuCount;
}
