using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSPcKeyConfigImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPcKeyConfigImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x889)]
public unsafe struct CSPcKeyConfigImp
{
    [FieldOffset(0x0)] public byte Unk_0;
    [FieldOffset(0x4)] public byte Unk_4;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x440)] public Vector4 Unk_440;
    [FieldOffset(0x450)] public uint Unk_450;
    [FieldOffset(0x878)] public ulong Unk_878;
    [FieldOffset(0x880)] public ulong Unk_880;
    [FieldOffset(0x888)] public byte Unk_888;
}
