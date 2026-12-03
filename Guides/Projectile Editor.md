# Projectile Editor

The Projectile Editor shows what a bullet or spell does: it fires the projectile in a 3D view so you can watch its
path, speed, homing, hits and any extra projectiles it creates, while you change its values.

**Games:** Demon's Souls, Dark Souls: Prepare to Die, Dark Souls: Remastered, Dark Souls II, Dark Souls II: Scholar of
the First Sin, Bloodborne, Dark Souls III, Sekiro: Shadows Die Twice, Elden Ring, Armored Core VI: Fires of Rubicon and
Elden Ring: Nightreign. The projectiles' visual effects play only in Dark Souls III, Sekiro, Elden Ring, Armored Core VI
and Nightreign, and need the FX Editor enabled for the project.

## Opening it

Click **Projectile Editor** in the Data group of the editor rail. It needs the [Param Editor](Param%20Editor.md)
enabled for the project, because the projectiles are rows of the game's params.

You can also open a row from the Param Editor: right-click a bullet or spell row and choose **Jump** > **Open in
Projectile Editor**.

## The window

- **Bullets**: pick the param at the top (bullet params, and spell params marked "spells"), then pick a row. Filter
  the list by ID or name. A bullet row is fired by itself; a spell row fires the bullets in its slots.
- **Viewport**: the 3D view where the projectile is fired. The ground is a grid of 1 m squares.
- **Properties**: the selected row's fields, then its attack, then **Bullets Created** (the projectiles this row
  fires). Click one of those to show it by itself. Edit values here as in the Param Editor.
- **Tools**: **Playback** and **Simulation Filters** (see below). Show or hide each window from the **View** menu.

## Your first edit

1. In **Bullets**, pick the bullet param and select a row, for example a sorcery's projectile.
2. Watch it fly in the viewport. Use **Play**, **Pause** and **Stop** in the **Playback** tool, or press **Space**.
3. In **Properties**, change a value such as the projectile's speed or life.
4. The simulation updates at once. Play it again to compare.
5. Choose **File** > **Save Params** (Ctrl+S) to save.

## Saving

The Projectile Editor has no files of its own: it changes the Param Editor's params. **File** > **Save Params** is the
same as saving in the Param Editor, and writes into your project folder. Undo and redo are shared with the Param
Editor.

## Useful tools

- **Playback**: the time slider, **Play** / **Pause**, **Stop**, **Frame** (moves the camera so the whole
  simulation is in view), **Loop** and **Speed**. It also holds the simulation setup:
  - **Launch Height**, **Cast Orientation**, **Emitter Duration** and, in some games, **Range Multiplier**.
  - **Wall** and **Target**: place a wall to hit, or a target for homing projectiles to chase. **Target Motion**
    makes the target move.
  - **Reroll Random Values**: try another set of random aim and timing.
  - **Notes**: ways the simulation differs from the game.
  - **Projectiles**: every projectile in the simulation, when it appeared and how it ended.
  - **Prefer Enemy Attacks**: some attack IDs exist for both players and enemies; this uses the enemy one.
- **Simulation Filters**: what the viewport draws (effects, trails, damage numbers, the target, the wall). These
  settings change only the view, not the simulation.

## Shortcuts

| Shortcut | Action |
|---|---|
| Space | Play or pause the simulation |
| Ctrl+S | Save the params |
| Ctrl+Z / Ctrl+Y | Undo / Redo |

## Tips

- The simulation is an approximation. Read **Notes** for anything it skips, such as homing without a target.
- Homing projectiles fly straight unless you turn on **Target**.
- Right-click a row or a projectile link and choose **Open in Param Editor** to see it there.
- If no effects play, check that the FX Editor is enabled for the project and that the game is one where effects play.

## See also

- [Param Editor](Param%20Editor.md)
- [Getting Started](Getting%20Started.md)
