using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::OpenFieldChrSet. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::OpenFieldChrSet", Vtable = 0x2C19B48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC898)]
public unsafe struct OpenFieldChrSet
{
    [FieldOffset(0x0)] public ChrSet Base;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x60)] public ulong Unk_60;
    [FieldOffset(0x6480)] public ulong Unk_6480;
    [FieldOffset(0xC890)] public ulong Unk_C890;
}
