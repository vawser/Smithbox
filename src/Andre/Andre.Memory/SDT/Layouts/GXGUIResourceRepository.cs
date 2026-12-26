using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXUT::GXGUIResourceRepository. Shaders and states used to draw the debug menus.</summary>
[GameClass("GXUT::GXGUIResourceRepository", Vtable = 0x3246628, Size = 0x228)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x228)]
public unsafe struct GXGUIResourceRepository
{
    [FieldOffset(0x0)]
    public IGXResourceRepository Base;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to 24C6630; passed as rcx to 19DD420; tested for 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: passed as rcx to 1B6E670; passed as rcx to 19DD420; tested for 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: passed as rcx to 1B6E6A0; passed as rcx to 19DD420; tested for 0.</summary>
    [FieldOffset(0x58)]
    public ulong Unk_58;

    /// <summary>Not named yet. Seen: passed as rcx to 1B6E6D0; passed as rcx to 19DD420; tested for 0.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>Not named yet. Seen: passed as rcx to 1B6E700; passed as rcx to 19DD420; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Not named yet. Seen: passed as rcx to 1B6E700; address passed as rcx to 237A000; passed as rcx to 19DD420.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Vertex layout of the shader with one texture.</summary>
    [FieldOffset(0xF0)]
    [Source("1DE880 makes it from the shader GXGuiShader_Tex1 with 3 vertex values")]
    public nint TextureInputLayout;

    /// <summary>Vertex layout of the shader with two textures.</summary>
    [FieldOffset(0xF8)]
    [Source("1DE880 makes it from the shader GXGuiShader_Tex2 with 4 vertex values")]
    public nint TwoTexturesInputLayout;

    /// <summary>Vertex layout of the shader with two colours.</summary>
    [FieldOffset(0x100)]
    [Source("1DE880 makes it from the shader GXGuiShader_Color2 with 4 vertex values")]
    public nint TwoColoursInputLayout;
}
