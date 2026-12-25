using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSLodImp points to at 0x390. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSLodImp+390")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSLodImp_390
{
    /// <summary>First level of detail item in use.</summary>
    [FieldOffset(0x0)]
    [Source("1307350, 1308EE0 and 1309040 start here and follow the pointer at 98 of each item")]
    public nint First;
}
