using System.Numerics;
using System.Runtime.InteropServices;

namespace Andre.Saves.ER;

/// <summary>The horse, Torrent.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedHorse
{
    /// <summary>Where it was, relative to the map in <see cref="MapId"/>. Zero in all saves seen.</summary>
    public Vector3 Position;

    /// <summary>Packed ID of the map, -1 for none</summary>
    public uint MapId;
    public Vector4 Rotation;

    /// <summary>HP it is given on loading; -1 before the first time</summary>
    public int Hp;

    /// <summary>Bits: 0 the values can be used, 1 dead, 2 and 3 are cleared together with the position</summary>
    public uint State;

    public bool IsDead
    {
        readonly get => (State & 2) != 0;
        set => State = value ? State | 2 : State & ~2u;
    }
}

/// <summary>The runes the character has lost, and where.</summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x44)]
public struct SavedBloodstain
{
    /// <summary>Position in the map</summary>
    [FieldOffset(0x0)]
    public Vector3 Position;

    /// <summary>In radians; Y is the direction</summary>
    [FieldOffset(0xC)]
    public Vector3 Rotation;

    /// <summary>A second value that is taken from the character at death and given back with the runes. 0 in the saves seen.</summary>
    [FieldOffset(0x30)]
    public int Unk_30;

    /// <summary>Lost runes, -1 when there are none to find</summary>
    [FieldOffset(0x34)]
    public int Runes;

    /// <summary>Packed ID of the map it is in, -1 for none</summary>
    [FieldOffset(0x38)]
    public uint MapId;

    /// <summary>The character died of deathblight</summary>
    [FieldOffset(0x3C)]
    public bool IsDeathblight;

    [FieldOffset(0x40)]
    public int Unk_40;
}

/// <summary>Items collected for the achievements, a bit for each one that counts.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SavedCollection
{
    public int Unk_0;

    /// <summary>Two times 64 bits</summary>
    public UInt128 Weapons;

    /// <summary>Goods that count, such as spells and spirit ashes</summary>
    public UInt128 Goods;
    public UInt128 Talismans;
}

/// <summary>
/// The game options, one byte each. The names are those the game reports them with; what isn't listed is in <see cref="Profile.OptionBytes"/>.
/// </summary>
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x140)]
public struct GameOptions
{
    /// <summary>0 to 10</summary>
    [FieldOffset(0x0)]
    public byte CameraSpeed;

    /// <summary>Controller vibration, 0 to 10</summary>
    [FieldOffset(0x1)]
    public byte Rumble;

    [FieldOffset(0x2)]
    public byte Brightness;

    [FieldOffset(0x3)]
    public byte SoundType;

    /// <summary>0 to 10</summary>
    [FieldOffset(0x4)]
    public byte MusicVolume;

    /// <summary>0 to 10</summary>
    [FieldOffset(0x5)]
    public byte SoundEffectVolume;

    /// <summary>0 to 10</summary>
    [FieldOffset(0x6)]
    public byte VoiceVolume;

    /// <summary>0 off, 1 on, 2 mild</summary>
    [FieldOffset(0x7)]
    public byte Blood;

    [FieldOffset(0x8)]
    public byte Subtitles;

    [FieldOffset(0x9)]
    public byte Hud;

    [FieldOffset(0xA)]
    public byte CameraXAxis;

    [FieldOffset(0xB)]
    public byte CameraYAxis;

    [FieldOffset(0xF)]
    public byte JumpButtonL3;

    [FieldOffset(0x10)]
    public byte ResetCameraYAxis;

    [FieldOffset(0x11)]
    public byte CameraDirection;

    /// <summary>0 to 10</summary>
    [FieldOffset(0x20)]
    public byte MasterVolume;
}

partial class CharacterSlot
{
    public ref SavedHorse Horse => ref entry.At<SavedHorse>(horse);

    /// <summary>Whether the slot has room for a bloodstain. It can have one without runes: see <see cref="SavedBloodstain.Runes"/>.</summary>
    public bool HasBloodstain => bloodstain >= 0;

    /// <summary>The lost runes</summary>
    /// <exception cref="InvalidOperationException"><see cref="HasBloodstain"/> is false</exception>
    public ref SavedBloodstain Bloodstain
    {
        get
        {
            if (!HasBloodstain)
                throw new InvalidOperationException("The character has no bloodstain.");

            return ref entry.At<SavedBloodstain>(bloodstain);
        }
    }

    public ref SavedCollection Collection => ref entry.At<SavedCollection>(collection);

    /// <summary>
    /// Every item the character ever got, by item ID with its category in the top four bits, in ascending order. Weapons are listed
    /// without affinity and level. A copy: changes to it aren't saved.
    /// </summary>
    /// <exception cref="InvalidDataException">The part is damaged</exception>
    public uint[] ObtainedItems
    {
        get
        {
            // Older versions have half as many places, twice as long
            const int HeaderSize = 8, Size = 0x1B580;
            int stride = Header.Version > 0xC8 ? 8 : 0x10;
            int count = entry.Read<int>(obtainedItems);
            if (count < 0 || count > Size / stride)
                throw new InvalidDataException($"{entry.Name} has a damaged list of obtained items ({count}).");

            var items = new uint[count];
            for (int i = 0; i < count; i++)
                items[i] = entry.Read<uint>(obtainedItems + HeaderSize + i * stride);
            return items;
        }
    }
}
