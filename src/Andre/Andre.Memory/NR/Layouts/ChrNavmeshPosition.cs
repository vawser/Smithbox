using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>What CS::ChrIns points to at 0x220. It has no vtable, so the game doesn't tell its name. Finds the navmesh face the character stands on.</summary>
[GameClass("CS::ChrIns+220")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct ChrNavmeshPosition
{
    /// <summary>Navmesh face under the character; null when none was found.</summary>
    [FieldOffset(0x0)]
    [Source("29CBB0 looks the face up again when the character moved")]
    public nint CurrentFace;

    /// <summary>Navmesh face of the update before.</summary>
    [FieldOffset(0x8)]
    [Source("29CBB0 moves CurrentFace here before each search")]
    public nint PreviousFace;

    /// <summary>Not named yet. Seen: passed as rdx to D73090; set to -1.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;

    /// <summary>The character this belongs to.</summary>
    [FieldOffset(0x28)]
    [Source("4A6340 calls the character functions 3CED90, 3D4920 and 3D1110 with it")]
    public ChrIns* Owner;
}
