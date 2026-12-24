using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldNvvManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldNvvManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x821C)]
public unsafe struct CSWorldNvvManager
{
    [FieldOffset(0x80B8)] public uint Unk_80B8;
    [FieldOffset(0x8200)] public ulong Unk_8200;
    [FieldOffset(0x8208)] public ulong Unk_8208;
    [FieldOffset(0x8210)] public ulong Unk_8210;
    [FieldOffset(0x8218)] public uint Unk_8218;
}
