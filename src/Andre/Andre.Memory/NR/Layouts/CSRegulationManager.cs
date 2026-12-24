using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRegulationManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSRegulationManagerImp", Vtable = 0x2CC44D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6A)]
public unsafe struct CSRegulationManager
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x40)] public uint Unk_40;
    [FieldOffset(0x44)] public uint Unk_44;
    [FieldOffset(0x48)] public uint Unk_48;
    [FieldOffset(0x69)] public byte Unk_69;
}
