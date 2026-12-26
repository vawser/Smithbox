namespace Andre.Saves.AC6;

/// <summary>
/// Where the save keeps each event flag. The first digits of a flag ID are its block, the last three the flag in it. Every block has a
/// fixed place: blocks 0 to 9, blocks 2100102 to 2120005 for up to 200 missions, and blocks 3000002 to 3000095. The last digit of the two
/// longer kinds is 2, 3 or 5.
/// </summary>
/// <remarks>From the game's registration of the places: AD9060, with AD64A0 and AD6420 for the longer kinds, in 1.9.0.0</remarks>
public static class EventFlagPlaces
{
    public const int PlaceCount = 640, BytesPerBlock = 125, FlagsPerBlock = 1000;

    const int BaseBlocks = 10, MissionStart = 2_100_000, MissionCount = 200, MissionStep = 100, CommonStart = 3_000_000, CommonCount = 10, CommonStep = 10;
    static ReadOnlySpan<byte> LastDigits => [2, 3, 5];

    /// <summary>All blocks with a place, from the lowest</summary>
    public static IEnumerable<int> Blocks
    {
        get
        {
            for (int i = 0; i < BaseBlocks; i++)
                yield return i;
            for (int i = 0; i < MissionCount * 3; i++)
                yield return MissionStart + (i / 3 + 1) * MissionStep + LastDigits[i % 3];
            for (int i = 0; i < CommonCount * 3; i++)
                yield return CommonStart + i / 3 * CommonStep + LastDigits[i % 3];
        }
    }

    /// <summary>Whether a save has a place for this flag. The game keeps other flags only while it runs, if at all.</summary>
    public static bool IsSaved(uint flag) => PlaceOf(flag) >= 0;

    /// <summary>The place of the flag's block, -1 for none</summary>
    public static int PlaceOf(uint flag)
    {
        int block = (int)(flag / FlagsPerBlock);
        if (block < BaseBlocks)
            return block;

        int digit = LastDigits.IndexOf((byte)(block % 10));
        if (digit < 0)
            return -1;

        block -= block % 10;
        int mission = (block - MissionStart) / MissionStep;
        if (mission is >= 1 and <= MissionCount && block == MissionStart + mission * MissionStep)
            return BaseBlocks + (mission - 1) * 3 + digit;

        int common = (block - CommonStart) / CommonStep;
        if (block >= CommonStart && common < CommonCount)
            return BaseBlocks + MissionCount * 3 + common * 3 + digit;
        return -1;
    }
}
