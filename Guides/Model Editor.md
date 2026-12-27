# Model Editor

The Model Editor lets you look at and change the game's 3D models: characters, objects or assets, armour and weapon
parts, and map pieces. You can edit their materials, bones, dummies (the attachment points that attacks, effects and
weapons use) and meshes, and see the result in a 3D view.

**Games:** All supported games. Some tools only appear for some games:
- **Make Variant...** (a recoloured copy of an asset): Elden Ring, Elden Ring: Nightreign and Armored Core VI: Fires of Rubicon.
- **Scale Character...**: Demon's Souls, Dark Souls: Remastered, Dark Souls III, Bloodborne, Sekiro: Shadows Die Twice,
  Elden Ring, Armored Core VI and Nightreign.
- **Grass**: Sekiro, Elden Ring, Armored Core VI and Nightreign. **Edges** (grapple points and ledges): Sekiro only.
- The Character Preview's **Masks** tab is not available in Dark Souls II or Dark Souls II: Scholar of the First Sin.

## Opening it
Click **Model Editor** in the Assets group of the editor rail. If it isn't there, tick **Model Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

Models only show their textures if **Material Data** is also ticked in the same list.

## The window
- **Source List**: the models in the game, in tabs: **Characters**, **Objects** (called **Assets** in Elden Ring,
  Nightreign and Armored Core VI), **Parts** and **Map Pieces**. Type in the filter box to find a model by name or by
  alias. A button by the filter switches between **Load on Select** and **Load on Double-Click**. Right-click a model
  for **Load**, **Copy Name** and **Update Alias**.
- **File List**: the model files inside the selected entry. Some entries hold more than one model. Use **Load** and
  **Unload** here.
- **Model Contents**: a tree of everything in the loaded model: its materials, bones, dummies and meshes. Click an item
  to select it; the eye toggles show or hide it in the viewport. Right-click the model's top entry for **Save**,
  **Reload from Disk**, **Unload**, **Make Variant...**, **Scale Character...** and **Show in File Browser**.
- **Properties**: the fields of the selected item. Change a value and click away to apply it. If you select several
  items of the same kind, a change applies to all of them. Fields that point at another item (such as a mesh's material)
  have a picker.
- **Viewport**: the 3D view of the loaded model. You can also select items here. For camera controls, see
  [Viewport camera](Map%20Editor.md#viewport-camera) in the Map Editor guide; the controls are the same.
- **Tools**: the editor's tool window. Open and close it with **View** > **Tools**.

## Your first edit
This moves a dummy, for example to change where an effect appears on a character.
1. In the **Source List**, open the **Characters** tab and type the character's ID (for example `c3000`) in the filter.
2. Select it, then load its model in the **File List** if it doesn't load by itself.
3. In **Model Contents**, open the dummies and click the one you want. It is highlighted in the viewport.
4. In **Properties**, change its position, or move it in the viewport.
5. Press **Ctrl+S** (or **File** > **Save**).

To add a new dummy, bone or material instead, use **Add** in the tool bar above the tree.

## Saving
**Save** writes the loaded model; **Save All Modified** also writes models you edited and then unloaded (the menu shows
how many are waiting). Files are written to your project folder, never to the game folder.

Before saving, Smithbox checks the model for mistakes that would break it in game. If it finds errors, nothing is
saved and the **Model Save Check** window lists the problems. Click a problem to select the item, fix it, then use
**Check Again** and **Save**. **Save Anyway** skips the check. You can turn the check off with
**File** > **Check Models Before Saving**, or run it at any time with **Check Model Now**.

**Reload from Disk** throws away a model's unsaved changes and loads it again. It asks first.

## Useful tools
All in the **Tools** window:
- **Edit History**: the undo steps of the loaded model.
- **Dummy Polygons**: select dummies by reference ID, and change the IDs of many dummies at once.
- **Collision**: reshape an asset's or object's collision, paint what each face is made of, or build it from the
  model's meshes.
- **Variant**: change the colours of a model made with **Make Variant...**.
- **Display Carousel**: turn the model in the viewport to look at it from other angles. This doesn't change the model.
- **Animation Browser** and **Character Preview**: play animations on the loaded model and preview characters. The
  Character Preview's **Masks** tab shows and hides the model's masked parts.
- **Model Browser**: browse models as a list or as a grid of 3D previews.
- **Search**: find dummies, materials, bones and meshes in the loaded model (**Local** tab), or in every
  model in the project (**Global** tab).
- **Mass Edit**: find items with a filter and edit or delete every match at once.
- **Used By**: list every place in the maps that uses a model. Click one to open it in the Map Editor.
- **Data Transfer**: copy dummies and materials from another model, or export and import them as a file. Its **OBJ**
  tab exports a model as an OBJ file.
- **Vanilla Comparison**: see how the loaded model differs from the game's own, and revert changes.

## Shortcuts
| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |
| Duplicate selection | Ctrl+D |
| Delete selection | Delete |
| Frame selection in the viewport | F |
| Move selection to the camera | X |
| Move up / down in the list | Alt+Up / Alt+Down |
| Move to top / bottom | Ctrl+Alt+Up / Ctrl+Alt+Down |
| Show or hide the Tools window | Ctrl+Numpad 1 |

## Tips
- With **Options** > **Viewport** > **Live Preview** on, the viewport redraws the model from your edits as you make
  them. With it off, use **Refresh Viewport** to see them.
- **Options** > **Contents** > **Highlight Changes from Vanilla** colours changed items green and new items blue.
- In the **Model Contents** filter, type `ref:` and an ID or range (for example `ref:200-299`) to list dummies by
  reference ID.
- Collision is shown in the Model Editor but not saved from **Properties**. To change map collision, use the Map Editor.
- A model can only be open in one view at a time. If it is open elsewhere, the File List says so.
- Unload keeps your unsaved edits (Save All Modified still saves them), but drops the model's undo history.

## See also
- [Map Editor](Map%20Editor.md)
- [Material Editor](Material%20Editor.md)
- [Texture Editor](Texture%20Editor.md)
