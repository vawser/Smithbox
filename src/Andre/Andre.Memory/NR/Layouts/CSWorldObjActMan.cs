using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSWorldObjActManImpl. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldObjActManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x65A1)]
public unsafe struct CSWorldObjActMan
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x8)] public int Unk_8;
    [FieldOffset(0x10)] public ulong Unk_10;
    [FieldOffset(0x18)] public uint Unk_18;
    [FieldOffset(0x20)] public ulong Unk_20;
    [FieldOffset(0x28)] public int Unk_28;
    [FieldOffset(0x30)] public ulong Unk_30;
    [FieldOffset(0x6480)] public ulong Unk_6480;
    [FieldOffset(0x6570)] public uint Unk_6570;
    [FieldOffset(0x6578)] public ulong Unk_6578;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x6580)] public nint FD4TimeTemplate_float;
    [FieldOffset(0x6588)] public float Unk_6588;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x6590)] public nint FD4TimeTemplate_float_6590;
    [FieldOffset(0x6598)] public float Unk_6598;
    [FieldOffset(0x65A0)] public byte Unk_65A0;
}
