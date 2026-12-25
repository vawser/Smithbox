using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMovieGxTexture</summary>
[GameClass("CS::CSMovieGxTexture", Vtable = 0x2CC84E0, Size = 0x68)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x68)]
public unsafe struct CSMovieGxTexture
{
    [FieldOffset(0x0)]
    public IGXTexture Base;

    /// <summary>Not named yet. Seen: set to the result of 1B869D0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 0.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: reads its +8 (UInt64).</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x28)]
    public ulong Unk_28;

    /// <summary>Not named yet. Seen: shr argument rdx.</summary>
    [FieldOffset(0x38)]
    public uint Unk_38;

    /// <summary>Not named yet. Seen: returned by F67F60 virtual CS::CSMovieGxTexture[30].</summary>
    [FieldOffset(0x48)]
    public uint Unk_48;
}
