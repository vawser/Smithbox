using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>A Nightfarer in the character selection.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedHero
{
    public byte HeroId;
    public byte Unk_1;
    public short Unk_2;
    public int ExpeditionsPlayed;
    public int ExpeditionsWon;
}

/// <summary>The outfit a Nightfarer wears.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 8)]
public struct SavedOutfit
{
    [FieldOffset(0x0)]
    public byte HeroId;

    /// <summary>CharaInitParam row the look comes from</summary>
    [FieldOffset(0x4)]
    public int CharaInitParamId;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedSideStory
{
    public byte Id;
    public byte Unk_1;
    public short Unk_2;
}

/// <summary>A number and its state, as several parts of a save have them.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedState
{
    public int Id;
    public int State;
}

/// <summary>What the menu for choosing an expedition keeps about a boss.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedBossChoice
{
    /// <summary>NightBossMenuParam row</summary>
    public int BossId;
    public int Unk_4;
    public int Unk_8;
}

/// <summary>Wins against a Nightlord.</summary>
public sealed class SavedBossWins
{
    readonly SaveEntry entry;
    readonly int offset;

    internal SavedBossWins(SaveEntry entry, int offset, bool hasEverdark)
    {
        this.entry = entry;
        this.offset = offset;
        HasEverdarkWins = hasEverdark;
    }

    /// <summary>NightBossMenuParam row</summary>
    public byte BossId => entry.Read<byte>(offset);

    public ref int Wins => ref entry.At<int>(offset + 4);

    /// <summary>False in a save from before the Everdark Sovereigns were counted</summary>
    public bool HasEverdarkWins { get; }

    /// <summary>Wins against the Everdark Sovereign version</summary>
    /// <exception cref="InvalidOperationException"><see cref="HasEverdarkWins"/> is false</exception>
    public ref int EverdarkWins
    {
        get
        {
            if (!HasEverdarkWins)
                throw new InvalidOperationException("This save is too old to have a number of wins against Everdark Sovereigns.");

            return ref entry.At<int>(offset + 8);
        }
    }
}

partial class CharacterSlot
{
    const int ObtainedItemsHeader = 8, ObtainedItemsSize = 0x1B580;

    /// <summary>Number that rises with the story</summary>
    public ref int MainScenario => ref entry.At<int>(scenario);

    /// <summary>The Nightfarers in the character selection</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedHero> Heroes => List<SavedHero>(heroes, "Nightfarers");

    /// <summary>The outfit of each Nightfarer</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedOutfit> Outfits => List<SavedOutfit>(outfits, "outfits");

    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedSideStory> SideStories => List<SavedSideStory>(sideStories, "side stories");

    /// <summary>Missions such as Remembrances, by mission ID</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedState> Missions => List<SavedState>(missions, "missions");

    /// <summary>Tutorials the player has seen, by TutorialParam row</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedState> Tutorials => List<SavedState>(tutorials, "tutorials");

    /// <summary>What the menu for choosing an expedition keeps</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedBossChoice> BossChoices => List<SavedBossChoice>(bossChoices, "boss choices");

    /// <summary>Entries unlocked in the archive</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public Span<SavedState> Archive
    {
        get
        {
            // Two lists after each other, with a count of one byte each
            if (archive.Length < 4)
                throw Damaged("archive");

            var counts = entry.Bytes(archive);
            return Values<SavedState>(archive, counts[0] + counts[1], "archive");
        }
    }

    /// <summary>Wins against each Nightlord</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public IReadOnlyList<SavedBossWins> BossWins
    {
        get
        {
            bool everdark = Header.Version >= EverdarkWinsVersion;
            int size = everdark ? 12 : 8;
            int count = bosses.Length < 4 ? -1 : entry.Read<int>(bosses.Offset);
            if (count < 0 || (long)count * size > bosses.Length - 4)
                throw Damaged("bosses");

            return [.. Enumerable.Range(0, count).Select(i => new SavedBossWins(entry, bosses.Offset + 4 + i * size, everdark))];
        }
    }

    /// <summary>Whether <see cref="Rewards"/> can be used. An older save has a shorter version of it.</summary>
    public bool HasRewards => Header.Version >= LongRewardsVersion;

    /// <summary>Rewards of an expedition that weren't given out yet</summary>
    /// <exception cref="InvalidOperationException"><see cref="HasRewards"/> is false</exception>
    public ref SavedRewards Rewards
    {
        get
        {
            if (!HasRewards)
                throw new InvalidOperationException("This save is too old to have rewards in the known form.");

            return ref entry.At<SavedRewards>(rewards);
        }
    }

    /// <summary>
    /// Every item the character ever got, by item ID with its category in the top four bits, in ascending order. A copy: changes to it
    /// aren't saved.
    /// </summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public uint[] ObtainedItems
    {
        get
        {
            const int Stride = 0x10;
            int count = entry.Read<int>(obtainedItems);
            if (count is < 0 or > ObtainedItemsSize / Stride)
                throw Damaged("obtained items");

            var ids = new uint[count];
            for (int i = 0; i < count; i++)
                ids[i] = entry.Read<uint>(obtainedItems + ObtainedItemsHeader + i * Stride);
            return ids;
        }
    }

    Span<T> List<T>(SavedRange range, string part) where T : unmanaged
    {
        if (range.Length < 4)
            throw Damaged(part);

        return Values<T>(range, entry.Read<int>(range.Offset), part);
    }

    unsafe Span<T> Values<T>(SavedRange range, int count, string part) where T : unmanaged
    {
        if (count < 0 || (long)count * sizeof(T) > range.Length - 4)
            throw Damaged(part);

        return entry.Many<T>(range.Offset + 4, count);
    }
}
