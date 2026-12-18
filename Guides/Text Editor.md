# Text Editor

The Text Editor lets you change the game's text: item names and descriptions, menu text, dialogue, place names and
more, in every language the game has.

**Games:** All supported games.

## Opening it

Click **Text Editor** in the Data group of the editor rail. If it isn't there, tick **Text Editor** under **Editors** in the Project Editor's **Overview** tab and click **Update Project**.

## The window

The text is stored in a few layers, and the editor shows one window for each, from left to right:

- **Container List**: the game's text files, grouped by language. A button at the top switches between showing only
  the primary language and all languages.
- **File List**: the files inside the selected container, for example weapon names or weapon descriptions (the
  game calls each of these an FMG). In games with DLC, files are split into **Base**, **DLC 1** and **DLC 2**: always
  add new entries to the **Base** file.
- **Text Entries**: the entries of the selected file, each with an **ID** and its text. Type in the box at the top to
  filter by ID or text. Entries you changed and entries only your project has are shown in their own colours.
- **Text Content**: the selected entry's **ID** and **Text**. For items, the linked **Title**, **Summary**,
  **Description** and **Effect** entries are shown together, so you can edit an item's name and description in one
  place.

A **Tools** window holds the editor's extra tools. Show or hide it from **View** > **Tools**.

## Your first edit

1. In **Container List**, open your language and select the item text container (for example `item`).
2. In **File List**, select the weapon names file.
3. In **Text Entries**, type part of a weapon's name in the filter box and select the entry.
4. In **Text Content**, change the text, then press Tab or click elsewhere. Press Escape to cancel.
5. Press **Ctrl+S** to save.

## Adding entries

- **Edit** > **Create** (Insert) opens the **Text Entry Creator**: set the **Base ID**, the text for each linked entry
  (title, summary, description, effect), and click **Create Entries**. **Amount** and the incremental template make
  several numbered entries at once, for example one per weapon upgrade path.
- **Edit** > **Duplicate** (Ctrl+D) copies the selected entries to the next free IDs. Alt+D opens a duplicate menu with
  more options.
- **Copy Entries** (Ctrl+C) and **Paste Entries** (Ctrl+V) copy entries between files or languages; **Paste as New
  Entries** (Ctrl+Shift+V) adds them at free IDs instead.
- If an item has no description yet, **Text Content** offers a button such as **Add Description Entry**.

## Comparing with the unmodified game

- Type `modified` in the filter box to list entries whose text differs from the unmodified game (or that are new), or
  `unique` to list entries only your project has.
- Hover a changed entry to see the original text.
- **Edit** > **Revert to Vanilla** puts the selected changed entries back to the original text.

## Saving

**File** > **Save All Modified** (Ctrl+S) writes every changed text file into your project folder. **File** >
**Save** writes only the selected container. The game folder is never changed.

## Useful tools

All of these are in the **Tools** window, except **Edit Selection...**.

- **Edit Selection...** (Edit menu, or right-click): change all selected entries at once: **Set Text**, **Add Prefix**,
  **Add Suffix** or **Find & Replace**.
- **Global Search**: search the text of every file.
- **Mass Edit**: find and replace across every file. Click **Preview Edit** to see what will change, untick any
  entries you want to keep, then **Apply Replacement**.
- **Language Sync**: copy your changes in one language (the **Source Language**) to all the other languages at once.
- **Translation Coverage**: for each language, list entries that are missing or still match the source language.
- **Merge**: combine another mod's text with yours. Choose **Merge From** (**Project**, **Mod Folder** or **Text
  Export**), click **Analyse**, review the added, updated and conflicting entries, then click **Apply**. Choose what
  happens when both of you changed the same entry: **Keep Mine**, **Take Theirs** or **Ask Each**.
- **Data Transfer**: export text to a file and import it again.
- **Edit History**: every change so far; click a step to go back to it.

## Shortcuts

| Shortcut | Action |
|---|---|
| Ctrl+S | Save all modified text |
| Ctrl+Z / Ctrl+Y | Undo / Redo |
| Ctrl+F | Find an entry by ID or text |
| Insert | Open the Text Entry Creator |
| Ctrl+D | Duplicate the selected entries |
| Alt+D | Duplicate with options |
| Ctrl+C / Ctrl+V | Copy / paste entries |
| Ctrl+Shift+V | Paste as new entries |
| Delete | Delete the selected entries |

While you type in a text box, the keys work on the text instead: Ctrl+Z / Ctrl+Y undo and redo your typing, Ctrl+F /
Ctrl+H find and replace in the box, and Ctrl+C / Ctrl+V copy and paste text.
## Tips

- Add new entries to the **Base** file, not the DLC files: an entry with the same ID in the Base file wins.
- Text can contain colour tags such as `<font color="#FF0000">`. Tags are coloured in the text box, so they stand out
  from the text. The editor can show a preview under each box and warns about unclosed tags.
- Long lines wrap to fit the text box. Turn this off with **Wrap Text** in the Contents panel's settings menu to
  scroll sideways instead. Wrapping only changes how the text is shown; it adds no line breaks.
- Deleting two or more entries asks first, and can be undone.
- In the [Param Editor](Param%20Editor.md), fields that point at text offer **Go to Text Entry**, which opens the entry
  here.

## See also

- [Param Editor](Param%20Editor.md)
- [Getting Started](Getting%20Started.md)
