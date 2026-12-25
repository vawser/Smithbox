using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXWaveTerrain</summary>
[GameClass("GXSR::GXWaveTerrain", Vtable = 0x303F5A0, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct GXWaveTerrain
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +40 (UInt64); points to an object: reads its +30 (UInt64); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +54 (Float32); points to an object: reads its +58 (Float32).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    [Source("1B9AA80 copies GXSeaWaveRenderObj+10 here")]
    public nint Allocator;

    /// <summary>Not named yet. Seen: passed as rcx to 13B4E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;
}
