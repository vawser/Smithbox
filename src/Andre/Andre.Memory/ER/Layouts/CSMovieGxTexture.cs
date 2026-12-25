using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMovieGxTexture</summary>
[GameClass("CS::CSMovieGxTexture", Vtable = 0x2BE41A0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSMovieGxTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The texture that all calls are passed on to</summary>
    [FieldOffset(0x10)]
    [Source("virtuals 20 and 50 pass the call on to it; E22BA0 gives the reference back")]
    public nint WrappedTexture;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +8 (UInt64); tested for 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x3C)]
    public uint Unk_3C;
}
