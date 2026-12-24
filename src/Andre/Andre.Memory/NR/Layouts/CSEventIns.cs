using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSEventIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventIns", Vtable = 0x2C24F10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6C)]
public unsafe struct CSEventIns
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x3C)] public ushort Unk_3C;
    [FieldOffset(0x68)] public uint Unk_68;
}
