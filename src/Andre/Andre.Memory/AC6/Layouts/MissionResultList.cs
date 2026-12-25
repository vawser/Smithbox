using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan+50 points to at 0x0. It has no vtable, so the game doesn't tell its name. Best results for one kind of mission.</summary>
[GameClass("CS::GameDataMan+50+0", Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct MissionResultList
{
    /// <summary>Text "Normal", "Hard" or "Training".</summary>
    [FieldOffset(0x0)]
    [Source("constructor 43C610 copies it from the table 4CAA298")]
    public nint Name;

    /// <summary>Kind of mission this list is for: 0 story mission, 3 training.</summary>
    [FieldOffset(0x8)]
    [Source("constructor 43C610 copies it from the table 4CAA298")]
    public byte MissionType;

    /// <summary>True for the list of results in hard mode.</summary>
    [FieldOffset(0x9)]
    [Source("constructor 43C610 copies it from the table 4CAA298")]
    public bool IsHardMode;

    [FieldOffset(0x10)]
    [Source("constructor 43C5D0, first member of the map at 18")]
    public nint RanksAllocator;

    /// <summary>Map from the mission ID to the best rank: 4 = S, 3 = A, 2 = B, 1 = C, 0 = D, -2 = not finished.</summary>
    [FieldOffset(0x18)]
    [Source("43D1C0 finds a mission by its number in it; 15AA020 works the rank out from MissionParam calcRankThreshold, 10D3BB0 keeps only a better one")]
    public nint Ranks;

    /// <summary>Number of missions in the list.</summary>
    [FieldOffset(0x20)]
    [Source("size of the map at Ranks")]
    public long RankCount;

    /// <summary>Lowest rank of all missions in the list, in the numbers of Ranks.</summary>
    [FieldOffset(0x28)]
    [Source("43D7E0")]
    public sbyte LowestRank;
}
