using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjHkBehManagerImplement points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjHkBehManagerImplement+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x218)]
public unsafe struct SprjHkBehManager_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0xA8)]
    public ulong Unk_A8;

    [FieldOffset(0xC0)]
    public ulong Unk_C0;

    [FieldOffset(0xD0)]
    public DLNonCopyable DLNonCopyable;
}
