using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>EntityThumbnailProbe. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("EntityThumbnailProbe")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct EntityThumbnailProbe
{
    [FieldOffset(0x8)]
    public ulong Unk_8;
}
