using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>What SprjHkBehManager points to at 0x8. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("SprjHkBehManager+8")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SprjHkBehManager_8
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
