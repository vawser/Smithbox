# Andre.Memory

The memory layout of each FromSoftware game, as C# structs: where the game keeps its singletons, what its classes look
like, and which classes exist. It has no dependencies, so mods and tools can use it without the rest of Smithbox.

| Namespace | Game | Traced from |
|---|---|---|
| `Andre.Memory.ER` | Elden Ring | 2.7.2.0 |
| `Andre.Memory.NR` | Elden Ring: Nightreign | 1.3.3.0 |
| `Andre.Memory.AC6` | Armored Core VI | 1.9.0.0 |
| `Andre.Memory.SDT` | Sekiro | 1.6.0.0 |
| `Andre.Memory.DS3` | Dark Souls III | 1.15.2.0 |
| `Andre.Memory.DS1R` | Dark Souls: Remastered | 1.3.1.0 |
| `Andre.Memory.DS1` | Dark Souls: Prepare to Die Edition (32-bit) | 1.0.2.0 |
| `Andre.Memory.DS2S` | Dark Souls II: Scholar of the First Sin | 1.0.3.0 |
| `Andre.Memory.DS2` | Dark Souls II (32-bit) | 1.0.12.0 |

## Reading a running game

```csharp
using Andre.Memory;
using Andre.Memory.ER;

using var game = GameProcess.Open(EldenRing.Executable);
if (game is null || !game.IsKnownVersion) return;

unsafe
{
    WorldChrMan* world = Singletons.WorldChrMan.Get(game);
    if (world == null) return;   // no world loaded

    PlayerIns* player = game.ReadPointer(&world->MainPlayer);
    if (player == null) return;

    PlayerGameData* data = game.ReadPointer(&player->PlayerGameData);
    ChrModules* modules = game.ReadPointer(&player->Base.Modules);
    CSChrDataModule* state = game.ReadPointer(&modules->Data);
    Console.WriteLine($"Level {game.Read(&data->Level)}, HP {game.Read(&state->Hp)} / {game.Read(&state->MaxHp)}");
}
```

The pointers are the game's own. From another process they can't be dereferenced, but `&world->MainPlayer` is only address
arithmetic, so it gives the address to read. Code loaded into the game can use `LocalMemory`, or dereference them directly.

- **Read one field at a time.** Some classes are over 100 KB; `game.Read(world)` copies all of it.
- **Other versions**: `Singletons.X.Get(game, new CodeImage(game))` finds the global by its signature instead of its
  address. The field offsets can still have moved, so don't write to a version that isn't the known one.
- **Unknown objects**: `ClassCatalogue.For(EldenRing.Executable).Identify(game, address)` names an object by its vtable.
- **Writing** needs `GameProcess.Open(..., writable: true)`, and is for offline play only.
- **32-bit games** store a pointer as `XAddress`, with a typed property `X` beside it. Read the first, or use
  `(T*)game.Read(&p->XAddress)`.

## Save files

`Andre.Memory.Saves` opens a game's save file, decrypts its entries, and puts checksums and encryption back on writing.

```csharp
using Andre.Memory.Saves;

var save = SaveFile.Read(SaveFormat.ER, path);
SaveEntry slot = save.Entries[0];
int version = slot.Read<int>(0);        // slot.Data is the whole content
slot.Write(offset, value);
save.Write(path, backupPath: path + ".old");
```

- Supported: DS1, DS1R, DS2S, DS3, SDT, ER, AC6, NR, and decrypted BB saves (one file for each entry). DS2 is there too, but
  hasn't been tried on a real save. Demon's Souls isn't supported.
- **The content is raw bytes.** Which offset holds what isn't described yet, and the runtime layouts can't be
  laid over it: a save isn't a copy of the game's classes.
- An entry's size is fixed. Without a change, the file written is the one that was read, byte for byte.
- Reading fails with an `InvalidDataException` if a checksum doesn't match or the save is from another game. BB saves have no
  checksum, so nothing is checked there.
- Close the game before writing, and keep a backup. Changed saves are for offline play only.

## What the names mean

- A class has the game's own name, without `Imp` on managers. `ChrIns_198` is what `ChrIns` points to at 0x198, for a class
  whose name the game doesn't give away.
- `Unk_XX` is a field the game reads at that offset and size, whose meaning isn't known. "Not named yet. Seen: ..." in its
  summary lists what the game's code does with it. That is a clue, not a meaning. An unsigned type there says
  nothing about the sign, and an 8-byte one is often a pointer.
- A field's summary says what it means, with units and values where they are known. Elden Ring, Nightreign,
  Armored Core VI and Sekiro have the most named fields; in the other games most are still `Unk_XX`.
- `[Source]` says how a named field is known; a number like `2C8B30` in it is a function's address, counted from the start of the
  executable. "inferred" means the meaning wasn't proven.
- `Flags_XX` holds single bits, or small numbers a few bits wide. Each known one has a property of its own, such as
  `IsAwayFromPlayers` or `BreakState`; read the whole struct or
  the flags field to use it.
- `First...` is the first of several entries that follow each other; the summary gives their number and size.
- `Base` is the class this one is built on. What both share is read through it, such as `FieldInsHandle` of a character.
- Space between fields is unknown, not unused.

Everything here was traced from the games' executables. The files are generated: change names in
`Claude/Tools/MemoryLayoutSurvey/names` and generate them again, or a later run replaces the change.
