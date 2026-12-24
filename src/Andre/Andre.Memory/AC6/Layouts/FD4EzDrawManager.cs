using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4EzDrawManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4EzDrawManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4EzDrawManager
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
