using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSDeathBoxInsManImpl. The boxes left by players who died, as they stand in the world; only the nearest one is shown.</summary>
[GameClass("CS::CSDeathBoxInsManImpl", Vtable = 0x2C1C760, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSDeathBoxInsMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    [Source("first member of the tree at DeathBoxMap")]
    public nint DeathBoxAllocator;

    /// <summary>Head of a tree map with all boxes that are placed.</summary>
    [FieldOffset(0x10)]
    [Source("53E600 goes through it to find the nearest box, 53F7C0 counts the boxes that were not opened")]
    public nint DeathBoxMap;

    [FieldOffset(0x18)]
    [Source("element count of the tree at DeathBoxMap")]
    public ulong DeathBoxCount;

    [FieldOffset(0x20)]
    [Source("first member of the job queue counted at 48")]
    public nint JobQueueAllocator;

    [FieldOffset(0x28)]
    [Source("second member of the same queue (80CAD0)")]
    public nint JobQueueProxy;

    /// <summary>Table of the blocks that hold the waiting jobs.</summary>
    [FieldOffset(0x30)]
    [Source("80C9D0 finds the first job through it")]
    public nint JobQueueBlocks;

    /// <summary>Size of the block table.</summary>
    [FieldOffset(0x38)]
    [Source("80C9D0 wraps the position with it")]
    public ulong JobQueueBlockCount;

    /// <summary>Position of the first waiting job.</summary>
    [FieldOffset(0x40)]
    [Source("80C9D0 reads the first job at it")]
    public ulong JobQueueStart;

    /// <summary>Jobs waiting.</summary>
    [FieldOffset(0x48)]
    [Source("element count of the queue that starts at 20")]
    public ulong QueuedJobCount;

    /// <summary>The job that runs now.</summary>
    [FieldOffset(0x58)]
    [Source("53E600 runs it")]
    public nint RunningJob;

    /// <summary>Figure of the dead player at the nearest box.</summary>
    [FieldOffset(0x60)]
    [Source("constructor makes it; 53E600 shows it at the nearest box with the equipment stored in the box")]
    public CSDisplayGhost* DisplayGhost;

    /// <summary>Effect on a box that was not opened yet.</summary>
    [FieldOffset(0x68)]
    [Source("53E600 creates it from NetworkParam.deathBoxSfxId at a box that was not opened and removes it when it is")]
    public nint UnopenedSfx;

    /// <summary>Dummy polygon of the figure the effect is attached to, -1 for none.</summary>
    [FieldOffset(0x70)]
    [Source("53E600 takes the place of this dummy polygon of the figure (NetworkParam+198), then puts the effect there")]
    public int UnopenedSfxModelPoint;

    /// <summary>Second effect at the position of the box.</summary>
    [FieldOffset(0x78)]
    [Source("53E600 creates it from NetworkParam.deathBoxSfxId2 when a flag of the box is set")]
    public nint SecondarySfx;

    /// <summary>Box that is shown now, 0 for none.</summary>
    [FieldOffset(0x80)]
    [Source("53E600 stores the box with the shortest distance to the main player")]
    public nint NearestDeathBox;

    /// <summary>Distance in metres within which a box is shown.</summary>
    [FieldOffset(0x88)]
    [Source("53E600 starts the search for the nearest box with it; constructor sets 50")]
    public float ShowDistance;

    /// <summary>0 no box shown, 1 the figure is being loaded, 2 the box is shown and can be opened.</summary>
    [FieldOffset(0x8C)]
    [Source("53E600 switches on it")]
    public byte ShowState;
}
