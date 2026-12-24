using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FaceGenManImp. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::FaceGenManImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x178)]
public unsafe struct FaceGenMan
{
    [FieldOffset(0x8)]
    public FrpgFgCtlIns* FgCtlIns;

    [FieldOffset(0x10)]
    public FrpgFgEgtIns* FgEgtIns;

    [FieldOffset(0x18)]
    public FrpgFgMeanImageIns* FgMeanImageIns;

    [FieldOffset(0x20)]
    public FrpgFgMeanImageIns* FgMeanImageIns_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xB0)]
    public ulong Unk_B0;

    [FieldOffset(0xB8)]
    public ulong Unk_B8;

    [FieldOffset(0x170)]
    public ulong Unk_170;
}
