using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::StageRend points to at 0x758. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::StageRend+758")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x31)]
public unsafe struct StageRend_758
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x30)]
    public byte Unk_30;
}
