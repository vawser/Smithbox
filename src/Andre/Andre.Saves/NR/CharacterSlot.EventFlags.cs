using System.Numerics;

namespace Andre.Saves.NR;

public sealed partial class CharacterSlot
{
    /// <summary>
    /// All event flags as they are stored: <see cref="EventFlagPlaces.PlaceCount"/> places of 125 bytes, each for a block of 1000 flags,
    /// the highest bit of a byte first. This includes the flags of the expedition's maps, which <see cref="GetEventFlag"/> doesn't know.
    /// </summary>
    public Span<byte> EventFlagData => entry.Data.Slice(eventFlags, EventFlagPlaces.PlaceCount * EventFlagPlaces.BytesPerBlock);

    /// <summary>State of an event flag. A flag without a fixed place gives false: see <see cref="EventFlagPlaces.IsSaved"/>.</summary>
    public bool GetEventFlag(uint flag) => EventFlagPlaces.IsSaved(flag) && (EventFlagByte(flag) & Mask(flag)) != 0;

    /// <summary>Sets an event flag. Only the flag: what the game does along with it, such as giving an item, doesn't happen.</summary>
    /// <exception cref="ArgumentException">The flag has no fixed place, so it can't be set</exception>
    public void SetEventFlag(uint flag, bool on)
    {
        if (!EventFlagPlaces.IsSaved(flag))
            throw new ArgumentException($"Event flag {flag} has no fixed place in a save.", nameof(flag));

        ref var value = ref EventFlagByte(flag);
        value = (byte)(on ? value | Mask(flag) : value & ~Mask(flag));
    }

    /// <summary>All event flags with a fixed place that are on, from the lowest ID</summary>
    public List<uint> GetActiveEventFlags()
    {
        var active = new List<uint>();
        var data = EventFlagData;
        foreach (int block in EventFlagPlaces.Blocks)
        {
            uint first = (uint)block * EventFlagPlaces.FlagsPerBlock;
            var bytes = data.Slice(EventFlagPlaces.PlaceOf(first) * EventFlagPlaces.BytesPerBlock, EventFlagPlaces.BytesPerBlock);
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
        ref EventFlagData[EventFlagPlaces.PlaceOf(flag) * EventFlagPlaces.BytesPerBlock + (int)(flag % EventFlagPlaces.FlagsPerBlock / 8)];

    static int Mask(uint flag) => 0x80 >> (int)(flag % EventFlagPlaces.FlagsPerBlock % 8);
}
