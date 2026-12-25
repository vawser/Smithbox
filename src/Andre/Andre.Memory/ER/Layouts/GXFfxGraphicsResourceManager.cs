using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>GXFFX::GXFfxGraphicsResourceManager</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager", Vtable = 0x306E1F8, Size = 0x198)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x198)]
public unsafe struct GXFfxGraphicsResourceManager
{
    [FieldOffset(0x0)]
    public GXFXCGGraphicsResourceManager Base;

    [FieldOffset(0x150)]
    [Source("constructor 1CDE370 stores its third argument; frees the members at 158 and 160 (1CDE470)")]
    public nint Allocator;

    /// <summary>Finds the textures of effects by number.</summary>
    [FieldOffset(0x158)]
    [Source("1CDE750 makes it from the effect texture repository; 1D41250 finds textures through it by names such as s00000_n")]
    public nint TextureFinder;

    /// <summary>Not named yet. Seen: set to the result of 1D41EB0; passed as rcx to 1D42380; passed as rcx to 1D41E20.</summary>
    [FieldOffset(0x160)]
    public ulong Unk_160;

    [FieldOffset(0x178)]
    [Source("1CDCD60 passes the graphics device")]
    public nint Device;
}
