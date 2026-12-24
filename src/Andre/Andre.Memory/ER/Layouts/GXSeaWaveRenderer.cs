using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXSR::GXSeaWaveRenderer</summary>
[GameClass("GXSR::GXSeaWaveRenderer", Vtable = 0x303F590, Size = 0xC590)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC590)]
public unsafe struct GXSeaWaveRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>List of the waves added together to shape the sea.</summary>
    [FieldOffset(0x18)]
    [Source("1B9C3C0 rebuilds the list, 0x20 bytes per wave")]
    public nint WavesBegin;

    [FieldOffset(0x20)]
    [Source("1B9C3C0")]
    public nint WavesEnd;

    [FieldOffset(0x28)]
    [Source("1B9C3C0")]
    public nint WavesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("1B9DE90 fills a grid of 256 by 256 points")]
    public nint VertexBuffer;

    [FieldOffset(0x38)]
    [Source("1B9DE90")]
    public nint IndexBuffer;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Height texture of the fine waves.</summary>
    [FieldOffset(0x68)]
    [Source("constructed in place")]
    public GXFftDisplacementTexture FftDisplacement;

    [FieldOffset(0xC148)]
    public ulong Unk_C148;

    [FieldOffset(0xC150)]
    public ulong Unk_C150;

    [FieldOffset(0xC160)]
    public ulong Unk_C160;

    [FieldOffset(0xC168)]
    public ulong Unk_C168;

    [FieldOffset(0xC170)]
    public ulong Unk_C170;

    [FieldOffset(0xC530)]
    public ulong Unk_C530;

    /// <summary>Main direction of the waves in degrees, 90 by default. The game overwrites it, so a change here does not last.</summary>
    [FieldOffset(0xC544)]
    [Source("1B9C3C0 multiplies it by pi/180; 1B9C710 copies it from the sea settings each update")]
    public float WaveAngle;

    /// <summary>Whether the sea waves are drawn. The game overwrites it, so a change here does not last.</summary>
    [FieldOffset(0xC550)]
    [Source("1B9B2F0 and 1B9C330 draw nothing when it is 0; 1B9C710 copies it from the sea settings each update")]
    public bool IsEnabled;

    [FieldOffset(0xC558)]
    [Source("constructor argument kept for later allocations")]
    public nint ResourceAllocator;
}
