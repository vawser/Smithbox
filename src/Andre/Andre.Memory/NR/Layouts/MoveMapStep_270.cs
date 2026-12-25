using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::MoveMapStep points to at 0x270. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::MoveMapStep+270")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC3)]
public unsafe struct MoveMapStep_270
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::MoveMapStep+270.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Not named yet. Seen: compared with GameDataMan&lt;CS::GameDataMan&gt;+DE PlayPhase; set to GameDataMan&lt;CS::GameDataMan&gt;+DE PlayPhase.</summary>
    [FieldOffset(0xA8)]
    public byte Unk_A8;

    /// <summary>Not named yet. Seen: bits 1 tested; and FDh; and FEh.</summary>
    [FieldOffset(0xA9)]
    public byte Unk_A9;

    /// <summary>Not named yet. Seen: and 1; and FEh; or 1.</summary>
    [FieldOffset(0xC2)]
    public byte Unk_C2;
}
