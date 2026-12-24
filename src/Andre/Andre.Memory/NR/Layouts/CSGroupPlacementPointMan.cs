using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGroupPlacementPointManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGroupPlacementPointManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x27A)]
public unsafe struct CSGroupPlacementPointMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x278)] public byte Unk_278;
    [FieldOffset(0x279)] public byte Unk_279;
}
