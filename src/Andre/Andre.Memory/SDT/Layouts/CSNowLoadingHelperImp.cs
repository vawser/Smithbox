using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSNowLoadingHelperImp. Picks the picture and the hint text of the loading screens</summary>
[GameClass("NS_SPRJ::CSNowLoadingHelperImp", Vtable = 0x2A682C8, Size = 0x90)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x90)]
public unsafe struct CSNowLoadingHelperImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Random numbers for the order of pictures and hints</summary>
    [FieldOffset(0x8)]
    [Source("made in the constructor AEE9F0, asked for a number at each swap (AEF330)")]
    public SprjRand_forDLRandomGenerator_DLRandomGeneratorXorshift* Random;

    [FieldOffset(0x10)]
    public SprjEzUpdateTask_SprjEzTask EzUpdateTask_SprjEzTask;

    /// <summary>Hints in random order, 0x10 bytes each with the text id at 8</summary>
    [FieldOffset(0x38)]
    [Source("AEEF10 copies the hints here and AEF330 shuffles them")]
    public nint HintIds;

    /// <summary>Number of hints in HintIds</summary>
    [FieldOffset(0x40)]
    [Source("AEEF10 sets it to the number of hints found, at most 0x100")]
    public int HintCount;

    /// <summary>Number of the hint shown next</summary>
    [FieldOffset(0x44)]
    [Source("AEEF10 returns the hint at it and goes on by one, back to 0 at HintCount")]
    public int NextHintIndex;

    /// <summary>Text id of the hint to show next; -1 for a random one</summary>
    [FieldOffset(0x48)]
    [Source("AEEF10 returns it once in place of a random hint and sets it back to -1")]
    public int ForcedHintId;

    /// <summary>Loading pictures in random order</summary>
    [FieldOffset(0x4C)]
    [Source("filled with 0 to 14 and shuffled in the constructor AEE9F0")]
    public fixed int PictureOrder[15];

    /// <summary>Place in PictureOrder of the picture shown now</summary>
    [FieldOffset(0x88)]
    [Source("AEF140 returns the picture at it; AEEEE0 goes on by one, back to 0 after 15")]
    public int PictureIndex;

    /// <summary>Not named yet. Seen: compared with 0.</summary>
    [FieldOffset(0x8D)]
    public byte Unk_8D;
}
