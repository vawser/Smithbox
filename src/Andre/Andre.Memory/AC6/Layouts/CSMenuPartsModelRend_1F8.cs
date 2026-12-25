using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::CSMenuPartsModelRend points to at 0x1F8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSMenuPartsModelRend+1F8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB1)]
public unsafe struct CSMenuPartsModelRend_1F8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: passed as r8 to 3B1690.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xB0)]
    public byte Unk_B0;
}
