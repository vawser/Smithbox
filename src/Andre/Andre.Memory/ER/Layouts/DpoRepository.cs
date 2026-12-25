using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::DpoRepositoryImp. Holds the loaded domain shaders (DPO)</summary>
[GameClass("CS::DpoRepositoryImp", Vtable = 0x2B79710, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct DpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shaders by name</summary>
    [FieldOffset(0x78)]
    [Source("B79350 looks a shader up in it and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
