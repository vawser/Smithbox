using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::GfxRepositoryImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::GfxRepositoryImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct GfxRepository
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::GfxRepositoryImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
