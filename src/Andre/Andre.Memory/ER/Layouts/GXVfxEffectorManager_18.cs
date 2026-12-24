using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What GXVFX::I::GXVfxEffectorManager points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("GXVFX::I::GXVfxEffectorManager+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct GXVfxEffectorManager_18
{
    [FieldOffset(0x0)] public ulong Unk_0;
    [FieldOffset(0x40)] public ulong Unk_40;
    [FieldOffset(0x58)] public ulong Unk_58;
}
