using System.Runtime.InteropServices;

namespace Andre.Saves;

/// <summary>Which of the equipped weapons and ammunition is in use.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ActiveEquipment
{
    /// <summary>1 one-handed, 2 left weapon in both hands, 3 right weapon in both hands</summary>
    public int ArmStyle;

    /// <summary>Left weapon in use, 0 to 2</summary>
    public int LeftWeaponSlot;

    /// <summary>Right weapon in use, 0 to 2</summary>
    public int RightWeaponSlot;
    public int ArrowSlot1;
    public int ArrowSlot2;
    public int BoltSlot1;
    public int BoltSlot2;
}

/// <summary>An item in a quick item or pouch slot.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ItemSlot
{
    /// <summary>Handle of the item, 0 for an empty slot</summary>
    public uint Handle;

    /// <summary>Inventory entry of the item, -1 for none</summary>
    public int InventoryIndex;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedWeather
{
    /// <summary>Map area number the weather was chosen for</summary>
    public short AreaNo;

    /// <summary>Weather type, -1 for none</summary>
    public short Weather;

    /// <summary>In-game seconds the weather has left</summary>
    public int Lifespan;
    public int Unk_8;
}

/// <summary>Time of day in the game world.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedTime
{
    public int Hour;
    public int Minute;
    public int Second;
}

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 0x10)]
public struct SavedGameVersion
{
    /// <summary>Version of the game the character was created with</summary>
    public int Created;

    /// <summary>Version of the game that last wrote the slot, up to the first load by a different version</summary>
    public int Saved;

    /// <summary>The character has only been played with one version of the game</summary>
    public bool IsSingleVersion;
}
