using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXBS::GXPostProcessManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXPostProcessManager", Vtable = 0x2F19F88)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB58)]
public unsafe struct GXPostProcessManager
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("1A60070 allocates the constant buffers from it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x730)]
    public GXTexture2D GXTexture2D;

    [FieldOffset(0x7A0)]
    public GXTexture2D GXTexture2D_7A0;

    [FieldOffset(0x810)]
    public ulong Unk_810;

    [FieldOffset(0x8F0)]
    public ulong Unk_8F0;

    [FieldOffset(0x938)]
    public ulong Unk_938;

    [FieldOffset(0x980)]
    [Source("1A60070 creates it with 0x40 bytes")]
    public nint ConstantBuffer;

    [FieldOffset(0x988)]
    public ulong Unk_988;

    [FieldOffset(0x990)]
    public ulong Unk_990;

    [FieldOffset(0x998)]
    public ulong Unk_998;

    [FieldOffset(0xAD0)]
    public ulong Unk_AD0;

    [FieldOffset(0xAD8)]
    public ulong Unk_AD8;

    [FieldOffset(0xAE0)]
    public ulong Unk_AE0;

    [FieldOffset(0xAE8)]
    public ulong Unk_AE8;

    [FieldOffset(0xAF8)]
    public ulong Unk_AF8;

    [FieldOffset(0xB00)]
    public ulong Unk_B00;

    [FieldOffset(0xB08)]
    public ulong Unk_B08;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB38)]
    public nint GXYebisFilterBase;

    [FieldOffset(0xB40)]
    public ulong Unk_B40;

    /// <summary>Points to a GXBS::GXYebisFilterBase</summary>
    [FieldOffset(0xB48)]
    public nint GXYebisFilterBase_B48;

    [FieldOffset(0xB50)]
    public ulong Unk_B50;
}
