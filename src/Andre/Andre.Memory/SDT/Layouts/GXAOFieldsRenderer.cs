using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXAOFieldsRenderer</summary>
[GameClass("GXSR::GXAOFieldsRenderer", Vtable = 0x3244448, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXAOFieldsRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    [Source("1D19E0 sets it once shaders and buffers are made; 1D1B50 clears it")]
    public bool IsReady;

    /// <summary>Vertices of the box drawn for each field.</summary>
    [FieldOffset(0x18)]
    [Source("1D20F0 creates it from the eight corners of a box")]
    public nint BoxVertexBuffer;

    /// <summary>Triangles of the box.</summary>
    [FieldOffset(0x20)]
    [Source("1D20F0 creates it from the triangles of the same box")]
    public nint BoxIndexBuffer;

    /// <summary>Not named yet. Seen: address passed as rcx to 1F7ED0; address passed as rcx to 1F7D60; address passed as r9 to 158AB0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x34)]
    [Source("1D2050 creates the constant buffer at 28 through 1F7D60, which stores the size of one entry (240h) here")]
    public uint ConstantBufferEntrySize;

    /// <summary>Not named yet. Seen: address passed as rcx to 1BAE00; passed as r8 to 1B5C7B0; copied to another object.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    [Source("1D2050 loads \"GXAOFields\", with another function than the two pixel shaders; 1D2330 uses it for every field")]
    public nint VertexShader;

    /// <summary>Shader of the fields that come from a 3D texture.</summary>
    [FieldOffset(0x48)]
    [Source("1D2050 loads \"GXAOFields_3DTex\"; 1D2330 uses it for fields made of a texture")]
    public nint Texture3DShader;

    [FieldOffset(0x50)]
    [Source("1D2050 loads \"GXAOFields_Sphere\"; 1D2330 uses it for fields that are spheres")]
    public nint SphereShader;

    [FieldOffset(0x58)]
    [Source("1D19E0 creates four in two nested loops of two; 1D1B50 releases them")]
    public fixed ulong DepthStencilStates[4];

    [FieldOffset(0x78)]
    [Source("1D1E00 lists it as \"Enable Depth Bounds Test\"; starts at 1")]
    public bool UsesDepthBounds;

    /// <summary>Not named yet. Seen: passed as rcx to 123500; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    [Source("1D1C40 draws no field when it is 0; starts at 1")]
    public bool IsEnabled;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x89)]
    public byte Unk_89;

    /// <summary>Not named yet. Seen: passed as xmm1 to 1B5C6F0; set to 1f.</summary>
    [FieldOffset(0x8C)]
    public float Unk_8C;

    /// <summary>Not named yet. Seen: set to 0.03f.</summary>
    [FieldOffset(0x90)]
    public float Unk_90;

    [FieldOffset(0x94)]
    [Source("19C200 fades a field out towards this distance; starts at 100")]
    public float FadeEndDistance;

    [FieldOffset(0x98)]
    [Source("19C200 starts the fade this far before FadeEndDistance; starts at 10")]
    public float FadeRange;

    [FieldOffset(0x9C)]
    [Source("1D1E00 lists it under \"3D Texture\" as \"Enable Offset\"; 1D2330 hands it to the shader; starts at 0")]
    public bool UsesOffset;

    [FieldOffset(0x9D)]
    [Source("1D1E00 lists it under \"Sphere Occluder\" as \"Enable Directional Component\"; 1D2330 hands it to the shader; starts at 1")]
    public bool HasDirectional;

    [FieldOffset(0x9E)]
    [Source("1D1E00 lists it under \"Sphere Occluder\" as \"Enable Ambient Component\"; 1D2330 hands it to the shader; starts at 1")]
    public bool HasAmbient;

    /// <summary>0 multiplies, 1 adds, 2 takes the largest.</summary>
    [FieldOffset(0x9F)]
    [Source("1D1E00 lists it as \"Sphere Blend Mode\" with MODULATE, ADD and MAX")]
    public byte SphereBlendMode;
}
