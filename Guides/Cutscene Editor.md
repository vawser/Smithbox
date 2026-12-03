# Cutscene Editor

The Cutscene Editor plays the game's cutscenes in a 3D view and lets you change them: where the scene takes place,
what happens and when, the camera, and which characters appear.

**Games:** Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring, Armored Core VI: Fires of Rubicon and Elden Ring:
Nightreign.

## Opening it

Click **Cutscene Editor** in the Animation group of the editor rail. If it isn't there, tick **Cutscene Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

Some parts use other editors. To show the map behind a cutscene, the Map Editor must be enabled and you need the normal
(Vulkan) version of Smithbox. Effects need the FX Editor, and voices and sounds need the Sound Editor.

## The window

- **Cutscenes**: every cutscene in the game, by name (for example `s10_00_0020`). Click one to open it. The cuts
  (shots) of the selected cutscene are listed above it; click a cut to show it. Under **Map**, pick the map the
  cutscene plays in. Open-world cutscenes don't say which tile they use, so you pick it here.
- **Viewport**: the scene. It plays through the cutscene's own camera while **Look Through** is on; turn it off to look
  around freely.
- **Timeline**: the events of the selected cut, as bars on rows, with **Play**, **Loop**, **Play Through** (go on to
  the next cut) and **Add Event**. Click a bar to select it, drag it to move it, and drag its right edge to change its
  length. Drag on empty space to move the playhead. Right-click a bar to **Duplicate** or **Delete** it.
- **Properties**: the selected event and its values. With no event selected, it shows the cut: its cameras, actors and
  placements. **Back to the Cut** returns there.
- **Tools**: extra tools. Show or hide it with **View > Tools**.

## Your first edit

1. In **Cutscenes**, click a cutscene, then a cut.
2. Press **Play** in the **Timeline** to watch it.
3. Click an event bar, for example a fade, and drag it to start a little later.
4. Or change one of its values in **Properties**.
5. Press **Ctrl+S** (or **File > Save**) to save.

## Saving

**File > Save** (**Ctrl+S**) saves the selected cutscene. **File > Save All Modified** saves every cutscene you
changed. Files are written to your project folder, never to the game folder.

## Useful tools

- **New Cutscene** and **New Starter Cutscene** (**File** menu, or right-click in **Cutscenes**): make a new cutscene.
  A starter cutscene is ready to play: it copies the player and one camera from a game cut you choose.
- **Rename**, **Copy**, **Paste** and **Delete** (right-click a cutscene or cut). **Add Cut After** and **Add Starter
  Cut After** add a cut.
- **Add Event**: add any type of event at the playhead, based on one from the game's cutscenes.
- **Camera keys**: select a camera, then under **Keys** choose **Offset** (small corrections over the game's camera)
  or **Keyed** (your own camera path). **Key From View** sets a key from where the viewport camera is.
- **Cut Placement** (Tools): move the whole cut so the player starts at a chosen spot, typed in, taken from the map, or
  picked in the viewport with **Pick in Viewport**.
- **Actors** (Tools): see which characters are in the cut, remove them, or add one from the map.
- **Cutscene Filters** (Tools): choose what the viewport shows (map, characters, camera path, subtitles, effects) and
  what plays (voices, sound events).
- **Character Preview** (Tools): choose what the player wears in the viewport.
- Links in **Properties**: right-click a param row, text entry, effect or sound to go to it in its own editor.

## Shortcuts

| Shortcut | Action |
|---|---|
| Ctrl+S | Save the selected cutscene |
| Ctrl+Z / Ctrl+Y | Undo / Redo |
| Ctrl+D | Duplicate the selected event |
| Delete | Delete the selected event, cut or cutscene |
| Ctrl+C / Ctrl+V | Copy / Paste a cut or cutscene in the list |
| Escape | Deselect |

## Tips

- Turn off **Look Through** to see the gizmos for moving the cut or an actor.
- A new empty cutscene can't hold a camera or characters. Start from **New Starter Cutscene** instead.
- Actors in boss and enemy cutscenes take their look from a character placed in the map. If the map isn't loaded, they
  may appear as bare bodies or markers.
- Adding an actor with **New DummyEnemy** also changes the map. Save the map in the Map Editor to keep it.
- The editor doesn't show how the game starts a cutscene. That is done by the map's event scripts.

## See also

- [Getting Started](Getting%20Started.md)
- [Map Editor](Map%20Editor.md)
- [Graphics Param Editor](Graphics%20Param%20Editor.md)
