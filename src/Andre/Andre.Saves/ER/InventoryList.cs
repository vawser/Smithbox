namespace Andre.Saves.ER;

/// <summary>The carried inventory or the storage box. Entries have a fixed place, so there can be empty ones in between.</summary>
public sealed class InventoryList
{
    readonly SaveEntry entry;
    readonly int start, capacity, keyStart, keyCapacity, end;

    internal InventoryList(SaveEntry entry, SaveReader reader, int capacity, int keyCapacity)
    {
        this.entry = entry;
        this.capacity = capacity;
        this.keyCapacity = keyCapacity;
        start = reader.Skip(4);
        reader.Skip<InventoryEntry>(capacity);
        keyStart = reader.Skip(4);
        reader.Skip<InventoryEntry>(keyCapacity);
        end = reader.Skip(8);
    }

    /// <summary>Number of ordinary entries in use</summary>
    public ref int ItemCount => ref entry.At<int>(start);

    /// <summary>All places for ordinary items, empty ones included</summary>
    public Span<InventoryEntry> Items => entry.Many<InventoryEntry>(start + 4, capacity);

    /// <summary>Number of key item entries in use</summary>
    public ref int KeyItemCount => ref entry.At<int>(keyStart);

    /// <summary>All places for key items, empty ones included</summary>
    public Span<InventoryEntry> KeyItems => entry.Many<InventoryEntry>(keyStart + 4, keyCapacity);

    /// <summary>Index of the last entry in use; key items come first in the numbering</summary>
    public ref int LastEntryIndex => ref entry.At<int>(end);

    /// <summary>Number the next picked up item gets</summary>
    public ref int NextAcquireNumber => ref entry.At<int>(end + 4);
}
