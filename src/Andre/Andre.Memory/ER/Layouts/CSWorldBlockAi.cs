using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSWorldBlockAi. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSWorldBlockAi", Vtable = 0x2A29410)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x80)]
public unsafe struct CSWorldBlockAi
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x78)]
    public ulong Unk_78;
}
