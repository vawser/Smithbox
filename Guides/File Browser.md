# File Browser

The File Browser shows every file the game and your project have, as one folder tree. You can look inside files, copy
game files into your project, export them for other tools, and jump to the editor that opens them.

**Games:** All supported games.

## Opening it

The File Browser is on the editor rail, near the top. It needs a loaded project with the **File Browser** turned on in
the Project Editor's **Editors** section (it is on by default).

## The window

- **File List**. The folder tree of every file the project can see. Type in the search box to filter it:
  - a name, such as `c2010`;
  - `ext:flver,tpf` to show only those file types;
  - `path:/chr/c2` to match part of the folder path.

  Colours show where a file comes from: **Override** files are in your project and replace the game's file, and
  **Project only** files exist only in your project. Uncoloured files come from the game. Tick
  **Project files only** to hide the game's files. The **Bookmarks** section keeps folders and files you use often.
  Above the tree, the path of the selected file has a button that scrolls the list back to it.
- **Item Viewer**. Details of the selected file: where it comes from, where it was read from (your project
  folder, a game archive, or a loose game file), its size and format. Some files are containers that hold other files;
  their contents are listed under **Internal Files**, and textures under **Texture Files**. **Preview** shows a texture
  as a picture, a text file as text, or the start of any other file as hex.
- **Tools**. **File Unpacker**, **File Exporter** and **Find in Binders**. Show or hide it from the **View**
  menu.

Click a file to select it. Ctrl+click adds files to the selection, and Shift+click selects a range.

## Right-click menu

On a file:

- **Open in ...**: switches to the editor for this file and opens it there. This works for maps (Map Editor), models
  (Model Editor), textures (Texture Editor), graphics params (Graphics Param Editor) and sound banks (Sound Editor).
- **Copy Path** and **Copy Name**.
- **Add Bookmark** / **Remove Bookmark**.
- **Copy to Project**: copies the game's version of the file into your project at the same path, ready to edit with
  another tool. Only available for files your project doesn't have yet. It never overwrites.
- **Export**: writes the file to your export folder (set in the **File Exporter**).
- **Show in Explorer**: opens your project's copy, or the game's loose copy, in Windows Explorer. It is greyed out for
  files that only exist inside the game's archives.

Folders have **Copy Path**, **Export Folder**, **Show in Explorer** and the bookmark item.

## Your first use

To copy a game file into your project:

1. Open the File Browser.
2. Type part of the file's name in the **File List** search box.
3. Right-click the file and choose **Copy to Project**.
4. The file now shows in the **Override** colour. It is in your project folder, at the same path as in the game.
5. Edit it with the right editor (**Open in ...**) or with another tool.

## Saving

The File Browser doesn't change files, so it has no Save. **Copy to Project** writes the file straight away. Exports and
unpacks go to folders you choose, never to the game folder.

## Useful tools

- **File Exporter**: set the export folder with **Set Output Directory**, then use **Export Container File**,
  **Export Internal File**, **Export Texture File**, **Export Folder**, **Export Selected Files** or
  **Export Container Unpacked**. Options: **Overwrite Existing Files**, **Keep Container Path**, **Decompress DCX** (so
  other tools can read the files directly) and **Texture Format**.
- **File Unpacker**: unpacks the game's files from its archives into a folder you choose with
  **Set Unpack Directory**, then **Unpack Game Files**. **Selective Unpack** lets you tick only the folders you want.
  **Delete Unpacked Game Files** removes only the files the unpacker created; anything else in that folder is left
  alone.
- **Find in Binders**: finds which container files under the selected folder hold a file with a matching name, for
  example which character file holds a given model. Select a folder in the **File List**, type a name, then click
  **Search Selected Folder**. Click a result to select it.
- **File** menu: **Open Game Directory** and **Open Project Directory** open those folders in Explorer, and **Refresh File List** to pick up files
  added to your project folder since it was loaded.

## Shortcuts

| Action | Default |
|---|---|
| Show or hide Tools | Ctrl+Numpad 1 |

## Tips

- Files saved by other tools into your project folder appear after **Refresh File List**, as long as **Detect New Files in the Project Folder** is on in Settings (**Project** preferences).
- **Export** and **Export Selected Files** need an export folder set in the **File Exporter** first.
- Existing files in the export folder are skipped unless **Overwrite Existing Files** is on.
- Unpacking a whole game takes a lot of disk space and time. **Selective Unpack** keeps it small, and **Parallel Files**
  sets how many files are written at once (2 to 4 suits a hard drive).
- **Find in Binders** opens every container in the folder, so start from a small folder.

## See also

- [Project Editor](Project%20Editor.md)
- [Getting Started](Getting%20Started.md)
- [Sound Editor](Sound%20Editor.md)
