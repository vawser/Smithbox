using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::EneDatManImp. Loaded character models and their data, up to 64 at once</summary>
[GameClass("CS::EneDatManImp", Vtable = 0x3832E08, Size = 0x280)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct EneDatMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>First of 64 pointers to loaded character data; 0 for an empty place</summary>
    [FieldOffset(0x30)]
    [Source("function 9440A0 puts a new CS::EneDat in the first empty place")]
    public nint LoadedChrs;

    /// <summary>Not named yet. Seen: returned by 9436F0 virtual CS::EneDatManImp[10].</summary>
    [FieldOffset(0x38)]
    public ulong Unk_38;

    /// <summary>Not named yet. Seen: returned by 943730 virtual CS::EneDatManImp[18].</summary>
    [FieldOffset(0x40)]
    public ulong Unk_40;

    /// <summary>Number of users that keep the characters in CommonChrs loaded</summary>
    [FieldOffset(0x230)]
    [Source("functions 9441A0 and 944270 add and take off one user")]
    public int CommonChrUserCount;

    /// <summary>Memory source of CommonChrs</summary>
    [FieldOffset(0x238)]
    [Source("944CE0 grows the list behind it with 944C50")]
    public nint CommonChrsAllocator;

    /// <summary>Start of the list of character data that all ACs share</summary>
    [FieldOffset(0x240)]
    [Source("944CE0 loads a c%04d character for each kind of legs (EquipParamProtector.legTypeModelId) while CommonChrUserCount is above 0 and adds it to the list")]
    public nint CommonChrsBegin;

    /// <summary>End of CommonChrs</summary>
    [FieldOffset(0x248)]
    [Source("944CE0 adds each loaded character here")]
    public nint CommonChrsEnd;

    /// <summary>End of the memory reserved for CommonChrs</summary>
    [FieldOffset(0x250)]
    [Source("944CE0 compares CommonChrsEnd with it")]
    public nint CommonChrsCapacityEnd;

    /// <summary>While above 0, characters that are no longer used stay loaded</summary>
    [FieldOffset(0x258)]
    [Source("985F40 sets it to 5; while it is above 0 function 945550 keeps a reference to every loaded character and lets them all go once it is 0")]
    public int KeepLoadedFrames;

    /// <summary>Memory source of KeptLoadedChrs</summary>
    [FieldOffset(0x260)]
    [Source("945550 makes the entries of the list with it")]
    public nint KeptLoadedChrsAllocator;

    /// <summary>Head node of the list of characters kept loaded</summary>
    [FieldOffset(0x268)]
    [Source("945550 fills the list with every loaded character while KeepLoadedFrames is above 0 and empties it at 0")]
    public nint KeptLoadedChrs;

    /// <summary>Characters in KeptLoadedChrs</summary>
    [FieldOffset(0x270)]
    [Source("945550 adds one for each entry")]
    public long KeptLoadedChrCount;

    /// <summary>The characters in CommonChrs must not be loaded now</summary>
    [FieldOffset(0x278)]
    [Source("944CE0 doesn't load the common characters while it is set; 9195B0 deals with it for the name \"c0\"")]
    public bool IsCommonChrBlocked;
}
