using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::IvInfoRepositoryImp. Holds the loaded irradiance volume information</summary>
[GameClass("CS::IvInfoRepositoryImp", Vtable = 0x2B763C8, Size = 0xB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct IvInfoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructed here as a resource table; look-up and release go through it")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA8)]
    public ulong Unk_A8;
}
