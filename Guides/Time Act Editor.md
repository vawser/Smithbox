# Time Act Editor

A time act is the timeline of events that runs alongside an animation. It says what happens, and when: the frames
where an attack can hit, when a sound plays, when an effect appears, when the character can cancel into another move.
The Time Act Editor lets you see those events on a timeline, play the animation on the character, and change them.

**Games:** All supported games except Dark Souls II and Dark Souls II: Scholar of the First Sin.
- Effects only play in the viewport in Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring, Armored Core VI: Fires
  of Rubicon and Elden Ring: Nightreign, and only if the FX Editor is turned on for the project.
- Sounds only play if the Sound Editor is turned on for the project.
- **Register in Behavior...** is only for Elden Ring, Nightreign, Dark Souls III and Sekiro.

## Opening it
Click **Time Act Editor** in the Animation group of the editor rail. If it isn't there, tick **Time Act Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

## The window
- **Time Act Sources**: the characters and objects that have time acts, in tabs: **Characters** and **Objects**
  (called **Assets** in Elden Ring, Nightreign and Armored Core VI). Armored Core VI also has a **Behavior** tab; its
  entries have events but no animation to play. Click a source to open it. Its model loads in the viewport.
- **Time Acts**: the groups of animations in the source. Right-click one for **Duplicate**, **Delete**, **Rename**,
  **Import**, **Export** and **Revert to Vanilla**.
- **Animations**: the animations of the selected time act. Click one to show its events and play it. Right-click for
  **Create**, **Duplicate**, **Copy**, **Paste**, **Change ID**, **Delete**, **Add to Combo**, **Edit in Animation
  Editor** and **Revert to Vanilla**.
- **Time Act Events**: the timeline. Each kind of event has its own row, and each event is a bar from its start to its
  end. Drag a bar to move it, or drag its ends to change when it starts or stops. Right-click for copy, duplicate,
  delete and paste. **Add Event** adds a new one at the playhead.
- **Viewport**: the character playing the animation. Attack hit areas, effects and the path the character travels
  can be shown here (see **Time Act Filters** below). For camera controls, see
  [Viewport camera](Map%20Editor.md#viewport-camera) in the Map Editor guide; the controls are the same.
- **Time Act Event Properties**: the values of what you selected: the time act, the animation, or an event. For an
  event, this includes its **Start Time** and **End Time** and its own settings (for example which attack or which
  sound it uses).
- **Tools**: the editor's tool window. Open and close it with **View** > **Tools**.

## Playback
The bar at the top of **Time Act Events** controls playback:
- **Play** / **Pause** (or Space with the mouse over the timeline) and **Stop**.
- The arrow buttons go to the start, one frame back, one frame on, and to the end. Hold Shift to step ten frames.
- **Loop** repeats the animation. The **Speed** slider plays it slower or faster; this only changes the preview.
- **-** and **+** zoom the timeline. Ctrl+scroll over the timeline also zooms.

Some events change how the preview plays, as they would in game (for example an event that slows the animation
down). You can turn each of these off in the **Time Act Simulation** tool.

## Your first edit
This makes an attack hit a few frames later.
1. In **Time Act Sources**, open **Characters** and click the character (for example `c0000` for the player).
2. In **Time Acts**, click the group that holds the attack, then click the attack in **Animations**.
3. Press **Play** to watch it. The attack's hit event is one of the bars in **Time Act Events**.
4. Click the bar, then drag it to the right. Or type a new **Start Time** and **End Time** in **Time Act Event
   Properties** (you can type a frame, such as `15f`).
5. Play it again to check the timing. Use **Edit** > **Undo** if you change your mind.
6. Choose **File** > **Save**.

## Saving
**File** > **Save** writes the source you have open; **Save All Modified** writes every source you changed. Files are
written to your project folder, never to the game folder. Saving the larger compressed files (Sekiro, Elden Ring,
Armored Core VI, Nightreign) can take a moment and shows a progress window. If the editor finds a problem in what is
about to be saved, it lists it and asks whether to fix it first, save anyway, or cancel.

In Elden Ring, **File** > **Save KRAK as Deflate** saves faster, at the cost of larger files.

## Useful tools
In the **Tools** window:
- **Time Act Filters**: what the editor shows and plays, such as **Show Attack and Bullet Capsules**, **Display
  Effects**, **Play Event Sounds**, **Apply Root Motion** and **Vanilla Markers** (colours what differs from the game).
- **Edit History**: every edit you made, oldest first. Click one to go back to it. Also under **Edit** > **History**.
- **Local Search** and **Global Search**: find animations and events in the open source, or in every source.
- **Mass Edit**: change many events or animations at once.
- **Merge**: bring another mod's time act changes into your project without losing yours. Also under **File** >
  **Merge from File...**.
- **Combo Builder**: play several animations one after another, to see what a combo looks like.
- **Time Act Simulation**: turn the in-game effects of events on the preview on and off.

## Shortcuts
With the mouse over the timeline:

| Action | Default |
|---|---|
| Play / pause | Space |
| Move selected events one frame (ten with Shift), or step the playhead | Left / Right |
| Step the playhead one frame (ten with Shift) | Comma / Period |
| Go to start / end | Home / End |
| Copy / paste events | Ctrl+C / Ctrl+V |
| Duplicate events | Ctrl+D |
| Delete events | Delete |
| Select all events | Ctrl+A |
| Save | Ctrl+S |
| Undo / redo | Ctrl+Z / Ctrl+Y |

## Tips
- Times are shown in seconds with the frame in brackets.
- Hold Alt while dragging an event to move it by less than a frame.
- Right-click a row's name in the timeline to hide that kind of event, show only it, or collapse it.
- Some animations play the events of another animation. Their events are read-only here; the timeline offers a button
  to go to the animation they come from.
- A source can only be open in one view at a time. **View** > **Add New View** opens a second view for another source.

## See also
- [Animation Editor](Animation%20Editor.md): change the motion itself.
- [Behavior Editor](Behavior%20Editor.md): how the game picks which animation to play.
- [Getting Started](Getting%20Started.md)
