# Havok Editor

The games keep their animations, skeletons, collision, navigation and some physics in Havok files (`.hkx`). The
Havok Editor is a general viewer and editor for these files: it shows everything a file holds as a tree, and lets you
change any value. It doesn't know what each value means in game, so it is aimed at more advanced users.

For the common tasks, use the editors built for them:
- to adjust an animation, the [Animation Editor](Animation%20Editor.md);
- to change which animation plays and what it leads to, the [Behavior Editor](Behavior%20Editor.md) (behavior files
  are not shown in the Havok Editor);
- to change what happens during an animation, the [Time Act Editor](Time%20Act%20Editor.md).

**Games:** Demon's Souls, Dark Souls: Prepare to Die, Dark Souls: Remastered, Dark Souls II: Scholar of the First Sin,
Bloodborne, Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring, Armored Core VI: Fires of Rubicon and Elden Ring:
Nightreign. Not Dark Souls II.

## Opening it
Click **Havok Editor** in the Assets group of the editor rail. If it isn't there, tick **Havok Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

## The window
- **Havok Categories**: the kinds of file to browse: **Animation**, **Character**, **Map Collision**, **Asset
  Collision**, **Navmesh**, **Cutscene**, **Part Collidable** and **Rumble** (camera shake).
- **Source List**: the files of the chosen kind, most of them archives holding several Havok files. Click one to open
  it. Buttons at the top switch between short and full names, and show or hide aliases (readable names).
- **File List**: the Havok files inside the selected archive. Click one to show it. Ctrl+click selects several.
  Right-click for **Copy**, **Paste**, **Delete**, **Rename**, **Insert** (add files from your computer), **Export**,
  **Copy Name**, **Compress** and **Change Compression Type**.
- **Categories** and **Contents**: **Outline** shows the file as a tree of the objects in it (skeletons, animations,
  shapes, physics). Click an object to edit it in **Properties**; click it again to edit the whole file.
- **Properties**: the fields of the selected object. Change a value and click away to apply it. Lists have **+** and
  **-** buttons to add and remove entries. Right-click a field to copy its name, description or type.
- **Tools**: the editor's tool window, with the **Character Reloader**, which reloads characters in the running game
  so your changes apply without a restart (in the games that support it). Open and close it with **View** > **Tools**.

## Your first edit
This changes one value in a character's Havok file.
1. In **Havok Categories**, click **Character**.
2. In **Source List**, click the character (for example `c0000`). Type in the filter box to find it.
3. In **File List**, click the file you want.
4. In **Contents**, open the tree and click the object that holds the value.
5. In **Properties**, change the value and click away. Use **Edit** > **Undo** if you change your mind.
6. Choose **File** > **Save**.

## Saving
**File** > **Save** writes the selected file; **Save All Modified** writes every file you changed. Changes to an
archive's file list (paste, delete, rename, insert, compress) are also written when you save. Files are written to
your project folder, never to the game folder. **Export** in the **File List** copies the selected files to a folder
you choose, with your unsaved changes.

## Shortcuts

| Action | Default |
|---|---|
| Save all modified | Ctrl+S |
| Undo / redo | Ctrl+Z / Ctrl+Y |
| Copy / paste files (File List) | Ctrl+C / Ctrl+V |
| Delete files (File List) | Delete |

## Tips
- A value changed here takes effect in game only if the game reads it. Many fields have no visible effect, and wrong
  values can crash the game, so keep a backup and change one thing at a time.
- Some archives hold other files as well; the **File List** shows how many are hidden, as only Havok files can be
  edited here.
- Map collision and navigation are easier to work with in the Map Editor, where you can see them in 3D.

## See also
- [Animation Editor](Animation%20Editor.md)
- [Behavior Editor](Behavior%20Editor.md)
- [Map Editor](Map%20Editor.md)
- [Getting Started](Getting%20Started.md)
