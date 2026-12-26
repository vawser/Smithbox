using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>GXBS::GXRenderTarget2D</summary>
[GameClass("GXBS::GXRenderTarget2D", Vtable = 0x323E698, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct GXRenderTarget2D
{
    [FieldOffset(0x0)]
    public GXTexture2D Base;

    /// <summary>Not named yet. Seen: address passed as rcx to virtual 8 of GXBS::GXRenderTarget2D.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>Views used to draw into the texture.</summary>
    [FieldOffset(0x78)]
    [Source("16CD50 makes one per slice and mip level as CGRenderTargetView")]
    public nint RenderTargetViews;

    /// <summary>Not named yet. Seen: compared with 0; set to 0; set to 1.</summary>
    [FieldOffset(0x80)]
    public byte Unk_80;

    /// <summary>Not named yet. Seen: address passed as r8 to 1B5F4F0; address passed as r8 to 1B65700; address passed as rdx to 1B63C50.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: set to the result of 1B6E780 sets up or destroys DLCG2::CGBuffer; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rdx to 1B5F8B0.</summary>
    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rdx to 1B5F8B0.</summary>
    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0; address passed as rdx to 1B5F7D0.</summary>
    [FieldOffset(0xC8)]
    public ulong Unk_C8;
}
