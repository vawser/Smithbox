using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CpoRepositoryImp. Holds the loaded compute shaders (CPO)</summary>
[GameClass("CS::CpoRepositoryImp", Vtable = 0x2B79308, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shaders by name</summary>
    [FieldOffset(0x78)]
    [Source("B78640 looks a shader up in it and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
