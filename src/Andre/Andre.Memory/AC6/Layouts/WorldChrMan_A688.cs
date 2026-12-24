using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What WorldChrMan points to at 0xA688. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("WorldChrMan+A688")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct WorldChrMan_A688
{
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
