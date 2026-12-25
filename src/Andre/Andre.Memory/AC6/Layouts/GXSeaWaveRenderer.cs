using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXSeaWaveRenderer</summary>
[GameClass("GXSR::GXSeaWaveRenderer", Vtable = 0x3F98EE0, Size = 0xC590)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC590)]
public unsafe struct GXSeaWaveRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("25960A0 stores it as the list allocator; 2598A40 adds waves through it")]
    public nint Allocator;

    /// <summary>List of the waves added together to shape the sea.</summary>
    [FieldOffset(0x18)]
    [Source("2598A40 rebuilds the list, 0x20 bytes per wave")]
    public nint WavesBegin;

    [FieldOffset(0x20)]
    [Source("2598A40")]
    public nint WavesEnd;

    [FieldOffset(0x28)]
    [Source("25960A0 sets it to 0 with the list; 2598A40 grows the list with 259B660")]
    public nint WavesCapacityEnd;

    [FieldOffset(0x30)]
    [Source("259A5C0 fills a grid of 256 by 256 points")]
    public nint VertexBuffer;

    [FieldOffset(0x38)]
    [Source("259A5C0")]
    public nint IndexBuffer;

    [FieldOffset(0x40)]
    [Source("2598850 copies InputLayout here; 2597900 binds it for the draw")]
    public nint BoundInputLayout;

    /// <summary>Constant buffer with the camera matrices.</summary>
    [FieldOffset(0x48)]
    [Source("259A450 creates it; 2597900 fills it from TransformConstants")]
    public nint TransformConstantBuffer;

    /// <summary>Constant buffer with the water settings.</summary>
    [FieldOffset(0x50)]
    [Source("259A450 creates it; 2597900 fills it from the settings starting at ShallowWaterColorConstant")]
    public nint MaterialConstantBuffer;

    /// <summary>Constant buffer with the waves.</summary>
    [FieldOffset(0x58)]
    [Source("259A450 creates it with the size of the wave list; 2597900 copies the list at WavesBegin into it")]
    public nint WaveConstantBuffer;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rdx to 23A9430; address passed as rdx to 303BE80.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Height texture of the fine waves.</summary>
    [FieldOffset(0x68)]
    [Source("the constructor 25960A0 calls 2679200, the constructor of GXFftDisplacementTexture, on it")]
    public GXFftDisplacementTexture FftDisplacement;

    /// <summary>Compiled shader that shapes the sea.</summary>
    [FieldOffset(0xC148)]
    [Source("2598850 loads \"GXOceanWave\"; 2597900 binds it")]
    public nint VertexShader;

    /// <summary>Compiled shader that colours the sea.</summary>
    [FieldOffset(0xC150)]
    [Source("2598850 loads \"GXOceanWave\"; 2597900 binds it")]
    public nint PixelShader;

    [FieldOffset(0xC158)]
    [Source("2598850 makes it from VertexShader")]
    public nint InputLayout;

    [FieldOffset(0xC160)]
    [Source("2598DAE copies it from the sea settings, where 2669EF0 labels it Normal Tex; 2597900 uses a default when empty")]
    public nint NormalTexture;

    [FieldOffset(0xC168)]
    [Source("2598DAE copies it from the sea settings, where 2669EF0 labels it Bubble Tex; 2597900 uses a default when empty")]
    public nint BubbleTexture;

    [FieldOffset(0xC170)]
    [Source("2598DAE copies it from the sea settings, where 2669EF0 labels it Bubble Mask Tex; 2597900 uses a default when empty")]
    public nint BubbleMaskTexture;

    /// <summary>Light bank of the light that shines on the water.</summary>
    [FieldOffset(0xC188)]
    [Source("24B6D10 passes the bank of the GPARAM pair in use and 2598DAE stores it; 2599390 finds the light (235EF90) with it and LightId")]
    public uint LightBankId;

    /// <summary>Light in LightBankId that shines on the water.</summary>
    [FieldOffset(0xC18C)]
    [Source("2598DB0 copies it from the setting labelled Light ID in 25A1120")]
    public uint LightId;

    /// <summary>Time the waves are drawn at, in seconds.</summary>
    [FieldOffset(0xC414)]
    [Source("2599390 adds the frame time multiplied by TimeRate")]
    public float WaveTime;

    [FieldOffset(0xC418)]
    [Source("2599390 stores the frame time it adds to WaveTime")]
    public float DeltaTime;

    /// <summary>Number of waves the shader adds together.</summary>
    [FieldOffset(0xC41C)]
    [Source("2599390 stores the length of the wave list as a float")]
    public float WaveCount;

    /// <summary>Copy of ShallowWaterColor for the shader.</summary>
    [FieldOffset(0xC420)]
    [Source("2599390 copies ShallowWaterColor here; 2597900 uploads it")]
    public Vector4 ShallowWaterColorConstant;

    /// <summary>Copy of DeepWaterColor for the shader.</summary>
    [FieldOffset(0xC430)]
    [Source("2599390 copies DeepWaterColor here; 2597900 uploads it")]
    public Vector4 DeepWaterColorConstant;

    [FieldOffset(0xC440)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float BorderFeedDepth;

    /// <summary>Water depth of the bubbles at the shore.</summary>
    [FieldOffset(0xC444)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float BorderBubbleDepth;

    [FieldOffset(0xC44C)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float TransparentDepth;

    [FieldOffset(0xC450)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float BlendBeginDepth;

    [FieldOffset(0xC454)]
    [Source("2598DAE copies it; label in 25A1120; 25960A0 default 15")]
    public float BlendEndDepth;

    /// <summary>Size of one repeat of the bump texture.</summary>
    [FieldOffset(0xC458)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float BumpMapTilingSize;

    /// <summary>Size of one repeat of the fine wave texture.</summary>
    [FieldOffset(0xC45C)]
    [Source("2598DAE copies it; label in 25A1120; 25960A0 default 200")]
    public float FftTilingSize;

    [FieldOffset(0xC460)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float BorderBubbleFlatScale;

    [FieldOffset(0xC464)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float BorderWaveScale;

    [FieldOffset(0xC46C)]
    [Source("2598DAE copies it; label in 25A1120; 25960A0 default 30")]
    public float DepthLimit;

    /// <summary>1 when the fine waves also move the water sideways, else 0.</summary>
    [FieldOffset(0xC47C)]
    [Source("2598DB0 sets it to 1 when the setting Enable Choppy is on, else 0; 2599390 has the sideways movement computed only above 0")]
    public float ChoppyRate;

    [FieldOffset(0xC508)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float ReflectionMax;

    [FieldOffset(0xC50C)]
    [Source("2598DB0 copies it; label Reflection Min in 25A1120")]
    public float ReflectionMin;

    [FieldOffset(0xC510)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float Shininess;

    [FieldOffset(0xC514)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float Reflectance;

    [FieldOffset(0xC518)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float ReflectionDistortionNear;

    [FieldOffset(0xC51C)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float ReflectionDistortionFar;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xC530)]
    public ulong Unk_C530;

    /// <summary>Speed of the waves.</summary>
    [FieldOffset(0xC540)]
    [Source("2598DAE copies it; label in 25A1120")]
    public float TimeRate;

    /// <summary>Main direction of the waves in degrees, 90 by default. The game overwrites it, so a change here does not last.</summary>
    [FieldOffset(0xC544)]
    [Source("2598A40 multiplies it by pi/180; 2598DAE copies it from the sea settings each update")]
    public float WaveAngle;

    [FieldOffset(0xC548)]
    [Source("2598DB0 copies it; label Basis Height in 25A1120")]
    public float BasisHeight;

    /// <summary>Whether the sea waves are drawn. The game overwrites it, so a change here does not last.</summary>
    [FieldOffset(0xC550)]
    [Source("2597900 and 2598950 draw nothing when it is 0; 2598DAE copies it from the sea settings each update")]
    public bool IsEnabled;

    [FieldOffset(0xC558)]
    [Source("the constructor 25960A0 stores its argument; 259A5C0 allocates the grid with it")]
    public nint ResourceAllocator;

    /// <summary>Graphics memory in use, in bytes.</summary>
    [FieldOffset(0xC560)]
    [Source("2599390 adds up the sizes of the vertex and index data and the wave textures")]
    public uint MemorySize;

    [FieldOffset(0xC564)]
    [Source("2599390 divides MemorySize by 100000h")]
    public uint MemorySizeInMegabytes;

    [FieldOffset(0xC570)]
    [Source("2598DAE copies it; label in 25A1120")]
    public Vector4 ShallowWaterColor;

    [FieldOffset(0xC580)]
    [Source("2598DAE copies it; label in 25A1120")]
    public Vector4 DeepWaterColor;
}
