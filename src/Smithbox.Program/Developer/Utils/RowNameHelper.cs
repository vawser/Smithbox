using StudioCore.Editors.ParamEditor;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace StudioCore.Application;

public static class RowNameHelper
{
    public static void TranslateFromCsvToJson()
    {
        // A folder of param CSV exports (ID, name) in, row name JSON out
        var csvSrc = DeveloperFolders.Pick("DEV_Folder_Row_Name_Csv_Source");
        if (csvSrc == null)
            return;

        var outputFolder = DeveloperFolders.Pick("DEV_Folder_Row_Name_Output");
        if (outputFolder == null)
            return;

        foreach(var file in Directory.EnumerateFiles(csvSrc))
        {
            var filename = Path.GetFileNameWithoutExtension(file);

            var newRowNameEntry = new RowNameParam
            {
                Name = filename
            };

            try
            {
                var filestring = File.ReadAllText(file);

                var entries = filestring.Split("\n");

                for(int i = 1; i < entries.Length; i++)
                {
                    var curEntry = entries[i];

                    var parts = curEntry.Split(CFG.Current.ParamEditor.Param_Import_Delimiter);
                    if (parts.Length > 1)
                    {
                        var id = parts[0];
                        var name = parts[1];

                        var newRowName = new RowNameEntry()
                        {
                            ID = int.Parse(id),
                            Entries = new()
                            {
                                name.Replace("\"", "").Trim()
                            }
                        };

                        newRowNameEntry.Entries.Add(newRowName);
                    }
                }

                // Write out row name json
                var options = new JsonSerializerOptions
                {
                    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                    WriteIndented = true,
                    IncludeFields = true
                };
                var json = JsonSerializer.Serialize(newRowNameEntry, typeof(RowNameParam), options);

                File.WriteAllText(Path.Combine(outputFolder, $"{filename}.json"), json);
            }
            catch (Exception e)
            {
                Smithbox.LogError(typeof(RowNameHelper), LOC.Get("DEV_Tool_Failed", "Row name export", e.Message), e);
            }
        }
    }
}
