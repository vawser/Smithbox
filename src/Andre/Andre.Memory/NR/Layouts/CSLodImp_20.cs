using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::CSLodImp points to at 0x20. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSLodImp+20")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSLodImp_20
{
    /// <summary>First level of detail item in use.</summary>
    [FieldOffset(0x0)]
    [Source("C94250 and C95F60 start here and follow the pointer at 80 of each item")]
    public nint First;
}
