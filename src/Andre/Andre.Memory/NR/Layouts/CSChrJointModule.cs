using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSChrJointModule</summary>
[GameClass("CS::CSChrJointModule", Vtable = 0x2C12580, Size = 0x28)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct CSChrJointModule
{
    [FieldOffset(0x0)]
    public CSChrModuleBase Base;

    /// <summary>Allocator of the JointedPlayers list.</summary>
    [FieldOffset(0x10)]
    [Source("DLList: allocator at the start")]
    public nint JointedPlayersAllocator;

    /// <summary>Head node of the IDs of the players tied to this character.</summary>
    [FieldOffset(0x18)]
    [Source("DLList of ints: 44DF30 adds an ID once; 44B630 finds the player with that PlayerId")]
    public nint JointedPlayersHead;

    /// <summary>Number of IDs in JointedPlayers.</summary>
    [FieldOffset(0x20)]
    [Source("DLList: 44DF30 counts it up, 44B800 down")]
    public ulong JointedPlayersCount;
}
