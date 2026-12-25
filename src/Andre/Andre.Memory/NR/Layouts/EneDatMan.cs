using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::EneDatManImp. Loaded character models and their data, up to 64 at once</summary>
[GameClass("CS::EneDatManImp", Vtable = 0x2C18018, Size = 0x268)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x268)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of 64 pointers to loaded character data; 0 for an empty place</summary>
    [FieldOffset(0x30)]
    [Source("function 4D8850 puts a new CS::EneDat in the first empty place")]
    public nint LoadedChrs;

    /// <summary>Number of users that keep c0000 loaded</summary>
    [FieldOffset(0x230)]
    [Source("functions 4D8960 and 4D8A10 add and take off one user")]
    public int CommonChrUserCount;

    /// <summary>Loaded data of c0000, the human character</summary>
    [FieldOffset(0x238)]
    [Source("same use as in ER, function 4D8640")]
    public nint CommonChr;

    /// <summary>While above 0, characters that are no longer used stay loaded</summary>
    [FieldOffset(0x240)]
    [Source("51E620 sets it to 5 while the world changes; while it is above 0 4D9060 keeps a reference to every loaded character, and lets them all go once it is 0")]
    public int KeepLoadedFrames;

    /// <summary>Memory source of KeptLoadedChrs</summary>
    [FieldOffset(0x248)]
    [Source("4D9060 makes the entries of the list with it")]
    public nint KeptLoadedChrsAllocator;

    /// <summary>Head node of the list of characters kept loaded</summary>
    [FieldOffset(0x250)]
    [Source("function 4D9060 fills the list with every loaded character while KeepLoadedFrames is above 0 and empties it at 0")]
    public nint KeptLoadedChrs;

    /// <summary>Number of characters kept loaded</summary>
    [FieldOffset(0x258)]
    [Source("function 4D9060 adds one for each character and sets it to 0 when it empties the list")]
    public long KeptLoadedChrCount;

    /// <summary>c0000, the human character, must not be loaded now</summary>
    [FieldOffset(0x260)]
    [Source("function 4D8E10 does not load c0000 while it is set; 4AD090 sets it and 4ACFC0 clears it when they are called for c0000")]
    public bool IsCommonChrBlocked;
}
