using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSEventIns. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSEventIns", Vtable = 0x2A62F70)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x98)]
public unsafe struct CSEventIns
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x3C)] public ushort Unk_3C;
    [FieldOffset(0x68)] public ulong Unk_68;
    [FieldOffset(0x90)] public ulong Unk_90;
}
