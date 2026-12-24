using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSActionButtonManImp</summary>
[GameClass("CS::CSActionButtonManImp", Vtable = 0x2B4A230, Size = 0xC0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC0)]
public unsafe struct CSActionButtonMan
{
    [FieldOffset(0x0)] public nint Vtable;
    [FieldOffset(0x8)] public ulong Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public ulong Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public byte Unk_28;
    [FieldOffset(0x29)] public byte Unk_29;
    [FieldOffset(0x2A)] public byte Unk_2A;
    [FieldOffset(0x2B)] public byte Unk_2B;
    [FieldOffset(0x2C)] public uint Unk_2C;
    [FieldOffset(0x30)] public Vector4 Unk_30;
    [FieldOffset(0x40)] public Vector4 Unk_40;
    [FieldOffset(0x50)] public Vector4 Unk_50;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x60)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x68)] public float Unk_68;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x70)] public nint FD4TimeTemplate_float_70;
    [FieldOffset(0x78)] public float Unk_78;
    [FieldOffset(0x80)] public byte Unk_80;
    [FieldOffset(0x81)] public byte Unk_81;
    [FieldOffset(0x82)] public byte Unk_82;
    [FieldOffset(0x83)] public byte Unk_83;
    [FieldOffset(0x84)] public byte Unk_84;
    [FieldOffset(0x85)] public byte Unk_85;
    [FieldOffset(0x86)] public byte Unk_86;
    [FieldOffset(0x87)] public byte Unk_87;
    [FieldOffset(0x88)] public byte Unk_88;

    /// <summary>vtable of an embedded DLKR::DLPlainLightMutex, whose own fields aren't traced</summary>
    [FieldOffset(0x90)] public nint DLPlainLightMutex;
}
