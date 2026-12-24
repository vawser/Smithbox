using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSRapidReentryHelper. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSRapidReentryHelper")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct CSRapidReentryHelper
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0xC)]
    public uint Unk_C;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x38)]
    public ulong Unk_38;
}
