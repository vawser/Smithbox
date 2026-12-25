using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0x58. It has no vtable, so the game doesn't tell its name. Progress in the arena against AI opponents.</summary>
[GameClass("CS::GameDataMan+58", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct NpcArena
{
    [FieldOffset(0x0)]
    [Source("constructor 445C40, first member of the map at 8")]
    public nint DefeatedAllocator;

    /// <summary>Map from an arena opponent to whether it was defeated.</summary>
    [FieldOffset(0x8)]
    [Source("446380 finds an opponent by its ID in it and tests the value; the debug menu 446650 sets all to defeated or undefeated")]
    public nint Defeated;

    /// <summary>Number of opponents in the map.</summary>
    [FieldOffset(0x10)]
    [Source("size of the map at Defeated")]
    public long DefeatedCount;
}
