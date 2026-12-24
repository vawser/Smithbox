using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldNvmManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldNvmManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x89A0)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x8488)] public uint Unk_8488;
    [FieldOffset(0x8490)] public ulong Unk_8490;
    [FieldOffset(0x8498)] public uint Unk_8498;
    [FieldOffset(0x84A0)] public ulong Unk_84A0;
    [FieldOffset(0x84A8)] public uint Unk_84A8;
    [FieldOffset(0x84B0)] public ulong Unk_84B0;
    [FieldOffset(0x84B8)] public uint Unk_84B8;
    [FieldOffset(0x84C0)] public ulong Unk_84C0;
    [FieldOffset(0x8600)] public ulong Unk_8600;
    [FieldOffset(0x8608)] public ulong Unk_8608;
    [FieldOffset(0x8610)] public ulong Unk_8610;
    [FieldOffset(0x8618)] public ulong Unk_8618;
    [FieldOffset(0x8620)] public uint Unk_8620;
    [FieldOffset(0x8628)] public ulong Unk_8628;
    [FieldOffset(0x86B0)] public ulong Unk_86B0;
    [FieldOffset(0x86B8)] public ulong Unk_86B8;
    [FieldOffset(0x8700)] public ulong Unk_8700;
    [FieldOffset(0x8708)] public ulong Unk_8708;
    [FieldOffset(0x871C)] public byte Unk_871C;
    [FieldOffset(0x8723)] public byte Unk_8723;
    [FieldOffset(0x8724)] public byte Unk_8724;
    [FieldOffset(0x8978)] public ulong Unk_8978;
    [FieldOffset(0x8980)] public ulong Unk_8980;
    [FieldOffset(0x8990)] public ulong Unk_8990;
    [FieldOffset(0x8998)] public ulong Unk_8998;
}
