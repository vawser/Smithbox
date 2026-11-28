using StudioCore.Utilities;
using System.Collections.Generic;
using System.IO;

namespace StudioCore.Application;

/// <summary>
/// Folders for the developer tools, picked by the user instead of hard-coded. The first time a tool needs a folder in
/// a session it asks with the folder dialog, then keeps the answer, so a tool that writes many files (or runs per
/// model) asks once. The folder dialog shows no title, so what is being asked for is logged first.
/// </summary>
public static class DeveloperFolders
{
    private static readonly Dictionary<string, string> Chosen = new();

    /// <summary>
    /// The folder for a purpose: the one picked earlier this session, else a new pick. Null when the dialog is
    /// cancelled; the caller then does nothing.
    /// </summary>
    /// <param name="purposeLocKey">Localization key describing the folder, also the key it is remembered by</param>
    public static string Pick(string purposeLocKey)
    {
        if (Chosen.TryGetValue(purposeLocKey, out var chosen) && Directory.Exists(chosen))
            return chosen;

        var purpose = LOC.Get(purposeLocKey);
        Smithbox.Log(typeof(DeveloperFolders), LOC.Get("DEV_Folder_Pick_Log", purpose));

        if (!PlatformUtils.Instance.OpenFolderDialog(purpose, out var path) || string.IsNullOrWhiteSpace(path))
        {
            Smithbox.Log(typeof(DeveloperFolders), LOC.Get("DEV_Folder_Pick_Cancelled", purpose));
            return null;
        }

        Chosen[purposeLocKey] = path;
        return path;
    }
}
