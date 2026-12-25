using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::TpfRepositoryImp. Holds the loaded texture files (TPF)</summary>
[GameClass("CS::TpfRepositoryImp", Vtable = 0x3A8F940, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct TpfRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("135D830 looks a name up in it with 323A720 and adds a new one")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
