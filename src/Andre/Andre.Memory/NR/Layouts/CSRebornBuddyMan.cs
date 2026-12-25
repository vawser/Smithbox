using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSRebornBuddyManImpl. Its size isn't known: the struct ends at the last field found. Enemies that the Revenant raised from the dead, for each player.</summary>
[GameClass("CS::CSRebornBuddyManImpl")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct CSRebornBuddyMan
{
    [FieldOffset(0x0)]
    [Source("first member of the tree at ControlMap")]
    public nint ControlMapAllocator;

    /// <summary>Head of a tree map from the handle of a player to the RebornBuddyControl of that player.</summary>
    [FieldOffset(0x8)]
    [Source("3937F0 adds a control for a player, 393F20 updates all of them")]
    public nint ControlMap;

    /// <summary>Handle of the main player at the last update.</summary>
    [FieldOffset(0x18)]
    [Source("393F20 compares it with the handle of the main player and moves the control to the new handle when it changed")]
    public ulong MainPlayerHandle;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x28)]
    public nint DLNonCopyable;

    /// <summary>Debug menu of the raised enemies.</summary>
    [FieldOffset(0x58)]
    [Source("393C00 stores the address of a fixed object that many classes share; 3937F0 adds a line for each control")]
    public nint DebugMenu;
}
