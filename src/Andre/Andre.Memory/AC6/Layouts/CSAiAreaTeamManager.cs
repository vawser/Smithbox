using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSAiAreaTeamManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSAiAreaTeamManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x24)]
public unsafe struct CSAiAreaTeamManager
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public int Unk_20;
}
