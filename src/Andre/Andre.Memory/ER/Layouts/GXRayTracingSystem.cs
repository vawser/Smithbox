using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXRT::GXRayTracingSystem</summary>
[GameClass("GXRT::GXRayTracingSystem", Vtable = 0x2F16288, Size = 0x208)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct GXRayTracingSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0; set to 1.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public GXShaderContainer* GXShaderContainer;

    /// <summary>Not named yet. Seen: set to the result of 1BE71C0; passed as rcx to 1BE7880; passed as rcx to 1BE7330.</summary>
    [FieldOffset(0x18)]
    public GXRayTracingSystem_18* Unk_18;

    [FieldOffset(0x20)]
    [Source("1A3E1C0 puts it in a GXState_GlobalRootSignature")]
    public nint GlobalRootSignature;

    [FieldOffset(0x28)]
    [Source("1A3E1C0 puts it in a GXState_LocalRootSignature")]
    public nint LocalRootSignature0;

    [FieldOffset(0x30)]
    [Source("1A3E1C0 puts it in a GXState_LocalRootSignature")]
    public nint LocalRootSignature1;

    [FieldOffset(0x38)]
    [Source("1A3E1C0 puts it in a GXState_LocalRootSignature")]
    public nint LocalRootSignature2;

    /// <summary>Not named yet. Seen: passed as rcx to 1EC9340; passed as rcx to 1E9CF20; tested for 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to a new object of E0h bytes; passed as rcx to 1EC9340; passed as rcx to 1BEE0C0.</summary>
    [FieldOffset(0x48)]
    public GXRtPSOBuilder* Unk_48;

    /// <summary>Work memory for building acceleration structures.</summary>
    [FieldOffset(0x50)]
    [Source("1A3D9C0 creates \"RaytracingScratchBuffer\"")]
    public nint ScratchBuffer;

    /// <summary>Size of ScratchBuffer in bytes.</summary>
    [FieldOffset(0x58)]
    [Source("1A3D9C0 grows it")]
    public ulong ScratchBufferSize;

    [FieldOffset(0x60)]
    [Source("held by 1A3D9C0")]
    public DLPlainLightMutex ScratchBufferLock;

    [FieldOffset(0x90)]
    [Source("set at the end of 1A3DB80")]
    public bool IsInitialized;

    [FieldOffset(0x91)]
    [Source("1A3D330 sets it after building the pipeline")]
    public bool IsPipelineCreated;

    /// <summary>Constant buffer with the values of one mesh for its hit shaders.</summary>
    [FieldOffset(0x98)]
    [Source("1A3DB80 makes it with 20h bytes; 1AC2340 fills it for each mesh and puts its address in the mesh's shader record")]
    public nint HitGroupConstantBuffer;

    /// <summary>Constant buffer of the compute shader that writes the moved vertices for ray tracing.</summary>
    [FieldOffset(0xC8)]
    [Source("1A3DB80 makes it with 90h bytes; 1AC3420 fills it with vertex count and matrix before each compute dispatch")]
    public nint VertexTransformConstantBuffer;

    /// <summary>Allocator of the parts of the ray tracing pipeline description.</summary>
    [FieldOffset(0xD8)]
    [Source("1BE5270 stores it; 1BE4940 and 1BE4A20 allocate the parts from it")]
    public nint PipelineAllocator;

    [FieldOffset(0xE0)]
    [Source("list allocator, 1BE5270")]
    public nint PipelinePartsAllocator;

    /// <summary>List of the parts of the pipeline description: shaders, hit groups, root signatures and settings.</summary>
    [FieldOffset(0xE8)]
    [Source("1BE4A20, 1A3B990 and others add each GXState part made to the list")]
    public nint PipelinePartsBegin;

    [FieldOffset(0xF0)]
    [Source("1A3B990 adds at the end")]
    public nint PipelinePartsEnd;

    [FieldOffset(0xF8)]
    [Source("1A3B990 grows the list when PipelinePartsEnd reaches it")]
    public nint PipelinePartsCapacityEnd;

    /// <summary>Part with the payload and attribute sizes.</summary>
    [FieldOffset(0x110)]
    [Source("1BE5A60 makes it once as GXState_RaytracingShaderConfig and sets its sizes")]
    public nint ShaderConfigPart;

    /// <summary>Part with the greatest recursion depth.</summary>
    [FieldOffset(0x118)]
    [Source("1BE5A20 makes it once and sets the recursion depth")]
    public nint PipelineConfigPart;

    /// <summary>Spreads the updates of the models over the frames.</summary>
    [FieldOffset(0x120)]
    [Source("1AC1BA0 raises it and keeps the result in the model item, which adds it to the frame number to choose its update frame")]
    public uint NextModelNumber;

    [FieldOffset(0x128)]
    [Source("1A3FEA0 builds a top level acceleration structure in it with one instance of DefaultModelBuffer")]
    public nint DefaultSceneBuffer;

    /// <summary>Acceleration structure of a small ball.</summary>
    [FieldOffset(0x130)]
    [Source("1A3FEA0 builds a bottom level acceleration structure in it from 12 vertices and 60 indices")]
    public nint DefaultModelBuffer;

    [FieldOffset(0x138)]
    [Source("1A3FEA0 creates it as the shader view of DefaultSceneBuffer")]
    public nint DefaultSceneView;

    /// <summary>Not named yet. Seen: compared with 0; set to 101h.</summary>
    [FieldOffset(0x140)]
    public byte Unk_140;

    /// <summary>Whether models may be updated only every few frames.</summary>
    [FieldOffset(0x141)]
    [Source("1AC3030 only considers the interval of 3 frames when it is set")]
    public bool AllowsReducedUpdates;

    [FieldOffset(0x148)]
    [Source("held by 1A3CEF0 and 1A3DDE0")]
    public DLPlainLightMutex ModelDataLock;

    [FieldOffset(0x178)]
    [Source("list allocator")]
    public nint ModelDataAllocator;

    /// <summary>List of the models that ray tracing can see.</summary>
    [FieldOffset(0x180)]
    [Source("1A3CEF0 adds, 1A3DDE0 removes GXRtModelData pointers")]
    public nint ModelDataBegin;

    [FieldOffset(0x188)]
    [Source("1A3CEF0 and 1A3DDE0")]
    public nint ModelDataEnd;

    [FieldOffset(0x190)]
    [Source("1A3CEF0")]
    public nint ModelDataCapacityEnd;

    /// <summary>Debug: ray tracing ignores the transparent parts of materials.</summary>
    [FieldOffset(0x198)]
    [Source("1AC10C0 picks the \"HitGroup_%s_[%s]_[A]\" variant only while it is 0")]
    public bool DisableAlphaHitGroups;

    /// <summary>Debug: updates every model each frame.</summary>
    [FieldOffset(0x19C)]
    [Source("1AC3030 skips all update intervals when it is set")]
    public bool ForceFullUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x19D)]
    [Source("1AC3030 then uses the interval of 31 frames for every model")]
    public bool ForceSlowUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x19E)]
    [Source("1AC3030 then uses the interval of 3 frames")]
    public bool ForceReducedUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x19F)]
    [Source("1AC3030 skips the interval of 3 frames when it is set")]
    public bool DisableReducedUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x1A0)]
    [Source("1AC3030 then builds the acceleration structure anew (1AC4380) in place of updating it (1AA14D0)")]
    public bool ForceRebuild;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x1A1)]
    [Source("1AC3030 then does not ask for a rebuild after a number of updates")]
    public bool DisablePeriodicRebuild;

    /// <summary>Work done this frame, in this order: moved vertices calculated, acceleration structures updated, acceleration structures built anew.</summary>
    [FieldOffset(0x1A8)]
    [Source("1A3D1A0 adds to the counter of the kind: 0 after the vertex calculation in 1AC3030, 1 in 1BF0390 (update in place), 2 in 1BEF820 (full build)")]
    public fixed int BuildCounts[3];

    /// <summary>The three counts of the last frame.</summary>
    [FieldOffset(0x1B4)]
    [Source("1A3DD10 copies BuildCounts here and clears it every frame")]
    public fixed int LastBuildCounts[3];

    /// <summary>Whether the build counters are kept.</summary>
    [FieldOffset(0x1C0)]
    [Source("1A3D1A0 and 1A3DD10 do nothing with the counters when it is 0")]
    public bool CountsBuilds;

    /// <summary>Debug: menu of the ray tracing system.</summary>
    [FieldOffset(0x1C8)]
    [Source("1A3CFB0 adds a \"World\" entry to it for each new world")]
    public nint DebugMenu;

    [FieldOffset(0x1D0)]
    [Source("list allocator, 1A3C570")]
    public nint WorldAllocator;

    /// <summary>List of the ray tracing worlds.</summary>
    [FieldOffset(0x1D8)]
    [Source("1A3CFB0 adds each new world, 1A3DE80 takes it out")]
    public nint WorldsBegin;

    [FieldOffset(0x1E0)]
    [Source("1A3CFB0 adds at the end")]
    public nint WorldsEnd;

    [FieldOffset(0x1E8)]
    [Source("1A41B70 grows the list when WorldsEnd reaches it")]
    public nint WorldsCapacityEnd;

    [FieldOffset(0x1F0)]
    [Source("map allocator, 1A3C570")]
    public nint WorldMenusAllocator;

    /// <summary>Map from a world to its debug menu.</summary>
    [FieldOffset(0x1F8)]
    [Source("1A3CFB0 adds the debug menu of each world, 1A3DE80 looks it up by world and closes it")]
    public nint WorldMenusHead;

    [FieldOffset(0x200)]
    [Source("1A3BC00 raises it with each entry of the map, 1A41730 lowers it")]
    public ulong WorldMenuCount;
}
