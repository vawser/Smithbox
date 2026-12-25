using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MsbResCap</summary>
[GameClass("CS::MsbResCap", Vtable = 0x2BAC8D0, Size = 0x1190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1190)]
public unsafe struct MsbResCap
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; tested for 0; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; passed as rcx to CF73E0; add 10h.</summary>
    [FieldOffset(0x838)]
    public ulong Unk_838;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; tested for 0; set to 0.</summary>
    [FieldOffset(0x840)]
    public ulong Unk_840;

    /// <summary>Not named yet. Seen: passed as rcx to E1D770; passed as rcx to CF1A30; tested for 0.</summary>
    [FieldOffset(0x898)]
    public ulong Unk_898;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA68)]
    public ulong Unk_A68;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0xA70)]
    public ulong Unk_A70;

    /// <summary>Not named yet. Seen: copied to CS::MsbResCap+A80; tested for 0; set to 0.</summary>
    [FieldOffset(0xA78)]
    public ulong Unk_A78;

    /// <summary>Not named yet. Seen: set to CS::MsbResCap+A78; set to 0.</summary>
    [FieldOffset(0xA80)]
    public ulong Unk_A80;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xA88)]
    public ulong Unk_A88;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; points to an object: calls its virtual 68.</summary>
    [FieldOffset(0xA90)]
    public ulong Unk_A90;

    /// <summary>Not named yet. Seen: copied to CS::MsbResCap+AA0; set to the result of 57DED99; passed as r8 to CF7F00.</summary>
    [FieldOffset(0xA98)]
    public ulong Unk_A98;

    /// <summary>Not named yet. Seen: set to the result of 57DED99; set to the result of CF7F00; passed as r8 to CF7F00.</summary>
    [FieldOffset(0xAA0)]
    public ulong Unk_AA0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xAA8)]
    public ulong Unk_AA8;
}
