using Andre.Formats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StudioCore.Editors.ParamEditor;


public static class RowNameHelper
{
    #region Row Name Import
    public static async void ImportRowNames(ProjectEntry project, ParamBank bank, string language, string filepath = "")
    {
        bool rowNamesImported;

        // async void: an exception after the await would end the program without the crash save
        try
        {
            rowNamesImported = await ImportRowNamesTask(project, bank, language, filepath, "");
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Imported_Names_FAIL"), e);
            return;
        }

        if (rowNamesImported)
        {
            Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Imported_Names_PASS"));
        }
        else
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Imported_Names_FAIL"));
        }
    }


    public static async void ImportRowNamesForParam(ProjectEntry project, ParamBank bank, string language, string targetParam = "", string filepath = "")
    {
        bool rowNamesImported;

        // async void: an exception after the await would end the program without the crash save
        try
        {
            rowNamesImported = await ImportRowNamesTask(project, bank, language, filepath, targetParam);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Imported_Specific_Names_FAIL", targetParam), e);
            return;
        }

        if (rowNamesImported)
        {
            Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Imported_Specific_Names_PASS", targetParam));
        }
        else
        {
            Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Imported_Specific_Names_FAIL", targetParam));
        }
    }

    public static async Task<bool> ImportRowNamesTask(ProjectEntry project, ParamBank bank, string language, string filepath = "", string targetParam = "")
    {
        await Task.Yield();

        RowNameStore store = new RowNameStore();
        store.Params = new();

        if (language == "External")
        {
            // For user-explicit imports
            if (!Directory.Exists(filepath))
            {
                Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Failed_To_Find_Row_Name_Dir", filepath));
                return false;
            }

            await ReadRowNameDirectory(filepath, store, targetParam);
        }
        else
        {
            var resolver = LocalizedAssets.CreateForProjectPath(project.Descriptor.ProjectPath);
            var game = ProjectUtils.GetGameDirectory(project.Descriptor.ProjectType);
            var current = $"PARAM/{game}/Param Row Names/{language}";
            var english = $"PARAM/{game}/Param Row Names/{LocalizedAssetResolver.EnglishFolder}";
            var directories = resolver.GetCandidates(current, current, english, english);

            // Low priority first: base English → project English → base language → project language
            var existing = LocalizedAssetResolver.MergeOrder(directories)
                .Where(c => Directory.Exists(c.Path))
                .ToList();

            if (existing.Count == 0)
            {
                Smithbox.LogError(typeof(RowNameHelper),
                    LOC.Get("PARAM_RowNames_Failed_To_Find_Row_Name_Dir", Path.Combine(AppContext.BaseDirectory, "Assets", current)));
                return false;
            }

            foreach (var directory in existing)
                await ReadRowNameDirectory(directory.Path, store, targetParam);
        }

        if (store == null)
            return false;

        if (store.Params == null)
            return false;

        var storeDict = store.Params.ToDictionary(e => e.Name);

        foreach (KeyValuePair<string, Param> p in bank.Params)
        {
            if (!storeDict.ContainsKey(p.Key))
                continue;

            if (targetParam != "")
            {
                if (p.Key != targetParam)
                    continue;
            }

            SetParamNames(p.Value, storeDict[p.Key]);
        }

        return true;
    }

    private static async Task ReadRowNameDirectory(string sourceDirectory, RowNameStore store, string targetParam)
    {
        if (targetParam != "")
        {
            var sourceFile = Path.Combine(sourceDirectory, $"{targetParam}.json");

            if (File.Exists(sourceFile))
            {
                try
                {
                    var filestring = await File.ReadAllTextAsync(sourceFile);
                    var item = JsonSerializer.Deserialize(filestring, ParamEditorJsonSerializerContext.Default.RowNameParam);

                    if (item != null)
                        LocalizedDataMerge.MergeRowNameParams(store.Params, new[] { item });
                }
                catch (Exception e)
                {
                    Smithbox.LogError(typeof(RowNameHelper),
                        LOC.Get("PARAM_RowNames_Failed_to_Load_Row_Name_Import", sourceFile), e);
                }
            }

            return;
        }

        foreach (var file in Directory.EnumerateFiles(sourceDirectory, "*.json"))
        {
            try
            {
                var filestring = await File.ReadAllTextAsync(file);
                var item = JsonSerializer.Deserialize(filestring, ParamEditorJsonSerializerContext.Default.RowNameParam);

                if (item != null)
                    LocalizedDataMerge.MergeRowNameParams(store.Params, new[] { item });
            }
            catch (Exception e)
            {
                Smithbox.LogError(typeof(RowNameHelper),
                    LOC.Get("PARAM_RowNames_Failed_to_Load_Row_Name_Import", file), e);
            }
        }
    }

    private static void SetParamNames(Param param, RowNameParam rowNames, bool markDirty = true)
    {
        if (rowNames == null)
            return;

        var nameEntriesByID = new Dictionary<int, RowNameEntry>();
        foreach (var entry in rowNames.Entries)
        {
            if (!nameEntriesByID.ContainsKey(entry.ID))
            {
                nameEntriesByID.Add(entry.ID, entry);
            }
        }
        var idCounts = new Dictionary<int, int>();

        foreach (var row in param.Rows)
        {
            if (!idCounts.TryGetValue(row.ID, out int index))
                index = 0;

            idCounts[row.ID] = index + 1;

            if (nameEntriesByID.TryGetValue(row.ID, out var nameEntry))
            {
                if (nameEntry.Entries != null)
                {
                    if (index < nameEntry.Entries.Count)
                    {
                        if (CFG.Current.ParamEditor.Param_RowNameImport_ReplaceEmptyNamesOnly)
                        {
                            if (row.Name == null || row.Name == "")
                            {
                                SetRowName(row, nameEntry.Entries[index], markDirty);
                            }
                        }
                        else
                        {
                            SetRowName(row, nameEntry.Entries[index], markDirty);
                        }
                    }
                }
            }
        }
    }

    private static void SetParamNamesLegacy(Param param, RowNameParamLegacy rowNames, bool markDirty = true)
    {
        var rowsByID = param.Rows.ToLookup(e => e.ID);
        var rowNamesByID = rowNames.Entries.ToLookup(e => e.ID);

        foreach (var entry in rowsByID)
        {
            foreach (var (row, nameEntry) in entry.Zip(rowNamesByID[entry.Key]))
            {
                if (CFG.Current.ParamEditor.Param_RowNameImport_ReplaceEmptyNamesOnly)
                {
                    if (row.Name == null || row.Name == "")
                    {
                        SetRowName(row, nameEntry.Name, markDirty);
                    }
                }
                else
                {
                    SetRowName(row, nameEntry.Name, markDirty);
                }
            }
        }
    }

    /// <summary>
    /// Set the row name, marking the param as modified if the name changed.
    /// <paramref name="markDirty"/> is false when restoring stripped row names on load: the names were only
    /// removed from the files on disk, so putting them back is not an edit (the next save strips them again).
    /// </summary>
    private static void SetRowName(Param.Row row, string name, bool markDirty = true)
    {
        if (row.Name == name)
            return;

        row.Name = name;

        if (markDirty)
        {
            ParamDirtyTracker.MarkDirty(row);
        }
    }

    #endregion

    #region Row Name Export
    public static async void ExportRowNames(ProjectEntry project, ParamRowNameExportType exportType, string filepath, string paramName = "")
    {
        var exportDir = Path.Combine(filepath, "Row Name Export");

        bool rowNamesExported;

        // async void: an exception after the await would end the program without the crash save, and one
        // before it (a folder that can't be created) would end it from the menu click
        try
        {
            if (!Directory.Exists(exportDir))
            {
                Directory.CreateDirectory(exportDir);
            }

            rowNamesExported = await ExportRowNamesTask(project, exportDir, exportType, filepath, paramName);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Exported_Names_FAIL", exportDir), e);
            return;
        }


        if (rowNamesExported)
        {
            Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Exported_Names_PASS", exportDir));
        }
        else
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Log_Exported_Names_FAIL", exportDir));
        }
    }

    public static async Task<bool> ExportRowNamesTask(ProjectEntry project, string exportDir, ParamRowNameExportType exportType, string filepath, string paramName = "")
    {
        await Task.Yield();

        var store = new RowNameStore();
        store.Params = new();

        foreach (KeyValuePair<string, Param> p in project.Handler.ParamData.PrimaryBank.Params)
        {
            if (paramName != "")
            {
                if (p.Key != paramName)
                    continue;
            }

            var paramEntry = new RowNameParam();
            paramEntry.Name = p.Key;
            paramEntry.Entries = new();

            var groupedRows = p.Value.Rows
                .GroupBy(r => r.ID)
                .ToDictionary(g => g.Key, g => g.Select(r => r.Name ?? "").ToList());

            paramEntry.Entries = groupedRows.Select(kvp => new RowNameEntry
            {
                ID = kvp.Key,
                Entries = kvp.Value
            }).ToList();

            // JSON
            if (exportType is ParamRowNameExportType.JSON)
            {
                var fullPath = Path.Combine(exportDir, $"{p.Key}.json");

                var options = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    WriteIndented = true,
                    IncludeFields = true
                };
                var json = JsonSerializer.Serialize(paramEntry, typeof(RowNameParam), options);

                await File.WriteAllTextAsync(fullPath, json);

                Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Exported_Names", fullPath));
            }

            if (exportType is ParamRowNameExportType.Text)
            {
                store.Params.Add(paramEntry);
            }
        }

        // Text
        if (exportType is ParamRowNameExportType.Text)
        {
            var textOuput = "";

            foreach (var entry in store.Params)
            {
                textOuput = "";

                var fullPath = Path.Combine(exportDir, $"{entry.Name}.txt");

                if (paramName != "")
                {
                    if (entry.Name != paramName)
                        continue;
                }
                textOuput = $"{textOuput}\n##{entry.Name}";

                foreach (var row in entry.Entries)
                {
                    textOuput = $"{textOuput}\n{row.ID};";

                    foreach (var indexRow in row.Entries)
                    {
                        textOuput = $"{textOuput};{indexRow}";
                    }
                }

                await File.WriteAllTextAsync(fullPath, textOuput);
            }
        }

        return true;
    }

    #endregion

    #region Row Name Strip / Restore
    /// <summary>
    /// Strips the bank's row names for a save, and puts them back when the returned scope is disposed.
    /// <para>
    /// The names are written to the "Stripped Row Names" folder first (the load-time restore reads them from there),
    /// and only then cleared, so a failure writing them leaves every name in place. The restore uses the names kept
    /// in memory, not the files, so it can't fail on IO and runs even when the save throws or returns early.
    /// </para>
    /// </summary>
    public static IDisposable BeginRowNameStrip(ProjectEntry project, ParamBank bank)
    {
        WriteStrippedRowNames(project, bank);

        return new RowNameStripScope(bank);
    }

    /// <summary>
    /// Keeps each row's name while the names are stripped, and restores them on dispose
    /// </summary>
    private sealed class RowNameStripScope : IDisposable
    {
        private readonly List<(Param.Row Row, string Name)> _names = new();
        private bool _disposed;

        public RowNameStripScope(ParamBank bank)
        {
            foreach (var param in bank.Params.Values)
            {
                foreach (var row in param.Rows)
                {
                    _names.Add((row, row.Name));
                    row.Name = "";
                }
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            foreach (var (row, name) in _names)
            {
                // Field edits (renames included) are allowed while a save runs. A row renamed during the save
                // keeps its new name, rather than being overwritten with the one from before the save.
                if (row.Name == "")
                {
                    row.Name = name;
                }
            }
        }
    }

    /// <summary>
    /// Writes each param's row names to the "Stripped Row Names" folder, for the load-time restore
    /// </summary>
    private static void WriteStrippedRowNames(ProjectEntry project, ParamBank bank)
    {
        var exportDir = Path.Combine(ProjectUtils.GetLocalProjectFolder(project), "Stripped Row Names");

        if (!Directory.Exists(exportDir))
        {
            Directory.CreateDirectory(exportDir);
        }

        foreach (KeyValuePair<string, Param> p in bank.Params)
        {
            var paramEntry = new RowNameParam();
            paramEntry.Name = p.Key;
            paramEntry.Entries = new();

            var groupedRows = p.Value.Rows
                .GroupBy(r => r.ID)
                .ToDictionary(g => g.Key, g => g.Select(r => r.Name ?? "").ToList());

            paramEntry.Entries = groupedRows.Select(kvp => new RowNameEntry
            {
                ID = kvp.Key,
                Entries = kvp.Value
            }).ToList();

            var fullPath = Path.Combine(exportDir, $"{p.Key}.json");

            var options = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = true,
                IncludeFields = true
            };
            var json = JsonSerializer.Serialize(paramEntry, typeof(RowNameParam), options);

            File.WriteAllText(fullPath, json);
        }
    }

    public static void RowNameRestore(ProjectEntry project)
    {
        RowNameStore store = new();
        store.Params = new();

        var importDir = Path.Combine(ProjectUtils.GetLocalProjectFolder(project), "Stripped Row Names");

        // Fallback to pre 2.0.6 method if the Stripped Row Names folder doesn't exist
        if (!Directory.Exists(importDir))
        {
            var importFile = Path.Combine(ProjectUtils.GetLocalProjectFolder(project), "Stripped Row Names.json");

            if (File.Exists(importFile))
            {
                var filestring = File.ReadAllText(importFile);

                RowNameStoreLegacy legacyStore = JsonSerializer.Deserialize(filestring, ParamEditorJsonSerializerContext.Default.RowNameStoreLegacy);

                if (legacyStore == null)
                {
                    Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Missing_Stripped_Row_Names", importDir));
                }
                else
                {
                    if (legacyStore == null)
                        return;

                    if (legacyStore.Params == null)
                        return;

                    var storeDict = legacyStore.Params.ToDictionary(e => e.Name);

                    foreach (KeyValuePair<string, Param> p in project.Handler.ParamData.PrimaryBank.Params)
                    {
                        if (!storeDict.ContainsKey(p.Key))
                            continue;

                        SetParamNamesLegacy(
                            p.Value,
                            storeDict[p.Key],
                            markDirty: false
                        );
                    }

                    Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Restored_Stripped_Row_Names"));
                }
            }
        }
        else
        {
            foreach (var file in Directory.EnumerateFiles(importDir))
            {
                try
                {
                    var filestring = File.ReadAllText(file);

                    RowNameParam item = JsonSerializer.Deserialize(filestring, ParamEditorJsonSerializerContext.Default.RowNameParam);

                    if (item != null)
                    {
                        store.Params.Add(item);
                    }
                }
                catch (Exception e)
                {
                    Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Failed_Stripped_Row_Names_Load", file), e);
                }
            }

            if (store == null)
                return;

            if (store.Params == null)
                return;

            var storeDict = store.Params.ToDictionary(e => e.Name);

            foreach (KeyValuePair<string, Param> p in project.Handler.ParamData.PrimaryBank.Params)
            {
                if (!storeDict.ContainsKey(p.Key))
                    continue;

                SetParamNames(
                    p.Value,
                    storeDict[p.Key],
                    markDirty: false
                );
            }

            Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Restored_Stripped_Row_Names"));

            var legacyFile = Path.Combine(ProjectUtils.GetLocalProjectFolder(project), "Stripped Row Names.json");
            if (File.Exists(legacyFile))
            {
                File.Delete(legacyFile);
            }
        }
    }

    #endregion

    #region Row Name CSV Import
    public static async void ImportRowNamesForParam_CSV(ProjectEntry project, string filepath = "", string targetParam = "")
    {
        bool rowNamesImported;

        // async void: an exception after the await would end the program without the crash save
        try
        {
            rowNamesImported = await ImportRowNamesTask_CSV(project, filepath, targetParam);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Import_Specific_Row_Names_FAIL", targetParam), e);
            return;
        }

        if (rowNamesImported)
        {
            Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Import_Specific_Row_Names_PASS", targetParam));
        }
        else
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Import_Specific_Row_Names_FAIL", targetParam));
        }
    }

    public static async Task<bool> ImportRowNamesTask_CSV(ProjectEntry project, string filepath = "", string targetParam = "")
    {
        await Task.Yield();

        var sourceFilepath = filepath;

        if (!File.Exists(sourceFilepath))
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Failed_Find_Import_Path", sourceFilepath));
            return false;
        }

        try
        {
            var filestring = await File.ReadAllTextAsync(sourceFilepath);

            var entries = filestring.Split("\n");
            var mapping = new Dictionary<int, string>();
            foreach (var entry in entries)
            {
                var parts = entry.Split(CFG.Current.ParamEditor.Param_Import_Delimiter);
                if (parts.Length > 1)
                {
                    var id = parts[0];
                    var name = parts[1];

                    try
                    {
                        var realID = int.Parse(id);

                        mapping.Add(realID, name);
                    }
                    catch
                    {
                        // A line whose ID isn't a number, or repeats one already read, is skipped
                    }
                }
            }

            foreach (KeyValuePair<string, Param> p in project.Handler.ParamData.PrimaryBank.Params)
            {
                if (targetParam != "")
                {
                    if (p.Key != targetParam)
                        continue;
                }

                for (var i = 0; i < p.Value.Rows.Count; i++)
                {
                    foreach (var entry in mapping)
                    {
                        if (entry.Key == p.Value.Rows[i].ID)
                        {
                            SetRowName(p.Value.Rows[i], entry.Value);
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Failed_Load_Import", sourceFilepath), e);
        }

        return true;
    }
    #endregion

    #region Row Name Import (Legacy)
    public static async void ImportRowNamesForParam_Legacy(ProjectEntry project, string folderPath = "", string targetParam = "")
    {
        bool rowNamesImported;

        // async void: an exception after the await would end the program without the crash save
        try
        {
            rowNamesImported = await ImportRowNamesTask_Legacy(project, folderPath, targetParam);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Legacy_Import_Row_Names_FAIL"), e);
            return;
        }

        if (rowNamesImported)
        {
            Smithbox.Log(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Legacy_Import_Row_Names_PASS"));
        }
        else
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Legacy_Import_Row_Names_FAIL"));
        }
    }

    public static async Task<bool> ImportRowNamesTask_Legacy(ProjectEntry project, string folderPath = "", string targetParam = "")
    {
        await Task.Yield();

        var sourceFolderPath = folderPath;

        if (!Directory.Exists(sourceFolderPath))
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Failed_Find_Import_Path", sourceFolderPath));
            return false;
        }

        try
        {
            foreach (var file in Directory.EnumerateFiles(sourceFolderPath))
            {
                var filename = Path.GetFileNameWithoutExtension(file);

                if (targetParam != "")
                {
                    if (targetParam != filename)
                        continue;
                }

                if (project.Handler.ParamData.PrimaryBank.Params.ContainsKey(filename))
                {
                    var param = project.Handler.ParamData.PrimaryBank.Params[filename];

                    var lines = await File.ReadAllLinesAsync(file);
                    Dictionary<int, string> nameDict = lines
                        .Select((value, index) => new { index, value })
                        .ToDictionary(x => x.index, x => x.value);

                    for (int i = 0; i < param.Rows.Count; i++)
                    {
                        var curRow = param.Rows[i];

                        if (nameDict.ContainsKey(i))
                        {
                            var name = nameDict[i];

                            Match match = Regex.Match(name, @"^\d+\s*(.*)$");
                            if (match.Success)
                            {
                                string nonNumericPart = match.Groups[1].Value;
                                SetRowName(curRow, nonNumericPart);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(RowNameHelper), LOC.Get("PARAM_RowNames_Failed_Load_Import", sourceFolderPath), e);
        }

        return true;
    }
    #endregion

}
