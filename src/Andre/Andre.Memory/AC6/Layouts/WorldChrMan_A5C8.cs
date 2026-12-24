using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What WorldChrMan points to at 0xA5C8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("WorldChrMan+A5C8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct WorldChrMan_A5C8
{
    [FieldOffset(0xC)]
    public uint Unk_C;
}
