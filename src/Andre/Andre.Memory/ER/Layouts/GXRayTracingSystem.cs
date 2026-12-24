using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXRT::GXRayTracingSystem</summary>
[GameClass("GXRT::GXRayTracingSystem", Vtable = 0x2F16288, Size = 0x208)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct GXRayTracingSystem
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public byte Unk_8;

    [FieldOffset(0x10)]
    public GXShaderContainer* GXShaderContainer;

    [FieldOffset(0x18)]
    public nint Unk_18;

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

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public nint Unk_48;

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

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x130)]
    public ulong Unk_130;

    [FieldOffset(0x138)]
    public ulong Unk_138;

    [FieldOffset(0x140)]
    public byte Unk_140;

    [FieldOffset(0x141)]
    public byte Unk_141;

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

    [FieldOffset(0x198)]
    public byte Unk_198;

    [FieldOffset(0x19C)]
    public byte Unk_19C;

    [FieldOffset(0x19D)]
    public byte Unk_19D;

    [FieldOffset(0x19E)]
    public byte Unk_19E;

    [FieldOffset(0x19F)]
    public byte Unk_19F;

    [FieldOffset(0x1A0)]
    public byte Unk_1A0;

    [FieldOffset(0x1A1)]
    public byte Unk_1A1;

    [FieldOffset(0x1A8)]
    public ulong Unk_1A8;

    [FieldOffset(0x1B0)]
    public uint Unk_1B0;

    [FieldOffset(0x1C0)]
    public byte Unk_1C0;

    [FieldOffset(0x1C8)]
    public ulong Unk_1C8;

    [FieldOffset(0x1D0)]
    public ulong Unk_1D0;

    [FieldOffset(0x1D8)]
    public ulong Unk_1D8;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x1F0)]
    public ulong Unk_1F0;

    [FieldOffset(0x1F8)]
    public ulong Unk_1F8;
}
