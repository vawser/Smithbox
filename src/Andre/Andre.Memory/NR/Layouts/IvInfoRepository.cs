using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::IvInfoRepositoryImp. Holds the loaded irradiance volume information</summary>
[GameClass("CS::IvInfoRepositoryImp", Vtable = 0x2C92A50, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct IvInfoRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructor CA3850 has it set up as a resource table by 27D3820")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
