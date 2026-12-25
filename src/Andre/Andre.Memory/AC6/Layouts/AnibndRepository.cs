using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::AnibndRepositoryImp. Holds the loaded animation binders</summary>
[GameClass("CS::AnibndRepositoryImp", Vtable = 0x3AE2E60, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct AnibndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The binders by name</summary>
    [FieldOffset(0x78)]
    [Source("1521A30 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
