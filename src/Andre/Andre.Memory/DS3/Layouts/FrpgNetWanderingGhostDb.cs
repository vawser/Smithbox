using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::FrpgNetWanderingGhostDb</summary>
[GameClass("NS_SPRJ::FrpgNetWanderingGhostDb", Vtable = 0x27BBFE8, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct FrpgNetWanderingGhostDb
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x68)]
    public ulong Unk_68;

    [FieldOffset(0x70)]
    public ulong Unk_70;

    [FieldOffset(0x7C)]
    public uint Unk_7C;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    [FieldOffset(0x88)]
    public ushort Unk_88;
}
