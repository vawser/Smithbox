using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSBugReportManagerImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSBugReportManagerImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A0)]
public unsafe struct CSBugReportManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x68)] public DLNonCopyable DLNonCopyable;
}
