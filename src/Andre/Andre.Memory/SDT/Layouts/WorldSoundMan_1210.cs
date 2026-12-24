using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::WorldSoundManImp points to at 0x1210. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::WorldSoundManImp+1210")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x2B7)]
public unsafe struct WorldSoundMan_1210
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x20)]
    public ulong Unk_20;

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

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x70)]
    public SprjEzVoidTask_SprjEzTask EzVoidTask_SprjEzTask;

    [FieldOffset(0x1E0)]
    public ulong Unk_1E0;

    [FieldOffset(0x2B4)]
    public byte Unk_2B4;

    [FieldOffset(0x2B5)]
    public byte Unk_2B5;

    [FieldOffset(0x2B6)]
    public byte Unk_2B6;
}
