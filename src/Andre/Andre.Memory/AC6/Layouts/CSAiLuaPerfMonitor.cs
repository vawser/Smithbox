using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSAiLuaPerfMonitor. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSAiLuaPerfMonitor")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct CSAiLuaPerfMonitor
{
    [FieldOffset(0x0)]
    public float Unk_0;

    /// <summary>Not named yet. Seen: copied to CSAiLuaPerfMonitor+10; points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: copied to CSAiLuaPerfMonitor+8; points to an object: reads its +8 (UInt64); points to an object: reads its +10 (UInt64).</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: tested for 0.</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x58)]
    public nint DLNonCopyable;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x88)]
    public byte Unk_88;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 68; address passed as rcx to 538A20.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as r9 to 538A20.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
