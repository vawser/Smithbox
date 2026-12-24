using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What GXSR::GXRenderingSystem points to at 0x4DF0. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXSR::GXRenderingSystem+4DF0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct GXRenderingSystem_4DF0
{
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public ulong Unk_28;

    [FieldOffset(0x40)]
    public ulong Unk_40;
}
