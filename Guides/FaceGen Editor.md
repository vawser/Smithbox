# FaceGen Editor

The FaceGen Editor lets you change the faces of player-like characters, such as NPC phantoms and invaders, and the
character creator's preset faces. You move sliders and pick hair, eyes and colours, and see the face in 3D.

**Games:** Demon's Souls, Dark Souls: Prepare to Die, Dark Souls: Remastered, Bloodborne, Dark Souls III, Sekiro:
Shadows Die Twice, Elden Ring and Elden Ring: Nightreign. How much the 3D view shows depends on the game:

| Game | What the 3D view shows |
|---|---|
| Elden Ring | Shape, parts and colours |
| Dark Souls III | Shape, parts, colours and face texture |
| Dark Souls: Prepare to Die, Dark Souls: Remastered | Head, shape and face texture |
| Demon's Souls | Head, shape, texture and hair colour |
| Sekiro | Faces are fixed models: you can edit the values, but the face doesn't change shape |
| Nightreign | No face models: values only |

## Opening it

Click **FaceGen Editor** in the Data group of the editor rail. It needs the [Param Editor](Param%20Editor.md) enabled
for the project, because faces are rows of the game's face params.

You can also open a face from the Param Editor: right-click a face row, or a character row that wears a face, and
choose **Jump** > **Open in FaceGen Editor**.

## The window

- **Faces**: pick the face param at the top, then a face. Filter by ID or name, or show only **Faces worn by a
  character** or **Faces no character wears**. **New Face** adds a copy of the shown face.
- **Viewport**: the face in 3D, on a body.
- **Properties**: the face's values in groups: **Face Template**, **Shape**, **Texture**, **Eyes**, **Hair**,
  **Skin & Makeup**, **Accessories & Decals**, **Body** and **Other**. Sliders, colour pickers and part lists edit them.
  Values changed from the unmodified game are marked.
- **References**: the character rows that wear this face. Click one to show it in the Param Editor.
- **Tools**: see below. Show or hide each window and tool from the **View** menu, which also has **Frame Face**,
  **Frame Body**, **Camera Angle** and **Turntable**.

## Your first edit

1. In **Faces**, pick a face that a character wears.
2. In **Properties**, open the **Hair** group and choose another hair part from its list.
3. Drag a slider in the **Shape** group and watch the face change in the viewport.
4. Right-click a value and choose **Revert to Vanilla** if you want the original back.
5. Choose **File** > **Save Params** (Ctrl+S) to save.

## Saving

The FaceGen Editor has no files of its own: it changes the Param Editor's params. **File** > **Save Params** is the same
as saving in the Param Editor, and writes into your project folder. Undo and redo are shared with the Param Editor.

## Useful tools

- **Viewport Filters**: the body the face is shown on (**As the First Wearer**, **Male** or **Female**) and **Apply
  Shape**. These change only the view.
- **Randomise**: randomise the face (**Around this face** or **From neutral**), choose which groups change, or make
  several **Variations** of a face for crowds of NPCs.
- **Face Library**: save a face to a file and import it again, in this project, another project or another game.
  Faces from another game are fitted to this game's sliders; parts aren't carried over between games.
- **Face Check**: finds characters that point at a face that doesn't exist, and parts with no model.
- **Character Preview**: dresses the face's character in an outfit in the viewport.
- **Animation Browser**: plays animations on the character, in games where that is available.
- **Assign to Characters...** (in the **Faces** window, and in a face's right-click menu): choose which character
  rows wear the face.

## Shortcuts

| Shortcut | Action |
|---|---|
| Ctrl+S | Save the params |
| Ctrl+Z / Ctrl+Y | Undo / Redo |

## Tips

- Right-click a group's header to **Copy Group**, paste it onto other faces, or **Revert Group to Vanilla**.
- Right-click a slider for **Reset to Neutral** and **Revert to Vanilla**.
- For amounts such as gloss, hover the slider to see the game value it stands for. Ctrl+click it to type a value.
- A face only appears in game on characters that point at it. Check the **References** window.

## See also

- [Param Editor](Param%20Editor.md)
- [Getting Started](Getting%20Started.md)
