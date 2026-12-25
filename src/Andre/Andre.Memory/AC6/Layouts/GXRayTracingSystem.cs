using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXRT::GXRayTracingSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRT::GXRayTracingSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct GXRayTracingSystem
{
    /// <summary>Not named yet. Seen: compared with 0; tested for 0.</summary>
    [FieldOffset(0x8)]
    public byte Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; tested for 0.</summary>
    [FieldOffset(0x9)]
    public byte Unk_9;

    [FieldOffset(0x10)]
    public GXShaderContainer* GXShaderContainer;

    /// <summary>Not named yet. Seen: set to the result of 2493230; passed as rcx to 24933B0; passed as rcx to 2493940.</summary>
    [FieldOffset(0x18)]
    public GXRayTracingSystem_18* Unk_18;

    [FieldOffset(0x20)]
    [Source("22CD510 puts it in a GXState_GlobalRootSignature")]
    public nint GlobalRootSignature;

    [FieldOffset(0x28)]
    [Source("22CD510 puts it in a GXState_LocalRootSignature")]
    public nint LocalRootSignature0;

    [FieldOffset(0x30)]
    [Source("22CD510 puts it in a GXState_LocalRootSignature")]
    public nint LocalRootSignature1;

    [FieldOffset(0x38)]
    [Source("22CD510 puts it in a GXState_LocalRootSignature")]
    public nint LocalRootSignature2;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 28FEF50; tested for 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Not named yet. Seen: set to a new object of E0h bytes; passed as rcx to 2921E60; passed as rcx to 2499540.</summary>
    [FieldOffset(0x48)]
    public GXRtPSOBuilder* Unk_48;

    /// <summary>Work memory for building acceleration structures.</summary>
    [FieldOffset(0x50)]
    [Source("22CCA30 creates \"RaytracingScratchBuffer\"")]
    public nint ScratchBuffer;

    /// <summary>Size of ScratchBuffer in bytes.</summary>
    [FieldOffset(0x58)]
    [Source("22CCA30 grows it")]
    public ulong ScratchBufferSize;

    [FieldOffset(0x60)]
    [Source("held by 22CCA30")]
    public DLPlainLightMutex ScratchBufferLock;

    [FieldOffset(0x90)]
    [Source("set at the end of 22CCC30")]
    public bool IsInitialized;

    [FieldOffset(0x91)]
    [Source("22CC2A0 sets it after building the pipeline")]
    public bool IsPipelineCreated;

    /// <summary>Constant buffer with the values of one mesh for its hit shaders.</summary>
    [FieldOffset(0x98)]
    [Source("22CCC30 makes it with 20h bytes; 2455850 fills it for each mesh and puts its address in the mesh's shader record")]
    public nint HitGroupConstantBuffer;

    /// <summary>Constant buffer of the compute shader that writes the moved vertices for ray tracing.</summary>
    [FieldOffset(0xC8)]
    [Source("22CCC30 makes it with 90h bytes; 24568F0 fills it with vertex count and matrix before each compute dispatch")]
    public nint VertexTransformConstantBuffer;

    /// <summary>Allocator of the parts of the ray tracing pipeline description.</summary>
    [FieldOffset(0xD8)]
    [Source("the constructor 22CACD0 has 2490ED0 store it; 24905A0 and 2490680 allocate the parts from it")]
    public nint PipelineAllocator;

    [FieldOffset(0xE0)]
    [Source("list allocator, 2490ED0")]
    public nint PipelinePartsAllocator;

    /// <summary>List of the parts of the pipeline description: shaders, hit groups, root signatures and settings.</summary>
    [FieldOffset(0xE8)]
    [Source("2490ED0 empties the list; 2490680 and 22C9EF0 add each GXState part made to it")]
    public nint PipelinePartsBegin;

    [FieldOffset(0xF0)]
    [Source("2490ED0; 22C9EF0 adds at the end")]
    public nint PipelinePartsEnd;

    [FieldOffset(0xF8)]
    [Source("2490ED0; 22C9EF0 grows the list when PipelinePartsEnd reaches it")]
    public nint PipelinePartsCapacityEnd;

    /// <summary>Part with the payload and attribute sizes.</summary>
    [FieldOffset(0x110)]
    [Source("2491880 makes it once (2490840) and sets its sizes")]
    public nint ShaderConfigPart;

    /// <summary>Part with the greatest recursion depth.</summary>
    [FieldOffset(0x118)]
    [Source("2491840 makes it once (2490760) and sets the recursion depth")]
    public nint PipelineConfigPart;

    /// <summary>Spreads the updates of the models over the frames.</summary>
    [FieldOffset(0x120)]
    [Source("24550D0 raises it and keeps the result in the model item, which adds it to the frame number to choose its update frame")]
    public uint NextModelNumber;

    [FieldOffset(0x128)]
    [Source("22CF800 builds a top level acceleration structure in it with one instance of DefaultModelBuffer")]
    public nint DefaultSceneBuffer;

    /// <summary>Acceleration structure of a small ball.</summary>
    [FieldOffset(0x130)]
    [Source("22CF800 builds a bottom level acceleration structure in it from 12 vertices and 60 indices")]
    public nint DefaultModelBuffer;

    [FieldOffset(0x138)]
    [Source("22CF800 creates it as the shader view of DefaultSceneBuffer")]
    public nint DefaultSceneView;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x140)]
    public byte Unk_140;

    /// <summary>Whether models may be updated only every few frames.</summary>
    [FieldOffset(0x141)]
    [Source("24564F0 only considers the interval of 3 frames when it is set")]
    public bool AllowsReducedUpdates;

    [FieldOffset(0x148)]
    [Source("held by 22CBA40 and 22CD060")]
    public DLPlainLightMutex ModelDataLock;

    [FieldOffset(0x178)]
    [Source("the constructor 22CACD0 stores it as the list allocator")]
    public nint ModelDataAllocator;

    /// <summary>List of the models that ray tracing can see.</summary>
    [FieldOffset(0x180)]
    [Source("22CBA40 adds, 22CD060 removes GXRtModelData pointers")]
    public nint ModelDataBegin;

    [FieldOffset(0x188)]
    [Source("22CBA40 and 22CD060")]
    public nint ModelDataEnd;

    [FieldOffset(0x190)]
    [Source("22CBA40")]
    public nint ModelDataCapacityEnd;

    /// <summary>Debug: ray tracing ignores the transparent parts of materials.</summary>
    [FieldOffset(0x198)]
    [Source("24545E0 picks the \"HitGroup_%s_[%s]_[A]\" variant only while it is 0")]
    public bool DisableAlphaHitGroups;

    /// <summary>Debug: updates every model each frame.</summary>
    [FieldOffset(0x19C)]
    [Source("24564F0 skips all update intervals when it is set")]
    public bool ForceFullUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x19D)]
    [Source("24564F0 then uses the interval of 31 frames for every model")]
    public bool ForceSlowUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x19E)]
    [Source("24564F0 then uses the interval of 3 frames")]
    public bool ForceReducedUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x19F)]
    [Source("24564F0 skips the interval of 3 frames when it is set")]
    public bool DisableReducedUpdates;

    /// <summary>Debug switch.</summary>
    [FieldOffset(0x1A0)]
    [Source("24564F0 then builds the acceleration structure anew (2457960) in place of updating it (24299C0)")]
    public bool ForceRebuild;

    /// <summary>Number of free ids, 8 at most, under which the graphics card signals that the update of a ray tracing world is done.</summary>
    [FieldOffset(0x1D0)]
    [Source("22CCF40 takes the last id of the list at 1A8 and lowers it; 22CCFC0 gives an id back only while it is below 8; 24441D0 signals the end of a world update under such an id")]
    public ulong FreeSignalIdCount;

    /// <summary>Debug: menu of the ray tracing system.</summary>
    [FieldOffset(0x1D8)]
    [Source("22CBB00 adds a \"World\" entry to it for each new world")]
    public nint DebugMenu;

    [FieldOffset(0x1E0)]
    [Source("list allocator, 22CACD0")]
    public nint WorldAllocator;

    /// <summary>List of the ray tracing worlds.</summary>
    [FieldOffset(0x1E8)]
    [Source("22CBB00 adds each new world, 22CD100 takes it out")]
    public nint WorldsBegin;

    [FieldOffset(0x1F0)]
    [Source("22CBB00 adds at the end")]
    public nint WorldsEnd;

    [FieldOffset(0x1F8)]
    [Source("22D13E0 grows the list when WorldsEnd reaches it")]
    public nint WorldsCapacityEnd;

    [FieldOffset(0x200)]
    [Source("map allocator, 22CACD0")]
    public nint WorldMenusAllocator;

    /// <summary>Map from a world to its debug menu.</summary>
    [FieldOffset(0x208)]
    [Source("22CBB00 adds the debug menu of each world, 22CD100 looks it up by world and closes it")]
    public nint WorldMenusHead;

    [FieldOffset(0x210)]
    [Source("22CA160 raises it with each entry of the map, 22D0FA0 lowers it")]
    public ulong WorldMenuCount;
}
