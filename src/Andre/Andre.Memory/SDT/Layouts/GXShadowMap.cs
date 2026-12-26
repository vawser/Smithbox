using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXSR::GXShadowMap</summary>
[GameClass("GXSR::GXShadowMap", Vtable = 0x32633D8, Size = 0x140)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public unsafe struct GXShadowMap
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Settings the map is drawn and read with.</summary>
    [FieldOffset(0x10)]
    [Source("202D00 and 205BF0 copy a block of cascade settings here")]
    public ShadowCascadeSettings Settings;

    [FieldOffset(0x100)]
    [Source("37D660 creates the depth texture with it; 37D880 clears it")]
    public int Width;

    [FieldOffset(0x104)]
    [Source("37D660 creates the depth texture with it")]
    public int Height;

    /// <summary>Texture the shadow depth is drawn into.</summary>
    [FieldOffset(0x110)]
    [Source("37D660 creates or borrows it; 37D880 releases it")]
    public GXDepthStencilBuffer* DepthTexture;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x120)]
    public ulong Unk_120;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; points to an object: reads its +8 (UInt32).</summary>
    [FieldOffset(0x128)]
    public ulong Unk_128;

    [FieldOffset(0x137)]
    [Source("37D660 sets it at the end; 37D880 clears it")]
    public bool IsCreated;

    /// <summary>Pool the texture was borrowed from, empty when the shadow map owns it.</summary>
    [FieldOffset(0x138)]
    [Source("37D660 stores it; 37D880 gives DepthTexture back to it")]
    public nint TexturePool;
}
