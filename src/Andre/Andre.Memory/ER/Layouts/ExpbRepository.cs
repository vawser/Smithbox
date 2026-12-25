using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::ExpbRepositoryImp. Holds the loaded expression files</summary>
[GameClass("CS::ExpbRepositoryImp", Vtable = 0x2BA8C68, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct ExpbRepository
{
    [FieldOffset(0x0)]
    public FD4ResCap Base;

    /// <summary>The loaded files by name</summary>
    [FieldOffset(0x78)]
    [Source("constructed here as a resource table; look-up and release go through it")]
    public FD4ResCapHashHolder ResCaps;

    /// <summary>Not named yet. Seen: compared with FD4::FD4ResCap+78; set to 0.</summary>
    [FieldOffset(0xA0)]
    public ulong Unk_A0;
}
