using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What NS_SPRJ::SprjTaskImp points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("NS_SPRJ::SprjTaskImp+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct SprjTaskImp_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public nint Unk_40;

    [FieldOffset(0x78)]
    public nint Unk_78;

    [FieldOffset(0x80)]
    public nint Unk_80;

    [FieldOffset(0xB0)]
    public nint Unk_B0;
}
