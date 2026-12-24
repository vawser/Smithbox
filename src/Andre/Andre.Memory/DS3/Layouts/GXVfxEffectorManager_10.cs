using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What GXVFX::GXVfxEffectorManager points to at 0x10. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXVFX::GXVfxEffectorManager+10")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXVfxEffectorManager_10
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x18)]
    public ulong Unk_18;

    [FieldOffset(0x40)]
    public ulong Unk_40;

    [FieldOffset(0x48)]
    public ulong Unk_48;

    [FieldOffset(0x50)]
    public ulong Unk_50;

    [FieldOffset(0x58)]
    public ulong Unk_58;
}
