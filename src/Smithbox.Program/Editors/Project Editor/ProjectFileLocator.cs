#nullable enable
using DotNext;
using DotNext.Collections.Generic;
using SoulsFormats;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;

namespace StudioCore.Application;

public class ProjectFileLocator : IDisposable
{
    public ProjectEntry Project;

    public FileDictionary FileDictionary = new();

    /// <summary>
    /// The base dictionary's entries marked "Validated": false, which <see cref="FileDictionary"/> leaves out. Some are
    /// files the game doesn't have (AC6's 228 extra banks), but some exist: every ER sd/sd_dlc02 entry is marked
    /// false. An editor that wants them checks each against the VFS (the Sound Editor does).
    /// </summary>
    public FileDictionary UnvalidatedFileDictionary = new();

    public FileDictionary MapFiles = new();
    public FileDictionary MapPieceFiles = new();
    public FileDictionary ChrFiles = new();
    public FileDictionary AssetFiles = new();
    public FileDictionary PartFiles = new();
    public FileDictionary CollisionFiles = new();
    public FileDictionary LightFiles = new();
    public FileDictionary DS2_LightFiles = new();
    public FileDictionary NavmeshFiles = new();

    /// <summary>
    /// The nav volumes for flying movement (AC6)
    /// </summary>
    public FileDictionary NavVolumeFiles = new();

    /// <summary>
    /// The mission area limits (AC6)
    /// </summary>
    public FileDictionary MapLimitFiles = new();
    public FileDictionary MultiPlayerWallFiles = new();

    /// <summary>
    /// The fog volume banks of the maps (AC6, ER, NR)
    /// </summary>
    public FileDictionary FogVolumeFiles = new();

    /// <summary>
    /// The irradiance volume infos of the maps, one ivinfobnd per quality level (AC6, ER, NR)
    /// </summary>
    public FileDictionary IrradianceVolumeFiles = new();

    /// <summary>
    /// The envmap textures of the maps, which hold the irradiance volumes and reflection cubemaps (AC6, ER, NR)
    /// </summary>
    public FileDictionary EnvMapTextureFiles = new();

    public FileDictionary BreakFiles = new();
    public FileDictionary AutoInvadeFiles = new();
    public FileDictionary LightAtlasFiles = new();
    public FileDictionary LightProbeFiles = new();

    public FileDictionary EntryFileListFiles = new();
    public FileDictionary LoadListFiles = new();

    /// <summary>
    /// The parts token ID lists of the maps (AC6)
    /// </summary>
    public FileDictionary PartsTokenIdListFiles = new();
    public FileDictionary AiThreadInfoFiles = new();

    public FileDictionary GparamFiles = new();

    // FX Editor: effect binders (/sfx/*.ffxbnd)
    public FileDictionary SfxFiles = new();
    public FileDictionary TextFiles = new();

    public FileDictionary MTD_Files = new();
    public FileDictionary MATBIN_Files = new();

    public FileDictionary TextureFiles = new();
    public FileDictionary TexturePackedFiles = new();
    public FileDictionary ShoeboxFiles = new();

    /// <summary>Scaleform movies of the menus (/menu/*.gfx), for the Texture Viewer's GFx mode.</summary>
    public FileDictionary MovieFiles = new();

    public FileDictionary TimeActFiles = new();

    public FileDictionary HavokAnimationFiles = new();
    public FileDictionary HavokBehaviorFiles = new();
    public FileDictionary HavokCharacterFiles = new();
    public FileDictionary HavokCollisionFiles = new();
    public FileDictionary HavokCutsceneFiles = new();
    public FileDictionary HavokNavmeshFiles = new();
    public FileDictionary HavokRumbleFiles = new();
    public FileDictionary HavokPartFiles = new();
    public FileDictionary HavokAssetFiles = new();

    public FileDictionary HavokScriptFiles = new();

    public ProjectFileLocator(ProjectEntry project)
    {
        Project = project;
    }

    #region Init
    public async Task Initialize(Action<ProjectLoadProgress>? reportProgress, bool silent = false)
    {
        var projectLocalFolder = Path.Combine(Project.Descriptor.ProjectPath, ".smithbox");

        if (!Directory.Exists(projectLocalFolder))
        {
            Directory.CreateDirectory(projectLocalFolder);
        }

        var folder = Path.Join(AppContext.BaseDirectory, "Assets", "File Dictionaries");
        // The game's file dictionary JSON, or none
        var file = Project.Profile.FileDictionaryName ?? "";

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Locator_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Locator_Compile_Root_Dir"),
                Percent = 0.25f
            });
        }

        var filepath = Path.Join(folder, file);

        var jsonFileDictionary = new FileDictionary();

        if (File.Exists(filepath))
        {
            try
            {
                var filestring = await File.ReadAllTextAsync(filepath);

                try
                {
                    jsonFileDictionary = JsonSerializer.Deserialize(filestring, ProjectJsonSerializerContext.Default.FileDictionary)
                        ?? new FileDictionary(); // a file holding "null" would otherwise fail the project load below
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this, LOC.Get("PROJECT_Setup_File_Directory_Derserialize_FAIL", filepath), e);
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("PROJECT_Setup_File_Directory_Read_FAIL", filepath), e);
            }
        }

        if (Project.Descriptor.ProjectType is ProjectType.DS1)
        {
            UseUnpackedDs1Names(jsonFileDictionary);
        }

        var baseDictionary = new FileDictionary();
        var unvalidated = new FileDictionary();
        // Add only validated entries
        foreach(var entry in jsonFileDictionary.Entries)
        {
            if(entry.Validated)
            {
                baseDictionary.Entries.Add(entry);
            }
            else
            {
                unvalidated.Entries.Add(entry);
            }
        }
        UnvalidatedFileDictionary = unvalidated;

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Locator_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Locator_Compile_Project_Dir"),
                Percent = 0.3f
            });
        }

        if (CFG.Current.Project.Project_Scan_Directory_For_Additions)
        {
            var projectFileDictionary = BuildProjectFileDictionary(
                Project.Descriptor.ProjectPath,
                baseDictionary, Project.Descriptor.ProjectType);

            FileDictionary = MergeFileDictionaries(baseDictionary, projectFileDictionary);
        }
        else
        {
            FileDictionary = baseDictionary;
        }

        if (Project.Descriptor.ProjectType is ProjectType.DES)
        {
            FileDictionary = RemoveDesUncompressedTwins(FileDictionary);
        }

        if (!silent)
        {
            reportProgress?.Invoke(new()
            {
                PhaseLabel = LOC.Get("PROJECT_Setup_Locator_Init_Project"),
                StepLabel = LOC.Get("PROJECT_Setup_Locator_Compile_Editor_Dir"),
                Percent = 0.35f
            });
        }

        CompileDictionaries();

        return;
    }

    private static readonly string[] ScanExcludedExtensions = [".bak", ".prev", ".temp"];

    private static bool IsExcludedFromScan(string relativePath)
    {
        foreach (var part in relativePath.Split('/', StringSplitOptions.RemoveEmptyEntries).SkipLast(1))
        {
            if (part.StartsWith('.'))
                return true;
        }

        var ext = Path.GetExtension(relativePath);

        return ScanExcludedExtensions.Any(e => e.Equals(ext, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Files in the project folder that FileDictionary doesn't list yet, found with the same rules as the scan at
    /// load (Project_Scan_Directory_For_Additions / Strict Mode). Changes nothing; empty when the scan is turned off.
    /// Used by the File Browser's Refresh to show files saved into the project after it loaded.
    /// </summary>
    public List<FileDictionaryEntry> FindNewProjectFiles(bool ignoreScanSetting = false)
    {
        if (!ignoreScanSetting && !CFG.Current.Project.Project_Scan_Directory_For_Additions)
            return new();

        var current = FileDictionary;

        var scanned = BuildProjectFileDictionary(Project.Descriptor.ProjectPath, current, Project.Descriptor.ProjectType);

        var known = new HashSet<string>(current.Entries.Select(e => e.Path), StringComparer.OrdinalIgnoreCase);

        return scanned.Entries.Where(e => !known.Contains(e.Path)).ToList();
    }

    /// <summary>
    /// Adds the files written into the project folder since it loaded (by a tool that writes files directly, such as
    /// the Map Editor's Port tool) to FileDictionary and rebuilds the per-type lists. Returns how many were added.
    /// Must run on the main thread, as the editors read the lists every frame.
    /// </summary>
    public int RegisterNewProjectFiles()
    {
        var added = FindNewProjectFiles(ignoreScanSetting: true);
        if (added.Count == 0)
            return 0;

        foreach (var entry in added)
        {
            entry.Validated = true;
            FileDictionary.Entries.Add(entry);
        }

        CompileDictionaries();
        return added.Count;
    }

    private FileDictionary BuildProjectFileDictionary(string projectPath, FileDictionary existingDict, ProjectType type)
    {
        var projectFileDictionary = new FileDictionary { Entries = new() };

        if (!Directory.Exists(projectPath))
            return projectFileDictionary;

        var existingPaths = new HashSet<string>(
            existingDict.Entries.Select(e => e.Path),
            StringComparer.OrdinalIgnoreCase);

        var existingFolders = new HashSet<string>(
            existingDict.Entries.Select(e => e.Folder),
            StringComparer.OrdinalIgnoreCase);

        var archiveName = Path.GetFileName(projectPath);

        foreach (var filePath in Directory.EnumerateFiles(projectPath, "*", SearchOption.AllDirectories))
        {
            var dir = Path.GetDirectoryName(filePath);
            var normalizedDir = NormalizePath(dir);

            var relativePath = "/" + Path.GetRelativePath(projectPath, filePath).Replace('\\', '/');
            var relativeFolder = Path.GetDirectoryName(relativePath)!.Replace('\\', '/');

            var add = false;

            // Skip any new base dir files
            if (relativeFolder == "/")
                continue;

            // Skip Smithbox's own files and the save leftovers: dot folders (.smithbox, .backup, .git) and the
            // backup/temporary copies written next to saved files
            if (IsExcludedFromScan(relativePath))
                continue;

            if (CFG.Current.Project.Project_Scan_Directory_Strict_Mode)
            {
                // If project relative path already exists in vanilla directory, ignore it as we don't need to include it
                if (existingPaths.Contains(relativePath))
                    continue;

                // Add if it is a file in a new map/aeg/aet folder
                if (relativeFolder.Contains("/map") || relativeFolder.Contains("/aeg") || relativeFolder.Contains("/aet"))
                    add = true;

                // Add if it is a new file in any of the vanilla directories
                foreach (var entry in existingFolders)
                {
                    if (entry == relativeFolder)
                    {
                        add = true;
                    }
                }
            }
            else
            {
                add = true;
            }

            if (add)
            {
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

                projectFileDictionary.Entries.Add(new FileDictionaryEntry
                {
                    Archive = archiveName,
                    Path = relativePath,
                    Folder = Path.GetDirectoryName(relativePath)?.Replace('\\', '/') ?? "",
                    Filename = fileName,
                    Extension = ext
                });
            }
        }

        return projectFileDictionary;
    }

    private FileDictionary MergeFileDictionaries(FileDictionary first, FileDictionary second)
    {
        var combined = new FileDictionary();
        combined.Entries = new();

        // Normalize and track unique paths
        var seenPaths = new HashSet<string>(
            first.Entries
                 .Select(e => NormalizePath(e.Path))
                 .OfType<string>(),
            StringComparer.OrdinalIgnoreCase);

        combined.Entries.AddAll(first.Entries);

        foreach (var entry in second.Entries)
        {
            var normalizedPath = NormalizePath(entry.Path);
            if (normalizedPath != null && !seenPaths.Contains(normalizedPath))
            {
                combined.Entries.Add(entry);
                seenPaths.Add(normalizedPath);
            }
        }

        combined.Entries = combined.Entries.OrderBy(e => e.Filename).ToHashSet();
        return combined;
    }

    public static string? NormalizePath(string? path)
    {
        return string.IsNullOrWhiteSpace(path)
            ? null
            : path.Trim().Replace('\\', '/'); // normalize separators and trim
    }
    #endregion

    /// <summary>
    /// Demon's Souls ships most files twice, X and X.dcx, with the same data, which both end up in every list as the
    /// same name. Only the .dcx is kept; files that only exist uncompressed (MSBs, collisions, loose chr files) stay.
    /// Saving a .dcx also writes the uncompressed copy (ProjectVFS.MirrorDesDcxWrite), so the two stay the same.
    /// </summary>
    private static FileDictionary RemoveDesUncompressedTwins(FileDictionary dictionary)
    {
        var paths = new HashSet<string>(dictionary.Entries.Select(e => e.Path), StringComparer.OrdinalIgnoreCase);

        return new FileDictionary
        {
            Entries = dictionary.Entries.Where(e => !paths.Contains(e.Path + ".dcx")).ToHashSet()
        };
    }

    #region Dictionaries
    public void CompileDictionaries()
    {
        var allEntries = FileDictionary.Entries;
        var projectType = Project.Descriptor.ProjectType;
        var profile = Project.Profile;

        // Initialize all lists
        var mapFiles = new HashSet<FileDictionaryEntry>();
        var chrFiles = new HashSet<FileDictionaryEntry>();
        var assetFiles = new HashSet<FileDictionaryEntry>();
        var partFiles = new HashSet<FileDictionaryEntry>();
        var collisionFiles = new HashSet<FileDictionaryEntry>();
        var mapPieceFiles = new HashSet<FileDictionaryEntry>();
        var lightFiles = new HashSet<FileDictionaryEntry>();
        var ds2LightFiles = new HashSet<FileDictionaryEntry>();
        var navmeshFiles = new HashSet<FileDictionaryEntry>();
        var navVolumeFiles = new HashSet<FileDictionaryEntry>();
        var mapLimitFiles = new HashSet<FileDictionaryEntry>();
        var multiPlayerWallFiles = new HashSet<FileDictionaryEntry>();
        var fogVolumeFiles = new HashSet<FileDictionaryEntry>();
        var irradianceVolumeFiles = new HashSet<FileDictionaryEntry>();
        var envMapTextureFiles = new HashSet<FileDictionaryEntry>();
        var breakFiles = new HashSet<FileDictionaryEntry>();
        var autoInvadeFiles = new HashSet<FileDictionaryEntry>();
        var lightAtlasFiles = new HashSet<FileDictionaryEntry>();
        var lightProbeFiles = new HashSet<FileDictionaryEntry>();
        var gparamFiles = new HashSet<FileDictionaryEntry>();
        var sfxFiles = new HashSet<FileDictionaryEntry>();
        var textFiles = new HashSet<FileDictionaryEntry>();
        var mtdFiles = new HashSet<FileDictionaryEntry>();
        var matbinFiles = new HashSet<FileDictionaryEntry>();
        var textureFiles = new HashSet<FileDictionaryEntry>();
        var texturePackedFiles = new HashSet<FileDictionaryEntry>();
        var shoeboxFiles = new HashSet<FileDictionaryEntry>();
        var movieFiles = new HashSet<FileDictionaryEntry>();
        var timeActFiles = new HashSet<FileDictionaryEntry>();
        var entryFileListFiles = new HashSet<FileDictionaryEntry>();
        var loadListFiles = new HashSet<FileDictionaryEntry>();
        var partsTokenIdListFiles = new HashSet<FileDictionaryEntry>();
        var aiThreadInfoFiles = new HashSet<FileDictionaryEntry>();

        var havokAnimationFiles = new HashSet<FileDictionaryEntry>();
        var havokBehaviorFiles = new HashSet<FileDictionaryEntry>();
        var havokCharacterFiles = new HashSet<FileDictionaryEntry>();
        var havokCollisionFiles = new HashSet<FileDictionaryEntry>();
        var havokCutsceneFiles = new HashSet<FileDictionaryEntry>();
        var havokNavmeshFiles = new HashSet<FileDictionaryEntry>();
        var havokPartFiles = new HashSet<FileDictionaryEntry>();
        var havokRumbleFiles = new HashSet<FileDictionaryEntry>();
        var havokAssetFiles = new HashSet<FileDictionaryEntry>();
        var havokScriptFiles = new HashSet<FileDictionaryEntry>();

        // Single pass - check each entry once
        foreach (var entry in allEntries)
        {
            var ext = entry.Extension;
            var folder = entry.Folder;
            var archive = entry.Archive;
            var isMap = folder.StartsWith("/map");

            // Duskbloods has 'prefab' like assets that make use of MSB, let us show them in the Map Editor
            if(Project.Descriptor.ProjectType is ProjectType.DB or ProjectType.DB_NT)
            {
                isMap = folder.StartsWith("/map") || folder.StartsWith("/asset/aep/mapstudio");
            }

            var isSd = archive.Contains("sd");
            var isDs2Map = folder.StartsWith("/model/map");

            // Map files
            if (ShouldAddToMapFiles(entry, isMap, isSd))
                mapFiles.Add(entry);

            // Character files
            if (ShouldAddToChrFiles(entry, profile, isSd))
                chrFiles.Add(entry);

            // Asset files
            if (ShouldAddToAssetFiles(entry, profile, isSd))
            {
                assetFiles.Add(entry);
            }

            if (ShouldAddToHavokAssetFiles(entry, profile, isSd))
            {
                havokAssetFiles.Add(entry);
            }

            // Part files
            if (ShouldAddToPartFiles(entry, profile, isSd))
            {
                partFiles.Add(entry);
                havokPartFiles.Add(entry);
            }

            // Collision files
            if (ShouldAddToCollisionFiles(entry, profile, isMap, isSd))
            {
                collisionFiles.Add(entry);
                havokCollisionFiles.Add(entry);
            }

            // Navmesh files
            if (ShouldAddToNavmeshFiles(entry, profile, isMap, isSd))
            {
                havokNavmeshFiles.Add(entry);
            }

            // Map piece files
            if (ShouldAddToMapPieceFiles(entry, profile, isMap, isSd))
                mapPieceFiles.Add(entry);

            // Light files
            if (isMap && ext == "btl" && !isSd)
                lightFiles.Add(entry);

            // Navmesh
            if (isMap && ext == "nva" && !isSd)
                navmeshFiles.Add(entry);

            // Nav volumes (AC6)
            if (isMap && ext == "nvva" && !isSd)
                navVolumeFiles.Add(entry);

            // Mission area limits (AC6)
            if (isMap && ext == "msld" && !isSd)
                mapLimitFiles.Add(entry);

            // Multiplayer walls (ER)
            if (isMap && ext == "mpw" && !isSd)
                multiPlayerWallFiles.Add(entry);

            // Fog volumes (AC6, ER, NR)
            if (isMap && ext == "fvb" && !isSd)
                fogVolumeFiles.Add(entry);

            // Irradiance volumes (AC6, ER, NR): infos, and the envmap textures holding the volumes
            // (ER/NR mAA_BB_CC_DD_envmap_00_high_00.tpfbnd, AC6 mAA_BB_CC_DD_envmap_00_high_w.tpf)
            if (isMap && ext == "ivinfobnd" && !isSd)
                irradianceVolumeFiles.Add(entry);
            if (isMap && (ext == "tpfbnd" || ext == "tpf") && !isSd
                && entry.Filename.Contains("_envmap_", StringComparison.OrdinalIgnoreCase))
                envMapTextureFiles.Add(entry);

            // Break data (DS2 keeps its breakobj files outside of /map)
            if ((ext == "breakobj" || ext == "breakgeom") && !isSd)
                breakFiles.Add(entry);

            // Auto invade
            if (folder.StartsWith("/other") && ext == "aipbnd" && !isSd)
                autoInvadeFiles.Add(entry);

            // Light atlas/probe
            if (isMap && ext == "btab" && !isSd)
                lightAtlasFiles.Add(entry);
            if (isMap && ext == "btpb" && !isSd)
                lightProbeFiles.Add(entry);

            // DS2 Light/Light Atlas/Light Probe
            if (isDs2Map && ext == "gibhd" && !isSd)
            {
                ds2LightFiles.Add(entry);
                lightAtlasFiles.Add(entry);
                lightProbeFiles.Add(entry);
            }

            // Entry File List
            if (projectType is ProjectType.DS3 
                or ProjectType.BB 
                or ProjectType.SDT 
                or ProjectType.ER 
                or ProjectType.AC6 
                or ProjectType.NR
                or ProjectType.DB_NT
                or ProjectType.DB)
            {
                if (ext == "entryfilelist" && !isSd)
                {
                    entryFileListFiles.Add(entry);
                }
            }

            // Load List (worldloadlistlist, ingamestay)
            if (!isSd && ((ext == "worldloadlistlist" && folder == "/map")
                || (ext == "loadlist" && folder == "/other")))
            {
                loadListFiles.Add(entry);
            }

            // Parts Token ID List (AC6)
            if (projectType is ProjectType.AC6 && ext == "ptidlbnd" && !isSd)
            {
                partsTokenIdListFiles.Add(entry);
            }

            // AI Thread Info (AC6): one per mission
            if (projectType is ProjectType.AC6 && ext == "aith" && folder == "/map/aithreadinfo" && !isSd)
            {
                aiThreadInfoFiles.Add(entry);
            }

            // Gparam
            if (folder.StartsWith("/param") && ext == "gparam" && !isSd)
            gparamFiles.Add(entry);

            if (projectType is ProjectType.BB)
            {
                if (folder.StartsWith("/param") && ext == "gparambnd" && !isSd)
                    gparamFiles.Add(entry);
            }

            if (profile.Ds2Layout)
            {
                if (folder.StartsWith("/filter") && ext == "fltparam" && !isSd)
                    gparamFiles.Add(entry);
            }

            // SFX binders (FX Editor). DS3 also has *_resource binders without FXRs; the FX bank skips them
            if (folder.StartsWith("/sfx") && ext == "ffxbnd" && !isSd)
                sfxFiles.Add(entry);

            // Text files
            if (folder.StartsWith("/msg") && ext == "msgbnd" && !isSd)
                textFiles.Add(entry);

            if (profile.Ds2Layout && folder.StartsWith("/menu") && ext == "fmg" && !isSd)
                textFiles.Add(entry);

            // Materials
            if (ShouldAddToMtdFiles(entry, profile) && !isSd)
                mtdFiles.Add(entry);

            if (folder.StartsWith("/material") && ext == "matbinbnd" && !isSd)
                matbinFiles.Add(entry);

            // Textures
            if (ShouldAddToTextureFiles(entry, profile) && !isSd)
                textureFiles.Add(entry);

            if (ext == "tpfbhd" && !isSd)
                texturePackedFiles.Add(entry);
            if (ext == "sblytbnd" && !isSd)
                shoeboxFiles.Add(entry);

            // Scaleform movies (Texture Viewer GFx mode): the menu screens, not the font libraries in /font
            if (ext == "gfx" && folder.StartsWith("/menu") && !isSd)
                movieFiles.Add(entry);

            // Animation
            if (ext == "anibnd" && !isSd)
            {
                timeActFiles.Add(entry);
                havokAnimationFiles.Add(entry);
            }

            // Havok Behavior
            if (ext == "behbnd" && !isSd)
            {
                havokBehaviorFiles.Add(entry);
            }

            // Bloodborne has no behbnds: each character's graph (Behaviors/, Characters/, Export/) is in its own
            // chr/cNNNN.anibnd; the suffixed anibnds (c0000_a00_hi, c0000_dlc...) hold clips only
            if (Project.Descriptor.ProjectType is ProjectType.BB && IsBloodborneBehaviorBinder(entry) && !isSd)
            {
                havokBehaviorFiles.Add(entry);
            }

            // Character: the chrbnds, or DS2's and DS2S's model/chr/cNNNN.bnd (ragdolls and character physics)
            if (ShouldAddToChrFiles(entry, profile, isSd))
            {
                havokCharacterFiles.Add(entry);
            }

            // Cutscene
            if ((ext == "cutscenebnd" || ext == "remobnd") && !isSd)
            {
                havokCutsceneFiles.Add(entry);
            }

            // Rumble
            if (ext == "rumblebnd" && !isSd)
            {
                havokRumbleFiles.Add(entry);
            }

            // Script
            if(ext == "hks" && !isSd)
            {
                havokScriptFiles.Add(entry);
            }
        }

        // Assign to public properties
        MapFiles.Entries = mapFiles;
        ChrFiles.Entries = chrFiles;
        AssetFiles.Entries = assetFiles;
        PartFiles.Entries = partFiles;
        CollisionFiles.Entries = collisionFiles;
        MapPieceFiles.Entries = mapPieceFiles;
        LightFiles.Entries = lightFiles;
        DS2_LightFiles.Entries = ds2LightFiles;
        NavmeshFiles.Entries = navmeshFiles;
        NavVolumeFiles.Entries = navVolumeFiles;
        MapLimitFiles.Entries = mapLimitFiles;
        MultiPlayerWallFiles.Entries = multiPlayerWallFiles;
        FogVolumeFiles.Entries = fogVolumeFiles;
        IrradianceVolumeFiles.Entries = irradianceVolumeFiles;
        EnvMapTextureFiles.Entries = envMapTextureFiles;
        BreakFiles.Entries = breakFiles;
        AutoInvadeFiles.Entries = autoInvadeFiles;
        LightAtlasFiles.Entries = lightAtlasFiles;
        LightProbeFiles.Entries = lightProbeFiles;
        GparamFiles.Entries = gparamFiles;
        SfxFiles.Entries = sfxFiles;
        MTD_Files.Entries = mtdFiles;
        MATBIN_Files.Entries = matbinFiles;
        TextureFiles.Entries = textureFiles;
        TexturePackedFiles.Entries = texturePackedFiles;
        ShoeboxFiles.Entries = shoeboxFiles;
        MovieFiles.Entries = movieFiles;
        TimeActFiles.Entries = timeActFiles;
        EntryFileListFiles.Entries = entryFileListFiles;
        LoadListFiles.Entries = loadListFiles;
        PartsTokenIdListFiles.Entries = partsTokenIdListFiles;
        AiThreadInfoFiles.Entries = aiThreadInfoFiles;

        HavokAnimationFiles.Entries = havokAnimationFiles;
        HavokBehaviorFiles.Entries = havokBehaviorFiles;
        HavokCharacterFiles.Entries = havokCharacterFiles;
        HavokCollisionFiles.Entries = havokCollisionFiles;
        HavokCutsceneFiles.Entries = havokCutsceneFiles;
        HavokNavmeshFiles.Entries = havokNavmeshFiles;
        HavokPartFiles.Entries = havokPartFiles;
        HavokRumbleFiles.Entries = havokRumbleFiles;
        HavokAssetFiles.Entries = havokAssetFiles;
        HavokScriptFiles.Entries = havokScriptFiles;

        // Special handling for text files
        if (projectType == ProjectType.ER && textFiles.Count > 0)
        {
            TextFiles.Entries = textFiles
                .OrderBy(e => e.Folder)
                .ThenBy(e => e.Filename.Contains("dlc02"))
                .ThenBy(e => e.Filename.Contains("dlc01"))
                .ThenBy(e => e.Filename)
                .ToHashSet();
        }
        else
        {
            TextFiles.Entries = textFiles;
        }
    }

    // Helper methods to check if entries should be added to specific categories

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    /// <summary>
    /// The DS1 dictionary names the packed archives' files (/chr/c1000.chrbnd.dcx), but Prepare to Die is modded
    /// unpacked (UnpackDarkSoulsForModding), where they are uncompressed and named without the .dcx (/chr/c1000.chrbnd),
    /// which is how PathBuilder already names them. Its validation was run against such an install, so 4,970 of the
    /// 5,171 entries it marked unvalidated were only .dcx names, and the Model Editor listed no models at all.
    /// An entry whose file is on disk without the .dcx takes that name and counts as validated; any other unvalidated
    /// entry that exists counts too. A .dcx file that does exist is left as it is.
    /// </summary>
    private void UseUnpackedDs1Names(FileDictionary dictionary)
    {
        var fs = Project.VFS?.FS;

        if (fs == null)
            return;

        // Rebuilt from copies, as the set hashes an entry by its path
        var entries = new HashSet<FileDictionaryEntry>();

        foreach (var original in dictionary.Entries)
        {
            var entry = original.Clone();

            if (entry.Path.EndsWith(".dcx", StringComparison.OrdinalIgnoreCase) && !fs.FileExists(entry.Path))
            {
                var unpacked = entry.Path[..^4];

                if (fs.FileExists(unpacked))
                {
                    entry.Path = unpacked;
                    entry.Validated = true;
                }
            }
            else if (!entry.Validated && fs.FileExists(entry.Path))
            {
                entry.Validated = true;
            }

            entries.Add(entry);
        }

        dictionary.Entries = entries;
    }

    private static bool ShouldAddToMapFiles(FileDictionaryEntry entry, bool isMap, bool isSd)
    {
        return isMap && entry.Extension == "msb" && !entry.Folder.Contains("autoroute") && !isSd;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToChrFiles(FileDictionaryEntry entry, GameProfile profile, bool isSd)
    {
        if (profile.Ds2Layout)
            return entry.Extension == "bnd" && entry.Folder.StartsWith("/model/chr");

        return entry.Extension == "chrbnd" && !isSd;
    }

    /// <summary>
    /// A Bloodborne character anibnd that can hold a behavior graph: chr/cNNNN.anibnd, no suffix. Of the 194 in the game,
    /// 175 hold one; the other 19 list no behavior files.
    /// </summary>
    public static bool IsBloodborneBehaviorBinder(FileDictionaryEntry entry)
    {
        return entry.Extension == "anibnd" && entry.Folder == "/chr" && !entry.Filename.Contains('_');
    }

    /// <summary>
    /// Whether a file outside the low-detail archives, or the game has none: the games with sd archives leave their
    /// copies out of these lists
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsFullDetail(GameProfile profile, bool isSd) => !profile.LowDetailArchives || !isSd;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToAssetFiles(FileDictionaryEntry entry, GameProfile profile, bool isSd)
    {
        if (profile.Type is ProjectType.Undefined)
            return false;

        if (profile.Ds2Layout)
            return entry.Extension == "bnd" && entry.Folder.StartsWith("/model/obj");

        if (profile.AssetLayout is not GameAssetLayout.None)
            return entry.Extension == "geombnd" && entry.Folder.StartsWith("/asset") && IsFullDetail(profile, isSd);

        return entry.Extension == "objbnd" && entry.Folder.StartsWith("/obj");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToHavokAssetFiles(FileDictionaryEntry entry, GameProfile profile, bool isSd)
    {
        if (profile.Type is ProjectType.Undefined)
            return false;

        if (profile.Ds2Layout)
            return entry.Extension == "bnd" && entry.Folder.StartsWith("/model/obj");

        if (profile.AssetLayout is not GameAssetLayout.None)
            return entry.Extension == "geomhkxbnd" && entry.Folder.StartsWith("/asset") && IsFullDetail(profile, isSd);

        return entry.Extension == "objbnd" && entry.Folder.StartsWith("/obj");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToPartFiles(FileDictionaryEntry entry, GameProfile profile, bool isSd)
    {
        if (profile.Type is ProjectType.Undefined)
            return false;

        if (profile.Ds2Layout)
            return entry.Extension == "bnd" && entry.Folder.StartsWith("/model/parts");

        return entry.Extension == "partsbnd" && entry.Folder.StartsWith("/parts") && IsFullDetail(profile, isSd);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToCollisionFiles(FileDictionaryEntry entry, GameProfile profile, bool isMap, bool isSd)
    {
        return profile.MapCollision switch
        {
            MapCollisionLayout.Ds2Binders => entry.Extension == "hkxbhd" && entry.Folder.StartsWith("/model/map"),
            MapCollisionLayout.LooseHkx => isMap && entry.Extension == "hkx",
            MapCollisionLayout.HkxBhd or MapCollisionLayout.LayeredHkxBhd
                => isMap && entry.Extension == "hkxbhd" && IsFullDetail(profile, isSd),
            _ => false
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToNavmeshFiles(FileDictionaryEntry entry, GameProfile profile, bool isMap, bool isSd)
    {
        return profile.Navmesh is MapNavmeshLayout.NvmHktBnd && isMap && entry.Extension == "nvmhktbnd" && !isSd;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToMapPieceFiles(FileDictionaryEntry entry, GameProfile profile, bool isMap, bool isSd)
    {
        if (profile.Ds2Layout)
            return entry.Extension == "mapbhd" && entry.Folder.StartsWith("/model/map");

        if (profile.LooseMapPieces)
            return isMap && entry.Extension == "flver";

        return isMap && entry.Extension == "mapbnd" && IsFullDetail(profile, isSd);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToMtdFiles(FileDictionaryEntry entry, GameProfile profile)
    {
        if (profile.Ds2Layout)
            return entry.Extension == "bnd" && entry.Folder.StartsWith("/material") && entry.Filename == "allmaterialbnd";

        return entry.Extension == "mtdbnd" && entry.Folder.StartsWith("/mtd");
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ShouldAddToTextureFiles(FileDictionaryEntry entry, GameProfile profile)
    {
        var ext = entry.Extension;
        var folder = entry.Folder;

        // Standalone texture files
        if (ext == "tpf")
            return true;

        // Texture container files
        if (ext is "texbnd" or "ffxbnd" or "commonbnd")
            return true;

        // Model bundles that contain textures
        if (ext == "objbnd")
            return true;

        if (ext == "partsbnd")
            return true;

        // DS2/DS2S special cases - bnd files in specific folders
        if (profile.Ds2Layout)
        {
            if (ext == "bnd" && (folder == "/model/obj" || folder.Contains("/model/parts")))
                return true;
        }

        return false;
    }
    #endregion

    #region Dispose
    public void Dispose()
    {
        // Released for the GC; the locator is not used after Dispose
        FileDictionary = null!;
        MapFiles = null!;
        LightFiles = null!;
        DS2_LightFiles = null!;
        NavmeshFiles = null!;
        NavVolumeFiles = null!;
        MapLimitFiles = null!;
        MultiPlayerWallFiles = null!;
        FogVolumeFiles = null!;
        IrradianceVolumeFiles = null!;
        EnvMapTextureFiles = null!;
        BreakFiles = null!;
        CollisionFiles = null!;
        AutoInvadeFiles = null!;
        LightAtlasFiles = null!;
        LightProbeFiles = null!;
        GparamFiles = null!;
        SfxFiles = null!;
        LoadListFiles = null!;
        PartsTokenIdListFiles = null!;
        AiThreadInfoFiles = null!;
        TextFiles = null!;
        MTD_Files = null!;
        MATBIN_Files = null!;
        MapPieceFiles = null!;
        ChrFiles = null!;
        AssetFiles = null!;
        PartFiles = null!;
        CollisionFiles = null!;
        MapFiles = null!;
        TextureFiles = null!;
        TexturePackedFiles = null!;
        ShoeboxFiles = null!;
        MovieFiles = null!;
        GC.SuppressFinalize(this);
    }
    #endregion
}
