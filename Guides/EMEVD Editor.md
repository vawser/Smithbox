# EMEVD Editor

The EMEVD Editor changes the game's event scripts: the rules that decide what happens in the world. Boss fights
starting and ending, fog walls, doors and levers, item pickups, and much of what changes once you have done something
are all events.

**Games:** Dark Souls: Prepare to Die, Dark Souls: Remastered, Dark Souls II, Dark Souls II: Scholar of the First Sin,
Bloodborne, Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring, Armored Core VI: Fires of Rubicon and Elden Ring:
Nightreign. Not Demon's Souls. In both versions of Dark Souls II the map logic lives in talk-style scripts (see the
[ESD Editor](ESD%20Editor.md)); the EMEVD Editor only shows the few special-effect scripts kept in the game's
regulation file.

## Opening it

The editor is off for a new project. Tick **EMEVD Editor** under **Available Editors** when you create the project, or
under **Editors** in the project's overview (then click **Update**). It then appears in the Scripting group of the
editor rail.

A few words you will see everywhere:

- An **event** is one small script with a number (its event ID). Most events wait for something, such as the player
  entering an area, and then do something, such as closing a door.
- An **instruction** is one line of an event: one check or one action.
- An **event flag** is an on/off switch the game remembers in your save, such as "boss defeated" or "item picked
  up". Events turn flags on and off and wait for them.
- An **entity** is something placed on a map (an enemy, an object, a region), found by its ID in the
  [Map Editor](Map%20Editor.md).

## The window

- **Event Files** lists the event files (`.emevd`). `common` holds events that run everywhere, `common_func` holds
  shared events that other files start, and each map has its own file. A file is read when you first select it.
- **Events** lists the selected file's events by ID. Right-click for **New Event**, **Duplicate Event**,
  **Change Event ID** and **Delete Event**, or **Alias** to give an event your own name.
- **Script** shows the selected event as coloured blocks, one per instruction. Blue hexagons are conditions (checks),
  orange blocks control the flow, red blocks end the event, and purple blocks start other events. Yellow pills are
  **parameters**: values the event receives when another event starts it. Click a value to edit it. Double-click (or
  press Enter on) a block that starts another event to jump there, and press Backspace to go back.
- **Properties** shows the selected instruction's arguments, with what each one means or refers to. Where a value is a
  map entity, a param row, a text entry or an event flag, a button beside it takes you to it in the
  [Map Editor](Map%20Editor.md), [Param Editor](Param%20Editor.md) or [Text Editor](Text%20Editor.md), or searches for
  the flag. Right-click a value to pick another from a list.
- **Tools** (**View** > **Tools Window**) holds the search and editing tools listed below.

**View** > **Structured View** shows jumps ("skip these lines if...", "go to label...") as blocks that hold the lines
they jump over, which is easier to read. Turn it off to see the lines in file order.

## Your first edit

1. Open the EMEVD Editor and select a map's file in **Event Files**.
2. Select an event in **Events**. Use the filter box to find one by ID.
3. In **Script**, click a value inside a block, for example the number of seconds in a wait, or an event flag.
4. Type the new value and click away (or press Enter). Escape cancels.
5. Check **Properties** to see what the argument means and that the value looks right.
6. Press Ctrl+S to save.

To add an instruction, open the **Palette** tool and double-click an instruction, or drag it onto the Script window.

## Saving

**File** > **Save** writes every event file you changed into your project folder, compressed the same way as the
game's file. Files you haven't edited are left alone, and the game folder is never touched. In Dark Souls II, saving
writes the changed scripts back into the project's copy of the regulation file.

Comments you add to blocks (right-click > **Add Comment**) are your own notes. They are kept with the project, not in
the game files.

## Useful tools

- **Search**: find every instruction that uses a value (a flag, an entity ID, a param row), a kind of instruction, or
  both, in the selected event, the selected file or **Every file**.
- **Mass Edit**: replace a value in many instructions at once, for example to move a block of flags. **Preview**
  lists every change first; **Apply** makes them as one undo step.
- **Called By**: list the events that start the selected event.
- **Palette**: every instruction the game has, by group, to insert into an event.
- **Templates**: ready-made event patterns taken from the game, with fields to fill in. You can save your own from a
  selection or a whole event.
- **Problems**: checks the selected file for mistakes such as a jump to a missing label. The game's own files have a
  few of these too, so not every entry is a bug.
- **Merge**: bring another mod's event changes into your project without losing yours. Also under **File** >
  **Merge from File...**.
- **Event Flags** (under Game Memory): watch the running game's flags turn on and off, and switch them yourself. Works
  for Elden Ring, Nightreign, Armored Core VI, Sekiro, Dark Souls III, Dark Souls II: Scholar of the First Sin and Dark
  Souls: Remastered.

## Shortcuts

These work in the Script window.

| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |
| Copy / Paste | Ctrl+C / Ctrl+V |
| Duplicate block | Ctrl+D |
| Delete block | Delete |
| Move block up / down | Alt+Up / Alt+Down |
| Select the whole event | Ctrl+A |
| Follow a call / go back | Enter / Backspace |

## Tips

- A new event does nothing until something starts it. Use an Initialize Event instruction in another event (or check
  **Called By** to see how existing events are started).
- Some edits are refused if they would break the event's jumps, for example deleting the label a jump goes to. The log
  says why.
- Values shown as yellow pills come from the event that starts this one. To change them, edit the starting
  instruction instead.
- In Elden Ring, the editor warns you when an event flag is one the game doesn't store: such a flag always reads as
  off, and setting it does nothing.
- If you prefer writing event scripts as text, [DarkScript3](https://github.com/AinTunez/DarkScript3) is an
  alternative to this editor.

## See also

- [ESD Editor](ESD%20Editor.md): NPC talk, shops and menus, which often check the same event flags.
- [Map Editor](Map%20Editor.md): the enemies and objects that events refer to.
- [Param Editor](Param%20Editor.md)
- [Getting Started](Getting%20Started.md)
