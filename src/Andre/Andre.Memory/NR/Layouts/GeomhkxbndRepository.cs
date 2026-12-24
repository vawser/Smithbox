using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::GeomhkxbndRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded asset collision binders (GEOMHKXBND)</summary>
[GameClass("CS::GeomhkxbndRepositoryImp", Vtable = 0x2CA5678)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GeomhkxbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded binders by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor E1E000 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;
}
