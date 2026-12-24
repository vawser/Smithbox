using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXBS::GXFftDisplacementTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXBS::GXFftDisplacementTexture")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE0)]
public unsafe struct GXFftDisplacementTexture
{
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x3C)]
    public ulong Unk_3C;

    /// <summary>Direction of the wind that makes the fine waves, in degrees.</summary>
    [FieldOffset(0x44)]
    [Source("6E8EEB2 copies it from the sea settings; label in 1D969D0; 1E71A80 default 90")]
    public float WindAngle;

    [FieldOffset(0x48)]
    [Source("6E8EEB2 copies it; label in 1D969D0; 1E71A80 default 13")]
    public float WindSpeed;

    [FieldOffset(0x4C)]
    [Source("6E8EEB2 copies it; label in 1D969D0; 1E71A80 default 1")]
    public float WaveAmplitude;

    [FieldOffset(0x50)]
    [Source("6E8EEB2 copies it; label in 1D969D0; 1E71A80 default 0.2")]
    public float WaveNumberCoefficient;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x98)]
    public ulong Unk_98;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xC8)]
    public ulong Unk_C8;

    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
