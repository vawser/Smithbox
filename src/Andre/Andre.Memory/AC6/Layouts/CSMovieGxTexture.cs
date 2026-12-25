using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMovieGxTexture</summary>
[GameClass("CS::CSMovieGxTexture", Vtable = 0x3B4A240, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSMovieGxTexture
{
    [FieldOffset(0x0)]
    public IGXTexture Base;

    /// <summary>The texture that all calls are passed on to</summary>
    [FieldOffset(0x10)]
    [Source("virtuals 20 and 50 pass the call on to it; 16F0AE0 gives the reference back")]
    public nint WrappedTexture;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +8 (UInt64); tested for 0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: shr argument rdx; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 16F0C60 virtual CS::CSMovieGxTexture[30]; set to 0.</summary>
    [FieldOffset(0x48)]
    public ulong Unk_48;
}
