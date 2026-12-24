using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSMemoryImp</summary>
[GameClass("NS_SPRJ::CSMemoryImp", Vtable = 0x2BBAC70, Size = 0x2B8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B8)]
public unsafe struct CSMemoryImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSMemoryImp_8* Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public CSMemoryImp_20* Unk_20;

    [FieldOffset(0x28)]
    public uint Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public CSMemoryImp_38* Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;

    [FieldOffset(0x48)]
    public int Unk_48;

    [FieldOffset(0x50)]
    public uint Unk_50;

    [FieldOffset(0x260)]
    public ulong Unk_260;

    [FieldOffset(0x278)]
    public ulong Unk_278;

    [FieldOffset(0x2B0)]
    public byte Unk_2B0;
}
