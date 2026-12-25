using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXSR::GXAOFieldsRenderer</summary>
[GameClass("GXSR::GXAOFieldsRenderer", Vtable = 0x3E699B0, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GXAOFieldsRenderer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x10)]
    public byte Unk_10;

    /// <summary>Vertices of the box drawn for each field.</summary>
    [FieldOffset(0x18)]
    [Source("24334F0 creates it from the eight corners of a box")]
    public nint BoxVertexBuffer;

    /// <summary>Triangles of the box.</summary>
    [FieldOffset(0x20)]
    [Source("24334F0 creates it from the triangles of the same box")]
    public nint BoxIndexBuffer;

    /// <summary>Not named yet. Seen: points to an object: calls its virtual 0; points to an object: reads its +0 (UInt64); address passed as rcx to 24186F0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x34)]
    [Source("2433760 creates the constant buffer at 28 through 2418810, which stores the size of one entry (240h) here")]
    public uint ConstantBufferEntrySize;

    /// <summary>Not named yet. Seen: compared with 0; address passed as rcx to 2418950; address passed as rcx to 2418940.</summary>
    [FieldOffset(0x38)]
    public byte Unk_38;

    /// <summary>Vertex shader of the occlusion fields.</summary>
    [FieldOffset(0x40)]
    [Source("function 2433760 gets the shader \"GXAOFields\" from the first kind of shader")]
    public nint VertexShader;

    /// <summary>Shader of the fields that come from a 3D texture.</summary>
    [FieldOffset(0x48)]
    [Source("function 2433760 gets the pixel shader \"GXAOFields_3DTex\"")]
    public nint Texture3DShader;

    /// <summary>Shader of the fields that are a sphere.</summary>
    [FieldOffset(0x50)]
    [Source("function 2433760 gets the pixel shader \"GXAOFields_Sphere\"")]
    public nint SphereShader;

    [FieldOffset(0x58)]
    [Source("2432370 creates four through 23A9660 in two nested loops of two, 8 bytes apart")]
    public fixed ulong DepthStencilStates[4];

    /// <summary>Only pixels within the depth of the field are drawn.</summary>
    [FieldOffset(0x78)]
    [Source("function 2431AB0 shows it as \"Enable Depth Bounds Test\"")]
    public bool UsesDepthBounds;

    /// <summary>Not named yet. Seen: passed as rcx to 290DE0; tested for 0; set to 0.</summary>
    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>Offset in the 3D texture fields.</summary>
    [FieldOffset(0x9C)]
    [Source("function 2431AB0 shows it as \"Enable Offset\" below \"3D Texture\"; 2433EC0 hands it to the shader")]
    public bool UsesOffset;

    /// <summary>Sphere fields darken by direction.</summary>
    [FieldOffset(0x9D)]
    [Source("function 2431AB0 shows it as \"Enable Directional Component\" of the \"Sphere Occluder\"; 2433EC0 hands it to the shader")]
    public bool HasDirectional;

    /// <summary>Sphere fields darken the ambient light.</summary>
    [FieldOffset(0x9E)]
    [Source("function 2431AB0 shows it as \"Enable Ambient Component\" of the \"Sphere Occluder\"; 2433EC0 hands it to the shader")]
    public bool HasAmbient;

    /// <summary>How overlapping sphere fields are combined: 0 multiply, 1 add, 2 the strongest.</summary>
    [FieldOffset(0x9F)]
    [Source("function 2431AB0 shows it as \"Sphere Blend Mode\" with MODULATE, ADD and MAX")]
    public byte SphereBlendMode;
}
