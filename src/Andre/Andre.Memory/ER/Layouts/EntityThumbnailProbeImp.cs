using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EntityThumbnailProbeImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EntityThumbnailProbeImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EntityThumbnailProbeImp
{
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
