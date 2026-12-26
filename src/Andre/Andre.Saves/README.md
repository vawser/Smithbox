# Andre.Saves

Reads and writes the save files of FromSoftware games. It has no dependencies, so mods and tools can use it without the rest of Smithbox.

`Andre.Saves` opens a game's save file, decrypts its entries, and puts checksums and encryption back on writing.

```csharp
using Andre.Saves;

var save = SaveFile.Read(SaveFormat.ER, path);
SaveEntry slot = save.Entries[0];
int version = slot.Read<int>(0);        // slot.Data is the whole content
slot.Write(offset, value);
save.Write(path, backupPath: path + ".old");
```

- Supported: DS1, DS1R, DS2S, DS3, SDT, ER, AC6, NR, and decrypted BB saves (one file for each entry). DS2 is there too, but
  hasn't been tried on a real save. Demon's Souls isn't supported.
- **The content is raw bytes**, except for Elden Ring, Nightreign and Armored Core VI (below). The runtime layouts of Andre.Memory can't be laid over it: a save
  isn't a copy of the game's classes.
- An entry's size is fixed. Without a change, the file written is the one that was read, byte for byte.
- Reading fails with an `InvalidDataException` if a checksum doesn't match or the save is from another game. BB saves have no
  checksum, so nothing is checked there.
- Close the game before writing, and keep a backup. Changed saves are for offline play only.

## Elden Ring

`Andre.Saves.ER` names what is inside. `CharacterSlot` is entry 0 to 9, `Profile` is entry 10, which all characters share.

```csharp
using Andre.Saves;
using Andre.Saves.ER;

var save = SaveFile.Read(SaveFormat.ER, path);
var character = CharacterSlot.Open(save.Entries[0]);
if (character is null) return;   // never used

Console.WriteLine($"{character.Player.Name}, level {character.Player.Level}");
character.Player.Runes = 50000;  // changed in the entry at once
save.Write(path, backupPath: path + ".old");
```

- Covered: stats, runes, name, equipment, inventory, storage box, weapons and armor, spells, quick items, gestures, position,
  respawn point, event flags, weather, time, world state, the world map, messages of other players, lost runes,
  the horse, every item ever obtained, the game options and more. Little is left over: PS5 activities and the game's data in entry 11.
- **Values can be changed, sizes can't**: adding a weapon, for example, would move everything behind it, and isn't supported.
- The profile has its own copy of name, level and equipment for the title screen: `Profile.Update` renews it.
- `UsedSlots` in the profile says which characters exist: a deleted character's data stays in its slot.
- The game stores check values of level, stats, runes and equipment (`CheckValues`). They aren't recalculated, so the game can tell
  that a save was edited, until it has saved again itself. Another reason to stay offline.

### Equipment

The game stores equipment in four places. `Equip` and `Unequip` change all of them together:

```csharp
int sword = character.FindCarried(1000000);             // Dagger, from EquipParamWeapon
if (sword >= 0)
    character.Equip(EquipmentSlot.RightWeapon1, sword); // swaps if it is in another weapon slot
character.Unequip(EquipmentSlot.Talisman1);
character.SetQuickItem(0, null);

Profile.Open(save.Entries[10]).Update(0, character);    // 0: the character's entry
```

- Only carried items can be equipped, not those in the storage box.
- For armor and talismans, `FindCarried` needs the category in the top four bits: `0x10000000 | row` and `0x20000000 | row`.
- Kind of item and number of talisman slots are checked. What only the params know isn't: that a helmet goes on the head, that two
  talismans can be worn together, or that an item can be used from a quick slot.
- Armor can be exchanged, but mostly not taken off: that needs a bare skin item, which most characters don't have.

### Event flags

```csharp
bool hasRune = character.GetEventFlag(191);              // Godrick's Great Rune
character.SetEventFlag(62010, true);                    // shows the map of Limgrave, West
List<uint> on = character.GetActiveEventFlags();
```

- The game saves only some flags. Another flag reads as off, and setting it throws an `ArgumentException`;
  `character.EventFlagMap.IsSaved(flag)` tells beforehand.
- Setting a flag does only that. What usually comes with it, such as an item or a defeated boss's reward, has to be added separately.
- A mod can save other flags, with eventflagalloclist files of its own. Set `character.EventFlagMap` to
  `EventFlagMap.FromAllocLists(...)`, with the decompressed text of the four files, before using flags.

### World state, world map and other players

```csharp
foreach (var map in character.CharacterStates)
    foreach (ref var state in map.Entries)
        state.IsDead = false;                           // c3000_9123 and so on: state.PartName

foreach (var marker in character.WorldMap!.Markers)     // null only when the slot has no map data
    if (!marker.IsEmpty)
        Console.WriteLine($"{marker.Icon} at {marker.Position}");

for (int i = 0; i < character.Network.Messages.Count; i++)
    Console.WriteLine(character.Network.Messages[i].Author);
```

- `CharacterStates`, `AssetStates` and `PickedAssets` list what changed in each map: dead characters, broken assets, items picked up.
  This is what the game forgets when the world resets, except for `PickedAssets`. Bosses that stay dead are event flags.
- `WorldMap` has beacons, markers, bookmarked graces and the revealed parts of the map.
- `Network` has messages of other players, own messages and the graces the character has come across.
- **These hold data of other people**: names, faces and group passwords. Take care before sharing a save, or what was read from it.
- Entries can be changed, but not added or removed. Markers and bookmarks have a fixed number of places, so empty ones can be filled.
- They are read when first used, and throw an `InvalidDataException` if that part is damaged. The rest of the slot still works.
- Names starting with `Unk_` are values whose meaning isn't known.

## Nightreign

`Andre.Saves.NR` does the same for Nightreign:

```csharp
using Andre.Saves;
using Andre.Saves.NR;

var save = SaveFile.Read(SaveFormat.NR, path);
var character = CharacterSlot.Open(save.Entries[0]);
if (character is null) return;   // never used

character.Player.Murk = 50000;
foreach (var relic in character.Relics)
    Console.WriteLine($"{relic.ParamId}: {string.Join(", ", relic.Effects.ToArray())}");

var profile = Profile.Open(save.Entries[10]);
foreach (ref var expedition in profile.Expeditions)
    if (!expedition.IsEmpty)
        Console.WriteLine($"Boss {expedition.TargetBoss}, won: {expedition.IsWon}");
save.Write(path, backupPath: path + ".old");
```

| Entry | Class | Content |
|---|---|---|
| 0 to 9 | `CharacterSlot` | Murk and Sovereign Sigils, relics and vessels, inventory, statistics, wins, missions, outfits, event flags, world state |
| 10 | `Profile` | Characters on the title screen, options as bytes, key bindings, the last 100 expeditions |
| 12 | `ExpeditionTracks` | Course of these expeditions, decompressed but not taken apart |
| 13 | `DeathBoxes` | Boxes with items of players who died |

- As with Elden Ring, values can be changed but sizes can't, and check values aren't recalculated.
- `RelicLoadouts` has the relics in each vessel. The relics in use are also in the equipment slots 26 to 31: change both.
  Whether a relic fits, by color or kind, isn't checked.
- `GetEventFlag` and `SetEventFlag` know the flags that always have the same place. Flags of an expedition's maps don't: their place
  depends on the expedition. `EventFlagData` has them all, as bytes.
- Saves from before the game's later updates can be read too, but parts that were stored differently are left out:
  `HasCurrentStatistics`, `HasRewards` and `HasExpeditions` tell. To get everything, load and save the game once.
- **Expeditions, network data and death boxes hold names of other players.** Take care before sharing a save, or what was read from it.

## Armored Core VI

`Andre.Saves.AC6` names what is inside. The game has one character, in entry 0:

```csharp
using Andre.Saves;
using Andre.Saves.AC6;

var save = SaveFile.Read(SaveFormat.AC6, path);
var character = CharacterSlot.Open(save.Entries[0]);
if (character is null) return;   // never used

character.Player.Coam = 5000000;
foreach (ref var mission in character.Garage.MissionRanks)
    if (mission.Rank >= 0)
        mission.Rank = 4;        // S

Console.WriteLine(character.GetDesign()?.AcName);
save.Write(path, backupPath: path + ".old");
```

| Entry | Class | Content |
|---|---|---|
| 0 | `CharacterSlot` | COAM, parts, inventory, equipment, OS tuning, mission ranks, arena, unlocks, event flags |
| 1 | `CustomColors` | Own colors |
| 2 to 6 | `SavedDesigns` | Saved ACs of the five tabs, with previews |
| 7 | `UserImages` | Emblem images |
| 8 | `BattleLogs` | Logs of online battles |
| 9 | `Profile` | Options, title screen, key bindings as bytes |

- As with Elden Ring, values can be changed but sizes can't. Lists such as the unlocks can't get longer.
- **AC designs and images are compressed in the save, and can only be read.** `GetDesign` and `GetEmblem` return copies. Colors, decals,
  markings and image layers are given as bytes.
- Equipment is stored in several places, one of them the AC design. So it can be read, but there is no method to change it.
- `Profile.Update` renews the title screen's copy of the names and the equipment.
- **Battle logs hold names and accounts of other players.** Take care before sharing a save, or what was read from it.
