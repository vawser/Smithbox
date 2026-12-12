using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace StudioCore.Application;

// CFG but before anything has occured.
public class Startup
{
    public static Startup Current { get; set; }
    public static Startup Default { get; } = new();

    #region Parameters

    public bool SetProgramLanguage = false;

    public string Program_Language = "English";

    public bool System_Enable_Soapstone_Server = true;

    #endregion

    #region Load / Save

    public static void Setup()
    {
        Current = new Startup();
    }

    public static void Load()
    {
        var startupDir = ProjectUtils.GetConfigurationFolder();
        var startupFile = Path.Combine(startupDir, "Startup.json");

        if (!File.Exists(startupFile))
        {
            Current = new Startup();
            TrySave();
        }
        else
        {
            try
            {
                var filestring = File.ReadAllText(startupFile);
                Current = JsonSerializer.Deserialize(filestring, ProjectJsonSerializerContext.Default.Startup);

                // A file holding just "null" deserializes without an error
                if (Current == null)
                {
                    throw new JsonException("Startup.json deserialized to null.");
                }
            }
            catch (Exception)
            {
                //Smithbox.LogError<Startup>("Startup configuration failed to load, default configuration has been restored.", e);

                // There is no logger yet, so it can't say so, but the unreadable file is kept as .bak before the
                // defaults are saved over it (as CFG does with ConfigFiles.KeepUnreadable)
                try
                {
                    File.Copy(startupFile, startupFile + ".bak", true);
                }
                catch
                {
                    // The defaults are still used; only the copy is missing
                }

                Current = new Startup();
                TrySave();
            }
        }
    }

    /// <summary>
    /// Saves without throwing. This runs before there is a logger or window, and the defaults are already in
    /// memory, so a folder that can't be written to shouldn't stop Smithbox from starting.
    /// </summary>
    public static void TrySave()
    {
        try
        {
            Save();
        }
        catch (Exception)
        {
            // Runs before there is a logger or window; the defaults are already in memory, so Smithbox still starts
        }
    }
    public static void Save()
    {
        var startupDir = ProjectUtils.GetConfigurationFolder();
        var startupFile = Path.Combine(startupDir, "Startup.json");

        if (!Directory.Exists(startupDir))
        {
            Directory.CreateDirectory(startupDir);
        }

        var json = JsonSerializer.Serialize(Current, ProjectJsonSerializerContext.Default.Startup);

        StudioCore.Application.ConfigFiles.Write(startupFile, json);
    }

    #endregion
}
