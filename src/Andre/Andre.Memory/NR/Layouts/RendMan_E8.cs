using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::RendManImp points to at 0xE8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+E8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct RendMan_E8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
