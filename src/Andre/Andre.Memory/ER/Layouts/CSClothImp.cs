using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSClothImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSClothImp", Vtable = 0x2B948E0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x54)]
public unsafe struct CSClothImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>vtable of an embedded FD4::FD4TimeTemplate&lt;float&gt;, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint FD4TimeTemplate_float;

    [FieldOffset(0x30)]
    public uint Unk_30;

    [FieldOffset(0x38)]
    public uint Unk_38;

    [FieldOffset(0x3C)]
    public uint Unk_3C;

    [FieldOffset(0x40)]
    public byte Unk_40;

    [FieldOffset(0x41)]
    public byte Unk_41;

    [FieldOffset(0x42)]
    public byte Unk_42;

    [FieldOffset(0x43)]
    public byte Unk_43;

    [FieldOffset(0x44)]
    public byte Unk_44;

    [FieldOffset(0x48)]
    public uint Unk_48;

    [FieldOffset(0x4C)]
    public float Unk_4C;

    [FieldOffset(0x50)]
    public float Unk_50;
}
