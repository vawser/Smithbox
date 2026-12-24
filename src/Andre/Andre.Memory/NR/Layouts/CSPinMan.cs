using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPinManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPinManImp", Vtable = 0x2C79EC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x59)]
public unsafe struct CSPinMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public byte Unk_20;
    [FieldOffset(0x21)] public byte Unk_21;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public byte Unk_30;
    [FieldOffset(0x34)] public uint Unk_34;
    [FieldOffset(0x38)] public byte Unk_38;
    [FieldOffset(0x39)] public byte Unk_39;
    [FieldOffset(0x40)] public float Unk_40;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x58)] public byte Unk_58;
}
