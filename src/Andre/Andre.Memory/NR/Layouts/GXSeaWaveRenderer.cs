using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>GXSR::GXSeaWaveRenderer. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXSeaWaveRenderer")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC590)]
public unsafe struct GXSeaWaveRenderer
{
    [FieldOffset(0x10)]
    [Source("list allocator")]
    public nint Allocator;

    /// <summary>List of the waves added together to shape the sea.</summary>
    [FieldOffset(0x18)]
    [Source("1D75AA0 frees the list; 1D79A10 makes room for 32 waves of 0x20 bytes")]
    public nint WavesBegin;

    [FieldOffset(0x20)]
    [Source("1D75640 and 1D75AA0 clear it with WavesBegin")]
    public nint WavesEnd;

    [FieldOffset(0x28)]
    [Source("1D79A10 compares the room up to it with the number asked for")]
    public nint WavesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("1D789B0 creates it")]
    public nint VertexBuffer;

    [FieldOffset(0x38)]
    [Source("inferred: 1D789B0 fills a second block of 0x17D018 bytes, aligned to 4, after the vertex buffer; same place as in ER")]
    public nint IndexBuffer;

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
    [Source("inferred: 6E8EEB2 fills it from the third texture of the sea settings, after Bubble and BubbleMask; 1D76040 uses a default when empty")]
    public nint NormalTexture;

    [FieldOffset(0xC168)]
    [Source("inferred: 6E8EEB2 fills it from the first texture of the sea settings; 1D76040 uses a default when empty")]
    public nint BubbleTexture;

    [FieldOffset(0xC170)]
    [Source("inferred: 6E8EEB2 fills it from the second texture of the sea settings; 1D76040 uses a default when empty")]
    public nint BubbleMaskTexture;

    [FieldOffset(0xC440)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float BorderFeedDepth;

    /// <summary>Water depth of the bubbles at the shore.</summary>
    [FieldOffset(0xC444)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float BorderBubbleDepth;

    [FieldOffset(0xC44C)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float TransparentDepth;

    [FieldOffset(0xC450)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float BlendBeginDepth;

    [FieldOffset(0xC454)]
    [Source("6E8EEB2 copies it; label in 1D969D0; 1D75640 default 15")]
    public float BlendEndDepth;

    /// <summary>Size of one repeat of the bump texture.</summary>
    [FieldOffset(0xC458)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float BumpMapTilingSize;

    /// <summary>Size of one repeat of the fine wave texture.</summary>
    [FieldOffset(0xC45C)]
    [Source("6E8EEB2 copies it; label in 1D969D0; 1D75640 default 200")]
    public float FftTilingSize;

    [FieldOffset(0xC460)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float BorderBubbleFlatScale;

    [FieldOffset(0xC464)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float BorderWaveScale;

    [FieldOffset(0xC46C)]
    [Source("6E8EEB2 copies it; label in 1D969D0; 1D75640 default 30")]
    public float DepthLimit;

    [FieldOffset(0xC508)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float ReflectionMax;

    [FieldOffset(0xC50C)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float ReflectionMin;

    [FieldOffset(0xC510)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float Shininess;

    [FieldOffset(0xC514)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float Reflectance;

    [FieldOffset(0xC518)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float ReflectionDistortionNear;

    [FieldOffset(0xC51C)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float ReflectionDistortionFar;

    [FieldOffset(0xC530)]
    public float Unk_C530;

    /// <summary>Speed of the waves.</summary>
    [FieldOffset(0xC540)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float TimeRate;

    /// <summary>Main direction of the waves in degrees, 90 by default. The game overwrites it, so a change here does not last.</summary>
    [FieldOffset(0xC544)]
    [Source("6E8EEB2 copies it; label in 1D969D0; 1D770B8 turns it into radians; 1D75640 default 90")]
    public float WaveAngle;

    [FieldOffset(0xC548)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public float BasisHeight;

    /// <summary>Whether the sea waves are drawn. The game overwrites it, so a change here does not last.</summary>
    [FieldOffset(0xC550)]
    [Source("6E8EEB2 copies it from the sea settings each update")]
    public bool IsEnabled;

    [FieldOffset(0xC558)]
    [Source("1D75640 stores its argument; 1D789B0 allocates the vertex and index data from it")]
    public nint ResourceAllocator;

    [FieldOffset(0xC570)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public Vector4 ShallowWaterColor;

    [FieldOffset(0xC580)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public Vector4 DeepWaterColor;
}
