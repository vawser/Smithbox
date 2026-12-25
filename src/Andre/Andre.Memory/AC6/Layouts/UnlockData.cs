using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>What CS::GameDataMan points to at 0x38. It has no vtable, so the game doesn't tell its name. One list for each kind of thing that can be unlocked.</summary>
[GameClass("CS::GameDataMan+38", Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct UnlockData
{
    /// <summary>Unlocked entries of the list the game calls "pieces".</summary>
    [FieldOffset(0x0)]
    [Source("constructor 128ADB0 creates 12 lists, 47D8D0 picks one by number; list 0, called ピース in the table 4CB9A40")]
    public nint Pieces;

    /// <summary>Unlocked entries of the list the game calls "images".</summary>
    [FieldOffset(0x8)]
    [Source("constructor 128ADB0; list 1, called イメージ")]
    public nint Images;

    /// <summary>Unlocked menu items.</summary>
    [FieldOffset(0x10)]
    [Source("constructor 128ADB0; list 2, called メニュー項目")]
    public nint MenuItems;

    /// <summary>Unlocked opponents of the arena against computer pilots.</summary>
    [FieldOffset(0x18)]
    [Source("constructor 128ADB0; list 3, called NPCアリーナ")]
    public nint NpcArena;

    /// <summary>Unlocked parts of the shop and the garage.</summary>
    [FieldOffset(0x20)]
    [Source("constructor 128ADB0; list 4, called 装備品; 4340C0 and 434880 ask it about EquipmentLineupParam rows")]
    public nint Equipment;

    /// <summary>Unlocked tips in the archive.</summary>
    [FieldOffset(0x28)]
    [Source("constructor 128ADB0; list 5, called アーカイブ:Tips")]
    public nint TipsArchive;

    /// <summary>Unlocked achievements.</summary>
    [FieldOffset(0x30)]
    [Source("constructor 128ADB0; list 6, called トロフィー")]
    public nint Trophies;

    /// <summary>Received OS tuning points.</summary>
    [FieldOffset(0x38)]
    [Source("constructor 128ADB0; list 7, called OS強化ポイント; 48AC70 and 48AEC0 add up its OsReinforcePoint rows")]
    public nint OsTuningPoints;

    /// <summary>Unlocked logs in the archive.</summary>
    [FieldOffset(0x40)]
    [Source("constructor 128ADB0; list 8, called アーカイブ:ログ")]
    public nint LogArchive;

    /// <summary>Unlocked content of DLCs.</summary>
    [FieldOffset(0x48)]
    [Source("constructor 128ADB0; list 9, called DLC")]
    public nint Dlc;

    /// <summary>Nameplates unlocked in the one-on-one arena.</summary>
    [FieldOffset(0x50)]
    [Source("constructor 128ADB0; list 10, called ネームプレート：ソロ")]
    public nint SoloNameplates;

    /// <summary>Nameplates unlocked in the team arena.</summary>
    [FieldOffset(0x58)]
    [Source("constructor 128ADB0; list 11, called ネームプレート：チーム")]
    public nint TeamNameplates;
}
