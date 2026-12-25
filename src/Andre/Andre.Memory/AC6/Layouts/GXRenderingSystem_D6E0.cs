using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What GXSR::GXRenderingSystem points to at 0xD6E0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+D6E0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public unsafe struct GXRenderingSystem_D6E0
{
    /// <summary>Not named yet. Seen: is an index into a table; tested for 0; set to 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Not named yet. Seen: tested for 0; set to 0.</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    [FieldOffset(0x40)]
    public uint Unk_40;
}
