using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSMissionFlagMan. Progress of the player through the missions: a value for each mission and the last chapter cleared.</summary>
[GameClass("CS::CSMissionFlagMan", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct CSMissionFlagMan
{
    /// <summary>Array with one entry for each mission: its value and its ID.</summary>
    [FieldOffset(0x0)]
    [Source("10D4620 allocates 256 entries of 8 bytes, 10D4410 searches the mission ID at 4 of each")]
    public nint Entries;

    /// <summary>Number of entries in the array.</summary>
    [FieldOffset(0x8)]
    [Source("10D4620 sets 256; 10D46D0 reads as many entries from the save file")]
    public int EntryCapacity;

    /// <summary>Last chapter that was cleared.</summary>
    [FieldOffset(0xC)]
    [Source("10D55B0 prints it with a debug text that says last cleared chapter; 10D4770 works it out anew after a reset")]
    public int LastClearedChapter;
}
