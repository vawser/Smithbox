# Project
Smithbox is a all purpose editor for FromSoftware games. 
It provides a database-like model for editing game data, and 3D editors for maps and models.

# Limitation
Do not delete files or folders. Instead move them to the .archive folder.

# UI
Do not use ImGuiInputTextFlags.EnterReturnsTrue: it confuses users, since an edit is lost when they click away instead of pressing Enter.
Apply a text field when it is deactivated instead: call GUI.InputCommitted() right after the InputText (true when the field is left after an edit, by Enter, Tab or a click, but not by Escape).
Beside a Cancel button, check ImGui.IsItemActive() right after drawing Cancel and skip the commit if true (the click that left the field was on Cancel).
In a dialog with several inputs, don't apply the dialog on a field's deactivation (moving to the next field would apply it): use the Apply button only.

# Game Data
The game data locations are found in the game_data.txt file.
For ER, use the VFS functionality from Smithbox to access the files.

# Tools
Use C# when writing temporary tools, except when intructed to use other languages.
Do not use Python.
If you need to use Oodle, the DLL file can be found in Smithbox/Claude
Create projects in the Smithbox/Claude/Tools folder for temporary tools.
Place temporary files in the Smithbox/Claude/Tools folder

# Reading (context budget)
Do not read a file over ~40 KB whole. Grep for the heading, symbol or field first, then Read only that range with offset and limit.
For C# code, prefer the vs-semantic tools (search_symbols, go_to_definition, find_references) over reading whole files.
Large generated files (Havok `Autogen/`, `SoulsFmg.Data.cs`, `obj/`) are never read whole; grep them.
For broad questions that span many files, delegate the search to an Explore agent and keep only its conclusion.

# Localization
Localized assets, the project/base layer priority and fallback rules, and how to add a new localizable resource are documented in Documentation/Localization.md.

# Plans
Create planning and analysis markdown (.MD) files in the Smithbox/Claude/Documentation folder.
Large docs are split: `<Doc>.md` is a short index, and its sections live in the `<Doc>/` folder, one file per `##` section (big sections in parts). Section numbers are unchanged, so citations like `Doc.md §5` still resolve through the index. Read the index, then only the section file you need. Add a new section as a new file in the folder and list it in the index.
Keep any single doc file under ~40 KB; when one grows past that, split it with `Claude/Tools/DocSplit`.

# Logs
When creating logs for diagnostics or other reasons, place them in the Smithbox/Claude/Logs folder.

# Verification
Do not try to verify changes by launching the program. Pass to the user and tell them what to check for. If additional information is needed during this step, include temporary changes to print additional diagnostics to a log that the user can pass back.

# Process
If a decision is needed, ask one decision at a time, with 2 to 4 concrete options, one marked recommended, a short rationale each. Use the structured-choice tool if one is available; otherwise ask in one short message.
