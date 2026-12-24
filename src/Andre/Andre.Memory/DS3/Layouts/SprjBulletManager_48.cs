using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What SprjBulletManager points to at 0x48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("SprjBulletManager+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4720)]
public unsafe struct SprjBulletManager_48
{
    [FieldOffset(0x0)]
    public uint Unk_0;

    [FieldOffset(0x4710)]
    public uint Unk_4710;

    [FieldOffset(0x4718)]
    public SprjBulletManager_48* Unk_4718;
}
