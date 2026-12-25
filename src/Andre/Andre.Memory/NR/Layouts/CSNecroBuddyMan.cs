using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNecroBuddyManImpl. Its size isn't known: the struct ends at the last field found. The Revenant's three family spirits, for each player who has them.</summary>
[GameClass("CS::CSNecroBuddyManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct CSNecroBuddyMan
{
    [FieldOffset(0x0)]
    [Source("first member of the tree at ControlMap")]
    public nint ControlMapAllocator;

    /// <summary>Head of a tree map from the handle of a player to the NecroBuddyControl of that player.</summary>
    [FieldOffset(0x8)]
    [Source("38A6B0 adds a control for a player, 38B320 updates all of them")]
    public nint ControlMap;

    [FieldOffset(0x18)]
    [Source("first member of the tree at BuddyIdMap")]
    public nint BuddyIdMapAllocator;

    /// <summary>Head of a tree map that gives the BuddyParam row for a number.</summary>
    [FieldOffset(0x20)]
    [Source("38AC90 looks up a number and returns the BuddyParam row that 38A9F0 compares with PlayerCommonParam.revenantSummon1_BuddyParamId to 3")]
    public nint BuddyIdMap;

    /// <summary>Not named yet. Seen: points to an object: reads its +FFFFFFFFFFFFFFF0 (UInt64); passed as rcx to F61390; tested for 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    /// <summary>Handle of the main player at the last update.</summary>
    [FieldOffset(0x38)]
    [Source("38B320 compares it with the handle of the main player and moves the control to the new handle when it changed")]
    public ulong MainPlayerHandle;

    /// <summary>Debug menu of the family spirits.</summary>
    [FieldOffset(0x48)]
    [Source("38AD00 stores the address of a fixed object that many classes share; 38A6B0 hands it to 385C20, which adds a line with the owner's name")]
    public nint DebugMenu;
}
