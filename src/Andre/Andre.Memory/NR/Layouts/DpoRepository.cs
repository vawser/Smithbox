using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::DpoRepositoryImp. Holds the loaded domain shaders (DPO)</summary>
[GameClass("CS::DpoRepositoryImp", Vtable = 0x2C93D58, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct DpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shaders by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CBBD20 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
