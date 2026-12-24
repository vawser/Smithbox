using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNecroBuddyManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSNecroBuddyManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSNecroBuddyMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public uint Unk_38;
    [FieldOffset(0x3C)] public uint Unk_3C;
    [FieldOffset(0x48)] public ulong Unk_48;
}
