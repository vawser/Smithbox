using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::EsdRepositoryImp. Holds the loaded state scripts (ESD)</summary>
[GameClass("CS::EsdRepositoryImp", Vtable = 0x3AE58A8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct EsdRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The scripts by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor 152F610 has it set up as a resource table by 323A870")]
    public FD4ResCapHashHolder ResCaps;
}
