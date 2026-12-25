using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSNowLoadingHelperImp. Picks the picture and the hint text of the loading screens</summary>
[GameClass("CS::CSNowLoadingHelperImp", Vtable = 0x2BF5340, Size = 0xC8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC8)]
public unsafe struct CSNowLoadingHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); passed as rcx to virtual 0 of CS::CSRand_forDLRandomGenerator&lt;DLUTD::DLRandomGeneratorXorshift&gt;; passed as rcx to F61390.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x10)]
    public CSEzUpdateTask_CSEzTask EzUpdateTask_CSEzTask;

    /// <summary>Row ids of the hints in random order, ints</summary>
    [FieldOffset(0x38)]
    [Source("filled from KnowledgeLoadScreenItemParam and shuffled (252B60)")]
    public nint HintIds;

    /// <summary>Number of ids in HintIds</summary>
    [FieldOffset(0x40)]
    [Source("number of rows copied, at most 256 (252B60)")]
    public int HintCount;

    /// <summary>Position in HintIds of the next hint</summary>
    [FieldOffset(0x44)]
    [Source("position of the next hint; the list is shuffled again at the end")]
    public int HintIndex;

    /// <summary>Loading pictures in random order</summary>
    [FieldOffset(0x48)]
    [Source("the constructor (252600) fills it with 1 to 23 and shuffles it; PictureIndex wraps at 23 (252B20)")]
    public fixed int PictureOrder[23];

    /// <summary>Position in PictureOrder of the next picture</summary>
    [FieldOffset(0xA4)]
    [Source("raised and wrapped at 23 for each loading screen (252B20)")]
    public int PictureIndex;

    /// <summary>Loaded picture for the next loading screen</summary>
    [FieldOffset(0xA8)]
    [Source("loaded through Scaleform for the picture (252FC0); KnowledgeLoadingScreen takes it")]
    public nint PictureMovie;

    /// <summary>Picture of the last loading screen, kept until the new one is ready</summary>
    [FieldOffset(0xB0)]
    [Source("receives PictureMovie before the next one is loaded (252FC0)")]
    public nint LastPictureMovie;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0xBD)]
    public byte Unk_BD;

    /// <summary>Hint to show next; -1 to pick one from the list</summary>
    [FieldOffset(0xC0)]
    [Source("returned once instead of a random hint when not negative (252B60)")]
    public int NextHintId;
}
