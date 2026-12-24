using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlaylogSystemImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSPlaylogSystemImp", Vtable = 0x2CCC8D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x130)]
public unsafe struct CSPlaylogSystem
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public byte Unk_10;
    [FieldOffset(0x11)] public byte Unk_11;
    [FieldOffset(0x12)] public byte Unk_12;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x38)] public ulong Unk_38;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x48)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x50)] public uint Unk_50;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x58)] public nint FD4TimeTemplate_float_58;
    [FieldOffset(0x60)] public float Unk_60;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x68)] public nint FD4TimeTemplate_float_68;
    [FieldOffset(0x70)] public float Unk_70;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x78)] public nint FD4TimeTemplate_float_78;
    [FieldOffset(0x80)] public float Unk_80;
    [FieldOffset(0xC8)] public byte Unk_C8;
    [FieldOffset(0xCC)] public uint Unk_CC;
    [FieldOffset(0xD0)] public uint Unk_D0;
    [FieldOffset(0xE0)] public ulong Unk_E0;
    [FieldOffset(0xE8)] public ulong Unk_E8;
    [FieldOffset(0xF0)] public uint Unk_F0;
    [FieldOffset(0xF4)] public byte Unk_F4;
    [FieldOffset(0x100)] public ulong Unk_100;
    [FieldOffset(0x108)] public ulong Unk_108;
    [FieldOffset(0x110)] public ulong Unk_110;
    [FieldOffset(0x118)] public ulong Unk_118;
    [FieldOffset(0x120)] public ulong Unk_120;
    [FieldOffset(0x128)] public ulong Unk_128;
}
