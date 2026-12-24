using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSGaitemImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSGaitemImp", Vtable = 0x2C32260)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x19032)]
public unsafe struct CSGaitemImp
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x19008)] public int Unk_19008;
    [FieldOffset(0x1900C)] public uint Unk_1900C;
    [FieldOffset(0x19010)] public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;
    [FieldOffset(0x19028)] public ulong Unk_19028;
    [FieldOffset(0x19030)] public byte Unk_19030;
    [FieldOffset(0x19031)] public byte Unk_19031;
}
