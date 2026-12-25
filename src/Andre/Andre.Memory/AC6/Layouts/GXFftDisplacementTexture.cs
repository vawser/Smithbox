using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXBS::GXFftDisplacementTexture</summary>
[GameClass("GXBS::GXFftDisplacementTexture", Vtable = 0x3FB6458, Size = 0xC0E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0E0)]
public unsafe struct GXFftDisplacementTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("the constructor 2679200 stores its argument; 26798D0 allocates everything from it")]
    public nint Allocator;

    /// <summary>Sideways movement of the water surface.</summary>
    [FieldOffset(0x10)]
    [Source("26798D0 creates it 64 by 64; 267AE40 uploads DisplacementPixels to it")]
    public GXTexture2D* DisplacementTexture;

    /// <summary>Slope of the water surface.</summary>
    [FieldOffset(0x18)]
    [Source("26798D0 creates it 64 by 64; 267AE40 uploads NormalPixels to it")]
    public GXTexture2D* NormalTexture;

    /// <summary>Height of the water surface.</summary>
    [FieldOffset(0x20)]
    [Source("26798D0 creates it 64 by 64; 267AE40 uploads HeightPixels to it")]
    public GXTexture2D* HeightTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; passed as rcx to 2921E60.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>State of the random numbers the waves are made with.</summary>
    [FieldOffset(0x30)]
    [Source("2679C80 sets it to 1 and steps it for each random number")]
    public int RandomSeed;

    [FieldOffset(0x34)]
    [Source("267A1A0 adds up the memory sizes of the three textures here")]
    public uint TextureMemorySize;

    /// <summary>Seconds the waves have been moving.</summary>
    [FieldOffset(0x38)]
    [Source("267A1A0 adds the frame time and turns the waves by it")]
    public float Time;

    /// <summary>Direction of the wind as a vector.</summary>
    [FieldOffset(0x3C)]
    [Source("2679C80 sets it to the cosine and sine of WindAngle")]
    public Vector2 WindDirection;

    /// <summary>Direction of the wind that makes the fine waves, in degrees.</summary>
    [FieldOffset(0x44)]
    [Source("2598DAE copies it from the sea settings; label in 25A1120; 2679200 default 90")]
    public float WindAngle;

    [FieldOffset(0x48)]
    [Source("2598DAE copies it; label in 25A1120; 2679200 default 13")]
    public float WindSpeed;

    [FieldOffset(0x4C)]
    [Source("2598DAE copies it; label in 25A1120; 2679200 default 1")]
    public float WaveAmplitude;

    [FieldOffset(0x50)]
    [Source("2598DAE copies it; label in 25A1120; 2679200 default 0.2")]
    public float WaveNumberCoefficient;

    [FieldOffset(0x5C)]
    [Source("2679C80 copies WindDirection here")]
    public Vector2 LastWindDirection;

    [FieldOffset(0x64)]
    [Source("2679C80 copies WindAngle here; 267A1A0 makes the waves anew when the two differ")]
    public float LastWindAngle;

    [FieldOffset(0x68)]
    [Source("2679C80 copies WindSpeed here; 267A1A0 makes the waves anew when the two differ")]
    public float LastWindSpeed;

    [FieldOffset(0x6C)]
    [Source("2679C80 copies WaveAmplitude here; 267A1A0 makes the waves anew when the two differ")]
    public float LastWaveAmplitude;

    [FieldOffset(0x70)]
    [Source("2679C80 copies WaveNumberCoefficient here; 267A1A0 makes the waves anew when the two differ")]
    public float LastWaveNumberCoefficient;

    /// <summary>Work table of the Fourier transform. Its first number is 0 while the tables are not filled.</summary>
    [FieldOffset(0x80)]
    [Source("26798D0 allocates it with 2 plus the square root of the size, as the Fourier transform 267C760 needs for swapping")]
    public nint TransformIndexTable;

    /// <summary>Rows of the wave tables, 64.</summary>
    [FieldOffset(0x88)]
    [Source("26798D0 sets it to 64 and makes the tables with it")]
    public int RowCount;

    /// <summary>Numbers in a row of the wave tables, 128: 64 pairs.</summary>
    [FieldOffset(0x8C)]
    [Source("26798D0 sets it to 128 and makes the tables with it")]
    public int ColumnCount;

    /// <summary>Number of entries in TransformTable.</summary>
    [FieldOffset(0x90)]
    [Source("26798D0 computes it and allocates TransformTable with it")]
    public int TransformTableLength;

    /// <summary>Heights of the water, 64 rows of doubles.</summary>
    [FieldOffset(0x98)]
    [Source("267A1A0 fills it from the waves and transforms it; HeightPixels is made from it")]
    public nint HeightTable;

    /// <summary>Sine and cosine table of the Fourier transform.</summary>
    [FieldOffset(0xA0)]
    [Source("26798D0 allocates TransformTableLength doubles; passed to the Fourier transform 267C760")]
    public nint TransformTable;

    /// <summary>Strength of each wave before it moves.</summary>
    [FieldOffset(0xA8)]
    [Source("2679C80 fills it with random numbers shaped by wind speed, direction and amplitude")]
    public nint InitialWaveTable;

    /// <summary>How fast each wave turns.</summary>
    [FieldOffset(0xB0)]
    [Source("2679C80 fills it with the square root of wave number times 9.80665")]
    public nint WaveFrequencyTable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to 29233D0; tested for 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Sideways movement of the water, first direction.</summary>
    [FieldOffset(0xC0)]
    [Source("267A1A0 fills it from HeightTable and WaveDirectionTable and transforms it")]
    public nint DisplacementXTable;

    /// <summary>Sideways movement of the water, second direction.</summary>
    [FieldOffset(0xC8)]
    [Source("267A1A0 fills it from HeightTable and WaveDirectionTable and transforms it")]
    public nint DisplacementZTable;

    /// <summary>Direction each wave runs in.</summary>
    [FieldOffset(0xD0)]
    [Source("2679C80 fills it with the direction of each wave, two doubles each")]
    public nint WaveDirectionTable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to 29233D0; tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;

    /// <summary>Two 16 bit numbers for each of the 64 by 64 pixels; the first is the height.</summary>
    [FieldOffset(0xE0)]
    [Source("267A1A0 packs HeightTable into it; 267AE40 uploads it to HeightTexture")]
    public fixed uint HeightPixels[4096];

    /// <summary>Four bytes for each of the 64 by 64 pixels.</summary>
    [FieldOffset(0x40E0)]
    [Source("267A1A0 packs the slopes into it; 267AE40 uploads it to NormalTexture")]
    public fixed uint NormalPixels[4096];

    /// <summary>Two 16 bit numbers for each of the 64 by 64 pixels.</summary>
    [FieldOffset(0x80E0)]
    [Source("267A1A0 packs the two displacement tables into it; 267AE40 uploads it to DisplacementTexture")]
    public fixed uint DisplacementPixels[4096];
}
