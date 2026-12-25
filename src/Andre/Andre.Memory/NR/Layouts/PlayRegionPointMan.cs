using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSPlayRegionPointManImpl. Its size isn't known: the struct ends at the last field found. Finds the MSB play region point the player stands in</summary>
[GameClass("CS::CSPlayRegionPointManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct PlayRegionPointMan
{
    /// <summary>Allocator of the point tree.</summary>
    [FieldOffset(0x0)]
    [Source("B83750 frees the entries of the tree after it with it")]
    public nint MapPointAllocator;

    /// <summary>Tree of each loaded map's play region points.</summary>
    [FieldOffset(0x8)]
    [Source("update walks this tree by map ID")]
    public nint MapPoints;

    /// <summary>Number of maps in the tree.</summary>
    [FieldOffset(0x10)]
    [Source("B852F0 clears it with the tree before it")]
    public long MapCount;

    /// <summary>Play region point the player is in; null for none.</summary>
    [FieldOffset(0x18)]
    [Source("update stores the point that holds the player, the play region ID is read from it")]
    public nint CurrentPoint;

    /// <summary>Not named yet. Seen: compared with 0; set to 0.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    [FieldOffset(0x28)]
    public CSEzVoidTask_CSEzTask EzVoidTask_CSEzTask;
}
