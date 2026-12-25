using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::EneDatManImp. Loaded character models and their data, up to 64 at once</summary>
[GameClass("CS::EneDatManImp", Vtable = 0x2A48D58, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of 64 pointers to loaded character data; 0 for an empty place</summary>
    [FieldOffset(0x30)]
    [Source("function 4CE5C0 puts a new CS::EneDat in the first empty place")]
    public nint LoadedChrs;

    /// <summary>Number of users that keep c0000 loaded</summary>
    [FieldOffset(0x230)]
    [Source("functions 4CE6E0 and 4CE7A0 add and take off one user")]
    public int CommonChrUserCount;

    /// <summary>Loaded data of c0000, the human character</summary>
    [FieldOffset(0x238)]
    [Source("function 4CEB70 loads c0000 into it while CommonChrUserCount is above 0")]
    public nint CommonChr;

    /// <summary>While above 0, characters that are loaded are kept loaded</summary>
    [FieldOffset(0x240)]
    [Source("50F220 sets it to 5 while the world changes; 4CEC50 counts it down, keeps a reference to every loaded character while it is above 0 and lets them all go once it is 0")]
    public int KeepLoadedFrames;

    /// <summary>Memory source of KeptLoadedChrs</summary>
    [FieldOffset(0x248)]
    [Source("4CEC50 makes the entries of the list with it")]
    public nint KeptLoadedChrsAllocator;

    /// <summary>Head node of the list of characters kept loaded</summary>
    [FieldOffset(0x250)]
    [Source("4CEC50 fills the list with every loaded character while KeepLoadedFrames is above 0 and empties it at 0")]
    public nint KeptLoadedChrs;

    /// <summary>Characters in KeptLoadedChrs</summary>
    [FieldOffset(0x258)]
    [Source("4CEC50 adds one for each entry")]
    public long KeptLoadedChrCount;

    /// <summary>c0000, the human character, must not be loaded now</summary>
    [FieldOffset(0x260)]
    [Source("4CEB70 does not load c0000 while it is set; 4944D0 sets it and 494400 clears it")]
    public bool IsCommonChrBlocked;
}
