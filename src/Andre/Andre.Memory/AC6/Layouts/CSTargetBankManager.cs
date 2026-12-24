using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSTargetBankManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSTargetBankManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSTargetBankManager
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
    public float Unk_20;

    [FieldOffset(0x24)]
    public float Unk_24;
}
