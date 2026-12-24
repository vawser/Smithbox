using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What RendMan points to at 0x198. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("RendMan+198")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB8)]
public unsafe struct RendMan_198
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0xB4)]
    public uint Unk_B4;
}
