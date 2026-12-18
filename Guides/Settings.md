# Settings

Settings is where you change how Smithbox looks and behaves, and which keys do what. It also has links to help.

**Games:** All supported games. Settings works with or without a project loaded.

## Opening it

Settings is the cog button at the bottom of the editor rail on the left. It is always there.

## The window

Settings shows three panes side by side. You can drag them to rearrange them.

- **Help**: shows your Smithbox version, with **Go to Wiki** and **Go to GitHub Repository** buttons that open those pages
  in your web browser.
- **Preferences**: every option in Smithbox, sorted into tabs. Type in **Search preferences...** at the top to find an
  option by its name or description.
- **Shortcuts**: the keyboard and mouse buttons for each action. **Keybinds** has the keyboard shortcuts,
  **Mousebinds** the mouse buttons used in 3D views.

## Preferences

The tabs are:

- **System**: **Program Language** and the logs shown in the menu bar.
- **Project**: auto-loading your last project, default folders for new projects, backups and automatic saving.
- **Interface**: **Interface Scale**, **Font Size**, fonts, the editor rail and **Theme Selection**, and the
  **Script Editor** (tab width, spaces or tabs, showing spaces and tabs, and autocomplete).
- **Viewport**: the 3D views used by the map and model editors.
- One tab per editor (for example **Map Editor**, **Param Editor**, **Text Editor**). An editor's tab only appears while
  a project that uses that editor is loaded.

Each tab is split into sections you can fold away. Some options only appear for the game of the loaded project.

Options worth knowing about early:

- **Auto-Load Project on Smithbox Start** (**Project**): opens your last project when Smithbox starts.
- **Default Project Directory** (**Project**): the folder offered for new projects. When it is set, the New Project form
  can create a folder for you there.
- **Enable Backup Saves** (**Project**): keeps a backup of a file each time you save over it.
- **Enable Automatic Save** and **Automatic Save Interval** (**Project**): save your work at a set interval, for the
  editors you tick below them.
- **ME3 Profile Directory** (**Project**): where Mod Engine 3 profiles go, used by the Project Editor's **Mod Engine 3**
  buttons.
- **ME3 Executable** (**Project**): the `me3.exe` that **Launch Mod** runs. Leave it empty and Smithbox finds me3 on
  PATH or in the installer's default folder; set it for an install it can't find.
- **Interface Scale** and **Font Size** (**Interface**): make everything bigger or smaller.

## Changing a shortcut

1. In **Shortcuts**, open **Keybinds**.
2. Type part of the action's name in **Search keybinds...**. You can also search for a key, such as `Ctrl+S`, to see what
   uses it.
3. Click the button in the **Binding** column. It changes to **Press combo...**.
4. Press the new key, holding Ctrl, Shift or Alt if you want them. Ctrl, Shift or Alt on their own don't count.
5. Leave Settings (click another editor on the rail). Your change is saved.

Each row also has two small buttons on the left: one resets that action to its default, and one clears it so no key
does it. Mousebinds work the same way, with a mouse button instead of a key.

## Saving

Preferences and shortcuts are saved automatically when you leave Settings. You can also save at any time from the
**File** menu with **Save Preferences** or **Save Shortcuts**.

To start over, **File** has **Revert Preferences** and **Revert Shortcuts**. Each one asks first, then puts every
preference or every shortcut back to its default.

## Tips

- Can't find an option? Use the search box. It searches the descriptions too.
- An editor's preferences tab is missing? Load a project that has that editor turned on.
- Some options, such as the rendering backend, only take effect after you restart Smithbox. Their description says so.
- Smithbox doesn't warn you if two actions share a key. Search for the key first to see what already uses it.
- Many actions have no key by default. Search for them and give them one if you use them often.

## See also

- [Getting Started](Getting%20Started.md)
- [Project Editor](Project%20Editor.md)
