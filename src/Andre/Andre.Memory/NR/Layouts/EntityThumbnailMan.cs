using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EntityThumbnailManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::EntityThumbnailManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct EntityThumbnailMan
{
    [FieldOffset(0x9)] public byte Unk_9;
    [FieldOffset(0xA)] public byte Unk_A;
    [FieldOffset(0x50)] public ulong Unk_50;
}
