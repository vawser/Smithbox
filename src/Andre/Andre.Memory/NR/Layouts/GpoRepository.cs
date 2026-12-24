using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GpoRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded geometry shaders (GPO)</summary>
[GameClass("CS::GpoRepositoryImp", Vtable = 0x2C941E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shaders by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CBCE80 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
