using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>WorldAreaWeather. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("WorldAreaWeather")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x72C)]
public unsafe struct WorldAreaWeather
{
    [FieldOffset(0x0)] public uint Unk_0;
    [FieldOffset(0x4)] public uint Unk_4;
    [FieldOffset(0x8)] public byte Unk_8;
    [FieldOffset(0xC)] public short Unk_C;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public uint Unk_30;
    [FieldOffset(0x3A)] public ushort Unk_3A;
    [FieldOffset(0x58)] public float Unk_58;
    [FieldOffset(0x81)] public byte Unk_81;
    [FieldOffset(0x84)] public uint Unk_84;
    [FieldOffset(0x670)] public ulong Unk_670;
    [FieldOffset(0x680)] public float Unk_680;
    [FieldOffset(0x688)] public float Unk_688;
    [FieldOffset(0x728)] public float Unk_728;
}
