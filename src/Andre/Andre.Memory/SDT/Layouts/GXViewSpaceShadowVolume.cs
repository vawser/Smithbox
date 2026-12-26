using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXViewSpaceShadowVolume. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXSR::GXViewSpaceShadowVolume", Vtable = 0x324AAE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct GXViewSpaceShadowVolume
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("227C40 frees the renderer at +10 with it")]
    public nint Allocator;

    [FieldOffset(0x10)]
    [Source("227E10 hands the drawing to 3947C0 on it; 394320, the destructor of that class, and 227C40 both release it through 3945D0")]
    public GXViewSpaceShadowVolumeImpl* Renderer;

    /// <summary>The renderer and the texture exist.</summary>
    [FieldOffset(0x24)]
    [Source("143220 passes a shift of the world origin on to Renderer only when it is set; 227C40 clears it when the texture and the renderer are released")]
    public bool IsCreated;

    /// <summary>Texture that holds the shadow for each cell of the view.</summary>
    [FieldOffset(0x28)]
    [Source("227E10 hands it to the renderer; 227C40 releases it")]
    public nint VolumeTexture;
}
