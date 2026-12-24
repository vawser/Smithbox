using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMovieGxTexture</summary>
[GameClass("CS::CSMovieGxTexture", Vtable = 0x2BE41A0, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSMovieGxTexture
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
