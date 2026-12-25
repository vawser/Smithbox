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

    [FieldOffset(0x40)]
    [Source("function 1D75BE0 copies InputLayout here; 1D76040 binds it for the draw")]
    public nint BoundInputLayout;

    /// <summary>Constant buffer with the camera matrices.</summary>
    [FieldOffset(0x48)]
    [Source("function 1D76C80 creates it; 1D76040 fills it from the camera matrices kept at C1A0")]
    public nint TransformConstantBuffer;

    /// <summary>Constant buffer with the water settings.</summary>
    [FieldOffset(0x50)]
    [Source("function 1D76C80 creates it; 1D76040 fills it from the settings copied to C420")]
    public nint MaterialConstantBuffer;

    /// <summary>Constant buffer with the waves.</summary>
    [FieldOffset(0x58)]
    [Source("function 1D76C80 creates it; 1D76040 copies the list at WavesBegin into it")]
    public nint WaveConstantBuffer;

    /// <summary>Not named yet. Seen: passed as rcx to 1C4D330; address passed as rdx to 26909A0; address passed as rdx to 1B8E4A0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Height texture of the fine waves.</summary>
    [FieldOffset(0x68)]
    [Source("constructed in place")]
    public GXFftDisplacementTexture FftDisplacement;

    /// <summary>Compiled shader that shapes the sea.</summary>
    [FieldOffset(0xC148)]
    [Source("function 1D75BE0 loads \"GXOceanWave\"; 1D76040 binds it")]
    public nint VertexShader;

    /// <summary>Compiled shader that colours the sea.</summary>
    [FieldOffset(0xC150)]
    [Source("function 1D75BE0 loads \"GXOceanWave\"; 1D76040 binds it")]
    public nint PixelShader;

    [FieldOffset(0xC158)]
    [Source("function 1D75BE0 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0xC160)]
    [Source("inferred: 6E8EEB2 fills it from the third texture of the sea settings, after Bubble and BubbleMask; 1D76040 uses a default when empty")]
    public nint NormalTexture;

    [FieldOffset(0xC168)]
    [Source("inferred: 6E8EEB2 fills it from the first texture of the sea settings; 1D76040 uses a default when empty")]
    public nint BubbleTexture;

    [FieldOffset(0xC170)]
    [Source("inferred: 6E8EEB2 fills it from the second texture of the sea settings; 1D76040 uses a default when empty")]
    public nint BubbleMaskTexture;

    /// <summary>Light bank of the light that shines on the water.</summary>
    [FieldOffset(0xC188)]
    [Source("function 6E8EEB2 copies it; 5392F9A looks up the light with it and LightId")]
    public uint LightBankId;

    /// <summary>Light in LightBankId that shines on the water.</summary>
    [FieldOffset(0xC18C)]
    [Source("function 6E8EEB2 copies it from the setting labelled Light ID")]
    public uint LightId;

    /// <summary>Time the waves are drawn at, in seconds.</summary>
    [FieldOffset(0xC414)]
    [Source("the wave update adds the frame time multiplied by TimeRate (1D787B0)")]
    public float WaveTime;

    /// <summary>Number of waves the shader adds together.</summary>
    [FieldOffset(0xC41C)]
    [Source("the wave update stores the length of the wave list as a float (1D787FA)")]
    public float WaveCount;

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

    /// <summary>1 when the fine waves also move the water sideways, else 0.</summary>
    [FieldOffset(0xC47C)]
    [Source("function 6E8EEB2 sets it to 1 when the setting Enable Choppy is on, else 0; read before the wave update 1E72790")]
    public float ChoppyRate;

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

    /// <summary>Graphics memory in use, in bytes.</summary>
    [FieldOffset(0xC560)]
    [Source("function 5CC95B8 adds the size of the index data to it, as the ER function 1B9CCD0 does")]
    public uint MemorySize;

    [FieldOffset(0xC570)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public Vector4 ShallowWaterColor;

    [FieldOffset(0xC580)]
    [Source("6E8EEB2 copies it; label in 1D969D0")]
    public Vector4 DeepWaterColor;
}
