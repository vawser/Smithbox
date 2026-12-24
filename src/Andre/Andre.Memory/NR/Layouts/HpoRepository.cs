using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::HpoRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded hull shaders (HPO)</summary>
[GameClass("CS::HpoRepositoryImp", Vtable = 0x2C94408)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct HpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shaders by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CBD8E0 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
