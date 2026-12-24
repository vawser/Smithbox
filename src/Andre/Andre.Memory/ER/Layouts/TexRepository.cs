using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::TexRepositoryImp. Holds the loaded textures</summary>
[GameClass("CS::TexRepositoryImp", Vtable = 0x2B7BC50, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct TexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded textures by name</summary>
    [FieldOffset(0x78)]
    [Source("constructed here as a resource table; look-up and release go through it")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Lock of ResCaps</summary>
    [FieldOffset(0xA0)]
    [Source("taken around look-up and release in ResCaps")]
    public DLPlainLightMutex ResCapsLock;
}
