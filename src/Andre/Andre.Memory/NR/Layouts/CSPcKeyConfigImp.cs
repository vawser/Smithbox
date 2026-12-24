using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPcKeyConfigImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPcKeyConfigImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x69)]
public unsafe struct CSPcKeyConfigImp
{
    [FieldOffset(0x0)] public uint Unk_0;
    [FieldOffset(0x4)] public byte Unk_4;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x49)] public byte Unk_49;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x68)] public byte Unk_68;
}
