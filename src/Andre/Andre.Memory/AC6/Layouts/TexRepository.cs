using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::TexRepositoryImp. Holds the loaded textures</summary>
[GameClass("CS::TexRepositoryImp", Vtable = 0x3A8F1F8, Size = 0xF0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF0)]
public unsafe struct TexRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The textures by name</summary>
    [FieldOffset(0x78)]
    [Source("C68B20 looks a name up in it with 323A720")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Lock of ResCaps</summary>
    [FieldOffset(0xA0)]
    [Source("C68B20 and 1358BE0 take it around look-up and release in ResCaps")]
    public DLPlainLightMutex ResCapsLock;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xDA)]
    public byte Unk_DA;
}
