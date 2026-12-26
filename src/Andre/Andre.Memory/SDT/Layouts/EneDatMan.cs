using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::EneDatManImp. Loaded character models and their data, up to 64 at once</summary>
[GameClass("NS_SPRJ::EneDatManImp", Vtable = 0x2A279C0, Size = 0x330)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x330)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Resource holder the character files are registered in</summary>
    [FieldOffset(0x8)]
    [Source("vtable of an embedded FD4::FD4ResRep, whose own fields aren't traced")]
    public nint Resources;

    /// <summary>First of 64 pointers to loaded character data; 0 for an empty place</summary>
    [FieldOffset(0x30)]
    [Source("A11400 puts new character data in the first empty place; A11A40 walks 64 of them")]
    public nint LoadedChrs;

    /// <summary>Number of users that keep c0000 loaded</summary>
    [FieldOffset(0x230)]
    [Source("A11560 and A11620 add and take off one user")]
    public int CommonChrUserCount;

    /// <summary>Loaded data of c0000, the human character</summary>
    [FieldOffset(0x238)]
    [Source("A11780 loads c0000 and stores it")]
    public nint CommonChr;

    /// <summary>While above 0, characters that are loaded are kept loaded</summary>
    [FieldOffset(0x240)]
    [Source("A11A40 tests it each frame and counts it down")]
    public int KeepLoadedFrames;

    /// <summary>Memory source of KeptLoadedChrs</summary>
    [FieldOffset(0x248)]
    [Source("A11A40 makes the entries of the list with it")]
    public nint KeptLoadedChrsAllocator;

    /// <summary>Head node of the list of characters kept loaded</summary>
    [FieldOffset(0x250)]
    [Source("A11A40 fills the list with every loaded character while KeepLoadedFrames is above 0 and empties it at 0")]
    public nint KeptLoadedChrs;

    /// <summary>Characters in KeptLoadedChrs</summary>
    [FieldOffset(0x258)]
    [Source("A11A40 adds one for each entry")]
    public long KeptLoadedChrCount;

    /// <summary>Node of this manager in the debug menu; 0 when there is none</summary>
    [FieldOffset(0x260)]
    [Source("constructor stores the result of 25E2890, A11700 removes it with 25DD590")]
    public nint DebugMenu;

    /// <summary>c0000, the human character, must not be loaded now</summary>
    [FieldOffset(0x268)]
    [Source("A11780 does not load c0000 while it is set; A07D20 sets it for a reload of the character files")]
    public bool IsCommonChrBlocked;

    /// <summary>c0000 was dropped for a reload, the other characters have to be refreshed once it is back</summary>
    [FieldOffset(0x269)]
    [Source("A11780 copies IsCommonChrBlocked to it when it drops c0000, and once c0000 is loaded again clears it and refreshes the other characters")]
    public bool IsCommonChrReloading;

    /// <summary>Six lists of ThrowKindParam rows by position, not by ID, one per throwCheckSituation, each as allocator, begin, end and end of the memory</summary>
    [FieldOffset(0x270)]
    [Source("A10EB0 sorts every ThrowKindParam row by its throwCheckSituation and stores the position of the row in the param; BE0E50 walks one list to look for a throw")]
    public fixed ulong ThrowKinds[24];
}
