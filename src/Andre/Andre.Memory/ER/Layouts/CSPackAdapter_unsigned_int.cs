using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPackAdapter&lt;unsigned int&gt;. Its size isn't known: the struct ends at the last field found. Packs one number into a network buffer and reads it back</summary>
[GameClass("CS::CSPackAdapter<unsigned int>", Vtable = 0x2A4D3C8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x11)]
public unsafe struct CSPackAdapter_unsigned_int
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>The number to pack</summary>
    [FieldOffset(0x8)]
    [Source("the number is copied from and to it")]
    public nint Value;

    /// <summary>True if the number is to be packed</summary>
    [FieldOffset(0x10)]
    [Source("nothing is packed when it is not set")]
    public bool IsIncluded;
}
