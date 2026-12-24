using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjFD4LocationImp points to at 0x9E8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjFD4LocationImp+9E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4C)]
public unsafe struct SprjFD4Location_9E8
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
    public uint Unk_48;
}
