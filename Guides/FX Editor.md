# FX Editor

The FX Editor lets you change the game's visual effects: sparks, fire, magic, blood, glows and so on. You can change an
effect's colours, sizes, timings and textures, build new effects from copies of old ones, and play them in a 3D view.

**Games:** All supported games. The FX Editor plays effects in its own viewport in every game. Effects playing inside
other editors (such as the Map Editor), and the **FX Reloader** tool, are only in Dark Souls III, Sekiro: Shadows Die
Twice, Elden Ring, Armored Core VI: Fires of Rubicon and Elden Ring: Nightreign.

## Opening it
Click **FX Editor** in the Assets group of the editor rail. If it isn't there, tick **FX Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

The first time it opens, it reads the game's effect files in the background ("Reading the effect binders...").

## The window
- **Effect List**: every effect, by ID and name. Type in the search box to find one, and use the filter to show only
  **Modified**, **Added**, **Unsaved**, **Favorites**, **Recent** or effects with **Problems**. Effects are stored in
  groups called binders; one effect can be in several. Right-click an effect for **Duplicate to New ID**,
  **Binders...**, **Delete Effect**, **Change ID**, **Revert to Vanilla**, **Compare with Vanilla**, **Edit Alias** and
  export and import.
- **Effect Tree**: how the selected effect is built: its states, nodes (the parts of the effect) and the actions in
  each node. Right-click a node to copy, paste, duplicate, delete or move it, **Add from Template**, or
  **Frame in Viewport**. **Solo**, **Show in Playback** and **Hide in Playback** let you look at one part at a time.
- **Action Inspector**: the values of the selected action, such as colour, size, speed or texture. Change a value
  and click away to apply it.
- **Curve Editor**: for values that change over time, a graph of the value and its keys. Open it with
  **View** > **Curve Editor**.
- **Viewport**: plays the selected effect. For camera controls, see [Viewport camera](Map%20Editor.md#viewport-camera)
  in the Map Editor guide.
- **Tools**: the editor's tool window. Open and close it with **View** > **Tools Window**.

## Your first edit
This changes the colour of an effect.
1. In the **Effect List**, type the effect's ID in the search box and select it. It plays in the viewport.
2. In the **Effect Tree**, open a node and select its appearance action (the one that draws the particles).
3. In the **Action Inspector**, change a colour value. The viewport replays the effect with the change.
4. Press **Ctrl+S** (or **File** > **Save**).

To make a new effect instead of changing one the game uses, right-click it in the **Effect List** and choose
**Duplicate to New ID**, then edit the copy.

## Saving
**Save** writes every changed effect, to every binder that holds it, in your project folder, never the game folder.
It also saves a value you are still typing. New, deleted and moved effects are added to or removed from their binders
when you save.

**File** > **Reload Effect** throws away the selected effect's unsaved changes and its undo history.

## Useful tools
In the **Tools** window:
- **Effect Preview**: **Play**, **Restart** and **Frame Effect**, the playback speed and length, and how the effect
  moves while it plays. **Live Editing** shows a value in the viewport while you drag or type it.
- **Search**: find actions across every effect by type, by a value, or by the texture or model they use.
- **References**: what uses the selected effect (other effects, params, time acts and maps), and what it starts.
- **Resources**: the textures and models the selected effect uses.
- **Merge**: bring another mod's effect changes into your project without losing yours.
- **FX Reloader**: connect to the running game and reload the selected effect in it. The game must run offline with
  EAC disabled.

## Shortcuts
| Action | Default |
|---|---|
| Save | Ctrl+S |
| Undo / Redo | Ctrl+Z / Ctrl+Y |
| Copy / Paste a node | Ctrl+C / Ctrl+V |
| Duplicate / Delete | Ctrl+D / Delete |
| Move up / down | Alt+Up / Alt+Down |
| Frame in Viewport | F |

## Tips
- **View** > **Action Descriptions** shows a short explanation of each value in the Action Inspector.
- Many effects start other effects. Use **References** before deleting or changing the ID of an effect, to see what
  still uses it.
- **Change ID** can update the effects that start the moved effect, but not params: it lists the param fields so you
  can change them yourself.
- Copied nodes can only be pasted into effects of the same game.
- **Compare with Vanilla** shows what you changed in an effect.

## See also
- [Map Editor](Map%20Editor.md)
- [Param Editor](Param%20Editor.md)
