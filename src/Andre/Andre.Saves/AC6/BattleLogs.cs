namespace Andre.Saves.AC6;

/// <summary>Logs of online battles: entry 8. They hold names, accounts and designs of other players.</summary>
public sealed class BattleLogs
{
    const int HeaderSize = 0x10, CountOffset = 0xC;

    /// <summary>Opens the entry; null when it was never used</summary>
    /// <exception cref="InvalidDataException">The entry is damaged</exception>
    public static BattleLogs? Open(SaveEntry entry) => entry.IsEmpty || entry.Read<int>(0) == -1 ? null : new BattleLogs(entry);

    BattleLogs(SaveEntry entry)
    {
        var logs = new List<BattleLog>();
        int next = HeaderSize;
        for (int count = entry.Read<int>(CountOffset); count > 0; count--)
            logs.Add(new BattleLog(entry, SavedSection.ReadList(entry.Data, next, entry.Data.Length, out next)));
        Logs = logs;
    }

    public IReadOnlyList<BattleLog> Logs { get; }
}

/// <summary>An online battle.</summary>
public sealed class BattleLog
{
    readonly SaveEntry entry;
    readonly SavedSection summary;

    internal BattleLog(SaveEntry entry, List<SavedSection> sections)
    {
        this.entry = entry;
        summary = sections.Get("Summary", 0x18);
        var members = new List<BattleLogMember>();
        var part = sections.Get("MemberList");
        for (int next = part.Offset; next < part.Offset + part.Length;)
            members.Add(new BattleLogMember(entry, SavedSection.ReadList(entry.Data, next, part.Offset + part.Length, out next)));
        Members = members;
    }

    /// <summary>When the battle was fought</summary>
    public ref SavedDate Date => ref entry.At<SavedDate>(summary.Offset + 8);

    /// <summary>The whole summary, with what has no name here</summary>
    public Span<byte> Summary => entry.Bytes(summary.Range);

    public IReadOnlyList<BattleLogMember> Members { get; }
}

/// <summary>A player in a logged battle.</summary>
public sealed class BattleLogMember
{
    readonly SaveEntry entry;
    readonly SavedSection account, result, assemble, emblem, pilotName, acName;

    internal BattleLogMember(SaveEntry entry, List<SavedSection> sections)
    {
        this.entry = entry;
        account = sections.Get("Account", 13);
        result = sections.Get("Result", 5);
        pilotName = sections.Get("PilotName");
        assemble = sections.Find("Assemble");
        emblem = sections.Find("Emblem");
        acName = sections.Find("AcName");
    }

    /// <summary>Account of the player</summary>
    public ref ulong AccountId => ref entry.At<ulong>(account.Offset);

    /// <summary>The account and two more values: a number and a byte</summary>
    public Span<byte> Account => entry.Bytes(account.Range);

    /// <summary>The result of the player: a byte and a number, whose meaning wasn't traced</summary>
    public Span<byte> Result => entry.Bytes(result.Range);

    public string PilotName => SavedText.Get(entry.Many<ushort>(pilotName.Offset, pilotName.Length / 2));

    /// <summary>Name of the AC, for a log that has no design; empty otherwise: see <see cref="AcDesign.AcName"/></summary>
    public string AcName => SavedText.Get(entry.Many<ushort>(acName.Offset, acName.Length / 2));

    /// <summary>The AC the player used; null when the log has only its name</summary>
    /// <exception cref="InvalidDataException">The design is damaged</exception>
    public AcDesign? GetDesign() => assemble.Length > 0 ? AcDesign.Unpack(entry.Bytes(assemble.Range)) : null;

    /// <summary>As in <see cref="CharacterSlot.EmblemId"/></summary>
    public int EmblemId => emblem.Length >= 4 ? entry.Read<int>(emblem.Offset) : 0;

    /// <summary>The image of the emblem; null when it is one of the game's own</summary>
    /// <exception cref="InvalidDataException">The image is damaged</exception>
    public EmblemImage? GetEmblem() => emblem.Length > 4 ? EmblemImage.Unpack(entry.Data.Slice(emblem.Offset + 4, emblem.Length - 4)) : null;
}
