using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldNvmManagerImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldNvmManagerImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x9BE0)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x9698)] public uint Unk_9698;
    [FieldOffset(0x96A0)] public ulong Unk_96A0;
    [FieldOffset(0x96A8)] public uint Unk_96A8;
    [FieldOffset(0x96B0)] public ulong Unk_96B0;
    [FieldOffset(0x96B8)] public uint Unk_96B8;
    [FieldOffset(0x96C0)] public ulong Unk_96C0;
    [FieldOffset(0x96C8)] public uint Unk_96C8;
    [FieldOffset(0x96D0)] public ulong Unk_96D0;
    [FieldOffset(0x97E0)] public ulong Unk_97E0;
    [FieldOffset(0x97E8)] public ulong Unk_97E8;
    [FieldOffset(0x97F0)] public ulong Unk_97F0;
    [FieldOffset(0x97F8)] public ulong Unk_97F8;
    [FieldOffset(0x9800)] public uint Unk_9800;
    [FieldOffset(0x9810)] public ulong Unk_9810;
    [FieldOffset(0x9820)] public ulong Unk_9820;
    [FieldOffset(0x9838)] public ulong Unk_9838;
    [FieldOffset(0x98A0)] public ulong Unk_98A0;
    [FieldOffset(0x98A8)] public ulong Unk_98A8;
    [FieldOffset(0x98C4)] public byte Unk_98C4;
    [FieldOffset(0x98CE)] public byte Unk_98CE;
    [FieldOffset(0x9B48)] public ulong Unk_9B48;
    [FieldOffset(0x9B50)] public ulong Unk_9B50;
    [FieldOffset(0x9B60)] public ulong Unk_9B60;
    [FieldOffset(0x9BA8)] public ulong Unk_9BA8;
    [FieldOffset(0x9BB0)] public ulong Unk_9BB0;
    [FieldOffset(0x9BD0)] public ulong Unk_9BD0;
    [FieldOffset(0x9BD8)] public ulong Unk_9BD8;
}
