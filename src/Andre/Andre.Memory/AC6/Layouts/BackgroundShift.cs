using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::FieldArea points to at 0x528. It has no vtable, so the game doesn't tell its name. Moves the background around a base character. Event scripts name the character, assets, map pieces and areas that take part (EMEVD 2016)</summary>
[GameClass("CS::FieldArea+528", Size = 0x22A0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x22A0)]
public unsafe struct BackgroundShift
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::FieldArea+528.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Handle of the character the background moves around; -1 for none.</summary>
    [FieldOffset(0x10)]
    [Source("B25590 stores it and starts Shift again when it changes, B25290 tests whether a character is the base")]
    public long BaseCharacterHandle;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x60)]
    public ulong Unk_60;

    [FieldOffset(0x80)]
    public ulong Unk_80;

    /// <summary>How far the background has moved.</summary>
    [FieldOffset(0x120)]
    [Source("B25590 sets it to no movement for a new base character, B25250 gives it to the physics")]
    public Matrix4x4 Shift;

    [FieldOffset(0x190)]
    public ulong Unk_190;

    [FieldOffset(0x1F90)]
    public ulong Unk_1F90;

    [FieldOffset(0x2170)]
    public ulong Unk_2170;

    [FieldOffset(0x2178)]
    public ulong Unk_2178;

    [FieldOffset(0x2190)]
    public ulong Unk_2190;
}
