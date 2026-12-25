using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MsbResCap</summary>
[GameClass("CS::MsbResCap", Vtable = 0x3AEF390, Size = 0x1420)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1420)]
public unsafe struct MsbResCap
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>Not named yet. Seen: passed as rcx to 29233D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x78)]
    public ulong Unk_78;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; tested for 0; set to 0.</summary>
    [FieldOffset(0x838)]
    public ulong Unk_838;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; tested for 0; set to 0.</summary>
    [FieldOffset(0x840)]
    public ulong Unk_840;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 1547110; tested for 0.</summary>
    [FieldOffset(0x898)]
    public ulong Unk_898;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x990)]
    public ulong Unk_990;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x998)]
    public ulong Unk_998;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; points to an object: calls its virtual 8.</summary>
    [FieldOffset(0x10D0)]
    public ulong Unk_10D0;

    /// <summary>Not named yet. Seen: copied to CS::MsbResCap+10E0; tested for 0; set to 0.</summary>
    [FieldOffset(0x10D8)]
    public ulong Unk_10D8;

    /// <summary>Not named yet. Seen: set to CS::MsbResCap+10D8; set to 0.</summary>
    [FieldOffset(0x10E0)]
    public ulong Unk_10E0;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x10E8)]
    public ulong Unk_10E8;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 8; address passed as rcx to 155B880.</summary>
    [FieldOffset(0x10F0)]
    public ulong Unk_10F0;

    /// <summary>Not named yet. Seen: copied to CS::MsbResCap+1100; set to 0.</summary>
    [FieldOffset(0x10F8)]
    public ulong Unk_10F8;

    /// <summary>Not named yet. Seen: set to CS::MsbResCap+10F8; set to 0.</summary>
    [FieldOffset(0x1100)]
    public ulong Unk_1100;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0x1108)]
    public ulong Unk_1108;

    /// <summary>Not named yet. Seen: passed as rcx to 29233D0; tested for 0; set to 0.</summary>
    [FieldOffset(0x1410)]
    public ulong Unk_1410;
}
