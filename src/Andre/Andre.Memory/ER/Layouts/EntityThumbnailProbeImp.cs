using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EntityThumbnailProbeImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EntityThumbnailProbeImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EntityThumbnailProbeImp
{
    /// <summary>Not named yet. Seen: passed as rcx to 268C470.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
