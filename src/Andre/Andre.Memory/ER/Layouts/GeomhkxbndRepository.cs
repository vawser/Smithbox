using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::GeomhkxbndRepositoryImp. Holds the loaded asset collision binders (GEOMHKXBND)</summary>
[GameClass("CS::GeomhkxbndRepositoryImp", Vtable = 0x2BA5A88, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct GeomhkxbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded binders by name</summary>
    [FieldOffset(0x78)]
    [Source("CD5DD0 looks a file up in it and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
