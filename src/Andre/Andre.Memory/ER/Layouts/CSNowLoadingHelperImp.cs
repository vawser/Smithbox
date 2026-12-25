using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::CSNowLoadingHelperImp. Picks the picture and the hint text of the loading screens</summary>
[GameClass("CS::CSNowLoadingHelperImp", Vtable = 0x29FE918, Size = 0xF8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xF8)]
public unsafe struct CSNowLoadingHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public CSRand_forDLRandomGenerator_DLRandomGeneratorXorshift* Rand_forDLRandomGenerator_DLRandomGeneratorXorshift;

    [FieldOffset(0x10)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    /// <summary>Row ids of the hints in random order, ints</summary>
    [FieldOffset(0x38)]
    [Source("filled from KnowledgeLoadScreenItemParam and shuffled (2A2510)")]
    public nint HintIds;

    /// <summary>Number of ids in HintIds</summary>
    [FieldOffset(0x40)]
    [Source("number of rows copied, at most 256 (2A2510)")]
    public int HintCount;

    /// <summary>Position in HintIds of the next hint</summary>
    [FieldOffset(0x44)]
    [Source("position of the next hint; the list is shuffled again at the end")]
    public int HintIndex;

    /// <summary>Loading pictures in random order</summary>
    [FieldOffset(0x48)]
    [Source("filled with 1 to 34 and shuffled in the constructor")]
    public fixed int PictureOrder[34];

    /// <summary>Position in PictureOrder of the next picture</summary>
    [FieldOffset(0xD0)]
    [Source("raised and wrapped at 34 for each loading screen (2A24D0)")]
    public int PictureIndex;

    /// <summary>Loaded picture for the next loading screen</summary>
    [FieldOffset(0xD8)]
    [Source("loaded through Scaleform for the picture (2A2930); KnowledgeLoadingScreen takes it")]
    public nint PictureMovie;

    /// <summary>Picture of the last loading screen, kept until the new one is ready</summary>
    [FieldOffset(0xE0)]
    [Source("receives PictureMovie before the next one is loaded (2A2930)")]
    public nint LastPictureMovie;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xED)]
    public byte Unk_ED;

    /// <summary>Hint to show next; -1 to pick one from the list</summary>
    [FieldOffset(0xF0)]
    [Source("returned once instead of a random hint when not negative (2A2510)")]
    public int NextHintId;
}
