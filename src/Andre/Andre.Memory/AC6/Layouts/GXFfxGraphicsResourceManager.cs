using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>GXFFX::GXFfxGraphicsResourceManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("GXFFX::GXFfxGraphicsResourceManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct GXFfxGraphicsResourceManager
{
    [FieldOffset(0x50)]
    [Source("function 26E2870 makes and frees TextureFinder with it")]
    public nint Allocator;

    /// <summary>Finds the textures of effects by number.</summary>
    [FieldOffset(0x58)]
    [Source("26E2870 makes it from the effect texture repository; 2758D80 finds textures through it by names such as s00000_3m")]
    public nint TextureFinder;

    /// <summary>Not named yet. Seen: passed as rcx to 275A2D0; passed as rcx to 2759A50.</summary>
    [FieldOffset(0x60)]
    public ulong Unk_60;
}
