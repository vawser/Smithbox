using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::GeombndRepositoryImp. Holds the loaded asset binders (GEOMBND)</summary>
[GameClass("CS::GeombndRepositoryImp", Vtable = 0x3AE3910, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GeombndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The binders by name</summary>
    [FieldOffset(0x78)]
    [Source("1526730 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
