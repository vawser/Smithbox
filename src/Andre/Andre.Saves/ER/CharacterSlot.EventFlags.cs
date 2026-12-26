using System.Numerics;

namespace Andre.Saves.ER;

public sealed partial class CharacterSlot
{
    /// <summary>
    /// Where each flag is. This is the unmodified game's; for a mod with its own eventflagalloclist files, set a map made by
    /// <see cref="ER.EventFlagMap.FromAllocLists"/> before using the flags.
    /// </summary>
    public EventFlagMap EventFlagMap { get; set; } = EventFlagMap.Vanilla;

    /// <summary>
    /// All event flags as they are stored: <see cref="ER.EventFlagMap.PlaceCount"/> places of 125 bytes, each for a block of 1000
    /// flags, the highest bit of a byte first
    /// </summary>
    public Span<byte> EventFlagData => entry.Data.Slice(eventFlags, EventFlagBytes);

    /// <summary>State of an event flag. A flag that isn't saved is off, as in the game.</summary>
    public bool GetEventFlag(uint flag) => EventFlagMap.IsSaved(flag) && (EventFlagByte(flag) & Mask(flag)) != 0;

    /// <summary>Sets an event flag. Only the flag: what the game does along with it, such as giving an item, doesn't happen.</summary>
    /// <exception cref="ArgumentException">The flag isn't saved, so it can't be set</exception>
    public void SetEventFlag(uint flag, bool on)
    {
        if (!EventFlagMap.IsSaved(flag))
            throw new ArgumentException($"Event flag {flag} isn't one that the game saves.", nameof(flag));

        ref var value = ref EventFlagByte(flag);
        value = (byte)(on ? value | Mask(flag) : value & ~Mask(flag));
    }

    /// <summary>All event flags that are on, from the lowest ID</summary>
    public List<uint> GetActiveEventFlags()
    {
        var active = new List<uint>();
        var data = EventFlagData;
        foreach (int block in EventFlagMap.Blocks)
        {
            uint first = (uint)block * EventFlagMap.FlagsPerBlock;
            var bytes = data.Slice(EventFlagMap.PlaceOf(first) * EventFlagMap.BytesPerBlock, EventFlagMap.BytesPerBlock);
            for (int i = 0; i < bytes.Length; i++)
                for (uint rest = (uint)bytes[i] << 24; rest != 0;)
                {
                    int bit = BitOperations.LeadingZeroCount(rest);
                    active.Add(first + (uint)(i * 8 + bit));
                    rest &= ~(0x80000000u >> bit);
                }
        }

        return active;
    }

    ref byte EventFlagByte(uint flag) =>
        ref EventFlagData[EventFlagMap.PlaceOf(flag) * EventFlagMap.BytesPerBlock + (int)(flag % EventFlagMap.FlagsPerBlock / 8)];

    static int Mask(uint flag) => 0x80 >> (int)(flag % EventFlagMap.FlagsPerBlock % 8);
}
