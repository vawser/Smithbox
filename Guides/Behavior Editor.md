# Behavior Editor

A character's behavior decides which animation plays and what it can lead to: what happens when you press attack,
which move follows which in a combo, when a character can roll out of an attack. The Behavior Editor lets you look at
and change these rules, and play the animations they use on the character.

**Games:** Demon's Souls, Dark Souls: Prepare to Die, Dark Souls: Remastered, Dark Souls II: Scholar of the First Sin,
Bloodborne, Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring, Armored Core VI: Fires of Rubicon and Elden Ring:
Nightreign.
- **Armored Core VI** uses a different kind of behavior file from the other games, so the editor looks different
  there. See [Armored Core VI](#armored-core-vi) below.
- **Register in Behavior** (adding a new animation to a behavior) is only for Elden Ring, Nightreign, Dark Souls III
  and Sekiro.

## Opening it
Click **Behavior Editor** in the Animation group of the editor rail. If it isn't there, tick **Behavior Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

## The window
- **File List**: the behavior files of the project, grouped as **Character Data** and **Project Data**. Click one to
  open it.
- **Categories**: what the **Contents** window lists for the open file:
  - **Outline**: the whole behavior as a tree of state machines (groups of states), states and what they play.
    Right-click a node for **Add Animation...**, **Clone State...** and **Add Transition...**.
  - **Animations**: one row per animation slot, with its animation ID, its state and its clips. A row can open the
    animation's events in the Time Act Editor.
  - **State Machines**, **Animation Selectors**, **Animation Clips**: every one of each in the file.
  - **Variables** and **Events**: the values and signals the game uses to drive the behavior (for example a button
    press or the character's speed), and everything that uses each one.
  - **Modifiers**: effects layered on the animation, such as head look-at or foot placement.
- **Contents**: the list for the chosen category. Click an entry to edit it in **Properties**.
- **Graph**: the selected state machine as boxes (states) joined by arrows (transitions: how one state leads to
  another). Double-click a box to go into a nested state machine.
- **Properties**: the fields of what you selected. Change a value and click away to apply it. Fields that refer to an
  event, variable or animation show its name and have a searchable list.
- **Script**: the behavior's scripts, which the game runs alongside it. You can read and edit them here. While
  editing, Ctrl+F finds and replaces, and Ctrl+Z undoes your typing word by word. As you type a name, a list of
  matching names appears (Ctrl+Space shows it at any time): Up and Down choose, Tab or Enter inserts. It lists
  the env and act names with what they take and return, the scripts' functions, and inside the quotes of
  `hkbFireEvent("…")` or `hkbGetVariable("…")` the behavior's event or variable names.
- **Viewport**: the character playing the clips of what you selected. Choose the character in the **Character
  Selector** tool. For camera controls, see [Viewport camera](Map%20Editor.md#viewport-camera) in the Map Editor guide.
- **Tools**: the editor's tool window. Open and close it with **View** > **Tools**.

## Your first edit
This makes one of the player's attacks play faster.
1. In **File List**, click the player's behavior file (in Elden Ring, `c0000`).
2. In **Categories**, click **Animation Clips**, and type the animation's name in the filter.
3. Click the clip. In **Properties**, raise its playback speed (for example from 1 to 1.2).
4. Use **Edit** > **Undo** if you change your mind.
5. Choose **File** > **Save**.

## Saving
**File** > **Save** writes the open file; **Save All Modified** writes every file you changed. Files are written to
your project folder, never to the game folder. Edited scripts are saved with the behavior file they belong to.

When **File** > **Update Name Tables** is turned on, saving also adds any new event, variable and state names you used
to the game's name lists. New names need to be in those lists for the game to find them.

## Useful tools
In the **Tools** window:
- **Search**: find events, variables, animations, states or anything with a name.
- **Mass Edit**: change a field of many entries at once, for example speed up every clip of one weapon type.
- **Templates**: add a common pattern in one step, such as a new weapon moveset or new states copied from a vanilla one.
- **Variable Assignment**: link a variable to a field of many entries at once, so the behavior's script can change
  that field while the game runs.
- **Changes**: what the open file changes compared with the game's copy. You can revert changed values.
- **Merge**: bring another mod's version of the same behavior file into yours.
- **Bookmarks**: states and other entries you bookmarked (right-click > Bookmark).
- **Problems**: checks for mistakes that make the game crash or quietly fail.
- **Character Reloader**: reload characters in the running game, so your changes apply without a restart.

## Shortcuts

| Action | Default |
|---|---|
| Go back / forward in the Outline | Alt+Left / Alt+Right |
| Save all modified | Ctrl+S |
| Undo / redo | Ctrl+Z / Ctrl+Y |

## Armored Core VI
Armored Core VI keeps its behaviors in FromSoftware's own format, so the editor has its own windows there:
- **Files**: the behavior files. **States**: the states of the open file, each with the animation it plays.
- **Transitions**: where the selected state can go next, and the conditions for each. The game tries them from last
  to first and takes the first one whose conditions pass; **View** > **Transitions in Game Order** lists them that way.
- **Animations**, **Structures**: the file's other lists. **Properties**: the fields of what you selected.
  **View** > **Hex View** also shows the raw data.
- **Graph**: the states as boxes and transitions as arrows. Drag an arrow's end to point it at another state.
- **Tools**: **Search**, **Used By** and **Problems**.

New states and animations are added at the end of the list. Ctrl+D duplicates and Delete removes the selected entry.
Save works as above.

## Bloodborne
Bloodborne has no behbnd files: each character's behavior is inside its animation binder, `chr/cXXXX.anibnd.dcx`
(the player is `c0000`). The **File List** shows these binders, and opening one lists only its behavior files
(`Behaviors/`, `Characters/` and the `cXXXX.hkx` next to them). The clips and time acts in the same binder stay with
the Animation Editor and the Time Act Editor, and **Save** writes the binder back with them untouched. Binders with a
suffix, such as `c0000_a00_hi`, hold clips only and aren't listed. **Register in Behavior** isn't available for
Bloodborne: use **Add Animation...** as below.

### Example: own animations for one weapon
Most of the player's weapons share one set of animations, category 0 (the `a000_` clips). A weapon's
`wepmotionOneHandId` in `EquipParamWeapon` picks the category (two-handed: `wepmotionBothHandId`). To give one weapon
its own animations and leave every other weapon as it is:
1. Pick a category no weapon uses, for example 35.
2. Add your clips as `a035_` plus the number of the animation they replace, for example `a035_003000` for the forward
   walk.
3. Add a time act `a35` (a copy of `a00` works).
4. Here, for each animation you added: in **Outline**, right-click its selector (the forward walk's is
   `WalkFront Normal Light [anim 3000]`), choose **Add Animation...**, set the category to 35 and click **Apply**.
   The dialog warns while the clip or the time act entry is missing. A selector can appear twice in the Outline when
   its parent is shared: both are the same node. Save.
5. In the Param Editor, set the weapon's `wepmotionOneHandId` to 35.

Animations you don't add for category 35 fall back to the shared category 0 ones, so add only the ones you change.

## Tips
- Entries that differ from the game's copy are coloured, so you can see what you changed.
- Renaming an event can break scripts that use the old name. The editor warns you.
- A new animation needs three things before the game plays it: the animation itself, its time act entry, and a
  place in the behavior. Use **Register in Behavior...** from the Time Act Editor or the Animation Editor.

## See also
- [Time Act Editor](Time%20Act%20Editor.md): the events during each animation.
- [Animation Editor](Animation%20Editor.md): change the motion itself.
- [Havok Editor](Havok%20Editor.md): the general viewer for the same kind of files.
- [Getting Started](Getting%20Started.md)
