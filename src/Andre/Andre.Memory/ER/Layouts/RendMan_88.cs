using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::RendManImp points to at 0x88. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::RendManImp+88")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x21)]
public unsafe struct RendMan_88
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x20)]
    public byte Unk_20;
}
