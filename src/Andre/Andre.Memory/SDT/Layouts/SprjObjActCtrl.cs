using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjObjActCtrl. Object actions of one map block that the AI can use</summary>
[GameClass("NS_SPRJ::SprjObjActCtrl", Vtable = 0x2989BD8, Size = 0x50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct SprjObjActCtrl
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Allocator of UsableActsBegin</summary>
    [FieldOffset(0x8)]
    [Source("6AE5E0 makes the list larger through it")]
    public nint UsableActsAllocator;

    /// <summary>Slot numbers of the object actions that can be used, 4 bytes each</summary>
    [FieldOffset(0x10)]
    [Source("6AE5E0 fills it from the object actions of the block (6BDC40)")]
    public nint UsableActsBegin;

    /// <summary>End of the entries in UsableActsBegin</summary>
    [FieldOffset(0x18)]
    [Source("6AE5E0 raises it by 4 for each entry")]
    public nint UsableActsEnd;

    /// <summary>End of the memory of UsableActsBegin</summary>
    [FieldOffset(0x20)]
    [Source("6AE5E0 makes the list larger when UsableActsEnd reaches it")]
    public nint UsableActsCapacityEnd;

    /// <summary>Meant as the time between two updates of the list, in seconds. Not used in this game: the list is made again on every call.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 6ADE10 sets 1.0; the debug menu shows it as UpdateTime")]
    public float UpdateInterval;

    /// <summary>Meant as the time since the last update of the list. Not used in this game.</summary>
    [FieldOffset(0x40)]
    [Source("the debug menu shows it as curUpdateTime; nothing found counts it")]
    public float ElapsedTime;

    /// <summary>Index of the map block</summary>
    [FieldOffset(0x48)]
    [Source("6AE5D0 stores its argument, the block index that 652020 reads from BlockInfo; -1 at the start")]
    public int BlockIndex;
}
