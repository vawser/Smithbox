using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrNavimeshCostEffectModule. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSChrNavimeshCostEffectModule", Vtable = 0x2C13548)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct CSChrNavimeshCostEffectModule
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0xA0)] public ulong Unk_A0;
    [FieldOffset(0xA8)] public ulong Unk_A8;
    [FieldOffset(0xC8)] public ulong Unk_C8;
}
