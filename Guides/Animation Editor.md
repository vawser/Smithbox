# Animation Editor

The Animation Editor lets you adjust the game's existing animations: turn or move a bone over part of a move, make
an animation faster or slower, trim it, reverse or mirror it, or change how far it moves the character. You see the
result on the character straight away.

**Games:** Demon's Souls, Dark Souls: Remastered, Bloodborne, Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring,
Armored Core VI: Fires of Rubicon and Elden Ring: Nightreign. Not Dark Souls: Prepare to Die or the Dark Souls II games.

## Opening it
Click **Animation Editor** in the Animation group of the editor rail. If it isn't there, tick **Animation Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

## The window
- **Models**: the characters, and the objects (called assets in Elden Ring, Nightreign and Armored Core VI), that
  have animations, in tabs. Click one to open its animations.
- **Clips**: the animations of the open model. Click one to play and edit it. Ctrl+click or Shift+click to pick
  several for the **Batch** tool. **Used Only** hides animations that nothing in the game uses. Right-click a clip
  for **Duplicate...**, **Rename...** and **Delete**.
- **Viewport**: the character playing the selected animation. When you select a bone, a handle (gizmo) appears on it
  that you drag to move or turn it. For camera controls, see [Viewport camera](Map%20Editor.md#viewport-camera) in
  the Map Editor guide; the controls are the same.
- **Timeline**: the frames of the animation, with **Play** / **Pause**, **Loop**, frame stepping and a playback speed.
  Your changes (keys) show as marks you can drag, copy or delete. The animation's time act events are shown under
  them, read-only.
- **Tools**: the editing tools, one section each. The two you use most are **Clip** (changes to the whole animation)
  and **Bones** (changes to one bone). Show or hide each tool from the **View** menu.

## How an edit works
You don't redraw an animation frame by frame. You select a bone, go to a frame, and move or turn the bone there. That
makes a **key**: an offset added on top of the original motion. One key changes the bone for the whole animation. To
limit it to part of the animation, add a zero key (no change) on each side of it. Between keys, the change blends
smoothly.

## Your first edit
This raises a character's arm during part of an attack.
1. In **Models**, click the character. In **Clips**, click the attack.
2. In the **Timeline**, go to the frame where the arm should be higher.
3. In the **Bones** tool, click the arm bone in the **Skeleton** list (or click it in the viewport).
4. Pick **Rotate**, then drag the gizmo in the viewport to raise the arm. Releasing the mouse makes a key at that frame.
5. Go a few frames before and after, and click **Add Zero Key at Frame ...** each time, so only that part changes.
6. Press **Play** to check it. Use **Edit** > **Undo** if needed.
7. Choose **File** > **Save Animations** to keep your work, then **File** > **Bake Animations** to write it into the
   game files.

## Saving
There are two steps:
- **Save Animations** keeps your work, including the keys, inside the project, so you can carry on editing it later.
  It doesn't change the game's animation files.
- **Bake Animations** writes the edited animations into the animation files in your project folder, which is what
  the game loads. Your work is kept, so you can keep editing and bake again. Baking reloads the character, so the undo
  history is cleared.

Nothing is ever written to the game folder.

## Useful tools
- **Clip**: **Trim**, **Speed** (play the whole animation faster or slower), **Reverse**, **Mirror** (swap left and
  right), append another animation, **Smooth**, **Range Timing** (speed up, cut or hold part of it), **Save as New ID**
  (a copy under a new number) and **Revert to Anibnd** (drop your changes to it).
- **Bones**: select bones, add or delete keys, set how keys blend (**Ease**), and **IK** (move a hand or foot and let
  the arm or leg follow).
- **Root Motion**: how far the animation moves and turns the character in game.
- **Layers**: keep groups of changes apart, and mute or weaken them.
- **Pose Library**: save a pose under a name and apply it to other animations.
- **Batch**: make the same change to several picked animations at once.
- **Transition**: preview another animation blending into this one, to check its start.
- **Retarget**: bring animations over from another character, project or game.
- **Character Preview**: how the character is drawn (**Configuration** tab), and the weapons in the player
  character's hands (**Weapon Assignment** tab).
- **FBX**: export an animation to an FBX file for Blender or other tools, and import one back onto the character.

## Shortcuts

| Action | Default |
|---|---|
| Key the selected bone at the first / current / last frame | J / K / L |
| Zero key at the first / current / last frame | Shift+J / Shift+K / Shift+L |
| Copy the pose at the current frame | Ctrl+Shift+C |
| Paste the copied offsets at the current frame | Ctrl+Shift+V |
| Play / pause (Timeline focused) | Space |
| Step one frame (Timeline focused) | Left / Right |
| Save | Ctrl+S |
| Undo / redo | Ctrl+Z / Ctrl+Y |

## Tips
- Some characters play another character's animations. Editing them changes them for every character that shares them.
- A dimmed bone in the **Skeleton** list isn't animated by that clip, so it can't be keyed.
- If you change an animation's length or timing, the editor offers **Retime Time Act Events**, so attacks and sounds
  still line up. Save the time acts in the Time Act Editor afterwards.
- **Speed** in the **Timeline** only changes the preview. Use **Speed** in the **Clip** tool to change the animation.
- A new animation ID also needs a time act entry and a behavior entry before the game plays it. The **Clip** tool's
  **Make Time Act Entry** and **Register in Behavior** help with this.

## See also
- [Time Act Editor](Time%20Act%20Editor.md): the events that happen during an animation.
- [Behavior Editor](Behavior%20Editor.md): when the game plays each animation.
- [Getting Started](Getting%20Started.md)
