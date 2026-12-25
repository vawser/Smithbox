using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSNowLoadingHelperImp. Its size isn't known: the struct ends at the last field found. Picks the picture and the hint text of the loading screens</summary>
[GameClass("CS::CSNowLoadingHelperImp")]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x78)]
public unsafe struct CSNowLoadingHelperImp
{
    /// <summary>Not named yet. Seen: passed as r8 to virtual 0 of CS::CSNowLoadingHelperImp.</summary>
    [FieldOffset(0x0)]
    public ulong Unk_0;

    /// <summary>Row ids of the hints in random order, ints</summary>
    [FieldOffset(0x38)]
    [Source("filled from KnowledgeLoadScreenItemParam and shuffled (4EF390)")]
    public nint HintIds;

    /// <summary>Number of ids in HintIds</summary>
    [FieldOffset(0x40)]
    [Source("number of rows copied, at most 256 (4EF390)")]
    public int HintCount;

    /// <summary>Position in HintIds of the next hint</summary>
    [FieldOffset(0x44)]
    [Source("position of the next hint; the list is shuffled again at the end")]
    public int HintIndex;

    /// <summary>Loading pictures in the order they are shown</summary>
    [FieldOffset(0x48)]
    [Source("4EF7C0 takes the entry at PictureIndex, 4EF800 goes through all five")]
    public fixed int PictureOrder[5];

    /// <summary>Position in PictureOrder of the next picture</summary>
    [FieldOffset(0x5C)]
    [Source("4EF7C0 raises it after each picture and starts again at 5")]
    public int PictureIndex;

    /// <summary>Not named yet. Seen: passed as xmm0 to 292A3B0; address passed as rdx to 15F3730; copied to another object.</summary>
    [FieldOffset(0x60)]
    public Vector4 Unk_60;

    /// <summary>Not named yet. Seen: compared with FFh; set to FFh.</summary>
    [FieldOffset(0x72)]
    public byte Unk_72;

    /// <summary>Row id of the hint to show next; 0 or less to pick one from the list</summary>
    [FieldOffset(0x74)]
    [Source("4EF390 takes it before the list when it is above 0 and sets it back to 0")]
    public int NextHintId;
}
