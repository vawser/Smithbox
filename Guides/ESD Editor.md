# ESD Editor

The ESD Editor changes how NPCs talk and how menus behave: the dialogue options an NPC offers, what happens when you
pick one, which shop opens, and the menus at rest points. It also opens the character and menu scripts the game uses
behind the scenes.

**Games:** All supported games. In Demon's Souls the scripts use a simpler format, so some options are hidden or
greyed out there (see Tips). In Dark Souls II the editor also opens the game's map event scripts and some enemy AI
scripts.

## Opening it

The editor is off for a new project. Tick **ESD Editor** under **Available Editors** when you create the project, or
under **Editors** in the project's overview (then click **Update**). It then appears in the Scripting group of the
editor rail.

The scripts are built from a few simple parts:

- A **machine** is one script, for example "what this NPC does when you talk to them". Some machines are small helpers
  that other machines **call**, like a shared "show this menu" step.
- A **state** is one step of a machine. On entering a state, it runs its **commands** (such as "show this line of
  dialogue" or "open the shop").
- A **transition** is a rule for leaving a state: when its **test** passes (for example "the player picked option 2"),
  the machine goes to another state.
- An **event flag** is an on/off switch the game remembers in your save, such as "this NPC has moved" or "this quest
  step is done". Scripts check and set flags to change what an NPC says over time.

## The window

- **Files** lists the script files, grouped by kind: **Talk** (NPC dialogue, shops and menus at NPCs and rest points),
  **Character**, **Menu**, and in Dark Souls II **Event** and **AI**. Most are archives holding many scripts: open one to
  see them. Talk scripts are named `t` followed by the talk ID, for example `t100010000`. Right-click a file for
  options such as **Duplicate ESD**, **Rename ESD**, **New ESD** and **Duplicate Binder**.
- **Machines** lists the selected script's machines: the ones the game starts first, then the helpers (`x0`, `x1`...).
- **States** shows the selected machine as blocks: each state with its commands and its transitions. Click a value
  chip to edit it, or a transition's state chip to change where it goes. Double-click (or press Enter on) a transition
  to follow it, or a call to open the machine it calls. Backspace goes back. Right-click a block to add, duplicate,
  move or delete things.
- **Properties** shows the selected block in full: a transition's target and test, or a command and its values. Values
  that are event flags, param rows, text entries or map entities show what they refer to, with links to the other
  editors.
- **Tools** (**View** > **Tools Window**) holds the tools listed below.

**View** > **Code view** draws a machine like a short program, with "if / else if / else" branches, which is often
easier to follow. Turn it off to see every state as its own block, in number order. Both views edit the same thing.

## Your first edit

1. Open the ESD Editor. Under **Talk** in **Files**, open a map's archive and select an NPC's talk script. (From the
   [Map Editor](Map%20Editor.md), Ctrl+click an NPC's **Talk Script** value to jump straight to it.)
2. Select a machine in **Machines**.
3. In **States**, find the block you want, for example a test that checks an event flag.
4. Click the value chip, type the new value, and press Enter or click away. Escape cancels.
5. To change a whole test, right-click the transition and choose **Edit Test as Text** (or press F2), type it, and
   press Enter.
6. Press Ctrl+S to save.

## Saving

**File** > **Save** writes every script file you changed into your project folder. An archive keeps its other scripts
and its compression. The game folder is never touched. Deleted files are moved into the project's backup folder when
you save, not erased.

Comments you add to blocks are your own notes. They are kept with the project, not in the game files.

## Useful tools

- **Search**: find every use of a value, such as an event flag or a param row, in this script or in **Every file**.
  **Search EMEVD Too** looks for the same flag in the event scripts.
- **Called By**: list the places in this file that call the selected machine.
- **Palette**: commands, functions, operators and values to drag into the States window.
- **Merge**: bring another mod's talk, character and menu changes into your project without losing yours. Also under
  **File** > **Merge from File...**.
- **Event Flags** (under Game Memory): watch the running game's flags turn on and off, and switch them yourself. Works
  for Elden Ring, Nightreign, Armored Core VI, Sekiro, Dark Souls III, Dark Souls II: Scholar of the First Sin and Dark
  Souls: Remastered.

## Shortcuts

These work in the States window.

| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |
| Duplicate | Ctrl+D |
| Delete | Delete |
| Move up / down | Alt+Up / Alt+Down |
| Edit a test as text | F2 |
| Follow a transition / go back | Enter / Backspace |

## Tips

- Some conditions are shared between several places in a machine (marked **shared x2** and so on). Editing one
  changes all of them. Right-click and choose **Make Unique** to change just one place.
- To make an NPC use a copied talk script, duplicate it under a new talk ID, then point the NPC's talk ID at the new
  number in the [Param Editor](Param%20Editor.md) or the [Map Editor](Map%20Editor.md).
- Names for commands and functions come from community documentation. Menu scripts have none, so they show as
  numbers.
- Demon's Souls can't hold every kind of edit. Edits it can't save are refused, and the log says why.
- If you prefer writing these scripts as text, [ESDLang](https://github.com/thefifthmatt/ESDLang) and
  [ESDStudio](https://github.com/GompDS/ESDStudio) are alternatives to this editor.

## See also

- [EMEVD Editor](EMEVD%20Editor.md): world events, which often set the flags NPC scripts check.
- [Text Editor](Text%20Editor.md): the dialogue and menu text itself.
- [Param Editor](Param%20Editor.md): shop contents and NPC settings.
- [Getting Started](Getting%20Started.md)
