using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXSLODBillboardTexture. Textures of one billboard: one for each kind of value such as colour and normal.</summary>
[GameClass("GXSR::GXSLODBillboardTexture", Vtable = 0x3266C40, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXSLODBillboardTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("3CAB10 stores the number of textures 3CAD90 made; 3C2ED0 stops when it is 0")]
    public int TextureCount;

    /// <summary>Width and height in pixels.</summary>
    [FieldOffset(0xC)]
    [Source("3CAD90 multiplies the two values for the number of pixels; 2ED890 makes the targets with it")]
    public Vector2 TextureSize;

    /// <summary>Not named yet. Seen: set to 2.</summary>
    [FieldOffset(0x14)]
    public uint Unk_14;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 2F09A0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    [Source("constructor 3CA980 stores the allocator as the head of the vector at +40")]
    public nint TexturesAllocator;

    /// <summary>Textures of the billboard.</summary>
    [FieldOffset(0x40)]
    [Source("3CAD90 makes a GXTexture2D for each entry; 2EE6C0 saves them")]
    public nint TexturesBegin;

    [FieldOffset(0x48)]
    [Source("end of the vector at +40 (3CAD90)")]
    public nint TexturesEnd;

    [FieldOffset(0x50)]
    [Source("third pointer of the vector at +40, cleared by 3CA980")]
    public nint TexturesCapacityEnd;

    [FieldOffset(0x58)]
    [Source("3CAB10 stores its argument; 3CAB80 frees the textures with it")]
    public nint Allocator;
}
