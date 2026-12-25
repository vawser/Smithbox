using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::FlverRepositoryImp. Holds the loaded models (FLVER)</summary>
[GameClass("CS::FlverRepositoryImp", Vtable = 0x2B74D08, Size = 0xA8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA8)]
public unsafe struct FlverRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded models by name</summary>
    [FieldOffset(0x78)]
    [Source("constructed here as a resource table; look-up and release go through it")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with CS::FlverRepositoryImp+A4; set to 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
