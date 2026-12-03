# Graphics Param Editor

The Graphics Param Editor changes how areas of the game look: lighting, fog, colour grading, bloom, shadows and other
visual settings. Each file holds the settings for one area or situation.

**Games:** Dark Souls II, Dark Souls II: Scholar of the First Sin, Bloodborne, Dark Souls III, Sekiro: Shadows Die
Twice, Elden Ring, Armored Core VI: Fires of Rubicon and Elden Ring: Nightreign. Not available for Demon's Souls,
Dark Souls: Prepare to Die or Dark Souls: Remastered.

## Opening it

Click **Graphics Param Editor** in the Data group of the editor rail. If it isn't there, tick **Graphics Param Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

## The window

The editor works like a set of nested lists, read left to right:

- **Files**: every graphics param file in the game (shown as `.gparam` names). Click one to open it. Right-click for
  **Copy As** (make a copy under a new name), **Delete** (remove your project's copy, going back to the game's version)
  and **Copy Name**.
- **Groups**: the sections of the selected file, such as fog or bloom settings.
- **Fields**: the individual settings in the selected group.
- **Values**: the values of the selected field. Each row has an **ID** and a **Value**; in newer games a field can have
  several values for different times of day, shown in the **Time of Day** column. Edit a value in the **Value** column;
  colours have a colour picker.
- **Viewport**: shows a map lit by the selected file, so you can see your changes. Set it up in the **Viewport
  Preview** section of the Tools window.
- **Tools**: search, mass edit and other tools. Show or hide it with **View > Tools**.

Right-click in **Groups** or **Fields** to **Add** missing entries the file doesn't have yet. **Edit > Groups > Add All
Missing Groups** and **Edit > Fields > Add All Missing Fields** add them all at once.

## Your first edit

1. In **Files**, click the file for the area you want to change.
2. In **Groups**, pick a group, then a field in **Fields**.
3. In **Values**, change the number or colour. The change is applied when you leave the field.
4. If the viewport shows the area's map, look at the result there.
5. Press **Ctrl+S** (or **File > Save**) to save the file.

## Saving

**File > Save** (**Ctrl+S**) saves the selected file. **File > Save All Modified** saves every file you changed. Files
are written to your project folder, never to the game folder.

## Useful tools

- **Local Search** and **Global Search**: find groups, fields or values in the selected file or in every file.
- **Mass Edit**: change, delete or duplicate many values at once. It shows every change before you apply it.
- **Data Transfer**: copy a whole file, a group, a field or some values, and paste them into another file. **Edit >
  Paste Special...** lets you choose how they are pasted. You can also export to a file and import from one.
- **Merge**: bring another mod's graphics changes into your project. Each file is compared with the game's copy, so
  your own changes are kept.
- **Viewport Preview**: pick which map the viewport shows, and load the map the selected file belongs to.
- **Gparam Reloader** (some games only): send the selected file to the running game, so you see the change without
  restarting. The game must be running.

## Shortcuts

| Shortcut | Action |
|---|---|
| Ctrl+S | Save the selected file |
| Ctrl+Z / Ctrl+Y | Undo / Redo |
| Ctrl+C / Ctrl+V | Copy / Paste the selection |
| Ctrl+D | Duplicate the selected value |
| Delete | Delete the selected group, field or value |

## Tips

- A field that changes through the day has one value per time of day. Changing one value changes the look only at that
  time.
- The viewport only previews some fields. Fields it can show are marked in the lists.
- The viewport needs the Map Editor enabled for your project.
- **Delete** in **Files** removes your project's copy only. If the game has the file, it goes back to the game's
  version.

## See also

- [Getting Started](Getting%20Started.md)
- [Map Editor](Map%20Editor.md)
- [Cutscene Editor](Cutscene%20Editor.md)
