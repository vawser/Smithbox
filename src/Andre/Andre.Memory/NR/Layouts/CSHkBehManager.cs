using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSHkBehManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSHkBehManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x6E)]
public unsafe struct CSHkBehManager
{
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public ulong Unk_38;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public ulong Unk_58;
    [FieldOffset(0x68)] public int Unk_68;
    [FieldOffset(0x6C)] public byte Unk_6C;
    [FieldOffset(0x6D)] public byte Unk_6D;
}
