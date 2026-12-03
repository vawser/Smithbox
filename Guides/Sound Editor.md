# Sound Editor

The Sound Editor lists every sound in the game, lets you listen to them, export them, and give them readable names
that the other editors show.

**Games:** Dark Souls: Prepare to Die, Dark Souls: Remastered, Dark Souls II, Dark Souls II: Scholar of the First Sin,
Bloodborne, Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring, Armored Core VI: Fires of Rubicon and
Elden Ring: Nightreign. Not Demon's Souls.

Replacing a sound with your own audio is switched off in this version, so for now the Sound Editor is for finding,
playing, exporting and naming sounds.

## Opening it

The Sound Editor is in the Audio group of the editor rail. It needs a loaded project with the **Sound Editor** turned
on in the Project Editor's **Editors** section.

## The window

- **Banks**: the game's sound banks (files that each hold many sounds), grouped by name. Hover the header to see what
  the name prefixes mean, such as characters, maps or voice. A bank marked **(project)** has its own copy in your
  project. Click a bank to open it.
- **Sounds**: the sounds in the selected bank, with their name, alias, length and format. Use the search box to
  filter them. Many banks also have an **Events** tab: events are what the game actually triggers, and each one plays
  one or more sounds. Tick **Play events only** to hide the matching "stop" events.
- **Properties**: details of the selected bank, sound or event. For an event, **Can Play** lists the sounds it can
  play; for a sound, **Played By** lists the events that use it. Click one to jump to it. The **Alias** section is
  where you name a sound.
- **Player**: **Play** / **Pause**, **Stop**, **Loop**, a **Volume** slider and a position bar you can drag.
- **Tools**: **Search** finds a sound in every bank at once, by sound ID, part of an event name or part of an alias.
  Show it from the **View** menu.

## Your first use

To find a sound, listen to it and name it:

1. Open **View** > **Tools** and type a sound ID or name in **Search**. (Or open a bank in **Banks**.)
2. Click a result to open it, or double-click it to play it.
3. In **Properties**, under **Alias**, type a readable name, then click **Set Alias**.
4. The name is saved to your project straight away. It now shows in the Sound Editor, and next to that sound in the
   Param Editor's sound fields and the Time Act Editor's sound events.

## Playing sounds

- Double-click a sound, or select it and press Enter, to play it.
- Space pauses and resumes. Up and Down step through the list.
- Turn on **Play on Select** in the **View** menu to play each sound as soon as you select it, which is handy with the
  arrow keys.
- **Loop** replays the whole sound when it ends. The game's own loop points aren't used.

## Exporting

Right-click to export:

- a sound: **Export as WAV...**, and for Elden Ring, Armored Core VI and Elden Ring: Nightreign also
  **Export as .wem...** (the file as the game stores it);
- the listed sounds of a bank: **Export All Sounds as WAV**, or **Export Listed Sounds as WAV** when the list is
  filtered;
- an event: **Export Event Sounds as WAV**;
- a bank, in the **Banks** list: **Export Bank as WAV...** (and **Export Bank as .wem...** for the same three games).

You pick a folder each time. When the export is done, **Open Folder** opens it.

## Saving

Aliases are saved as soon as you click **Set Alias** or **Clear Alias**. **File** > **Save** only has something to do
when a bank in your project has unsaved changes, such as after **Revert to Vanilla** (Elden Ring, Armored Core VI and
Elden Ring: Nightreign), which restores the game's own audio for a sound your project has changed. Saved banks go to
your project folder, never the game folder.

## Useful tools

- **Search** (Tools window): finds sounds in every bank without opening them. A plain number is looked up as a sound ID,
  so you can paste the number from a param field.
- Right-click a sound for **Copy Name**, **Copy Sound ID** and other copy items.
- In the Param Editor and Time Act Editor, sound fields can play a sound or open it in the Sound Editor.

## Shortcuts

| Action | Default |
|---|---|
| Play the selected sound | Enter |
| Pause or resume | Space |
| Step through the list | Up / Down |
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |

## Tips

- In Elden Ring, Armored Core VI and Elden Ring: Nightreign, many sounds are listed by number until they have a name.
  Events usually have names; use the **Events** tab and **Can Play** to find the sound you want.
- A name marked as guessed may be wrong. Hover it to see why.
- A sound ID is a letter plus a number, such as `c107001001`. Only sounds with an ID can have an alias.
- If nothing plays, check the log: the audio player ships in Smithbox's `vgmstream` folder and must be there.
- Exported WAV files play once; loop points aren't written.

## See also

- [Project Editor](Project%20Editor.md)
- [File Browser](File%20Browser.md)
