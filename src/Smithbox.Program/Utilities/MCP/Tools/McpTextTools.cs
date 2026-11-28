using ModelContextProtocol.Server;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.TextEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// MCP tools for the Text Editor (FMG files). Edits use the Text Editor's own actions on its active view, so they
/// can be undone and mark the file modified.
/// </summary>
[McpServerToolType]
public static class McpTextTools
{
    private const int MaxEntriesPerCall = 500;

    #region Read
    [McpServerTool(Name = "list_text_files", Title = "List text files", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the project's text files (each holds several FMGs), with their language and whether they have " +
                 "unsaved changes. Paths are what the other text tools take.")]
    public static Task<string> ListTextFiles(
        [Description("Optional: only files of this language (e.g. English, or the folder name like engus).")] string language = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            RequireTextEditor(project);
            var bank = GetTextBank(project);

            var files = bank.Containers
                .Where(e => e.Value != null)
                .Where(e => string.IsNullOrWhiteSpace(language)
                    || Language(e.Value).Contains(language.Trim(), StringComparison.OrdinalIgnoreCase)
                    || (e.Key.Path ?? "").Contains(language.Trim(), StringComparison.OrdinalIgnoreCase))
                .OrderBy(e => e.Key.Path)
                .Select(e => new
                {
                    path = e.Key.Path,
                    language = Language(e.Value),
                    fmgs = e.Value.FmgWrappers?.Count ?? 0,
                    modified = e.Value.IsDirty()
                })
                .ToList();

            return ToJson(new { count = files.Count, files });
        }, cancellationToken);
    }

    [McpServerTool(Name = "list_fmgs", Title = "List FMGs in a text file", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the FMGs (text tables such as item names or descriptions) in a text file: ID, name and entry count.")]
    public static Task<string> ListFmgs(
        [Description("Text file path from list_text_files, or its file name when only one language has it.")] string file,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            RequireTextEditor(project);
            var (entry, container) = RequireTextFile(GetTextBank(project), file);

            var fmgs = (container.FmgWrappers ?? new List<TextFmgWrapper>())
                .Where(w => w.File != null)
                .OrderBy(w => w.ID)
                .Select(w => new { id = w.ID, name = w.Name, entries = w.File.Entries.Count, modified = w.IsDirty })
                .ToList();

            return ToJson(new { path = entry.Path, language = Language(container), fmgs });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_text", Title = "Get text entries", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Text entries of an FMG, by ID. With no IDs, lists the entries a page at a time.")]
    public static Task<string> GetText(
        [Description("Text file path from list_text_files.")] string file,
        [Description("FMG ID or name from list_fmgs.")] string fmg,
        [Description("Optional: entry IDs. Missing IDs come back with found = false.")] int[] ids = null,
        [Description("Without ids: entries to skip. Default 0.")] int offset = 0,
        [Description("Without ids: entries to return, at most 500. Default 100.")] int limit = 100,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            RequireTextEditor(project);
            var (entry, container) = RequireTextFile(GetTextBank(project), file);
            var wrapper = RequireFmg(container, fmg);
            var entries = wrapper.File.Entries;

            if (ids != null && ids.Length > 0)
            {
                var byId = ids.Take(MaxEntriesPerCall).Select(id =>
                {
                    var e = entries.FirstOrDefault(x => x.ID == id);
                    return (object)(e == null ? new { id, found = false, text = (string)null } : new { id, found = true, text = e.Text });
                }).ToList();

                return ToJson(new { path = entry.Path, fmg = wrapper.Name, entries = byId });
            }

            var page = entries.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, MaxEntriesPerCall))
                .Select(e => new { id = e.ID, text = e.Text })
                .ToList();

            return ToJson(new { path = entry.Path, fmg = wrapper.Name, total = entries.Count, offset = Math.Max(0, offset), entries = page });
        }, cancellationToken);
    }

    [McpServerTool(Name = "search_text", Title = "Search text", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Finds text entries containing a string (ignoring case), across files and FMGs, or within one.")]
    public static Task<string> SearchText(
        [Description("Text to look for.")] string query,
        [Description("Optional: only files of this language (e.g. English or engus). Recommended, as each language repeats the same entries.")] string language = null,
        [Description("Optional: only this text file.")] string file = null,
        [Description("Optional: only this FMG (ID or name); needs file.")] string fmg = null,
        [Description("Results to return, at most 500. Default 50.")] int limit = 50,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            if (string.IsNullOrEmpty(query))
                throw Error("query is required.");

            var project = RequireProject();
            RequireTextEditor(project);
            var bank = GetTextBank(project);

            IEnumerable<KeyValuePair<FileDictionaryEntry, TextContainerWrapper>> files;

            if (!string.IsNullOrWhiteSpace(file))
                files = new[] { RequireTextFile(bank, file) };
            else
                files = bank.Containers.Where(e => e.Value != null).OrderBy(e => e.Key.Path);

            if (!string.IsNullOrWhiteSpace(language))
                files = files.Where(e => Language(e.Value).Contains(language.Trim(), StringComparison.OrdinalIgnoreCase)
                    || (e.Key.Path ?? "").Contains(language.Trim(), StringComparison.OrdinalIgnoreCase));

            var max = Math.Clamp(limit, 1, MaxEntriesPerCall);
            var results = new List<object>();
            var total = 0;

            foreach (var (entry, container) in files)
            {
                IEnumerable<TextFmgWrapper> fmgs = !string.IsNullOrWhiteSpace(fmg)
                    ? new[] { RequireFmg(container, fmg) }
                    : (container.FmgWrappers ?? new List<TextFmgWrapper>()).Where(w => w.File != null);

                foreach (var w in fmgs)
                {
                    foreach (var e in w.File.Entries)
                    {
                        if (e.Text == null || !e.Text.Contains(query, StringComparison.OrdinalIgnoreCase))
                            continue;

                        total++;
                        if (results.Count < max)
                            results.Add(new { path = entry.Path, fmg = w.Name, fmgId = w.ID, id = e.ID, text = e.Text });
                    }
                }
            }

            return ToJson(new { total, returned = results.Count, results });
        }, cancellationToken);
    }
    #endregion

    #region Write
    [McpServerTool(Name = "set_text", Title = "Set a text entry", Destructive = true, Idempotent = true, OpenWorld = false)]
    [Description("Sets the text of an FMG entry, or adds the entry when the ID doesn't exist (as one undoable edit). " +
                 "Line breaks are ordinary newline characters.")]
    public static Task<string> SetText(
        [Description("Text file path from list_text_files.")] string file,
        [Description("FMG ID or name from list_fmgs.")] string fmg,
        [Description("Entry ID.")] int id,
        [Description("The new text.")] string text,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            RequireEditsAllowed();
            var project = RequireProject();
            var editor = RequireTextEditor(project);
            var view = editor.ViewHandler.ActiveView;
            var (entry, container) = RequireTextFile(GetTextBank(project), file);
            var wrapper = RequireFmg(container, fmg);

            text ??= "";

            var existing = wrapper.File.Entries.FirstOrDefault(e => e.ID == id);

            if (existing != null)
            {
                if (existing.Text == text)
                    return ToJson(new { changed = false, message = "The entry already has this text." });

                var old = existing.Text;
                view.ActionManager.ExecuteAction(new ChangeFmgEntryText(view, container, existing, text));

                return ToJson(new { changed = true, added = false, path = entry.Path, fmg = wrapper.Name, id, from = old, to = text });
            }

            var newEntry = new FMG.Entry(wrapper.File, id, text);
            view.ActionManager.ExecuteAction(new AddFmgEntry(view, container, newEntry, newEntry, id));

            return ToJson(new { changed = true, added = true, path = entry.Path, fmg = wrapper.Name, id, to = text });
        }, cancellationToken);
    }
    #endregion
}
