using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::WorldSfxManImp points to at 0x48. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::WorldSfxManImp+48")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct WorldSfxMan_48
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::WorldSfxManImp+48.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
