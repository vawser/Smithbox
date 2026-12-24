using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXRT::GXRayTracingSystem. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXRT::GXRayTracingSystem")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct GXRayTracingSystem
{
    [FieldOffset(0x8)]
    public ushort Unk_8;

    [FieldOffset(0x10)]
    public GXShaderContainer* GXShaderContainer;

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

    [FieldOffset(0x40)]
    public ulong Unk_40;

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

    [FieldOffset(0x118)]
    public ulong Unk_118;

    [FieldOffset(0x120)]
    public ulong Unk_120;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public byte Unk_130;

    [FieldOffset(0x131)]
    public byte Unk_131;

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

    [FieldOffset(0x188)]
    public byte Unk_188;

    [FieldOffset(0x18C)]
    public byte Unk_18C;

    [FieldOffset(0x18D)]
    public byte Unk_18D;

    [FieldOffset(0x18E)]
    public byte Unk_18E;

    [FieldOffset(0x18F)]
    public byte Unk_18F;

    [FieldOffset(0x190)]
    public byte Unk_190;

    [FieldOffset(0x191)]
    public byte Unk_191;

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

    /// <summary>Number of free ray tracing world ids, 8 at most.</summary>
    [FieldOffset(0x1E0)]
    [Source("1C1A620 takes an id and lowers it; 1C1A6B0 gives one back")]
    public ulong FreeWorldIdCount;

    [FieldOffset(0x1E8)]
    public ulong Unk_1E8;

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
    public ulong Unk_210;

    [FieldOffset(0x218)]
    public ulong Unk_218;
}
