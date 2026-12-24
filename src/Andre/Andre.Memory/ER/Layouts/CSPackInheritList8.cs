using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPackInheritList8. Its size isn't known: the struct ends at the last field found. List of up to eight things to pack into a network buffer</summary>
[GameClass("CS::CSPackInheritList8", Vtable = 0x2A38CC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct CSPackInheritList8
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Number of entries</summary>
    [FieldOffset(0x50)]
    [Source("returned as the number of entries; the pack loops end at it")]
    public uint Count;
}
