using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CsChrProxy</summary>
[GameClass("CS::CsChrProxy", Vtable = 0x2C9E6A0, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CsChrProxy
{
    [FieldOffset(0x0)]
    public CSPhysIns Base;

    [FieldOffset(0x60)]
    public CsChrProxy* Unk_60;

    [FieldOffset(0x7A)]
    public ushort Unk_7A;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ulong Unk_88;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public uint Unk_B8;
}
