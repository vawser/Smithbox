using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::WorldSoundManImp points to at 0x5C38. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldSoundManImp+5C38")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct WorldSoundMan_5C38
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x2C)]
    public byte Unk_2C;

    [FieldOffset(0x30)]
    public ulong Unk_30;
}
