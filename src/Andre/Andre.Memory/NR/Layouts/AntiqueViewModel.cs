using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::AntiqueViewModel</summary>
[GameClass("CS::AntiqueViewModel", Vtable = 0x2C46BD0, Size = 0x220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x220)]
public unsafe struct AntiqueViewModel
{
    [FieldOffset(0x0)]
    public MenuViewModel Base;

    /// <summary>Not named yet. Seen: passed as rdx to 23BD5E0.</summary>
    [FieldOffset(0x58)]
    public uint Unk_58;
}
