using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::CSFileImp points to at 0x18. It has no vtable, so the game doesn't tell its name.</summary>
[GameClass("CS::CSFileImp+18")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x8)]
public unsafe struct CSFileImp_18
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 8 of CS::CSFileImp+18.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;
}
