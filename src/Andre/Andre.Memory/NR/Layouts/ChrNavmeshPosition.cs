using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x220. It has no vtable, so the game doesn't tell its name. Finds the navmesh face the character stands on.</summary>
[GameClass("CS::ChrIns+220")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ChrNavmeshPosition
{
    [FieldOffset(0x0)]
    public ulong Unk_0;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The character this belongs to.</summary>
    [FieldOffset(0x28)]
    [Source("4A6340 calls the character functions 3CED90, 3D4920 and 3D1110 with it")]
    public ChrIns* Owner;
}
