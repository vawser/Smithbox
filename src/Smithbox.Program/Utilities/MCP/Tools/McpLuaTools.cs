using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.LuaEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Lua Editor (the AI scripts in *.luabnd binders). The Lua Editor keeps no ActionManager: each
/// script has its own whole-text undo stack (LuaScript.Commit / Undo), so edits here are commits on the script, the
/// same as leaving the editor's text box. The edit box's pending typing is applied first, so it isn't lost.
/// </summary>
[McpServerToolType]
public static class McpLuaTools
{
    private const int MaxLinesPerCall = 2000;
    private const int MaxSearchHits = 200;

    #region Files
    [McpServerTool(Name = "list_lua_files", Title = "List Lua binders", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's Lua binders (*.luabnd): name (e.g. 430000_battle, m10_00_00_00), kind (Battle, " +
                 "Logic, Common, Map, Other), whether the project has its own copy, and unsaved changes.")]
    public static Task<string> ListLuaFiles(
        [Description("Optional: only binders whose name contains this text.")] string filter = null,
        [Description("Optional: only this kind (Battle, Logic, Common, Map, Other).")] string kind = null,
        [Description("Binders to skip (for paging). Default 0.")] int offset = 0,
        [Description("Binders to return, at most 1000. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var editor = RequireLuaEditor(RequireProject());

            var matched = editor.Bank.Containers
                .Where(c => string.IsNullOrWhiteSpace(filter) || c.Name.Contains(filter.Trim(), StringComparison.OrdinalIgnoreCase))
                .Where(c => string.IsNullOrWhiteSpace(kind) || string.Equals(c.Kind.ToString(), kind.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            var page = matched.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000))
                .Select(c => new
                {
                    name = c.Name,
                    kind = c.Kind.ToString(),
                    path = c.Path,
                    inProject = c.InProject ? true : (bool?)null,
                    scripts = c.IsLoaded ? c.Scripts.Count : (int?)null,
                    modified = c.IsDirty ? true : (bool?)null
                })
                .ToList();

            return ToJson(new { total = matched.Count, offset = Math.Max(0, offset), files = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "list_lua_scripts", Title = "List the scripts in a Lua binder", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the Lua scripts in a binder: entry name (e.g. 430000_battle.lua), kind, goal ID and character, " +
                 "and unsaved changes. Loads the binder if needed.")]
    public static Task<string> ListLuaScripts(
        [Description("Binder name from list_lua_files, e.g. 430000_battle.")] string file,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var editor = RequireLuaEditor(RequireProject());
            var container = RequireContainer(editor, file);

            return ToJson(new
            {
                file = container.Name,
                kind = container.Kind.ToString(),
                scripts = container.Scripts.Select(s => new
                {
                    entry = s.EntryName,
                    kind = s.Kind.ToString(),
                    goalId = s.GoalId,
                    character = s.CharacterId,
                    modified = s.IsDirty ? true : (bool?)null
                })
            });
        }, cancellationToken);
    }
    #endregion

    #region Scripts
    [McpServerTool(Name = "get_lua_script", Title = "Read a Lua script", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("A Lua script's text (vanilla bytecode is decompiled, which can take a moment the first time), with " +
                 "line numbers, plus its syntax problems and whether it can be saved. Long scripts are returned in pages " +
                 "of lines.")]
    public static Task<string> GetLuaScript(
        [Description("Binder name from list_lua_files.")] string file,
        [Description("Optional: entry name from list_lua_scripts; default the binder's first script.")] string entry = null,
        [Description("First line to return (1-based). Default 1.")] int startLine = 1,
        [Description("Lines to return, at most 2000. Default 2000.")] int lineCount = MaxLinesPerCall,
        [Description("Prefix each line with its number. Default true.")] bool lineNumbers = true,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var editor = RequireLuaEditor(RequireProject());
            var script = RequireScript(editor, file, entry);
            var text = RequireText(script);

            var lines = text.Split('\n');
            var start = Math.Clamp(startLine, 1, Math.Max(1, lines.Length));
            var count = Math.Clamp(lineCount, 1, MaxLinesPerCall);
            var slice = lines.Skip(start - 1).Take(count)
                .Select((l, i) => lineNumbers ? $"{start + i,5}: {l.TrimEnd('\r')}" : l.TrimEnd('\r'));

            return ToJson(new
            {
                file = script.Container.Name,
                entry = script.EntryName,
                totalLines = lines.Length,
                startLine = start,
                endLine = Math.Min(lines.Length, start + count - 1),
                modified = script.IsDirty ? true : (bool?)null,
                decompiled = script.IsBytecode ? true : (bool?)null,
                saveProblem = script.SaveProblem(),
                text = string.Join("\n", slice)
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "search_lua", Title = "Search Lua scripts", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Finds lines containing a text (ignoring case) in one binder's scripts, or in every script that is " +
                 "already decompiled (searching all binders would decompile every script, which is slow). Returns the " +
                 "binder, entry, line number and line.")]
    public static Task<string> SearchLua(
        [Description("Text to find.")] string text,
        [Description("Optional: a binder name; its scripts are decompiled if needed. Without it, only scripts already " +
                     "decompiled are searched.")] string file = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            if (string.IsNullOrEmpty(text))
                throw Error("A search text is required.");

            var editor = RequireLuaEditor(RequireProject());

            var scripts = string.IsNullOrWhiteSpace(file)
                ? editor.Bank.Containers.Where(c => c.IsLoaded).SelectMany(c => c.Scripts).Where(s => s.IsTextReady).ToList()
                : RequireContainer(editor, file).Scripts.ToList();

            var hits = new List<object>();
            var more = false;

            foreach (var script in scripts)
            {
                var body = script.Text;
                if (body == null)
                    continue;

                var lines = body.Split('\n');
                for (var i = 0; i < lines.Length; i++)
                {
                    if (!lines[i].Contains(text, StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (hits.Count >= MaxSearchHits)
                    {
                        more = true;
                        break;
                    }

                    hits.Add(new { file = script.Container.Name, entry = script.EntryName, line = i + 1, text = lines[i].Trim() });
                }

                if (more)
                    break;
            }

            return ToJson(new
            {
                searched = scripts.Count,
                hits = hits.Count,
                truncated = more ? true : (bool?)null,
                results = hits
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "set_lua_script", Title = "Replace a Lua script's text", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Replaces a script's whole text, as one undoable edit. Prefer replace_lua_text for small changes. The " +
                 "result reports syntax problems; a script with problems stays edited but can't be saved until fixed.")]
    public static Task<string> SetLuaScript(
        [Description("Binder name from list_lua_files.")] string file,
        [Description("Entry name from list_lua_scripts.")] string entry,
        [Description("The new text of the whole script.")] string text,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var editor = RequireLuaEditor(RequireProject());
            var script = RequireScript(editor, file, entry);
            RequireText(script);

            if (text == null)
                throw Error("The new text is required.");

            return Commit(editor, script, text.Replace("\r\n", "\n"));
        }, cancellationToken);
    }

    [McpServerTool(Name = "replace_lua_text", Title = "Edit part of a Lua script", Destructive = true, OpenWorld = false)]
    [Description("Replaces an exact piece of a script's text (case and whitespace must match) with new text, as one " +
                 "undoable edit. The piece must occur once unless all is true. Reports syntax problems after the edit.")]
    public static Task<string> ReplaceLuaText(
        [Description("Binder name from list_lua_files.")] string file,
        [Description("Entry name from list_lua_scripts.")] string entry,
        [Description("The exact text to replace (without the line-number prefix get_lua_script adds).")] string find,
        [Description("The new text.")] string replace,
        [Description("Replace every occurrence instead of requiring one. Default false.")] bool all = false,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var editor = RequireLuaEditor(RequireProject());
            var script = RequireScript(editor, file, entry);

            // Commit the edit box first, so the text searched is what the user sees
            editor.ScriptView.CommitPending();
            var current = RequireText(script);

            if (string.IsNullOrEmpty(find))
                throw Error("find is required.");

            find = find.Replace("\r\n", "\n");
            replace = (replace ?? "").Replace("\r\n", "\n");

            var count = Count(current, find);

            if (count == 0)
                throw Error($"The text to replace was not found in {script.EntryName}. Check it with get_lua_script " +
                            "(case and whitespace must match).");

            if (count > 1 && !all)
                throw Error($"The text occurs {count} times in {script.EntryName}. Give more surrounding text, or set all.");

            return Commit(editor, script, current.Replace(find, replace, StringComparison.Ordinal), count);
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_lua_script", Title = "Show a Lua script", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Selects a script in the Lua Editor and scrolls to a line, to show it to the user. Changes no data.")]
    public static Task<string> SelectLuaScript(
        [Description("Binder name from list_lua_files.")] string file,
        [Description("Optional: entry name; default the binder's first script.")] string entry = null,
        [Description("Optional: line to show (1-based).")] int line = 0,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var editor = RequireLuaEditor(RequireProject());
            var script = RequireScript(editor, file, entry);

            if (line > 0)
                editor.ShowLine(script, line);
            else
                editor.SelectScript(script);

            editor.FileList.ScrollToSelection = true;

            return ToJson(new { selected = script.Key, line = line > 0 ? line : (int?)null, note = "Shown in the Lua Editor." });
        }, cancellationToken);
    }
    #endregion

    #region Undo
    /// <summary>
    /// Undoes the last edit of a script (the named one, else the one selected in the Lua Editor). Called by undo.
    /// </summary>
    public static string Undo(ProjectEntry project, string script)
    {
        var editor = RequireLuaEditor(project);
        editor.ScriptView.CommitPending();

        LuaScript target;

        if (string.IsNullOrWhiteSpace(script))
        {
            target = editor.SelectedScript
                ?? throw Error("No Lua script is selected. Pass the script as 'binder/entry' (e.g. 430000_battle/430000_battle.lua).");
        }
        else
        {
            var parts = script.Trim().Split('/', '|');
            target = RequireScript(editor, parts[0], parts.Length > 1 ? parts[1] : null);
        }

        if (!target.CanUndo)
            throw Error($"There is nothing to undo in {target.Key}.");

        target.Undo();

        return ToJson(new { undone = $"Lua edit of {target.Key}" });
    }
    #endregion

    #region Lookups
    public static LuaEditorScreen RequireLuaEditor(ProjectEntry project)
    {
        var editor = project.Handler?.LuaEditor;

        if (editor == null)
            throw Error("The Lua Editor is not enabled for this project (it supports Lua games such as ER and NR).");

        if (editor.Bank == null)
            throw Error("The Lua scripts are not loaded yet. Try again in a moment.");

        return editor;
    }

    internal static LuaContainer RequireContainer(LuaEditorScreen editor, string file)
    {
        if (string.IsNullOrWhiteSpace(file))
            throw Error("A binder name is required (e.g. 430000_battle). Use list_lua_files to see them.");

        var name = file.Trim();

        // Accept a path or file name too
        name = System.IO.Path.GetFileName(name.Replace('\\', '/'));
        if (name.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase))
            name = name[..^4];
        if (name.EndsWith(".luabnd", StringComparison.OrdinalIgnoreCase))
            name = name[..^7];

        var container = editor.Bank.FindContainer(name)
            ?? throw Error($"Lua binder '{file}' not found. Use list_lua_files to see the names.");

        if (!container.EnsureLoaded())
            throw Error($"{container.Name} could not be read: {container.LoadError ?? "see the Smithbox log"}.");

        return container;
    }

    internal static LuaScript RequireScript(LuaEditorScreen editor, string file, string entry)
    {
        var container = RequireContainer(editor, file);

        if (container.Scripts.Count == 0)
            throw Error($"{container.Name} holds no scripts.");

        if (string.IsNullOrWhiteSpace(entry))
            return container.Scripts[0];

        var wanted = entry.Trim();
        var script = container.Scripts.FirstOrDefault(s => string.Equals(s.EntryName, wanted, StringComparison.OrdinalIgnoreCase))
            ?? container.Scripts.FirstOrDefault(s => string.Equals(System.IO.Path.GetFileNameWithoutExtension(s.EntryName), wanted, StringComparison.OrdinalIgnoreCase));

        return script ?? throw Error($"{container.Name} has no script '{entry}'. Scripts: " +
                                     string.Join(", ", container.Scripts.Select(s => s.EntryName).Take(30)));
    }

    private static string RequireText(LuaScript script)
    {
        return script.Text ?? throw Error($"{script.Key} could not be decompiled: {script.LoadError ?? "see the Smithbox log"}.");
    }

    private static int Count(string text, string find)
    {
        var count = 0;
        for (var i = text.IndexOf(find, StringComparison.Ordinal); i >= 0; i = text.IndexOf(find, i + find.Length, StringComparison.Ordinal))
            count++;
        return count;
    }

    private static string Commit(LuaEditorScreen editor, LuaScript script, string text, int replaced = 0)
    {
        // The edit box's typing, then ours on top (the box re-syncs from the script's revision)
        editor.ScriptView.CommitPending();

        if (text == script.Text)
            return ToJson(new { changed = false, message = "The script already has this text." });

        script.Commit(text);

        var parse = script.Parse;

        return ToJson(new
        {
            file = script.Container.Name,
            entry = script.EntryName,
            changed = true,
            replaced = replaced > 0 ? replaced : (int?)null,
            syntaxProblems = parse == null || parse.IsValid
                ? null
                : parse.Problems.Select(p => $"line {p.Line}, column {p.Column}: {p.Message}").ToList(),
            saveProblem = script.SaveProblem()
        });
    }
    #endregion
}
