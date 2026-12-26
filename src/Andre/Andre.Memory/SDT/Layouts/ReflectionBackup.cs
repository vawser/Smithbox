using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::PlayerGameData points to at 0x190. It has no vtable, so the game doesn't tell its name. What the player had before a Reflection of Strength.</summary>
[GameClass("NS_SPRJ::PlayerGameData+190", Size = 0x1010)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x1010)]
public unsafe struct ReflectionBackup
{
    /// <summary>Sen of the player.</summary>
    [FieldOffset(0x0)]
    [Source("7C4A30 stores PlayerGameData Sen, 7C3C80 sets it back")]
    public int Sen;

    /// <summary>Bytes of inventory data in Data.</summary>
    [FieldOffset(0x4)]
    [Source("7C4A30 stores the result of 7A0160, 7C3C80 reads the items with it")]
    public int InventorySize;

    /// <summary>Bytes of storage data in Data.</summary>
    [FieldOffset(0x8)]
    [Source("7C4A30 stores the result of 7A8D80, 7C3C80 reads the storage with it")]
    public int StorageSize;

    /// <summary>Spirit Emblems in the storage.</summary>
    [FieldOffset(0xC)]
    [Source("7C4A30 counts goods 1000 in the storage box, 7C3C80 sets the count back")]
    public ushort StoredEmblems;

    /// <summary>The kept state is put back at the next map start.</summary>
    [FieldOffset(0xE)]
    [Source("7C3C60 sets it, called by A8F7E0 when a Reflection of Strength is left; 7C3C80 only works while it is set and clears it")]
    public bool IsRestoreRequested;

    /// <summary>Inventory and storage as saved data.</summary>
    [FieldOffset(0xF)]
    [Source("7C4A30 writes and 7C3C80 reads it as a stream")]
    public fixed byte Data[4096];
}
