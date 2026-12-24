using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSAutoInvadePointImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSAutoInvadePointImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct CSAutoInvadePointImpl
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x50)] public ulong Unk_50;
}
