using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CSGuiManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSGuiManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct CSGuiManager
{
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x28)]
    public byte Unk_28;
}
