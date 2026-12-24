using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldNvmManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldNvmManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x7350)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x6DF0)] public ulong Unk_6DF0;
    [FieldOffset(0x6DF8)] public uint Unk_6DF8;
    [FieldOffset(0x6E00)] public ulong Unk_6E00;
    [FieldOffset(0x6E08)] public uint Unk_6E08;
    [FieldOffset(0x6E10)] public ulong Unk_6E10;
    [FieldOffset(0x6E18)] public uint Unk_6E18;
    [FieldOffset(0x6E20)] public ulong Unk_6E20;
    [FieldOffset(0x6E28)] public uint Unk_6E28;
    [FieldOffset(0x6E30)] public ulong Unk_6E30;
    [FieldOffset(0x6F20)] public ulong Unk_6F20;
    [FieldOffset(0x6F28)] public ulong Unk_6F28;
    [FieldOffset(0x6F30)] public ulong Unk_6F30;
    [FieldOffset(0x6F38)] public ulong Unk_6F38;
    [FieldOffset(0x6F40)] public uint Unk_6F40;
    [FieldOffset(0x6F44)] public float Unk_6F44;
    [FieldOffset(0x6F48)] public float Unk_6F48;
    [FieldOffset(0x6F4C)] public uint Unk_6F4C;
    [FieldOffset(0x6F60)] public ulong Unk_6F60;
    [FieldOffset(0x6F70)] public ulong Unk_6F70;
    [FieldOffset(0x6FC8)] public byte Unk_6FC8;
    [FieldOffset(0x7034)] public uint Unk_7034;
    [FieldOffset(0x7288)] public ulong Unk_7288;
    [FieldOffset(0x7290)] public ulong Unk_7290;
    [FieldOffset(0x72A0)] public ulong Unk_72A0;
    [FieldOffset(0x72A8)] public byte Unk_72A8;
    [FieldOffset(0x72E8)] public ulong Unk_72E8;
    [FieldOffset(0x72F0)] public ulong Unk_72F0;
    [FieldOffset(0x72F8)] public ulong Unk_72F8;
    [FieldOffset(0x7310)] public ulong Unk_7310;
    [FieldOffset(0x7318)] public ulong Unk_7318;
    [FieldOffset(0x7320)] public ulong Unk_7320;
    [FieldOffset(0x7340)] public ulong Unk_7340;
    [FieldOffset(0x7348)] public ulong Unk_7348;
}
