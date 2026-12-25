using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::VpoRepositoryImp. Holds the loaded vertex shaders (VPO)</summary>
[GameClass("CS::VpoRepositoryImp", Vtable = 0x2B7ADB8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct VpoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded shaders by name</summary>
    [FieldOffset(0x78)]
    [Source("B7DBE0 looks a shader up in it and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
