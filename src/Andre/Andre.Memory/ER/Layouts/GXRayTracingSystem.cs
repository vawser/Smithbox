using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXRT::GXRayTracingSystem</summary>
[GameClass("GXRT::GXRayTracingSystem", Vtable = 0x2F16288, Size = 0x208)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x208)]
public unsafe struct GXRayTracingSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0x10)] public GXShaderContainer* GXShaderContainer;
    [FieldOffset(0x18)] public nint Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public nint Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x60)] public nint DLPlainLightMutex;
    [FieldOffset(0x90)] public byte Unk_90;
    [FieldOffset(0x91)] public byte Unk_91;
    [FieldOffset(0x98)] public ulong Unk_98;
    [FieldOffset(0x128)] public ulong Unk_128;
    [FieldOffset(0x130)] public ulong Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x140)] public byte Unk_140;
    [FieldOffset(0x141)] public byte Unk_141;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x148)] public nint DLPlainLightMutex_148;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x190)] public ulong Unk_190;
    [FieldOffset(0x198)] public byte Unk_198;
    [FieldOffset(0x19C)] public byte Unk_19C;
    [FieldOffset(0x19D)] public byte Unk_19D;
    [FieldOffset(0x19E)] public byte Unk_19E;
    [FieldOffset(0x19F)] public byte Unk_19F;
    [FieldOffset(0x1A0)] public byte Unk_1A0;
    [FieldOffset(0x1A1)] public byte Unk_1A1;
    [FieldOffset(0x1A8)] public ulong Unk_1A8;
    [FieldOffset(0x1B0)] public uint Unk_1B0;
    [FieldOffset(0x1C0)] public byte Unk_1C0;
    [FieldOffset(0x1C8)] public ulong Unk_1C8;
    [FieldOffset(0x1D0)] public ulong Unk_1D0;
    [FieldOffset(0x1D8)] public ulong Unk_1D8;
    [FieldOffset(0x1E0)] public ulong Unk_1E0;
    [FieldOffset(0x1F0)] public ulong Unk_1F0;
    [FieldOffset(0x1F8)] public ulong Unk_1F8;
}
