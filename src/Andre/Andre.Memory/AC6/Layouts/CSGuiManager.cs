using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSGuiManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSGuiManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x29)]
public unsafe struct CSGuiManager
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CSGuiManager.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with 0; passed as rcx to 12D9D20; passed as rcx to 3253980.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0; returned by 3239B40; passed as xmm0 to 292A3B0.</summary>
    [FieldOffset(0x28)]
    public byte Unk_28;
}
