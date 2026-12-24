using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::RendManImp points to at 0xE0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct RendMan_E0
{
    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}
