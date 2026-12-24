using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CSWorldNvmManager. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CSWorldNvmManager")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x89A0)]
public unsafe struct CSWorldNvmManager
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4)]
    public uint Unk_4;

    [FieldOffset(0x8)]
    public uint Unk_8;

    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x14)]
    public uint Unk_14;

    [FieldOffset(0x18)]
    public uint Unk_18;

    [FieldOffset(0x8488)]
    public uint Unk_8488;

    [FieldOffset(0x8490)]
    public ulong Unk_8490;

    [FieldOffset(0x8498)]
    public uint Unk_8498;

    [FieldOffset(0x84A0)]
    public ulong Unk_84A0;

    [FieldOffset(0x84A8)]
    public uint Unk_84A8;

    [FieldOffset(0x84B0)]
    public ulong Unk_84B0;

    [FieldOffset(0x84B8)]
    public uint Unk_84B8;

    [FieldOffset(0x84C0)]
    public ulong Unk_84C0;

    [FieldOffset(0x8600)]
    public ulong Unk_8600;

    [FieldOffset(0x8608)]
    public ulong Unk_8608;

    [FieldOffset(0x8610)]
    public ulong Unk_8610;

    [FieldOffset(0x8618)]
    public ulong Unk_8618;

    [FieldOffset(0x8620)]
    public uint Unk_8620;

    [FieldOffset(0x8628)]
    public ulong Unk_8628;

    [FieldOffset(0x8638)]
    public ulong Unk_8638;

    [FieldOffset(0x8660)]
    public float Unk_8660;

    [FieldOffset(0x8664)]
    public float Unk_8664;

    [FieldOffset(0x8668)]
    public float Unk_8668;

    [FieldOffset(0x866C)]
    public float Unk_866C;

    [FieldOffset(0x8670)]
    public float Unk_8670;

    [FieldOffset(0x8674)]
    public float Unk_8674;

    [FieldOffset(0x8678)]
    public float Unk_8678;

    [FieldOffset(0x867C)]
    public float Unk_867C;

    [FieldOffset(0x8680)]
    public float Unk_8680;

    [FieldOffset(0x8684)]
    public float Unk_8684;

    [FieldOffset(0x8688)]
    public float Unk_8688;

    [FieldOffset(0x868C)]
    public float Unk_868C;

    [FieldOffset(0x86A0)]
    public float Unk_86A0;

    [FieldOffset(0x86A4)]
    public float Unk_86A4;

    [FieldOffset(0x86A8)]
    public float Unk_86A8;

    [FieldOffset(0x86AC)]
    public float Unk_86AC;

    [FieldOffset(0x86B0)]
    public ulong Unk_86B0;

    [FieldOffset(0x86B8)]
    public ulong Unk_86B8;

    [FieldOffset(0x86C0)]
    public ulong Unk_86C0;

    [FieldOffset(0x86D0)]
    public byte Unk_86D0;

    [FieldOffset(0x86DC)]
    public byte Unk_86DC;

    [FieldOffset(0x8700)]
    public ulong Unk_8700;

    [FieldOffset(0x8708)]
    public ulong Unk_8708;

    [FieldOffset(0x871C)]
    public byte Unk_871C;

    [FieldOffset(0x8723)]
    public byte Unk_8723;

    [FieldOffset(0x8724)]
    public byte Unk_8724;

    [FieldOffset(0x8978)]
    public ulong Unk_8978;

    [FieldOffset(0x8980)]
    public ulong Unk_8980;

    [FieldOffset(0x8990)]
    public ulong Unk_8990;

    [FieldOffset(0x8998)]
    public ulong Unk_8998;
}
