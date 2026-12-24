using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSServerInterfaceImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSServerInterfaceImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1A8)]
public unsafe struct CSServerInterfaceImpl
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public uint Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public ulong Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x38)] public LoginJob* LoginJob;
    [FieldOffset(0x48)] public ulong Unk_48;
    [FieldOffset(0x50)] public ulong Unk_50;
    [FieldOffset(0x70)] public ulong Unk_70;
    [FieldOffset(0x80)] public ulong Unk_80;
    [FieldOffset(0x88)] public ulong Unk_88;
    [FieldOffset(0x90)] public ulong Unk_90;
    [FieldOffset(0xB0)] public ulong Unk_B0;
    [FieldOffset(0xC0)] public ulong Unk_C0;
    [FieldOffset(0xC8)] public ulong Unk_C8;
    [FieldOffset(0xD0)] public ulong Unk_D0;
    [FieldOffset(0xF0)] public ulong Unk_F0;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public uint Unk_108;
    [FieldOffset(0x10C)] public byte Unk_10C;

    /// <summary>vtable of an embedded Asterids::ASAllocator, whose own fields aren't traced</summary>
    [FieldOffset(0x110)] public nint ASAllocator;
    [FieldOffset(0x130)] public uint Unk_130;
    [FieldOffset(0x138)] public ulong Unk_138;
    [FieldOffset(0x144)] public byte Unk_144;
    [FieldOffset(0x148)] public ulong Unk_148;
    [FieldOffset(0x150)] public ulong Unk_150;
    [FieldOffset(0x168)] public ulong Unk_168;
    [FieldOffset(0x178)] public ulong Unk_178;
    [FieldOffset(0x180)] public ulong Unk_180;
    [FieldOffset(0x188)] public ulong Unk_188;
    [FieldOffset(0x1A0)] public float Unk_1A0;
    [FieldOffset(0x1A4)] public uint Unk_1A4;
}
