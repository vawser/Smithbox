using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::CSMemoryImp</summary>
[GameClass("NS_SPRJ::CSMemoryImp", Vtable = 0x29A3E18, Size = 0x2F0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2F0)]
public unsafe struct CSMemoryImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSMemoryImp_8* Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x28)]
    public nint Unk_28;

    [FieldOffset(0x40)]
    public nint Unk_40;

    [FieldOffset(0x58)]
    public nint Unk_58;

    [FieldOffset(0x70)]
    public nint Unk_70;

    [FieldOffset(0x88)]
    public uint Unk_88;

    [FieldOffset(0x90)]
    public ushort Unk_90;

    [FieldOffset(0xA0)]
    public ulong Unk_A0;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0x2E8)]
    public byte Unk_2E8;
}
