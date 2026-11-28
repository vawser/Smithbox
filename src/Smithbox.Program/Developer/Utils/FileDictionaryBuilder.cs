using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace StudioCore.Application;

public static class FileDictionaryBuilder
{
    public static void BuildFileDictionary()
    {
        // The game's root folder, holding its files unpacked
        var baseDir = DeveloperFolders.Pick("DEV_Folder_File_Dictionary_Source");
        if (baseDir == null)
            return;

        var fileDictionary = new FileDictionary { Entries = new() };

        foreach (var filePath in Directory.EnumerateFiles(baseDir, "*", SearchOption.AllDirectories))
        {
            var dir = Path.GetDirectoryName(filePath);
            var normalizedDir = NormalizePath(dir);

            var relativePath = "/" + Path.GetRelativePath(baseDir, filePath).Replace('\\', '/');
            var relativeFolder = Path.GetDirectoryName(relativePath).Replace('\\', '/');

            var ext = Path.GetExtension(filePath).TrimStart('.').ToLowerInvariant();
            var fileName = Path.GetFileNameWithoutExtension(filePath);

            if (ext == "dcx")
            {
                var prevExt = Path.GetExtension(fileName);
                if (!string.IsNullOrEmpty(prevExt))
                {
                    ext = prevExt.TrimStart('.').ToLowerInvariant();
                    fileName = Path.GetFileNameWithoutExtension(fileName);
                }
            }

            fileDictionary.Entries.Add(new FileDictionaryEntry
            {
                Archive = "",
                Path = relativePath,
                Folder = Path.GetDirectoryName(relativePath)?.Replace('\\', '/'),
                Filename = fileName,
                Extension = ext
            });
        }

        // Write out file dictionary
        var options = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true,
            IncludeFields = true
        };
        var json = JsonSerializer.Serialize(fileDictionary, typeof(FileDictionary), options);

        var outputDir = DeveloperFolders.Pick("DEV_Folder_File_Dictionary_Output");
        if (outputDir == null)
            return;

        File.WriteAllText(Path.Combine(outputDir, "new_dict.json"), json);
    }

    public static string NormalizePath(string path)
    {
        return string.IsNullOrWhiteSpace(path)
            ? null
            : path.Trim().Replace('\\', '/'); // normalize separators and trim
    }
}
