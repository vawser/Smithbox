# Material Editor

The Material Editor lets you change the game's materials: the settings that tell a model's surface which shader to
use, which textures to read and how it looks (colour, shine, glow, transparency, scrolling and so on).

**Games:** All supported games. Elden Ring, Elden Ring: Nightreign and Armored Core VI: Fires of Rubicon also have a
**MATBIN** tab for their newer kind of material. The **Material Reloader** tool works only in Elden Ring, Nightreign
and Armored Core VI.

## Opening it
Click **Material Editor** in the Assets group of the editor rail. If it isn't there, tick **Material Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

The Material Editor has no 3D view of its own. To see your changes, open a model that uses the material in the
[Model Editor](Model%20Editor.md) or the [Map Editor](Map%20Editor.md).

## The window
- **Container List**: the game's material collections, in the **MTD** tab and, in the newer games, the **MATBIN**
  tab. Select one to list its materials.
- **File List**: the materials in the selected collection. Type in the filter to find one by name. A filter button
  lets you show only some **Material Kinds** (for example **Emissive**, **Transparent** or **Metallic**), and another
  shows only materials that differ from the game's. Right-click a material to **Duplicate**, **Rename** or **Delete**
  it, or to revert it to the game's version.
- **Parameters**: the material's fields and values, such as its shader and its params. Change a value and click away
  to apply it. Colour values have a colour picker.
- **Textures**: the textures the material uses, each with a small preview. Right-click a texture for
  **Pick Texture...**, **Scan Textures** and **Open in Texture Editor**.
- **Tools**: the editor's tool window. Open and close it with **View** > **Tools**.

## Your first edit
This changes a material's colour value.
1. In the **Container List**, select the collection (in Elden Ring, the **MATBIN** tab).
2. In the **File List**, type part of the material's name in the filter and select it.
3. In **Parameters**, find the value you want and change it.
4. Open a model that uses this material in the Model Editor to see the change. With **View** > **Live Preview** on,
   the model updates shortly after each edit.
5. Press **Ctrl+S** (or **File** > **Save**).

## Saving
**Save** writes every material with unsaved changes, to your project folder, never to the game folder.

Materials with errors (values that can't be saved) are not saved: the log says which, and the **Material Check** tool
lists the problems. Materials with only warnings are saved, and the log tells you how many warnings there were.

## Useful tools
All in the **Tools** window:
- **Material Search**: find materials, params and textures by name, shader, value or texture path, then change the
  values of every result at once.
- **Used By**: find which models use the selected material. The first scan reads every model, which takes a while; the
  result is kept for later.
- **Shader Information**: what the material's shader does with each texture and param. **Add Missing** adds the params
  and textures that every other material with this shader has.
- **Material Merge**: bring materials from another project, a material file or a JSON export into this project,
  keeping your own edits.
- **Material Check**: find materials that can't be saved, or that differ from how the game's own are made.
- **Material Reloader**: connect to the running game and reload a material in it from the editor. The game must run
  offline with EAC disabled.

## Shortcuts
| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |
| Show or hide the Tools window | Ctrl+Numpad 1 |

## Tips
- Models find their materials by name. Renaming or deleting a material breaks every model that uses it; run
  **Used By** first to see which those are.
- To make a material for your own model, **Duplicate** an existing one and give it a new name, rather than changing
  one the game already uses.
- A texture preview only appears once the texture is loaded in a viewport, or after **Scan Textures**.
- With **View** > **Live Preview** off, viewports catch up when you save.
- Models with unsaved changes in the Model Editor are not refreshed by Live Preview.

## See also
- [Model Editor](Model%20Editor.md)
- [Texture Editor](Texture%20Editor.md)
- [Map Editor](Map%20Editor.md)
