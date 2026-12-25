using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>What CS::StageRend points to at 0x728. It has no vtable, so the game doesn't tell its name. Map blocks with lights that depend on regions.</summary>
[GameClass("CS::StageRend+728", Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct CSRegionLightManager
{
    [FieldOffset(0x0)]
    [Source("first member of the search tree at 8")]
    public nint BlocksAllocator;

    /// <summary>Map blocks that have region lights, by map id.</summary>
    [FieldOffset(0x8)]
    [Source("function B3F7C0 adds the CS::WorldBlockMap of a map id; B3F8D0 looks it up again")]
    public nint Blocks;

    [FieldOffset(0x10)]
    [Source("counted up by function 7227F0 when an entry is added")]
    public long BlockCount;
}
