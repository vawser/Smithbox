using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMovieGxTexture. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMovieGxTexture", Vtable = 0x2CC84E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C)]
public unsafe struct CSMovieGxTexture
{
    [FieldOffset(0x0)]
    public IGXTexture Base;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x48)]
    public uint Unk_48;
}
