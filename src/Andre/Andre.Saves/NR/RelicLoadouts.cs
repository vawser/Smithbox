using System.Runtime.InteropServices;

namespace Andre.Saves.NR;

/// <summary>A vessel and the relics in it.</summary>
public sealed class RelicVessel
{
    readonly SaveEntry entry;
    readonly int offset, relics;

    internal RelicVessel(SaveEntry entry, int offset, int relics)
    {
        this.entry = entry;
        this.offset = offset;
        this.relics = relics;
    }

    /// <summary>AntiqueStandParam row</summary>
    public int VesselId => entry.Read<int>(offset);

    /// <summary>
    /// Handles of the relics, 0 for an empty place: three relics, then three deep relics. A save from before those has only the first
    /// three. The game checks color and kind; this doesn't.
    /// </summary>
    public Span<uint> Relics => entry.Many<uint>(offset + 4, relics);
}

/// <summary>The relics of one Nightfarer.</summary>
public sealed class HeroRelics
{
    readonly SaveEntry entry;
    readonly int offset;

    internal HeroRelics(SaveEntry entry, int offset, IReadOnlyList<RelicVessel> sharedVessels)
    {
        this.entry = entry;
        this.offset = offset;
        SharedVessels = sharedVessels;
    }

    public byte HeroId => entry.Read<byte>(offset);

    /// <summary>The saved set in use, 0xFF for none. In a save from before version 0x133 the game doesn't use the value.</summary>
    public ref byte SelectedPreset => ref entry.At<byte>(offset + 1);

    /// <summary>AntiqueStandParam row of the vessel in use, one of <see cref="SharedVessels"/> or <see cref="RelicLoadouts.Vessels"/></summary>
    public ref int SelectedVesselId => ref entry.At<int>(offset + 4);

    /// <summary>What this Nightfarer has in the vessels that everyone can use</summary>
    public IReadOnlyList<RelicVessel> SharedVessels { get; }
}

/// <summary>A set of relics the player saved.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x50)]
public unsafe struct RelicPreset
{
    /// <summary>The name among them. No save with a set was at hand, so this isn't taken apart.</summary>
    [FieldOffset(0x0)]
    public fixed byte Unk_0[0x2C];

    /// <summary>AntiqueStandParam row of the vessel, -1 in an empty place</summary>
    [FieldOffset(0x2C)]
    public int VesselId;

    /// <summary>Handles of the relics, as <see cref="RelicVessel.Relics"/></summary>
    [FieldOffset(0x30)]
    public fixed uint Relics[6];

    [FieldOffset(0x48)]
    public long Unk_48;

    public readonly bool IsEmpty => VesselId == -1;
}

/// <summary>Which relics are in which vessel, for all Nightfarers.</summary>
public sealed class RelicLoadouts
{
    const int HeaderSize = 0xC, HeroHeaderSize = 8, PresetVersion = 3, PresetAlignment = 8;

    readonly SaveEntry entry;
    readonly int presets, presetCount;

    internal unsafe RelicLoadouts(SaveEntry entry, SavedRange part, int relics)
    {
        this.entry = entry;
        if (part.Length < HeaderSize)
            throw Damaged(entry);

        var header = entry.Many<ushort>(part.Offset, 5);
        int version = header[0], heroCount = header[1], sharedCount = header[2], ownCount = header[3];
        int vesselSize = 4 + relics * 4;
        long heroSize = HeroHeaderSize + (long)sharedCount * vesselSize;
        long own = HeaderSize + heroCount * heroSize;
        long end = own + (long)ownCount * vesselSize;
        if (end > part.Length)
            throw Damaged(entry);

        Heroes = [.. Enumerable.Range(0, heroCount).Select(i =>
        {
            int hero = part.Offset + HeaderSize + i * (int)heroSize;
            return new HeroRelics(entry, hero, Vessels(hero + HeroHeaderSize, sharedCount));
        })];
        this.Vessels = Vessels(part.Offset + (int)own, ownCount);

        if (version >= PresetVersion)
        {
            presetCount = header[4];
            end = (end + PresetAlignment - 1) & ~(PresetAlignment - 1L);
            if (end + (long)presetCount * sizeof(RelicPreset) > part.Length)
                throw Damaged(entry);
            presets = part.Offset + (int)end;
        }

        List<RelicVessel> Vessels(int start, int count) =>
            [.. Enumerable.Range(0, count).Select(i => new RelicVessel(entry, start + i * vesselSize, relics))];
    }

    public IReadOnlyList<HeroRelics> Heroes { get; }

    /// <summary>The vessels that belong to one Nightfarer each, for all of them. AntiqueStandParam says whose they are.</summary>
    public IReadOnlyList<RelicVessel> Vessels { get; }

    /// <summary>All places for saved sets, empty ones included; none in a save from an older version</summary>
    public Span<RelicPreset> Presets => entry.Many<RelicPreset>(presets, presetCount);

    /// <summary>The vessel a Nightfarer uses; null when it isn't in the save, as for a Nightfarer that came later</summary>
    public RelicVessel? SelectedVessel(int heroId)
    {
        var hero = Heroes.FirstOrDefault(h => h.HeroId == heroId);
        return hero is null ? null : hero.SharedVessels.Concat(Vessels).FirstOrDefault(v => v.VesselId == hero.SelectedVesselId);
    }

    static InvalidDataException Damaged(SaveEntry entry) => new($"{entry.Name} has damaged relic sets, or is from an unknown version.");
}

partial class CharacterSlot
{
    RelicLoadouts? relicLoadouts;

    /// <summary>The relics in the vessels of each Nightfarer</summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public RelicLoadouts RelicLoadouts => relicLoadouts ??= new RelicLoadouts(entry, loadouts, Header.Version >= DeepRelicVersion ? 6 : 3);
}
