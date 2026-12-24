using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What WorldChrMan points to at 0xA5A0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("WorldChrMan+A5A0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x310)]
public unsafe struct PlayerIns
{
    [FieldOffset(0x308)]
    [Source("SpEffect give trace")]
    public nint SpecialEffect;
}
