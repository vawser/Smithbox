using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRebornBuddyManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRebornBuddyManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x160)]
public unsafe struct CSRebornBuddyMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x1C)] public uint Unk_1C;
    [FieldOffset(0x28)] public DLNonCopyable DLNonCopyable;
}
