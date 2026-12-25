using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CSGuiManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSGuiManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct CSGuiManager
{
    /// <summary>Not named yet. Seen: passed as rcx to 140B34.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: returned by 27F1020; passed as xmm0 to 2153380; asked for through 27F1020 by 23A350.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: returned by 27F1010; passed as xmm0 to 214E1D0; set through 27F1020 to 0, by 23A350.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;
}
