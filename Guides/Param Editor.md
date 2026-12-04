# Param Editor

The Param Editor lets you change the numbers behind almost everything in the game: weapon stats, armor, spells,
enemy health and attacks, item drops, shop stock and much more.

**Games:** All supported games. The **Upgrader** works for Elden Ring, Armored Core VI and Elden Ring:
Nightreign only.

## What params are

The game keeps its values in tables. In Smithbox:

- Each table is a **param**, for example the table of weapons or the table of item drops.
- Each entry in a table is a **row**, for example one weapon. A row has an ID number and, usually, a name.
- Each value in a row is a **field**, for example the weapon's weight or its damage.

You pick a param, then a row, then change its fields.

## Opening it

Click **Param Editor** in the Data group of the editor rail. If it isn't there, tick **Param Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**. Loading the params can take a moment the first time.

## The window

The editor has three main windows, from left to right:

- **Params** (titled **Param List**): every param in the game. Type in the search box at the top to filter the list.
  Params with changes from the unmodified game are shown in a different colour. Buttons above the list switch between
  internal and community param names, and show or hide categories.
- **Rows** (titled **Row List**): the rows of the selected param, with their **Id** and **Name**. Use the search box
  above the list to find rows (see [Searching rows](#searching-rows)).
- **Fields** (titled **Field List**): the fields of the selected row. The **Project** column holds your values; the
  **Vanilla** column shows the unmodified game's values for comparison. A button above the list switches between
  internal field names and easier community names. Hover a field name to see its description.

A **Tools** window holds the editor's extra tools. Show or hide it from **View** > **Tools**.

## Searching rows

The search box above the row list accepts plain text or simple commands. Plain text matches a row's ID or name.
Some useful commands:

| Type this | To find |
|---|---|
| `Dagger` | rows whose ID or name contains "Dagger" |
| `id 10000` | rows whose ID contains 10000 |
| `idrange 10000 20000` | rows with an ID from 10000 to 20000 |
| `name Dagger` | rows whose name contains "Dagger" |
| `prop weight 3` | rows whose `weight` field contains 3 |
| `modified` | rows you have changed from the unmodified game |

Searches ignore upper and lower case. Join two conditions with `&&`, for example `name Dagger && idrange 10000 Infinity`.
To match a value exactly, write it as `^10$`. If a search can't be understood, the box gets a red outline and its
tooltip says why.

To jump straight to a row by ID, press **Ctrl+G**, type the ID and click the arrow.

## Editing a value

Click a value in the **Fields** window, type the new value, then press Enter, press Tab or click elsewhere. Press
Escape to cancel. If the value isn't valid for that field (for example a number that is too big), the box gets a red
outline and the old value is kept.

Every change can be undone with **Ctrl+Z**. **Edit** > **History** shows every change so far; click a step to go back
to it.

## Duplicating a row

To make a new weapon or item, copy an existing row:

- Select the row and press **Ctrl+D**. The copy gets the next free ID.
- Or right-click the row and open **Duplicate**. Set **Offset** (how far the new ID is from the old one) and
  **Amount** (how many copies), then click **Apply**. For some params this menu also offers to shift the copy's links
  to other params (for example its attack or bullet) by the same offset.

To rename a row or change its ID, right-click it and type in the name or ID box at the top of the menu.

## References to other params

Many fields point at a row in another param. For example, a weapon's fields point at its attack and its special
effects. When a field holds a reference, the name of the row it points at is shown beside the value.

- **Ctrl+click** that name to go to the row. Hold **Shift** as well to open it in a new view.
- Right-click the value for **Go to** options, and a box where you can search the other param and pick a row to point
  at.

Fields that point at game text (item names and descriptions) offer **Go to Text Entry**, which opens the
[Text Editor](Text%20Editor.md) at that entry.

## Comparing with the unmodified game

Smithbox compares your project with the unmodified game (often called *vanilla*):

- In the row list, rows you changed are shown in green, and rows you added (with an ID the game doesn't have) in blue.
- Params that contain changes are coloured in the param list.
- Changed fields are highlighted in the field list, next to the **Vanilla** column.

To undo your changes to one field, right-click it and choose **Reset to Vanilla**. To undo all your changes to the
selected rows, right-click them and choose **Value** > **Revert to Default**. To reset a whole param, right-click it in
the param list and choose **Reset to Vanilla...**; it shows what will change and asks first.

## Your first edit

1. In **Params**, search for the weapon param (for example `EquipParamWeapon`) and select it.
2. In **Rows**, search for a weapon by name, for example `Dagger`, and select it.
3. In **Fields**, find the weight field (type `weight` in the field search box).
4. Click the value, type a new weight and press Enter. The row turns green in the row list.
5. Press **Ctrl+S** to save.

## Saving

**File** > **Save** (Ctrl+S) writes the params into your project folder. The game folder is never changed. While the
save runs, the menu reads **Saving...** and the log lists the params that were written.

## Useful tools

All of these are in the **Tools** window.

- **Mass Edit**: change many rows at once. Its **Structured** tab lets you pick rows and fields without writing
  anything. Its **Command Palette** tab takes short commands, for example
  `param EquipParamWeapon: name Dagger.*: weight: * 2;` doubles the weight of every weapon whose name starts with
  "Dagger". **Preview** shows what would change first, and a mass edit can be undone like any other edit.
- **Search**: search every param at once for a field name, a value, a row name or a row ID.
- **Upgrader**: after a game update, brings your project's params up to the new game version. Fields you
  changed keep your values; fields you didn't change take the update's values. Click **Check for Conflicts** to see
  where your changes and the update disagree, then **Apply Upgrade**. Elden Ring, Armored Core VI and Nightreign only.
- **Merge**: combine other mods' params with yours. Add regulation files or other Smithbox projects as sources,
  click **Analyze Sources**, settle any conflicts, then import the result into this project, save it as a delta, or
  build a new regulation file. Regulation files can be used for Elden Ring, Armored Core VI, Nightreign and Dark
  Souls III; other games use project sources. These are on the **Mods** tab; the **Patches** tab merges delta
  patches.
- **Row Names**: import the row names that come with Smithbox (or from a file) so rows are easier to recognise, or
  export your own. Its **Edit** tab changes many row names at once, and its **Generate** tab names rows from what
  they link to, useful for mods that come without row names.

## Shortcuts

| Shortcut | Action |
|---|---|
| Ctrl+S | Save |
| Ctrl+Z / Ctrl+Y | Undo / Redo |
| Ctrl+F | Focus the search box |
| Ctrl+G | Go to a row by ID |
| Ctrl+Q | Scroll to the selected row |
| Ctrl+D | Duplicate the selected rows |
| Ctrl+C / Ctrl+V | Copy / paste rows |
| Delete | Delete the selected rows |
| Alt+Up / Alt+Down | Move the selected rows up or down |

## Tips

- Copied rows can only be pasted into the param they were copied from.
- Turn on community names (the buttons above the param and field lists) if the internal names are hard to read.
- Right-click a row, value or param: most actions are in these menus.
- Search for `modified` in the row list to see everything you have changed in a param.
- Bullet and spell rows can be opened in the [Projectile Editor](Projectile%20Editor.md), and face rows in the
  [FaceGen Editor](FaceGen%20Editor.md): right-click the row and look under **Jump**.

## See also

- [Getting Started](Getting%20Started.md)
- [Text Editor](Text%20Editor.md)
- [Projectile Editor](Projectile%20Editor.md)
- [FaceGen Editor](FaceGen%20Editor.md)
