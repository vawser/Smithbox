using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::HkxpwvRepositoryImp. Its size isn't known: the struct ends at the last field found. Holds the loaded HKXPWV files</summary>
[GameClass("CS::HkxpwvRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA0)]
public unsafe struct HkxpwvRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::HkxpwvRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>The files by name</summary>
    [FieldOffset(0x78)]
    [Source("14CF810 looks a name up in it with 323A720")]
    public FD4ResCapHashHolder ResCaps;
}
