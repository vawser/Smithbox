# Getting Started

This guide explains the parts of Smithbox that every editor shares: projects, the editor rail, menus, the Tools window, searching and saving. Read it first, then open the guide for the editor you want to use.

## Before you start
- Install the game you want to mod. Smithbox reads the game's files directly, so you don't need to unpack it first.
- Start **Smithbox.Vulkan.exe**. If it closes straight away, or your graphics card is old, start **Smithbox.OpenGL.exe** instead: it has the same editors, but no 3D view.

## Projects
Everything you do in Smithbox happens inside a **project**. A project is a folder that holds only the files you have changed. Smithbox reads the game folder but doesn't write to it: when you save, the changed file goes into your project folder, and the game's own copy stays as it was. (The one exception is if you choose the game folder itself as the project folder, which isn't recommended.)

To make your first project:

1. Smithbox opens on the **Project Editor**. If you have no projects yet, it shows **Welcome to Smithbox**, with **Installed Games**: a button for each game found in your Steam libraries.
2. Pick the game (or choose **New Project**), then work through the four steps: **Game**, **Game Data Folder** (where the game is installed), **Name**, and **Project Folder** (an empty folder for your mod). A tick means a step is ready.
3. Press **Create and Load**. Smithbox reads the game's data. This can take a minute for the larger games.

Next time, double-click the project in the list on the left to load it. See the [Project Editor](Project%20Editor.md) guide for more.

To play your mod, launch the game with a mod loader that points at your project folder. For the recent games, [ME3](https://github.com/garyttierney/me3) is the usual choice, and Smithbox can create an ME3 profile for your project.

## The editor rail
Down the left side of the window is the **editor rail**: one icon button per editor, grouped by what they edit.

| Group | Editors |
|---|---|
| Project | [Project Editor](Project%20Editor.md), [File Browser](File%20Browser.md) |
| World | [Map Editor](Map%20Editor.md) |
| Assets | [Model Editor](Model%20Editor.md), [Material Editor](Material%20Editor.md), [Texture Editor](Texture%20Editor.md), [FX Editor](FX%20Editor.md), [Havok Editor](Havok%20Editor.md) |
| Animation | [Time Act Editor](Time%20Act%20Editor.md), [Cutscene Editor](Cutscene%20Editor.md), [Animation Editor](Animation%20Editor.md), [Behavior Editor](Behavior%20Editor.md) |
| Data | [Param Editor](Param%20Editor.md), [Projectile Editor](Projectile%20Editor.md), [FaceGen Editor](FaceGen%20Editor.md), [Text Editor](Text%20Editor.md), [Graphics Param Editor](Graphics%20Param%20Editor.md) |
| Scripting | [EMEVD Editor](EMEVD%20Editor.md), [ESD Editor](ESD%20Editor.md), [Lua Editor](Lua%20Editor.md) |
| Audio | [Sound Editor](Sound%20Editor.md) |

[Settings](Settings.md) is the last button on the rail.

Click a button to show that editor. Only one editor is shown at a time, but the others keep their state, so you can switch back and forth freely.

- Hover a button to see the editor's name (unless the rail already shows names beside its icons).
- A dot on a button means that editor has unsaved changes. Hover it to see how many files.
- An editor appears only if your game supports it. You can also turn editors off for a project, in the Project Editor's **Overview** tab, to make loading faster. Click **Update Project** to apply the change: it reloads the project.

## Inside an editor
Most editors follow the same pattern:

- **A menu bar** along the top, usually with **File**, **Edit**, **View**, **Tools** and **Options**.
- **Lists on the left**, from broad to narrow. For example, in the Param Editor you pick a table, then a row in that table. In the Text Editor you pick a file, then an entry in it.
- **The details of the selected item** on the right, where you change its values.
- **A 3D view** (the viewport) in the editors that show maps, models or effects.

Panels can be resized, moved and docked by dragging their title bars. **View** in an editor's menu bar shows or hides its panels, if you close one by mistake.

### The Tools window
Each editor has a **Tools** window holding its extra features: search tools, generators, importers, checks and so on. Tools are grouped by category down its left side; click one to show it. Double-click a category title to hide or show the tools inside it.

Many tools and options have a small **?** beside them. Click it for a description of the feature and how to use it.

## Searching lists
Most lists have a search bar above them. Type to filter the list. A few extras work in every list:

| Type | To find |
|---|---|
| `sword+fire` | items matching **both** terms |
| `sword\|fire` | items matching **either** term |
| `!fire` | items that **don't** match the term |
| `modified` | only items you have changed |
| `added` | only items you have added |

Tick the small checkbox to the left of the search bar to ignore partial matches (exact match). Hover the search bar for a reminder of these options.

## Changed and added items
Lists show how each item compares with the unmodified game, by the colour of its text:

- **Green**: you have changed it.
- **Blue**: you have added it (the unmodified game doesn't have it).
- Normal colour: it is the same as in the game.

## Undo and saving
- **Ctrl+Z** undoes, and **Ctrl+Y** redoes. Each editor keeps its own undo history.
- **Ctrl+S**, or **File > Save**, saves the file you are working on in the current editor.
- **File > Save All Modified** saves every file you have changed in that editor.
- If you close Smithbox, or unload or reload a project, while there are unsaved changes, Smithbox asks whether to save them first.

Saved files go into your project folder, in the same folder layout as the game. To undo everything you did to a file, delete it from your project folder: the game then uses its own copy again.

## Common shortcuts
These are the defaults. You can change any of them under **Settings > Shortcuts**.

| Shortcut | Action |
|---|---|
| Ctrl+S | Save |
| Ctrl+Z | Undo |
| Ctrl+Y | Redo |
| Ctrl+D | Duplicate the selection |
| Delete | Delete the selection |

Each editor guide lists its own shortcuts.

## If something goes wrong
If an editor hits an error, it shows a panel saying so. The rest of Smithbox keeps working and your changes are kept. Use **Retry** to open the editor again, and **Copy Error Details** to include the error in a bug report on the [Smithbox Discord](https://discord.gg/5p9bRKkK4J) or the [Issues](https://github.com/vawser/Smithbox/issues) page.

## Where next
- New to modding? The [Param Editor](Param%20Editor.md) (weapon stats, enemy health, item effects) and the [Text Editor](Text%20Editor.md) (item names and descriptions) are the easiest places to make a first change.
- The full list of guides is in the [Guides index](README.md).
