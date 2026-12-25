using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSMapbndRepositoryImp. Holds the loaded map binders</summary>
[GameClass("CS::CSMapbndRepositoryImp", Vtable = 0x2BAA7B8, Size = 0xA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct CSMapbndRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded map binders by name</summary>
    [FieldOffset(0x78)]
    [Source("CEC8C0 looks a file up in it and adds a new one")]
    public FD4ResCapHashHolder ResCaps;
}
