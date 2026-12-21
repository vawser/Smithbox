# Lua Editor

The Lua Editor changes the scripts that decide how enemies fight: which attack they pick, how close they get before
swinging, when they back off or strafe. You read and edit them as text, and you can watch an enemy try out its
attacks in a 3D view.

**Games:** Demon's Souls, Dark Souls: Remastered, Bloodborne, Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring,
Armored Core VI: Fires of Rubicon and Elden Ring: Nightreign. Not Dark Souls: Prepare to Die or either version of Dark
Souls II. In Demon's Souls the same archives also hold each world's event scripts.

## Opening it

Click **Lua Editor** in the Scripting group of the editor rail. If it isn't there, tick **Lua Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

A few words you will see:

- A **battle goal** is the script for how one kind of enemy fights. Its number (the goal ID) is in its name, for
  example `430000_battle`.
- An **act** is one thing the enemy can choose to do, such as "combo attack" or "jump back". Each act has a
  **weight**: the bigger it is compared with the others, the more often the enemy picks it.
- A **logic** script decides what an enemy does outside a fight, such as patrolling or reacting to noise.
- Which scripts an enemy uses is set in the [Param Editor](Param%20Editor.md), in NpcThinkParam
  (`battleGoalID` and `logicId`).

## The window

- **Binders** (the Files window) lists the script archives (`.luabnd`), grouped as **Battle Goals**, **Logic**,
  **Common** (shared helper scripts), **Maps** (in games that keep many scripts per map) and **Other**. Green means the
  project has its own copy. Right-click for **New Script...**, **Duplicate Script...** and **Delete Script**.
- **Script** shows the selected script as coloured text. Click in it to select and copy text, or press Ctrl+F to find.
  Ctrl+click a name to jump to where it is defined. Right-click a word to search every script for it. Switch to editing with the **Edit** button, or **Edit** >
  **Edit Script**; your change is applied when you click out of the editor or press Escape. While editing, Ctrl+F
  finds and replaces, and Ctrl+Z undoes your typing word by word. As you type a name, a list of matching names
  appears: Up and Down choose, Tab or Enter inserts, Escape closes it. It offers the script's words, the
  functions of the scripts in the same file and of aicommon, aicommon's constants with their values, and after `ai:`
  or `goal:` the methods the game's scripts call, with notes on what some of them do.
- **Tools** (**View** > **Tools Window**) holds the outline, search and simulation tools below.
- The **viewport** shows the enemy and its target while the Battle Simulation runs.

**View** > **Readable Local Names** gives the game's unnamed values readable names (such as `targetDist`) when a script
is first shown. **View** > **NpcThinkParam Users** shows which param rows use each script.

## Your first edit

1. Open the Lua Editor and select a script under **Battle Goals**.
2. Open **Tools** and expand **Battle Simulation**. Choose the **Character** if it isn't picked for you. The **Acts**
   table lists each act with its chance of being picked.
3. Change the **Situation** inputs, such as the distance to the target, to see how the chances change.
4. Double-click an act to show its function in the script. Click **Edit**, change a number (for example an act's
   weight or a distance), and click out of the editor to apply it.
5. Check the **Acts** table again, or click an act to watch the enemy play it. **Play** runs the goal as the game would.
6. Press Ctrl+S to save.

## Saving

**File** > **Save** writes every archive you changed into your project folder. Edited scripts are saved as text, and
the other scripts in the archive are kept exactly as they were. The game folder is never touched. A script with a
mistake in it (a syntax error) is not saved: the Script window shows the problem line, and the log says why.

**Compile on Save**, in the Script window's cog menu, saves the scripts you edit in the compiled form the game ships
instead of as text. The game loads either, so you can leave it off. A compiled script loses its comments and layout the
next time you open the project. It is only available on Windows, and does nothing in Demon's Souls.

## Useful tools

- **Act Outline**: everything the selected script defines, in order. Click an entry to jump to it.
- **Global Search**: find text or a number in every Lua script, including your unsaved edits.
- **Battle Simulation**: pick the enemy and its target, set the situation, see each act's chance, and play acts or
  the whole goal in the viewport. **Interrupts** lets you trigger the enemy's reactions to things like being attacked.
- **First Person**: become the target and fight the enemy yourself on flat ground, to see how it reacts.
- **Viewport Filters**: choose which effects, bullet lines and characters the viewport shows.

## Shortcuts

| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |
| Go to a definition | Ctrl+click a name |
| Find in the script / replace (while editing) | Ctrl+F / Ctrl+H |
| Comment or uncomment lines (while editing) | Ctrl+/ |
| Duplicate / delete lines (while editing) | Ctrl+D / Ctrl+Shift+K |
| Add a cursor (while editing) | Alt+click |
| Show name suggestions (while editing) | Ctrl+Space |

## Tips

- Some scripts can't be fully turned back into text. They are marked **Incomplete**: you can read them, but edits to
  them can't be saved.
- All scripts share the same names. When you copy a goal, use **Duplicate Script...** rather than copying the text by
  hand: it gives the copy a new goal ID and renames its parts so it doesn't replace the original.
- The simulation is a preview, on flat ground and without the rest of the game running. Always test changes in game.
- Effects and attack timings in the viewport need the [Time Act Editor](Time%20Act%20Editor.md) and the
  [FX Editor](FX%20Editor.md) turned on for the project.
- The enemy's attacks themselves (animations, damage, hitboxes) live in the Time Act and Param editors, not here.

## See also

- [Param Editor](Param%20Editor.md): NpcParam and NpcThinkParam, which pick the scripts and set the enemy's stats.
- [Time Act Editor](Time%20Act%20Editor.md): what happens during each animation.
- [Getting Started](Getting%20Started.md)
