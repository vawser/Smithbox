using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSBugReportManagerImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBugReportManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xCF)]
public unsafe struct CSBugReportManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x68)]
    public nint DLNonCopyable;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x98)]
    public nint FD4TimeTemplate_float;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0xCD)]
    public byte Unk_CD;

    [FieldOffset(0xCE)]
    public byte Unk_CE;
}
