namespace Andre.Saves.AC6;

/// <summary>What the lists of <see cref="GarageData.GetUnlocked"/> are about. Except for the last ones, the entries are IDs the game's menus use.</summary>
public enum UnlockKind
{
    /// <summary>What the game calls pieces</summary>
    Pieces,

    /// <summary>What the game calls images</summary>
    Images,
    MenuItems,

    /// <summary>Opponents of the arena against computer pilots</summary>
    NpcArena,

    /// <summary>Parts of the shop and the garage</summary>
    Equipment,

    /// <summary>Tips in the archive</summary>
    Tips,
    Achievements,

    /// <summary>Received OS tuning points</summary>
    OsTuningPoints,

    /// <summary>Logs in the archive</summary>
    Logs,
    Dlc,

    /// <summary>Nameplates of the one-on-one arena</summary>
    SoloNameplates,

    /// <summary>Nameplates of the team arena</summary>
    TeamNameplates,
}

/// <summary>
/// What the player has received, unlocked and finished. The lists have the length the game gave them, so entries can be changed but not
/// added.
/// </summary>
public sealed class GarageData
{
    const int UnlockKinds = 12;

    readonly SaveEntry entry;
    readonly SavedList shop, newMarks, secondNewMarks, normal, hard, training, arena, contributions, tokens, nameplates, tutorials;
    readonly SavedList[] unlocked = new SavedList[UnlockKinds];

    internal GarageData(SaveEntry entry, List<SavedSection> sections)
    {
        this.entry = entry;

        var reader = Reader("EquipmentLineup");
        shop = SavedList.Read<SavedShopPart>(reader);
        newMarks = SavedList.Read<int>(reader);
        secondNewMarks = SavedList.Read<int>(reader);
        End(reader, "EquipmentLineup");

        reader = Reader("MissionAchieve");
        normal = SavedList.Read<SavedMissionRank>(reader);
        hard = SavedList.Read<SavedMissionRank>(reader);
        training = SavedList.Read<SavedMissionRank>(reader);
        End(reader, "MissionAchieve");

        arena = Read<int>("NpcArena");
        contributions = Read<SavedReceipt>("Contribution");
        tokens = Read<SavedReceipt>("PartsToken");
        nameplates = Read<int>("NamePlateParts");
        tutorials = Read<int>("Tutorial");

        reader = Reader("Unlock");
        if (reader.Int32() != UnlockKinds)
            throw Damaged("Unlock");
        for (int i = 0; i < UnlockKinds; i++)
            unlocked[i] = SavedList.Read<int>(reader);
        End(reader, "Unlock");

        SaveReader Reader(string name) => new(entry, sections.Get(name).Range);

        SavedList Read<T>(string name) where T : unmanaged
        {
            var part = Reader(name);
            var list = SavedList.Read<T>(part);
            End(part, name);
            return list;
        }
    }

    void End(SaveReader reader, string part)
    {
        if (!reader.IsAtEnd)
            throw Damaged(part);
    }

    InvalidDataException Damaged(string part) => new($"{entry.Name} has damaged data ({part}), or is from an unknown version.");

    /// <summary>All parts the shop and the garage can offer, and whether the game noted them as received</summary>
    public Span<SavedShopPart> ShopParts => shop.In<SavedShopPart>(entry);

    /// <summary>
    /// Item IDs of parts, by which the game decides on their NEW mark. There are two such lists; which means what wasn't traced.
    /// </summary>
    public Span<int> NewMarkParts => newMarks.In<int>(entry);

    /// <summary>The second list for the NEW mark</summary>
    public Span<int> SecondNewMarkParts => secondNewMarks.In<int>(entry);

    /// <summary>Best rank of each story mission</summary>
    public Span<SavedMissionRank> MissionRanks => normal.In<SavedMissionRank>(entry);

    /// <summary>Best rank of each story mission in hard mode</summary>
    public Span<SavedMissionRank> HardMissionRanks => hard.In<SavedMissionRank>(entry);

    /// <summary>Best rank of each training mission</summary>
    public Span<SavedMissionRank> TrainingRanks => training.In<SavedMissionRank>(entry);

    /// <summary>Opponents defeated in the arena against computer pilots</summary>
    public Span<int> DefeatedArenaOpponents => arena.In<int>(entry);

    /// <summary>Contributions to the companies, as CompanyContributePointParam rows</summary>
    public Span<SavedReceipt> Contributions => contributions.In<SavedReceipt>(entry);

    /// <summary>Tokens earned in missions, as PartsTokenParam rows. They raise the mercenary rank.</summary>
    public Span<SavedReceipt> PartsTokens => tokens.In<SavedReceipt>(entry);

    /// <summary>Backgrounds and other parts of the name plate the player owns</summary>
    public Span<int> NameplateParts => nameplates.In<int>(entry);

    /// <summary>Tutorials the player has seen</summary>
    public Span<int> Tutorials => tutorials.In<int>(entry);

    /// <summary>IDs of what is unlocked</summary>
    public Span<int> GetUnlocked(UnlockKind kind) => unlocked[(int)kind].In<int>(entry);
}
