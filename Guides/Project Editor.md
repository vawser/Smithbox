# Project Editor

The Project Editor is where you create, load and manage your projects. Every change you make in Smithbox belongs to a
project.

**Games:** All supported games.

## What a project is

A project pairs two folders:

- **Your project folder** (your mod's folder). Smithbox saves your changes here. It only holds the files you have
  changed or added.
- **The game's data folder.** Smithbox reads the original game files from here. It doesn't write to it.

So when you save, the changed file is written to your project folder at the same path the game uses. Anything you
haven't touched is still read from the game. If you set the project folder to the game folder itself, Smithbox warns
you, because saving would then overwrite game files.

## Opening it

The Project Editor is the house button at the top of the editor rail on the left. It is always there, with or without
a project loaded.

## The window

- **Projects list** (left). An **Open** group lists the projects that are loaded now. Below it, your projects are
  grouped by game, and by **Group Tag** if you gave them one. Click a project to see its details. Double-click it to
  load it, or to switch to it if it is already loaded. Right-click for **Load**, **Switch To**, **Reload** and
  **Unload**. **New Project** and **Import project.json** are at the top.
- **Header card** (top right). The project's name, game and status (**Not loaded**, **Loaded**, or **Loaded and
  selected**), its **Project:** and **Data:** folders with buttons to open them, and the buttons that fit its state:
  **Load**, **Switch To**, **Reload** and **Unload**.
- **Tabs** below the header:
  - **Overview**: the project's settings, which editors it uses, Mod Engine 3, and maintenance.
  - **Aliases**: readable names for IDs, such as character, map piece and event flag IDs. The editors show these next
    to the IDs. Pick a type on the left, then edit its entries.
  - **Enums**: named lists of values that param fields use. This tab needs the Param Editor.
  - **Merge**: **Project Merge** combines two or more complete mod folders into a new, empty output folder. This tab
    needs the Param Editor.
  - **Release**: packs your project folder into a ZIP you can share (see Useful tools).

The **Aliases**, **Enums** and **Merge** tabs work on the loaded, selected project. If the project isn't loaded, or
another project is selected, the tab says so and gives you a **Load** or **Switch To** button.

## Your first project

1. Click **New Project**. If Smithbox found games in your Steam libraries, the welcome screen also has a
   **Create a ... project** button for each one, which fills in steps 1 and 2 for you.
2. **1. Game**: pick the game. This can't be changed later.
3. **2. Game Data Folder**: pick the game's folder. For most games this is the folder with the game's .exe. For
   Demon's Souls pick the `USRDIR` folder, and for Bloodborne the `dvdroot_ps4` folder. **Use Steam Install** fills it in
   when Smithbox knows where the game is.
4. **3. Name**: type a name. If you leave it empty, the project takes its folder's name.
5. **4. Project Folder**: pick an empty folder for your mod. If you have set a default project folder in Settings,
   **Create Folder in Default Mod Folder** makes one for you.
6. Each step shows a tick when it is ready. A warning is worth reading but doesn't stop you.
7. Optional: open **Advanced** to set a **Group Tag** or choose which editors to use. All editors are on by default.
8. Click **Create and Load**. When loading finishes, you can start editing.

## Loading, switching and unloading

- You can have several projects loaded at once. Loading one doesn't unload the others.
- The editors show one project at a time: the selected one. Use **Switch To** to change which one.
- **Unload** frees the project's memory. **Reload** reads it again from disk.
- If a project has unsaved changes when you unload, reload or remove it, or close Smithbox, you are asked to
  **Save All**, continue without saving, or **Cancel**.

## The Overview tab

- **Settings**: the project's name, game (read-only), **Project Directory**, **Data Directory** and **Group Tag**.
- **Editors**: tick the editors this project uses. **Enable All** and **Disable All** are there too. Editors that don't
  support the game are greyed out. Turning off editors you don't need makes the project load faster.
- Changes to these two sections aren't applied until you click **Update Project**. If the project is loaded, this
  reloads it. **Revert** throws the changes away.
- **Mod Engine 3** (Dark Souls III, Sekiro, Elden Ring, Armored Core VI and Elden Ring: Nightreign only):
  **Create Profile** writes a Mod Engine 3 profile for the project, and **Launch Mod** starts the game with it by
  running `me3 launch` on that profile. Set **ME3 Profile Directory** in Settings first. me3 is found on PATH or in its
  installer's default folder; if yours is elsewhere, set **ME3 Executable** in Settings.
- **Maintenance**: backup cleanup (see Saving and backups) and **Remove Project**. Removing a project only removes it
  from Smithbox's list; the files in your project folder aren't touched.

## Saving and backups

The Project Editor has no Save of its own. Each editor saves its own changes into your project folder. Aliases and
enums are saved from their tabs' **File** menus.

With **Enable Backup Saves** on (Settings, **Project** preferences; on by default), saving keeps a `.prev` copy of the file as it was
before. If your project folder is the game folder, the original game file is also kept as `.bak`. Under
**Maintenance**:

- **Delete Backup Files** deletes the `.bak` and `.prev` files in your project folder. It shows what it will delete
  first. When your project folder is the game folder, `.bak` files are kept, because they hold the original game files.
- **Delete Timestamped Backups** deletes the dated backup folders that are written when **Enable Timestamp Backups for
  Regulation** (Settings, **Param Editor** preferences) is on.

## Useful tools

- **Release** tab: choose an **Output Folder** and **Archive Name**, check the **Included** and **Left Out** lists,
  then click **Create Release ZIP**. Backups, Smithbox's own data and unpacked folders are always left out. Add your own
  patterns under **Extra Exclusions**. The ZIP is made from the files on disk, so save first.
- **Merge** tab: add the mod folders under **Sources**, click **Analyze Mod Folders**, pick a **Conflict Strategy**,
  then **Build Merged Mod** into a new or empty output folder.
- **File** menu, **Open Project Storage**: opens the folder where Smithbox keeps its list of your projects.

## Shortcuts

These work in the **Aliases** and **Enums** tabs.

| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo | Ctrl+Z |
| Redo | Ctrl+Y |
| Duplicate | Ctrl+D |
| Delete | Delete |

## Tips

- Keep your project folder separate from the game folder. It keeps the game install clean and your mod small.
- Settings and editor changes on the Overview tab do nothing until you click **Update Project**.
- If a tab says **This project isn't loaded** or **Another project is selected**, use the button it shows.
- **Enums** and **Merge** need the Param Editor turned on for the project. The Enums tab has a **Go to Editors** button
  that takes you there.
- Turn on **Auto-Load Project on Smithbox Start** in Settings to open your last project automatically.

## See also

- [Getting Started](Getting%20Started.md)
- [Settings](Settings.md)
- [File Browser](File%20Browser.md)
