using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXFogVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXFogVolume")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct GXFogVolume
{
    [FieldOffset(0x8)]
    [Source("236DF90 allocates every part from it; 236CEE0 frees them with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("236DF90 sets it at the end; 236CEE0 clears it")]
    public bool IsCreated;

    /// <summary>Table with the fog volumes of the map.</summary>
    [FieldOffset(0x18)]
    [Source("236DF90 makes VolumeCapacity entries of 30h bytes, with the id FFFFFFFFh at 8 for a free one; 236CEE0 frees the volume of each")]
    public nint Slots;

    /// <summary>Room for fog volumes.</summary>
    [FieldOffset(0x24)]
    [Source("236DF90 stores its argument and makes Slots that long")]
    public uint VolumeCapacity;

    [FieldOffset(0x30)]
    [Source("236DF90 makes it with 24606F0 and gives it the size kept in three global numbers through 23754A0")]
    public GXTexture3D* VolumeTexture;

    [FieldOffset(0x38)]
    [Source("236DF90 makes it with 2384A70, 8 by 8 pixels")]
    public GXTexture2D* SmallTexture;

    /// <summary>Texture of a single white pixel.</summary>
    [FieldOffset(0x40)]
    [Source("236DF90 makes it with 2384A70 as one pixel of one byte with the value FFh")]
    public GXTexture2D* WhiteTexture;

    [FieldOffset(0x48)]
    [Source("236DF90 loads the shader GXFogVolume")]
    public nint ModelShader;

    /// <summary>Shaders for the steps of drawing the fog volumes.</summary>
    [FieldOffset(0x50)]
    [Source("236DF90 loads 12 shaders by name from the table at 4D6DC00, such as GXFogVolume_noShadowing")]
    public fixed ulong Shaders[12];

    /// <summary>Shader that writes the density of the fog into the volume.</summary>
    [FieldOffset(0xB0)]
    [Source("236DF90 loads the shader GXFogVolume_WriteInjectingDensity from the table at 4D6DC60")]
    public nint DensityShader;

    /// <summary>Layout of the box's vertices.</summary>
    [FieldOffset(0xB8)]
    [Source("236DF90 creates it through 24189D0")]
    public nint InputLayout;

    [FieldOffset(0xC0)]
    [Source("236DF90 makes it with 80h bytes, 8 corners of four floats, from fixed data")]
    public nint BoxVertexBuffer;

    [FieldOffset(0xC8)]
    [Source("236DF90 makes it with 48h bytes, 36 indices, from fixed data")]
    public nint BoxIndexBuffer;

    [FieldOffset(0xD0)]
    [Source("236DF90 makes five of 220h, 160h, 150h, 60h and 70h bytes; 236CEE0 frees them")]
    public fixed ulong ConstantBuffers[5];

    [FieldOffset(0xF8)]
    [Source("236DF90 creates two through 23A93A0; 236CEE0 releases them")]
    public fixed ulong BlendStates[2];

    [FieldOffset(0x108)]
    [Source("236DF90 creates four through 23A9660; 236CEE0 releases them")]
    public fixed ulong DepthStencilStates[4];

    [FieldOffset(0x12A)]
    [Source("236DF90 copies FogVolumesEnabled of the quality settings")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +6F (UInt8); points to an object: reads its +0 (UInt64).</summary>
    [FieldOffset(0x158)]
    public ulong Unk_158;

    /// <summary>Numbers of each volume for the drawing.</summary>
    [FieldOffset(0x160)]
    [Source("236DF90 makes 70h bytes for each of VolumeCapacity")]
    public nint VolumeWorkData;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 10; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x170)]
    public ulong Unk_170;
}
