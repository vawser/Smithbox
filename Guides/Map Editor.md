# Map Editor

The Map Editor lets you change what is placed in the game's levels: enemies, objects, item pickups, lights, trigger
areas and the level pieces themselves. You see the map in 3D and can move, copy, add and remove things.

**Games:** All supported games. The **Map Information** window (world map) is only in Elden Ring and Elden Ring:
Nightreign.

## Opening it

Click **Map Editor** in the World group of the editor rail. If it isn't there, tick **Map Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

The 3D view needs the normal (Vulkan) version of Smithbox. With the OpenGL version, the viewport is turned off.

## The window

- **Map List**: every map in the game, by ID and name (for example `m10_00_00_00`). Type in the search bar to filter
  it. Loaded maps are listed first. A map with unsaved changes has a `*` after its name.
- **Map Contents**: what is in the loaded map, grouped by type (parts, regions, events, lights). Click an entry to select
  it; double-click to move the camera to it. The eye icon hides or shows an object in the editor only (Shift+click sets
  every object of that type at once). Right-click an entry for actions such as **Duplicate**, **Delete** and **Frame
  Selection**.
- **Viewport**: the 3D view of the loaded maps. It has its own small menu bar (**Settings**, **Overlay**, **Gizmos**
  and others).
- **Properties**: the fields of the selected object, in sections: **Header**, **Properties**, **References** (objects
  this one points at), **Referenced By** (objects that point at it) and **Params** (the param rows it uses). Change a
  value here to edit the object.
- **Tools**: a window of extra tools, grouped by category. Show or hide it with **View > Tools**.

The main parts of a map:

| Type | What it is |
|---|---|
| Part | Things in the level: map pieces, enemies, objects, collision |
| Region | Invisible areas and points, used to detect the player or to place things |
| Event | Settings for the map, such as treasure and spawn points |
| Light | Lights in the map |

## Your first edit

1. In the **Map List**, find a map. Right-click it and choose **Load Map**.
2. Wait for it to load. Its contents appear in **Map Contents** and the viewport.
3. Click an enemy in the viewport, or find it under **Map Contents** and click it there.
4. Drag one of the coloured arrows on the gizmo to move it. Or type a new **Position** in **Properties**.
5. Press **Ctrl+S** (or **File > Save**) to save.

To load a map by double-clicking it instead, turn on **Enable Load on Double-click** in Settings.

## Working with objects

- **Select**: click an object in the viewport. Hold Shift to add to the selection, Ctrl to add or remove. Hold Alt and
  drag to select everything in a box.
- **Move, rotate, scale**: drag the gizmo on the selected object. Switch the gizmo with **Shift+W** (move),
  **Shift+E** (rotate) and **Shift+G** (scale), or from the viewport's **Gizmos** menu, which also switches between
  world and local space.
- **Duplicate**: **Ctrl+D**, or **Edit > Duplicate**. The copy goes into the same map.
- **Copy and paste**: **Ctrl+C**, then **Ctrl+V** pastes into the active map (the map of the last thing you selected).
  **Edit > Duplicate to Map** and **Move to Map** copy or move objects into another loaded map.
- **Delete**: the **Delete** key, or **Edit > Delete**. If other objects point at the ones you delete, Smithbox lists
  them and asks what to do.
- **Create**: **Edit > Create New Object**, or the **Create** section of the Tools window. Pick the **Target Map**,
  **Base Type** and **Sub Type**, then click **Create Map Object**. The new object appears at the placement orb, the
  small marker in front of the camera.
- **Undo**: **Ctrl+Z**; **Redo**: **Ctrl+Y**. **Edit > History** lists every step.

## Viewport camera

You move the camera while you hold the right mouse button over the viewport.

| Control | Action |
|---|---|
| Hold right mouse button + move mouse | Look around |
| W / A / S / D (while holding) | Move forward, left, back, right |
| Q / E (while holding) | Move up / down |
| Shift / Ctrl (while holding) | Move faster / slower |
| Mouse wheel (while holding) | Change movement speed |
| F | Frame the selection |
| R | Reset the camera |
| Numpad 7 / 1 / 3 | Top, front, right view (add Alt for the opposite view) |
| Numpad 5 | Switch between Perspective, Orthographic and Oblique view |

In Orthographic and Oblique views, the mouse wheel zooms and the middle mouse button pans.

## Saving

**File > Save** (**Ctrl+S**) saves every loaded map you changed. Files are written to your project folder, never to
the game folder. You can also right-click a map in the **Map List** and choose **Save Map**.

Before saving, Smithbox checks the maps for problems such as broken references and duplicate IDs (**File > Check Maps
Before Saving**, on by default). If it finds errors, nothing is saved and the **Save Check** window lists them. Fix
them, or click **Save Anyway**. **File > Check Maps Now** runs the check without saving.

When you unload a map with unsaved changes, Smithbox asks whether to save them first.

## Useful tools

All of these are in the Tools window unless noted.

- **Search**: find objects by type, name, field and value, in the loaded maps (**Local** tab) or in every
  map of the project (**Global** tab).
- **Mass Edit**: change a field on many objects at once.
- **Create** and **Duplicate**: make new objects, or copies in place, in another map (**To Map**) or in a pattern
  (**Replicate**).
- **Transform**: move, turn, scramble or reset the selection, drop it onto the ground (**Snap to Floor**) or bring it
  to the camera (**Pull to Camera**). Each is a tab.
- **Visibility**: what the viewport shows. Its **Display Groups** tab chooses which groups of objects the viewport
  draws, as the game does when you stand in an area.
- **Selection Groups**: save a selection to pick it again later.
- **Ruler**: click two points in the viewport to measure the distance between them, in metres.
- **Vanilla Comparison**: see what you changed compared with the game's own map.
- **Map Information** (Elden Ring and Nightreign; **M**): a world map with the map tiles over it. Right-click the map
  to pick the tiles there and load them.
- **Collision** and **Navigation**: tools for editing collision and the navigation data enemies walk on.

## Shortcuts

| Shortcut | Action |
|---|---|
| Ctrl+S | Save |
| Ctrl+Z / Ctrl+Y | Undo / Redo |
| Ctrl+C / Ctrl+V | Copy / Paste |
| Ctrl+D | Duplicate |
| Alt+D | Duplicate to Map |
| Delete | Delete |
| Ctrl+Q | Show the selection in Map Contents |
| F | Frame the selection |
| Shift+W / Shift+E / Shift+G | Gizmo: move / rotate / scale |
| Ctrl+R | Reset the selection's rotation |
| M | Map Information (Elden Ring, Nightreign) |

You can change these in Settings.

## Tips

- Hiding something with the eye icon only hides it in the editor. It doesn't change the game.
- Paste goes into the active map: the map of the last object you selected. Select something in the right map first.
- Objects refer to each other by name. Renaming or deleting one can break those links; the **Referenced By** section
  of **Properties** shows what points at an object.
- Big open-world maps use a lot of memory. Unload maps you aren't using: right-click them in the **Map List** and
  choose **Unload Map**.

## See also

- [Getting Started](Getting%20Started.md)
- [Param Editor](Param%20Editor.md)
- [Graphics Param Editor](Graphics%20Param%20Editor.md)
- [Cutscene Editor](Cutscene%20Editor.md)
