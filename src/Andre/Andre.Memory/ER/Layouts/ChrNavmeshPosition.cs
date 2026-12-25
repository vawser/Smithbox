using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::ChrIns points to at 0x1F0. It has no vtable, so the game doesn't tell its name. Finds the navmesh face the character stands on.</summary>
[GameClass("CS::ChrIns+1F0")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct ChrNavmeshPosition
{
    /// <summary>Navmesh face under the character; null when none was found.</summary>
    [FieldOffset(0x0)]
    [Source("2E56F0 looks the face up again when the character moved (C3C1A0)")]
    public nint CurrentFace;

    /// <summary>Navmesh face of the update before.</summary>
    [FieldOffset(0x8)]
    [Source("2E56F0 moves CurrentFace here before each search")]
    public nint PreviousFace;

    /// <summary>Not named yet. Seen: passed as rdx to C3C1A0; set to -1.</summary>
    [FieldOffset(0x10)]
    public uint Unk_10;

    [FieldOffset(0x30)]
    [Source("48C600 stores the character")]
    public ChrIns* Owner;
}
