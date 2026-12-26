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
- **The content is raw bytes.** Which offset holds what isn't described yet, and the runtime layouts can't be
  laid over it: a save isn't a copy of the game's classes.
- An entry's size is fixed. Without a change, the file written is the one that was read, byte for byte.
- Reading fails with an `InvalidDataException` if a checksum doesn't match or the save is from another game. BB saves have no
  checksum, so nothing is checked there.
- Close the game before writing, and keep a backup. Changed saves are for offline play only.
