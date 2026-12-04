# Texture Editor

The Texture Editor lets you view, export and replace the game's textures: the images on models and maps, and the
menu images and item icons. You can also edit the layouts that cut menu icons out of a larger sheet.

**Games:** All supported games. Only PC textures can be changed, so in Demon's Souls and Bloodborne you can view and
export textures but not replace them.

## Opening it
Click **Texture Editor** in the Assets group of the editor rail. If it isn't there, tick **Texture Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

## The window
- **Container List**: the files that hold textures, in tabs by category (for example **Characters**, **Parts**,
  **Menu**). Type in the filter to find one. Right-click a file for **Copy to Project**, **Export** and copy actions.
  In games with menu screens Smithbox can open, a box at the top switches between **Texture** and **GFX** (the menu
  and HUD screens).
- **File List**: the texture packs inside the selected file, usually one. Right-click a pack to add textures to it,
  replace them from a folder, or add, duplicate, rename and delete packs.
- **Texture List**: the textures in the selected pack. Right-click a texture for **Export**, **Replace from File**,
  **Copy**, **Paste**, **Duplicate** and **Delete**.
- **Viewer**: the selected texture. Hold **Ctrl** and scroll to zoom.
- **Properties**: details of the selected texture, such as its name, size and format.
- **Layout**: for menu sheets, the named cells that the menus cut icons from. You can select, move, resize and add
  cells. Open and close it with **View** > **Layout**.
- **Tools**: the editor's tool window. Open and close it with **View** > **Tools**.

## Your first edit
This replaces a texture with your own image.
1. In the **Container List**, pick the tab and type the file's name in the filter, then select it.
2. Select the pack in the **File List**, then the texture in the **Texture List**. It shows in the **Viewer**.
3. Right-click the texture and choose **Replace from File**, then pick your image. DDS, PNG, TGA, TIFF, BMP, JPEG and
   WEBP files work.
4. Check the result in the **Viewer**.
5. Press **Ctrl+S** (or **File** > **Save**).

The options on the **Import** tab of **Data Transfer** in the **Tools** window (format, mip maps, size) apply to every import. The
defaults keep the replaced texture's format and size, which is what the game expects.

## Saving
**Save** writes every changed file to your project folder, never to the game folder. Models and maps open in the other
editors are refreshed with the new textures after you save. Changed layouts are saved to the project as well.

You don't need **Copy to Project** to edit a file: saving always writes edited files into the project.

## Useful tools
In the **Tools** window:
- **Data Transfer**, **Import** tab: replace the selected texture, add new textures, or replace every texture that has a matching
  image in a folder. For menu sheets, also replace single icons (**Replace Selected Cells**) or add new ones
  (**Insert Images as New Cells**) without touching the rest of the sheet.
- **Data Transfer**, **Export** tab: export the texture you are viewing. Choose the file type (DDS, PNG and others) and the output
  folder here; the type also applies to the right-click export actions.
- **Scaleform Configuration**, **Scaleform Reloader** and **Item Icon Injector**: tools for the menu screens, shown
  only when the game has them.

## Shortcuts
| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |
| Export the selected texture | Ctrl+X |
| Reset the zoom to 100% | Ctrl+R |
| Zoom | Ctrl + mouse wheel |
| Copy / Paste a texture | Ctrl+C / Ctrl+V |
| Duplicate / Delete a texture | Ctrl+D / Delete |
| Show or hide the Tools window | Ctrl+Numpad 1 |

## Tips
- Materials find textures by name. Renaming or deleting a texture shows as a missing texture on every model that uses it.
- Keep the replaced texture's format unless you know the game accepts another one.
- To change one item icon, use the **Layout** window or select the cell in the Viewer, then **Replace Selected Cells**.
  The other icons on the sheet keep their exact pixels.
- Every import and edit can be undone.
- File names in the default colour come from the game; files already in your project are shown in another colour.

## See also
- [Material Editor](Material%20Editor.md)
- [Model Editor](Model%20Editor.md)
