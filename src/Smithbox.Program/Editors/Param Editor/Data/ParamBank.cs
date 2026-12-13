using Andre.Formats;
using Andre.IO.VFS;
using DotNext.Collections.Generic;
using Microsoft.Extensions.Logging;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Formats;

namespace StudioCore.Editors.ParamEditor;

/// <summary>
///     Utilities for dealing with global params for a game
/// </summary>
public class ParamBank : IDisposable
{
    public ProjectEntry Project;

    public VirtualFileSystem TargetFS;

    public string Name;

    private readonly HashSet<Param.Row> EMPTYSET = new();

    public Dictionary<string, Param> _params;

    public ulong _paramVersion;

    public bool _pendingUpgrade;
    private Dictionary<string, HashSet<Param.Row>> _primaryDiffCache; //If param != primaryparam

    private Dictionary<string, string> _usedTentativeParamTypes = new();

    /// <summary>Set by <see cref="WriteParamFile"/> when a write in the current save failed</summary>
    private bool _paramWriteFailed;

    /// <summary>
    /// Writes a param file through <see cref="ProjectUtils.WriteWithBackup"/> and records a failure, so
    /// <see cref="Save"/> doesn't report success or clear the dirty state when a file wasn't written
    /// </summary>
    private bool WriteParamFile<T>(VirtualFileSystem vanillaFs, VirtualFileSystem toFs, string assetPath, T item,
        ProjectType gameType = ProjectType.Undefined) where T : SoulsFile<T>, new()
    {
        var written = ProjectUtils.WriteWithBackup(Project, vanillaFs, toFs, assetPath, item, gameType);

        if (!written)
        {
            _paramWriteFailed = true;
        }

        return written;
    }

    private Dictionary<string, HashSet<Param.Row>> _vanillaDiffCache; //If param != vanillaparam

    private Param EnemyParam;

    public string ClipboardParam = null;
    public List<Param.Row> ClipboardRows = new();

    public Dictionary<string, StructParam> StayParams = new();

    /// <summary>
    /// SDT far model params: param name -> path of the loose map file it was loaded from.
    /// The params themselves live in _params so the normal row and field editors work on them.
    /// </summary>
    public Dictionary<string, string> FarModelParams = new();

    public IReadOnlyDictionary<string, Param> Params
    {
        get
        {
            return _params;
        }
    }

    public ulong ParamVersion => _paramVersion;

    public IReadOnlyDictionary<string, HashSet<Param.Row>> VanillaDiffCache
    {
        get
        {
            return _vanillaDiffCache;
        }
    }

    public IReadOnlyDictionary<string, HashSet<Param.Row>> PrimaryDiffCache
    {
        get
        {
            return _primaryDiffCache;
        }
    }

    public ParamBank(string name, ProjectEntry project, VirtualFileSystem targetFs)
    {
        Name = name;
        Project = project;
        TargetFS = targetFs;
    }

    /// <summary>
    /// Load task for this Param bank
    /// </summary>
    public async Task<bool> Load()
    {
        await Task.Yield();

        _params = new Dictionary<string, Param>();

        CacheBank.ClearCaches();

        var successfulLoad = false;

        switch (Project.Descriptor.ProjectType)
        {
            case ProjectType.DES: successfulLoad = LoadParameters_DES(); break;
            case ProjectType.DS1: successfulLoad = LoadParameters_DS1(); break;
            case ProjectType.DS1R: successfulLoad = LoadParameters_DS1R(); break;
            case ProjectType.DS2: successfulLoad = LoadParameters_DS2(); break;
            case ProjectType.DS2S: successfulLoad = LoadParameters_DS2S(); break;
            case ProjectType.DS3: successfulLoad = LoadParameters_DS3(); break;
            case ProjectType.BB: successfulLoad = LoadParameters_BB(); break;
            case ProjectType.SDT: successfulLoad = LoadParameters_SDT(); break;
            case ProjectType.ER: successfulLoad = LoadParameters_ER(); break;
            case ProjectType.AC6: successfulLoad = LoadParameters_AC6(); break;
            case ProjectType.NR: successfulLoad = LoadParameters_NR(); break;
            case ProjectType.DB_NT: successfulLoad = LoadParameters_DB_NT(); break;
            case ProjectType.DB: successfulLoad = LoadParameters_DB(); break;
        }

        ClearParamDiffCaches();

        return successfulLoad;
    }

    /// <summary>
    /// Save task for this Param bank
    /// </summary>
    public async Task<bool> Save()
    {
        await Task.Yield();

        if (_params == null)
        {
            return false;
        }

        // Only save if the params have been modified
        if (!CFG.Current.ParamEditor.ParamEditor_Allow_Unmodified_Save && !IsDirty())
        {
            Smithbox.Log(this, LOC.Get("PARAM_Data_Skip_Save", Name));
            return false;
        }

        // Snapshot the edit versions before writing, so edits made while the save runs stay dirty
        var dirtySnapshot = TakeDirtySnapshot();

        // The params with changes in this save, for the save log
        var modifiedParams = _params.Where(e => ParamDirtyTracker.IsDirty(e.Value)).Select(e => e.Key)
            .Concat(StayParams.Where(e => ParamDirtyTracker.IsDirty(e.Value)).Select(e => e.Key))
            .OrderBy(e => e)
            .ToList();

        var successfulSave = false;
        _paramWriteFailed = false;

        // Row names are stripped for the whole write and put back in the finally, so a failed write or an early
        // return can't leave the rows nameless (the next save would then store the empty names as the backup)
        using var rowNameStrip = ShouldStripRowNames() ? RowNameHelper.BeginRowNameStrip(Project, this) : null;

        switch (Project.Descriptor.ProjectType)
        {
            case ProjectType.DES:
                successfulSave = SaveParameters_DES(); break;
            case ProjectType.DS1:
                successfulSave = SaveParameters_DS1(); break;
            case ProjectType.DS1R:
                successfulSave = SaveParameters_DS1R(); break;
            case ProjectType.DS2:
                successfulSave = SaveParameters_DS2(); break;
            case ProjectType.DS2S:
                successfulSave = SaveParameters_DS2S(); break;
            case ProjectType.DS3:
                successfulSave = SaveParameters_DS3(); break;
            case ProjectType.BB:
                successfulSave = SaveParameters_BB(); break;
            case ProjectType.SDT:
                successfulSave = SaveParameters_SDT(); break;
            case ProjectType.ER:
                successfulSave = SaveParameters_ER(); break;
            case ProjectType.AC6:
                successfulSave = SaveParameters_AC6(); break;
            case ProjectType.NR:
                successfulSave = SaveParameters_NR(); break;
            case ProjectType.DB_NT:
                successfulSave = SaveParameters_DB_NT(); break;
            case ProjectType.DB:
                successfulSave = SaveParameters_DB(); break;
            default: break;
        }

        // A file write that failed (locked, read-only, disk full) keeps the params dirty, so the unsaved-changes
        // prompt still offers them. WriteWithBackup has already logged the error.
        if (_paramWriteFailed)
        {
            successfulSave = false;
        }

        if (successfulSave)
        {
            ClearDirtyState(dirtySnapshot);
            LastSaveModifiedParams = modifiedParams;
        }

        return successfulSave;
    }

    /// <summary>
    /// Whether the "strip row names on save" option is on for this project's game
    /// </summary>
    private bool ShouldStripRowNames()
    {
        return Project.Descriptor.ProjectType switch
        {
            ProjectType.DES => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_DES,
            ProjectType.DS1 or ProjectType.DS1R => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_DS1,
            ProjectType.DS2 or ProjectType.DS2S => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_DS2,
            ProjectType.DS3 => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_DS3,
            ProjectType.BB => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_BB,
            ProjectType.SDT => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_SDT,
            ProjectType.ER => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_ER,
            ProjectType.AC6 => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_AC6,
            ProjectType.NR => CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_NR,
            // DB_NT and DB never stripped (their strip calls are commented out). They used to restore names from
            // disk on every save, which overwrote renames made since the last strip, so they now do neither.
            _ => false
        };
    }

    /// <summary>
    /// The params that had changes when the last successful save started (sorted by name)
    /// </summary>
    public IReadOnlyList<string> LastSaveModifiedParams { get; private set; } = new List<string>();

    /// <summary>
    /// The current edit version of every param and stay param in the bank
    /// </summary>
    private List<(object Param, long Version)> TakeDirtySnapshot()
    {
        var snapshot = new List<(object, long)>();

        foreach (var param in _params.Values)
        {
            snapshot.Add((param, ParamDirtyTracker.GetVersion(param)));
        }

        foreach (var stayParam in StayParams.Values)
        {
            snapshot.Add((stayParam, ParamDirtyTracker.GetVersion(stayParam)));
        }

        return snapshot;
    }

    /// <summary>
    /// Clear the dirty state of the params in the snapshot that haven't been edited since it was taken
    /// </summary>
    private void ClearDirtyState(List<(object Param, long Version)> snapshot)
    {
        var editedDuringSave = 0;

        foreach (var (param, version) in snapshot)
        {
            if (!ParamDirtyTracker.ClearDirtyIfUnchanged(param, version))
            {
                editedDuringSave++;
            }
        }

        if (editedDuringSave > 0)
        {
            Smithbox.Log(this, LOC.Get("PARAM_Data_Edited_During_Save", editedDuringSave), LogLevel.Warning);
        }
    }

    #region Dirty State
    /// <summary>
    /// Whether the param (or stay param) has been modified since it was last loaded or saved
    /// </summary>
    public bool IsParamDirty(string paramName)
    {
        if (_params != null && _params.TryGetValue(paramName, out var param))
            return ParamDirtyTracker.IsDirty(param);

        if (StayParams.TryGetValue(paramName, out var stayParam))
            return ParamDirtyTracker.IsDirty(stayParam);

        return false;
    }

    /// <summary>
    /// Whether any of the params within this bank have been modified
    /// </summary>
    public bool IsDirty()
    {
        if (_params == null)
            return false;

        return _params.Values.Any(ParamDirtyTracker.IsDirty)
            || StayParams.Values.Any(ParamDirtyTracker.IsDirty);
    }

    public void MarkAllParamsDirty()
    {
        if (_params == null)
            return;

        foreach (var param in _params.Values)
        {
            ParamDirtyTracker.MarkDirty(param);
        }

        foreach (var stayParam in StayParams.Values)
        {
            ParamDirtyTracker.MarkDirty(stayParam);
        }
    }

    public void ClearDirtyState()
    {
        if (_params == null)
            return;

        foreach (var param in _params.Values)
        {
            ParamDirtyTracker.ClearDirty(param);
        }

        foreach (var stayParam in StayParams.Values)
        {
            ParamDirtyTracker.ClearDirty(stayParam);
        }
    }

    /// <summary>
    /// Whether the binder contains any modified params
    /// </summary>
    private bool IsBinderDirty(IBinder binder)
    {
        return binder.Files.Any(e => IsParamDirty(Path.GetFileNameWithoutExtension(e.Name)));
    }

    /// <summary>
    /// Whether the binder should be written: it contains modified params, or unmodified saves are allowed
    /// </summary>
    private bool ShouldWriteBinder(IBinder binder)
    {
        return CFG.Current.ParamEditor.ParamEditor_Allow_Unmodified_Save || IsBinderDirty(binder);
    }

    /// <summary>
    /// Whether the secondary binder (system, graphics or event params) should be written: it contains modified params,
    /// or unmodified saves are allowed and the binder's params differ from vanilla
    /// </summary>
    private bool ShouldWriteSecondaryBinder(IBinder binder, Func<bool> isTouched)
    {
        if (IsBinderDirty(binder))
            return true;

        return CFG.Current.ParamEditor.ParamEditor_Allow_Unmodified_Save && isTouched();
    }

    /// <summary>
    /// Whether the loose param file should be written: it is modified, or unmodified saves are allowed
    /// </summary>
    private bool ShouldWriteLooseParam(string paramName)
    {
        return CFG.Current.ParamEditor.ParamEditor_Allow_Unmodified_Save || IsParamDirty(paramName);
    }
    #endregion

    #region Param Load
    private void LoadParamFromBinder(IBinder parambnd, ref Dictionary<string, Param> paramBank, out ulong version, bool checkVersion = false, string parambndFileName = "")
    {
        var success = ulong.TryParse(parambnd.Version, out version);

        if (checkVersion && !success)
        {
            Smithbox.LogError(this, LOC.Get("PARAM_Data_Failed_Regulation_Load"));
            return;
        }

        // Load every param in the regulation
        foreach (BinderFile f in parambnd.Files)
        {
            var paramName = Path.GetFileNameWithoutExtension(f.Name.Replace('\\', Path.DirectorySeparatorChar));

            if (!f.Name.EndsWith(".PARAM", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (paramBank.ContainsKey(paramName))
            {
                continue;
            }

            Param curParam;

            // AC6/SDT - Tentative ParamTypes
            if (Project.Descriptor.ProjectType is ProjectType.AC6 or ProjectType.SDT or ProjectType.DS3)
            {
                curParam = TryReadParam(f, paramName);
                if (curParam == null)
                    continue;

                // Missing paramtype
                if (!string.IsNullOrEmpty(curParam.ParamType))
                {
                    if (!Project.Handler.ParamData.ParamDefs.ContainsKey(curParam.ParamType) || Project.Handler.ParamData.ParamTypeInfo.Exceptions.Contains(paramName))
                    {
                        if (Project.Handler.ParamData.ParamTypeInfo.Mapping.TryGetValue(paramName, out var newParamType))
                        {
                            _usedTentativeParamTypes[paramName] = curParam.ParamType;
                            curParam.ParamType = newParamType;
                        }
                        else
                        {
                            Smithbox.LogError(this, LOC.Get("PARAM_Data_Missing_ParamDef", paramName));

                            continue;
                        }
                    }
                }
                else
                {
                    if (Project.Handler.ParamData.ParamTypeInfo.Mapping.TryGetValue(paramName, out var newParamType))
                    {
                        _usedTentativeParamTypes[paramName] = curParam.ParamType;

                        curParam.ParamType = newParamType;
                    }
                    else
                    {
                        Smithbox.LogError(this, LOC.Get("PARAM_Data_Missing_ParamType", paramName));

                        continue;
                    }
                }
            }
            // Normal
            else
            {
                curParam = TryReadParam(f, paramName);
                if (curParam == null)
                    continue;

                //Smithbox.Log(this, $"{paramName}: {curParam.ParamdefDataVersion} - {curParam.ParamdefFormatVersion}");

                if (!Project.Handler.ParamData.ParamDefs.ContainsKey(curParam.ParamType ?? ""))
                {
                    Smithbox.LogError(this, LOC.Get("PARAM_Data_Missing_ParamDef_ParamType", paramName, curParam.ParamType));

                    //ParamDefHelper.GenerateEmptyDefFile(paramName, curParam.ParamType);

                    continue;
                }
            }

            if (curParam.ParamType == null)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_Regulation_Load"));

                continue;
            }

            // Skip these for DS1 so the param load is not slowed down by the catching
            if (Project.Descriptor.ProjectType is ProjectType.DS1 or ProjectType.DS1R)
            {
                if (paramName is "m99_ToneCorrectBank" or "m99_ToneMapBank" or "default_ToneCorrectBank")
                {
                    Smithbox.Log(this,
                        LOC.Get("PARAM_Data_Skipped_Param", paramName));
                    continue;
                }
            }

            // A tentative ParamType can name a type with no paramdef
            if (!Project.Handler.ParamData.ParamDefs.TryGetValue(curParam.ParamType, out PARAMDEF def))
            {
                Smithbox.LogError(this, LOC.Get("PARAM_Data_Missing_ParamDef_ParamType", paramName, curParam.ParamType));

                continue;
            }

            // One param that fails here is skipped; the rest still load. Params that didn't load keep their
            // original bytes on save, since only loaded params are written back into the binder.
            try
            {
                ApplyParamFixups(curParam);
                curParam.ApplyParamdef(def, version, paramName);
                paramBank.Add(paramName, curParam);
            }
            catch (Exception e)
            {
                var name = f.Name.Split("\\").Last();
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Apply_ParamDef_Bank", name, Name), e);
            }
        }
    }

    /// <summary>Reads a param from its binder entry, or logs the param's name and returns null if it can't be read</summary>
    private Param TryReadParam(BinderFile f, string paramName)
    {
        try
        {
            return Param.ReadIgnoreCompression(f.Bytes);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("PARAM_Data_Failed_Read_Param", paramName, Name), e);

            return null;
        }
    }

    private void ApplyParamFixups(Param p)
    {
        // Try to fixup Elden Ring ChrModelParam for ER 1.06 because many have been saving botched params and
        // it's an easy fixup
        if (Project.Descriptor.ProjectType is ProjectType.ER && ParamVersion >= 10601000)
        {
            if (p.ParamType == "CHR_MODEL_PARAM_ST")
            {
                if (p.ExpandParamSize(12, 16))
                {
                    Smithbox.Log(this, LOC.Get("PARAM_Data_Fixed_Up_Param", "CHR_MODEL_PARAM_ST"));
                }
            }
        }

        // Add in the new data for these params, which 1.11 expanded (the paramdefs named the new fields from 1.12.1)
        if (Project.Descriptor.ProjectType is ProjectType.ER && ParamVersion >= 11101000)
        {
            if (p.ParamType == "GAME_SYSTEM_COMMON_PARAM_ST")
            {
                if (p.ExpandParamSize(880, 1024))
                {
                    Smithbox.Log(this, LOC.Get("PARAM_Data_Fixed_Up_Param", "GAME_SYSTEM_COMMON_PARAM_ST"));
                }
            }
            if (p.ParamType == "POSTURE_CONTROL_PARAM_WEP_RIGHT_ST")
            {
                if (p.ExpandParamSize(112, 144))
                {
                    Smithbox.Log(this, LOC.Get("PARAM_Data_Fixed_Up_Param", "POSTURE_CONTROL_PARAM_WEP_RIGHT_ST"));
                }
            }
            if (p.ParamType == "SIGN_PUDDLE_PARAM_ST")
            {
                if (p.ExpandParamSize(32, 48))
                {
                    Smithbox.Log(this, LOC.Get("PARAM_Data_Fixed_Up_Param", "SIGN_PUDDLE_PARAM_ST"));
                }
            }
        }
    }
    #endregion

    #region Demon's Souls
    private bool LoadParameters_DES()
    {
        var successfulLoad = true;

        var paramPath = GetGameParam_DES(TargetFS);

        if (!TargetFS.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", paramPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(paramPath).GetData();
                using var bnd = BND3.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }

            // Draw Params
            foreach (var f in TargetFS.FsRoot.GetDirectory("param")?.GetDirectory("drawparam")?.EnumerateFileNames() ?? [])
            {
                if (f.EndsWith(".parambnd.dcx"))
                {
                    paramPath = $"param/drawparam/{f}";

                    try
                    {
                        var data = TargetFS.GetFile(paramPath).GetData();
                        using var bnd = BND3.Read(data);
                        LoadParamFromBinder(bnd, ref _params, out _paramVersion);
                    }
                    catch (Exception e)
                    {
                        Smithbox.LogError(this,
                            LOC.Get("PARAM_Data_Failed_to_Load_DrawParam", paramPath, Name), e);

                        successfulLoad = false;
                    }
                }
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_DES()
    {
        var successfulSave = true;

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);

        var paramPath = GetGameParam_DES(fs);

        if (!fs.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        var data = fs.GetFile(paramPath).GetData().ToArray();

        using var paramBnd = BND3.Read(fs.GetFile(paramPath).GetData());


        if (ShouldWriteBinder(paramBnd))
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
                }
            }

            // Write all gameparam variations since we don't know which one the the game will use.
            // Compressed
            paramBnd.Compression = DCX.Type.DCX_EDGE;
            var naParamPath = Path.Join("param", "gameparam", "gameparamna.parambnd.dcx");

            if (fs.FileExists(naParamPath))
            {
                WriteParamFile(fs, toFs, naParamPath, paramBnd);
            }

            WriteParamFile(fs, toFs, Path.Join("param", "gameparam", "gameparam.parambnd.dcx"), paramBnd);

            // Decompressed
            paramBnd.Compression = DCX.Type.None;
            naParamPath = Path.Join("param", "gameparam", "gameparamna.parambnd");
            if (fs.FileExists(naParamPath))
            {
                WriteParamFile(fs, toFs, naParamPath, paramBnd);
            }

            WriteParamFile(fs, toFs, Path.Join("param", "gameparam", "gameparam.parambnd"), paramBnd);
        }

        // Drawparam
        List<string> drawParambndPaths = new();
        if (fs.DirectoryExists(Path.Join("param", "drawparam")))
        {
            foreach (var bnd in fs.GetFileNamesWithExtensions(Path.Join("param", "drawparam"), ".parambnd", ".parambnd.dcx"))
            {
                drawParambndPaths.Add(bnd);
            }

            foreach (var bnd in drawParambndPaths)
            {
                using var drawParamBnd = BND3.Read(fs.GetFile(bnd).GetData());

                if (!ShouldWriteBinder(drawParamBnd))
                    continue;

                foreach (BinderFile p in drawParamBnd.Files)
                {
                    if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                    {
                        p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
                    }
                }

                WriteParamFile(fs, toFs, Path.Join("param", "drawparam", Path.GetFileName(bnd)), drawParamBnd);
            }
        }


        return successfulSave;
    }

    /// <summary>
    /// Checks for DeS paramBNDs and returns the name of the parambnd with the highest priority.
    /// </summary>
    private string GetGameParam_DES(VirtualFileSystem fs)
    {
        var name = Path.Join("param", "gameparam", "gameparamna.parambnd.dcx");

        if (fs.FileExists($@"{name}"))
        {
            return name;
        }

        name = Path.Join("param", "gameparam", "gameparamna.parambnd");
        if (fs.FileExists($@"{name}"))
        {
            return name;
        }

        name = Path.Join("param", "gameparam", "gameparam.parambnd.dcx");
        if (fs.FileExists($@"{name}"))
        {
            return name;
        }

        name = Path.Join("param", "gameparam", "gameparam.parambnd");
        if (fs.FileExists($@"{name}"))
        {
            return name;
        }

        return name;
    }

    #endregion

    #region Dark Souls
    private bool LoadParameters_DS1()
    {
        var successfulLoad = true;

        var paramPath = GetGameParam_DS1(TargetFS);

        if (!TargetFS.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", paramPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(paramPath).GetData();
                using var bnd = BND3.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }

            // Draw Params
            foreach (var f in TargetFS.FsRoot.GetDirectory("param")?.GetDirectory("drawparam")?.EnumerateFileNames() ?? [])
            {
                if (f.EndsWith(".parambnd.dcx"))
                {
                    paramPath = $"param/drawparam/{f}";

                    try
                    {
                        var data = TargetFS.GetFile(paramPath).GetData();
                        using var bnd = BND3.Read(data);
                        LoadParamFromBinder(bnd, ref _params, out _paramVersion);
                    }
                    catch (Exception e)
                    {
                        Smithbox.LogError(this,
                            LOC.Get("PARAM_Data_Failed_to_Load_DrawParam", paramPath, Name), e);

                        successfulLoad = false;
                    }
                }
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_DS1()
    {
        var successfulSave = true;

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);

        string param = Path.Join("param", "GameParam", "GameParam.parambnd");
        if (!fs.FileExists(param))
        {
            param += ".dcx";
            if (!fs.FileExists(param))
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

                return false;
            }
        }

        using var paramBnd = BND3.Read(fs.GetFile(param).GetData());


        if (ShouldWriteBinder(paramBnd))
        {
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
                }
            }

            WriteParamFile(fs, toFs, Path.Join("param", "GameParam", "GameParam.parambnd"), paramBnd);
        }

        if (fs.DirectoryExists(Path.Join("param", "DrawParam")))
        {
            foreach (var bnd in fs.GetFileNamesWithExtensions(Path.Join("param", "DrawParam"), ".parambnd"))
            {
                using var drawParamBnd = BND3.Read(fs.GetFile(bnd).GetData());

                if (!ShouldWriteBinder(drawParamBnd))
                    continue;

                foreach (BinderFile p in drawParamBnd.Files)
                {
                    if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                    {
                        p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
                    }
                }

                WriteParamFile(fs, toFs, Path.Join("param", "DrawParam", Path.GetFileName(bnd)), drawParamBnd);
            }
        }


        return successfulSave;
    }

    public string GetGameParam_DS1(VirtualFileSystem fs)
    {
        var name = Path.Join("param", "GameParam", "GameParam.parambnd");
        if (fs.FileExists($@"{name}"))
        {
            return name;
        }

        name = Path.Join("param", "GameParam", "GameParam.parambnd.dcx");
        if (fs.FileExists($@"{name}"))
        {
            return name;
        }
        return name;
    }
    #endregion

    #region Dark Souls Remastered
    private bool LoadParameters_DS1R()
    {
        var successfulLoad = true;

        var paramPath = Path.Join("param", "GameParam", "GameParam.parambnd.dcx");

        if (!TargetFS.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", paramPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(paramPath).GetData();
                using var bnd = BND3.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }

            // Draw Params
            foreach (var f in TargetFS.FsRoot.GetDirectory("param")?.GetDirectory("drawparam")?.EnumerateFileNames() ?? [])
            {
                if (f.EndsWith(".parambnd.dcx"))
                {
                    paramPath = $"param/drawparam/{f}";

                    try
                    {
                        var data = TargetFS.GetFile(paramPath).GetData();
                        using var bnd = BND3.Read(data);
                        LoadParamFromBinder(bnd, ref _params, out _paramVersion);
                    }
                    catch (Exception e)
                    {
                        Smithbox.LogError(this,
                            LOC.Get("PARAM_Data_Failed_to_Load_DrawParam", paramPath, Name), e);

                        successfulLoad = false;
                    }
                }
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_DS1R()
    {
        var successfulSave = true;

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project); ;
        string param = Path.Join("param", "GameParam", "GameParam.parambnd.dcx");

        if (!fs.FileExists(param))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        using var paramBnd = BND3.Read(fs.GetFile(param).GetData());


        if (ShouldWriteBinder(paramBnd))
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
                }
            }
            WriteParamFile(fs, toFs, Path.Join("param", "GameParam", "GameParam.parambnd.dcx"), paramBnd);
        }

        //DrawParam
        if (fs.DirectoryExists(Path.Join("param", "DrawParam")))
        {
            foreach (var bnd in fs.GetFileNamesWithExtensions(Path.Join("param", "DrawParam"), ".parambnd.dcx"))
            {
                using var drawParamBnd = BND3.Read(fs.GetFile(bnd).GetData());

                if (!ShouldWriteBinder(drawParamBnd))
                    continue;

                foreach (BinderFile p in drawParamBnd.Files)
                {
                    if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                    {
                        p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
                    }
                }

                WriteParamFile(fs, toFs, Path.Join("param", "DrawParam", Path.GetFileName(bnd)), drawParamBnd);
            }
        }


        return successfulSave;
    }
    #endregion

    #region Dark Souls II
    private bool LoadParameters_DS2()
    {
        var successfulLoad = true;

        var paramPath = $@"enc_regulation.bnd.dcx";
        var enemyPath = $@"Param\\EnemyParam.param";

        if (!TargetFS.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", paramPath, Name));

            successfulLoad = false;
        }

        // Load loose params (prioritizing ones in mod folder)
        List<string> looseParams = ProjectUtils.GetLooseParamsInDir(TargetFS, "");

        BND4 paramBnd = null;
        byte[] data = TargetFS.GetFile(paramPath).GetData().ToArray();

        if (!BND4.Is(data))
        {
            try
            {
                paramBnd = SFUtil.DecryptDS2Regulation(data);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_Encrypted_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }
        }
        else
        {
            try
            {
                paramBnd = BND4.Read(data);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }
        }

        BinderFile bndfile = paramBnd.Files.Find(x => Path.GetFileName(x.Name) == "EnemyParam.param");

        if (bndfile != null)
        {
            EnemyParam = Param.Read(bndfile.Bytes);
        }

        // Otherwise the param is a loose param
        if (TargetFS.FileExists(enemyPath))
        {
            var paramData = TargetFS.GetFile(enemyPath).GetData();
            EnemyParam = Param.Read(paramData);
        }

        if (EnemyParam is { ParamType: not null })
        {
            try
            {
                PARAMDEF def = Project.Handler.ParamData.ParamDefs[EnemyParam.ParamType];
                EnemyParam.ApplyParamdef(def);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Apply_ParamDef_Bank", EnemyParam.ParamType, Name), e);

                successfulLoad = false;
            }
        }

        LoadParamFromBinder(paramBnd, ref _params, out _paramVersion);

        foreach (var p in looseParams)
        {
            var name = Path.GetFileNameWithoutExtension(p);
            Param lp;

            // One unreadable loose param is skipped (and left unchanged on save); the rest still load
            try
            {
                lp = Param.Read(TargetFS.GetFile(p).GetData());
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("PARAM_Data_Failed_Read_Param", name, Name), e);
                continue;
            }

            var fname = lp.ParamType;

            if (fname is "GENERATOR_DBG_LOCATION_PARAM")
                continue;

            try
            {
                if (CFG.Current.ParamEditor.ParamEditor_Loose_Param_Mode_DS2)
                {
                    // Loose params: override params already loaded via regulation
                    PARAMDEF def = Project.Handler.ParamData.ParamDefs[lp.ParamType];
                    lp.ApplyParamdef(def);
                    _params[name] = lp;
                }
                else
                {
                    // Non-loose params: do not override params already loaded via regulation
                    if (!Params.ContainsKey(name))
                    {
                        PARAMDEF def = Project.Handler.ParamData.ParamDefs[lp.ParamType];
                        lp.ApplyParamdef(def);
                        _params.Add(name, lp);
                    }
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Apply_ParamDef_Bank", fname, Name), e);

                successfulLoad = false;
            }
        }

        paramBnd.Dispose();

        return successfulLoad;
    }

    private bool SaveParameters_DS2()
    {
        // No need to duplicate code here
        var successfulSave = SaveParameters_DS2S();

        return successfulSave;
    }
    #endregion

    #region Dark Souls II: Scholar of the First Sin
    private bool LoadParameters_DS2S()
    {
        var successfulLoad = true;

        var paramPath = $@"enc_regulation.bnd.dcx";
        var enemyPath = $@"Param\\EnemyParam.param";

        if (!TargetFS.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", paramPath, Name));

            successfulLoad = false;
        }

        // Load loose params (prioritizing ones in mod folder)
        List<string> looseParams = ProjectUtils.GetLooseParamsInDir(TargetFS, "");

        BND4 paramBnd = null;
        byte[] data = TargetFS.GetFile(paramPath).GetData().ToArray();

        if (!BND4.Is(data))
        {
            try
            {
                paramBnd = SFUtil.DecryptDS2Regulation(data);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_Encrypted_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }
        }
        else
        {
            try
            {
                paramBnd = BND4.Read(data);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }
        }

        BinderFile bndfile = paramBnd.Files.Find(x => Path.GetFileName(x.Name) == "EnemyParam.param");

        if (bndfile != null)
        {
            EnemyParam = Param.Read(bndfile.Bytes);
        }

        // Otherwise the param is a loose param
        if (TargetFS.FileExists(enemyPath))
        {
            var paramData = TargetFS.GetFile(enemyPath).GetData();
            EnemyParam = Param.Read(paramData);
        }

        if (EnemyParam is { ParamType: not null })
        {
            try
            {
                PARAMDEF def = Project.Handler.ParamData.ParamDefs[EnemyParam.ParamType];
                EnemyParam.ApplyParamdef(def);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Apply_ParamDef_Bank", EnemyParam.ParamType, Name), e);

                successfulLoad = false;
            }
        }

        LoadParamFromBinder(paramBnd, ref _params, out _paramVersion);

        foreach (var p in looseParams)
        {
            var name = Path.GetFileNameWithoutExtension(p);
            Param lp;

            // One unreadable loose param is skipped (and left unchanged on save); the rest still load
            try
            {
                lp = Param.Read(TargetFS.GetFile(p).GetData());
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("PARAM_Data_Failed_Read_Param", name, Name), e);
                continue;
            }

            var fname = lp.ParamType;

            if (fname is "GENERATOR_DBG_LOCATION_PARAM")
                continue;

            try
            {
                if (CFG.Current.ParamEditor.ParamEditor_Loose_Param_Mode_DS2)
                {
                    // Loose params: override params already loaded via regulation
                    PARAMDEF def = Project.Handler.ParamData.ParamDefs[lp.ParamType];
                    lp.ApplyParamdef(def);
                    _params[name] = lp;
                }
                else
                {
                    // Non-loose params: do not override params already loaded via regulation
                    if (!Params.ContainsKey(name))
                    {
                        PARAMDEF def = Project.Handler.ParamData.ParamDefs[lp.ParamType];
                        lp.ApplyParamdef(def);
                        _params.Add(name, lp);
                    }
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Apply_ParamDef_Bank", fname, Name), e);

                successfulLoad = false;
            }
        }

        paramBnd.Dispose();

        return successfulLoad;
    }

    private bool SaveParameters_DS2S()
    {
        var successfulSave = true;

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);
        string paramPath = @"enc_regulation.bnd.dcx";

        if (!fs.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        BND4 paramBnd;
        var data = fs.GetFile(paramPath).GetData().ToArray();
        if (!BND4.Is(data))
        {
            // Decrypt the file
            paramBnd = SFUtil.DecryptDS2Regulation(data);

            // Since the file is encrypted, check for a backup. If it has none, then make one and write a decrypted one.
            if (!toFs.FileExists($"{paramPath}.bak"))
            {
                if (CFG.Current.Project.Project_Enable_Backup_Saves)
                {
                    toFs.WriteFile($"{paramPath}.bak", data);
                }
            }
            toFs.WriteFile(paramPath, paramBnd.Write());
        }
        else
        {
            paramBnd = BND4.Read(data);
        }

        var writeRegulation = true;

        if (!CFG.Current.ParamEditor.ParamEditor_Loose_Param_Mode_DS2)
        {
            // Save params non-loosely: Replace params regulation and write remaining params loosely.
            if (paramBnd.Files.Find(e => e.Name.EndsWith(".param")) == null)
            {
                if (CFG.Current.ParamEditor.ParamEditor_Repack_Loose_Params_DS2)
                {
                    paramBnd.Dispose();
                    paramPath = $@"enc_regulation.bnd.dcx";
                    data = Project.VFS.VanillaFS.GetFile(paramPath).GetData().ToArray();

                    if (!BND4.Is(data))
                    {
                        // Decrypt the file.
                        paramBnd = SFUtil.DecryptDS2Regulation(data);

                        // Since the file is encrypted, check for a backup. If it has none, then make one and write a decrypted one.
                        if (!toFs.FileExists($@"{paramPath}.bak"))
                        {
                            if (CFG.Current.Project.Project_Enable_Backup_Saves)
                            {
                                toFs.WriteFile($"{paramPath}.bak", data);
                            }

                            toFs.WriteFile(paramPath, paramBnd.Write());
                        }
                    }
                    else
                    {
                        paramBnd = BND4.Read(data);
                    }
                }
            }

            // Row names are stripped for the whole save by Save() (too many row names can cause DS2 to crash)
            writeRegulation = ShouldWriteBinder(paramBnd);

            foreach (KeyValuePair<string, Param> p in Params)
            {
                BinderFile bnd = paramBnd.Files.Find(e => Path.GetFileNameWithoutExtension(e.Name) == p.Key);

                if (bnd != null)
                {
                    // Regulation contains this param, overwrite it.
                    if (writeRegulation)
                    {
                        bnd.Bytes = p.Value.Write();
                    }
                }
                else
                {
                    // Regulation does not contain this param, write param loosely.
                    if (ShouldWriteLooseParam(p.Key))
                    {
                        WriteParamFile(fs, toFs, Path.Join("Param", $"{p.Key}.param"), p.Value);
                    }
                }
            }
        }
        else if (CFG.Current.ParamEditor.ParamEditor_Loose_Param_Mode_DS2)
        {
            // Save params loosely: Strip params from regulation and write all params loosely.

            List<BinderFile> newFiles = new();
            foreach (BinderFile p in paramBnd.Files)
            {
                // Strip params from regulation bnd
                if (!p.Name.Contains(".PARAM", StringComparison.OrdinalIgnoreCase))
                {
                    newFiles.Add(p);
                }
            }

            paramBnd.Files = newFiles;

            // Write params to loose files. Row names are stripped for the whole save by Save().
            foreach (KeyValuePair<string, Param> p in Params)
            {
                if (ShouldWriteLooseParam(p.Key))
                {
                    WriteParamFile(fs, toFs, Path.Join("Param", $"{p.Key}.param"), p.Value);
                }
            }
        }

        // In loose mode the regulation has its params stripped, which only needs writing once something has changed
        if (writeRegulation)
        {
            WriteParamFile(fs, toFs, @"enc_regulation.bnd.dcx", paramBnd);
        }

        paramBnd.Dispose();

        return successfulSave;
    }
    #endregion

    #region Dark Souls III
    /// <summary>
    /// Dark Souls III
    /// </summary>
    private bool LoadParameters_DS3()
    {
        var successfulLoad = true;

        var looseFilePath = $@"param\\gameparam\\gameparam_dlc2.parambnd.dcx";
        var packedFilePath = $@"Data0.bdt";

        if (!TargetFS.FileExists(packedFilePath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", packedFilePath, Name));

            successfulLoad = false;
        }
        else
        {
            if (CFG.Current.ParamEditor.ParamEditor_Loose_Param_Mode_DS3 && TargetFS.FileExists(looseFilePath))
            {
                try
                {
                    var data = TargetFS.GetFile(looseFilePath).GetData();
                    using var bnd = BND4.Read(data);
                    LoadParamFromBinder(bnd, ref _params, out _paramVersion);
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this,
                        LOC.Get("PARAM_Data_Failed_to_Load_GameParam", looseFilePath, Name), e);

                    successfulLoad = false;
                }
            }
            else
            {
                try
                {
                    var data = TargetFS.GetFile(packedFilePath).GetData().ToArray();
                    using var bnd = SFUtil.DecryptDS3Regulation(data);
                    LoadParamFromBinder(bnd, ref _params, out _paramVersion);
                }
                catch (Exception e)
                {
                    Smithbox.LogError(this,
                        LOC.Get("PARAM_Data_Failed_to_Load_GameParam", packedFilePath, Name), e);

                    successfulLoad = false;
                }
            }
        }

        // Stay Params
        StayParams = new();
        // Vanilla DS3 ships no stayparam container; the 5 stay params live inside Data0.bdt
        if (TargetFS.FileExists(packedFilePath))
        {
            try
            {
                var data = TargetFS.GetFile(packedFilePath).GetData().ToArray();
                using var bnd = SFUtil.DecryptDS3Regulation(data);

                // Load DS3 stay params
                foreach (BinderFile f in bnd.Files)
                {
                    if (!f.Name.EndsWith(".stayparam", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    var paramName = Path.GetFileNameWithoutExtension(f.Name.Replace('\\', Path.DirectorySeparatorChar));

                    if (StayParams.ContainsKey(paramName))
                    {
                        continue;
                    }

                    var paramType = Project.Handler.ParamData.ParamTypeInfo.Mapping.FirstOrDefault(e => e.Key == paramName);

                    PARAMDEF def = Project.Handler.ParamData.ParamDefs[paramType.Value];

                    try
                    {
                        var structParam = StructParam.Read(f.Bytes, def);

                        StayParams.Add(paramName, structParam);
                    }
                    catch
                    {
                        Smithbox.LogError(this,
                            LOC.Get("PARAM_Data_Failed_to_Load_StayParam", paramName));
                    }
                }
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", packedFilePath, Name), e);
            }
        }

        LoadDrawParams_DS3();

        return successfulLoad;
    }

    /// <summary>
    /// Draw params: param/drawparam/aXX_drawparam.parambnd.dcx (and default_drawparam), BND4 binders of light, fog,
    /// shadow, LOD and other bank params (mXX_LightBank...). Optional: a missing or unreadable binder doesn't fail the
    /// load. The folder also holds gparam binders (.gparambnd.dcx), which are not params.
    /// </summary>
    private void LoadDrawParams_DS3()
    {
        foreach (var f in TargetFS.FsRoot.GetDirectory("param")?.GetDirectory("drawparam")?.EnumerateFileNames() ?? [])
        {
            if (!f.EndsWith(".parambnd.dcx", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var paramPath = $"param/drawparam/{f}";

            try
            {
                var data = TargetFS.GetFile(paramPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_DrawParam", paramPath, Name), e);
            }
        }
    }

    /// <summary>
    /// Writes each draw param binder that holds a modified param (or, with unmodified saves allowed, a param that
    /// differs from vanilla). A param loaded under a tentative ParamType (default_LodBank, see Param Type Info) is
    /// written with its original ParamType.
    /// </summary>
    private void SaveDrawParams_DS3(VirtualFileSystem fs, VirtualFileSystem toFs)
    {
        var drawParamDir = Path.Join("param", "drawparam");

        if (!fs.DirectoryExists(drawParamDir))
        {
            return;
        }

        static string ParamNameOf(BinderFile f) => Path.GetFileNameWithoutExtension(f.Name.Replace('\\', Path.DirectorySeparatorChar));

        foreach (var bndPath in fs.GetFileNamesWithExtensions(drawParamDir, ".parambnd.dcx"))
        {
            BND4 drawParamBnd;

            try
            {
                drawParamBnd = BND4.Read(fs.GetFile(bndPath).GetData());
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_DrawParam", bndPath, Name), e);
                continue;
            }

            using (drawParamBnd)
            {
                var names = drawParamBnd.Files.Select(ParamNameOf).ToList();
                var isDirty = names.Any(IsParamDirty);
                var isTouched = CFG.Current.ParamEditor.ParamEditor_Allow_Unmodified_Save &&
                    names.Any(n => VanillaDiffCache?.GetValueOrDefault(n, null) is { } diff && diff.Any());

                if (!isDirty && !isTouched)
                {
                    continue;
                }

                foreach (BinderFile p in drawParamBnd.Files)
                {
                    if (!Params.TryGetValue(ParamNameOf(p), out Param paramFile))
                    {
                        continue;
                    }

                    if (_usedTentativeParamTypes.TryGetValue(ParamNameOf(p), out var oldParamType))
                    {
                        var prevParamType = paramFile.ParamType;
                        paramFile.ParamType = oldParamType ?? "";
                        p.Bytes = paramFile.Write();
                        paramFile.ParamType = prevParamType;
                        continue;
                    }

                    p.Bytes = paramFile.Write();
                }

                WriteParamFile(fs, toFs, Path.Join(drawParamDir, Path.GetFileName(bndPath)), drawParamBnd);
            }
        }
    }

    private bool SaveParameters_DS3()
    {
        var successfulSave = true;

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);
        string param = @"Data0.bdt";

        if (!fs.FileExists(param))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        var data = fs.GetFile(param).GetData().ToArray();

        BND4 paramBnd = SFUtil.DecryptDS3Regulation(data);


        // Replace params with edited ones
        foreach (BinderFile p in paramBnd.Files)
        {
            if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
            {
                p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
            }
            // Stay params sit next to the params inside Data0.bdt
            else if (StayParams.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
            {
                p.Bytes = StayParams[Path.GetFileNameWithoutExtension(p.Name)].Write();
            }
        }

        // If not loose write out the new regulation
        if (!CFG.Current.ParamEditor.ParamEditor_Loose_Param_Mode_DS3)
        {
            if (ShouldWriteBinder(paramBnd))
            {
                WriteParamFile(fs, toFs, @"Data0.bdt", paramBnd, ProjectType.DS3);
            }
        }
        else
        {
            // Otherwise write them out as parambnds
            BND4 paramBND = new()
            {
                BigEndian = false,
                Compression = DCX.Type.DCX_DFLT_10000_44_9,
                Extended = 0x04,
                Unk04 = false,
                Unk05 = false,
                Format = Binder.Format.Compression | Binder.Format.Flag6 | Binder.Format.LongOffsets |
                         Binder.Format.Names1,
                Unicode = true,
                Files = paramBnd.Files.Where(f => f.Name.EndsWith(".param")).ToList()
            };

            if (ShouldWriteBinder(paramBND))
            {
                WriteParamFile(fs, toFs, Path.Join("param", "gameparam", "gameparam_dlc2.parambnd.dcx"), paramBND);
            }

            // Flush stay params to Data0.bdt
            var isStayParamsDirty = CFG.Current.ParamEditor.ParamEditor_Allow_Unmodified_Save || StayParams.Keys.Any(IsParamDirty);

            if (StayParams.Count > 0 && isStayParamsDirty)
            {
                WriteParamFile(fs, toFs, @"Data0.bdt", paramBnd, ProjectType.DS3);
            }
        }

        SaveDrawParams_DS3(fs, toFs);

        return successfulSave;
    }
    #endregion

    #region Bloodborne
    private bool LoadParameters_BB()
    {
        var successfulLoad = true;

        var paramPath = Path.Join("param", "gameparam", "gameparam.parambnd.dcx");

        if (!TargetFS.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", paramPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(paramPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_BB()
    {
        var successfulSave = true;

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);
        string param = Path.Join("param", "gameparam", "gameparam.parambnd.dcx");

        if (!fs.FileExists(param))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        var data = fs.GetFile(param).GetData().ToArray();

        var paramBnd = BND4.Read(data);


        if (ShouldWriteBinder(paramBnd))
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    p.Bytes = Params[Path.GetFileNameWithoutExtension(p.Name)].Write();
                }
            }

            WriteParamFile(fs, toFs, Path.Join("param", "gameparam", "gameparam.parambnd.dcx"), paramBnd);
        }


        return successfulSave;
    }
    #endregion

    #region Sekiro: Shadows Die Twice
    private bool LoadParameters_SDT()
    {
        var successfulLoad = true;

        var paramPath = Path.Join("param", "gameparam", "gameparam.parambnd.dcx");

        if (!TargetFS.FileExists(paramPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", paramPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(paramPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", paramPath, Name), e);

                successfulLoad = false;
            }
        }

        // Graphics Config Param: the Gconfig_* quality tables and GraphicsConfig presets.
        // Optional: a missing or unreadable file doesn't fail the load, as the game params are what matters.
        var graphicsParamPath = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");

        if (TargetFS.FileExists(graphicsParamPath))
        {
            try
            {
                var data = TargetFS.GetFile(graphicsParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GraphicsParam", graphicsParamPath, Name), e);
            }
        }

        LoadFarModelParams_SDT();

        return successfulLoad;
    }

    /// <summary>
    /// Far model params are loose per-map files: map/mXX_XX_XX_XX/mXX_XX_XX_XX_farmodel.param.dcx
    /// </summary>
    private void LoadFarModelParams_SDT()
    {
        FarModelParams = new();

        foreach (var mapId in TargetFS.FsRoot.GetDirectory("map")?.EnumerateDirectoryNames() ?? [])
        {
            var paramName = $"{mapId}_farmodel";
            var paramPath = $"map/{mapId}/{paramName}.param.dcx";

            if (!TargetFS.FileExists(paramPath) || _params.ContainsKey(paramName))
            {
                continue;
            }

            try
            {
                var curParam = Param.Read(TargetFS.GetFile(paramPath).GetData());

                if (!Project.Handler.ParamData.ParamDefs.TryGetValue(curParam.ParamType ?? "", out var def))
                {
                    Smithbox.LogError(this, LOC.Get("PARAM_Data_Missing_ParamDef_ParamType", paramName, curParam.ParamType));
                    continue;
                }

                curParam.ApplyParamdef(def, _paramVersion, paramName);

                _params.Add(paramName, curParam);
                FarModelParams.Add(paramName, paramPath);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_FarModelParam", paramPath, Name), e);
            }
        }
    }

    private bool SaveParameters_SDT()
    {
        var successfulSave = true;

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);
        string param = Path.Join("param", "gameparam", "gameparam.parambnd.dcx");

        if (!fs.FileExists(param))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        var data = fs.GetFile(param).GetData().ToArray();

        var paramBnd = BND4.Read(data);

        void OverwriteParamsSDT(BND4 bnd)
        {
            // Replace params with edited ones
            foreach (BinderFile p in bnd.Files)
            {
                var paramName = Path.GetFileNameWithoutExtension(p.Name);
                if (Params.TryGetValue(paramName, out Param paramFile))
                {
                    IReadOnlyList<Param.Row> backup = paramFile.Rows;

                    if (_usedTentativeParamTypes.TryGetValue(paramName, out var oldParamType))
                    {
                        // This param was given a tentative ParamType, return original ParamType if possible.
                        oldParamType ??= "";
                        var prevParamType = paramFile.ParamType;
                        paramFile.ParamType = oldParamType;

                        p.Bytes = paramFile.Write();
                        paramFile.ParamType = prevParamType;
                        paramFile.Rows = backup;
                        continue;
                    }

                    p.Bytes = paramFile.Write();
                    paramFile.Rows = backup;
                }
            }
        }

        if (ShouldWriteBinder(paramBnd))
        {
            OverwriteParamsSDT(paramBnd);
            WriteParamFile(fs, toFs, Path.Join("param", "gameparam", "gameparam.parambnd.dcx"), paramBnd);
        }

        // Graphics Config Param (optional, as in LoadParameters_SDT)
        var graphicsParam = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");

        if (fs.TryGetFile(graphicsParam, out var graphicsParamF))
        {
            using var graphicsParams = BND4.Read(graphicsParamF.GetData());

            if (ShouldWriteSecondaryBinder(graphicsParams, () => ParamUtils.IsGraphicsParamTouched(Project, this)))
            {
                OverwriteParamsSDT(graphicsParams);
                WriteParamFile(fs, toFs, graphicsParam, graphicsParams);
            }
        }

        // Far model params are written back to their loose map files
        foreach (var (paramName, paramPath) in FarModelParams)
        {
            if (!ShouldWriteLooseParam(paramName) || !Params.TryGetValue(paramName, out Param farModelParam))
            {
                continue;
            }

            WriteParamFile(fs, toFs, paramPath, farModelParam);
        }


        return successfulSave;
    }
    #endregion

    #region Elden Ring
    private bool LoadParameters_ER()
    {
        var successfulLoad = true;

        var gameParamPath = $@"regulation.bin";
        var systemParamPath = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");

        if (!TargetFS.FileExists(gameParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", gameParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(gameParamPath).GetData().ToArray();
                using BND4 bnd = SFUtil.DecryptERRegulation(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", gameParamPath, Name), e);

                successfulLoad = false;
            }
        }

        if (!TargetFS.FileExists(systemParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", systemParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(systemParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_SystemParam", systemParamPath, Name), e);

                successfulLoad = false;
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_ER()
    {
        var successfulSave = true;

        void OverwriteParamsER(BND4 paramBnd)
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    Param paramFile = Params[Path.GetFileNameWithoutExtension(p.Name)];
                    IReadOnlyList<Param.Row> backup = paramFile.Rows;

                    p.Bytes = paramFile.Write();
                    paramFile.Rows = backup;
                }
            }
        }

        var sourceFs = Project.VFS.FS;
        var gameFs = Project.VFS.VanillaRealFS;
        var writeFs = ProjectUtils.GetFilesystemForWrite(Project);

        string param = @"regulation.bin";

        if (!sourceFs.FileExists(param))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        var data = sourceFs.GetFile(param).GetData().ToArray();

        // Use the game root version in this case
        if (!sourceFs.FileExists(param) || _pendingUpgrade)
        {
            data = gameFs.GetFile(param).GetData().ToArray();
        }

        BND4 regParams = SFUtil.DecryptERRegulation(data);


        if (ShouldWriteBinder(regParams))
        {
            OverwriteParamsER(regParams);

            WriteParamFile(sourceFs, writeFs, @"regulation.bin", regParams, ProjectType.ER);
        }

        var sysParam = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");

        if (!sourceFs.FileExists(sysParam))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_System_Param_Path", Name));

            return false;
        }

        if (sourceFs.TryGetFile(sysParam, out var sysParamF))
        {
            using var sysParams = BND4.Read(sysParamF.GetData());

            if (ShouldWriteSecondaryBinder(sysParams, () => ParamUtils.IsSystemParamTouched(Project, this)))
            {
                OverwriteParamsER(sysParams);
                WriteParamFile(sourceFs, writeFs, Path.Join("param", "systemparam", "systemparam.parambnd.dcx"), sysParams);
            }
        }

        return successfulSave;
    }
    #endregion

    #region Armored Core VI: Fires of Rubicon
    private bool LoadParameters_AC6()
    {
        var successfulLoad = true;

        var dataPath = Project.Descriptor.DataPath;
        var projectPath = Project.Descriptor.ProjectPath;

        var gameParamPath = $@"regulation.bin";
        var systemParamPath = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");
        var graphicsParamPath = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");
        var eventParamPath = Path.Join("param", "eventparam", "eventparam.parambnd.dcx");

        // Game Param
        if (!TargetFS.FileExists(gameParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", gameParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(gameParamPath).GetData().ToArray();
                using BND4 bnd = SFUtil.DecryptAC6Regulation(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", gameParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // System Param
        if (!TargetFS.FileExists(systemParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", systemParamPath, Name));
            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(systemParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_SystemParam", systemParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // Graphics Param
        if (!TargetFS.FileExists(graphicsParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", graphicsParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(graphicsParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GraphicsParam", graphicsParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // Event Param
        if (!TargetFS.FileExists(eventParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", eventParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(eventParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_EventParam", eventParamPath, Name), e);

                successfulLoad = false;
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_AC6()
    {
        var successfulSave = true;

        void OverwriteParamsAC6(BND4 paramBnd)
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                var paramName = Path.GetFileNameWithoutExtension(p.Name);
                if (Params.TryGetValue(paramName, out Param paramFile))
                {
                    IReadOnlyList<Param.Row> backup = paramFile.Rows;

                    if (_usedTentativeParamTypes.TryGetValue(paramName, out var oldParamType))
                    {
                        // This param was given a tentative ParamType, return original ParamType if possible.
                        oldParamType ??= "";
                        var prevParamType = paramFile.ParamType;
                        paramFile.ParamType = oldParamType;

                        p.Bytes = paramFile.Write();
                        paramFile.ParamType = prevParamType;
                        paramFile.Rows = backup;
                        continue;
                    }

                    p.Bytes = paramFile.Write();
                    paramFile.Rows = backup;
                }
            }
        }

        var sourceFs = Project.VFS.FS;
        var gameFs = Project.VFS.VanillaRealFS;
        var writeFs = ProjectUtils.GetFilesystemForWrite(Project);

        string param = @"regulation.bin";
        if (!sourceFs.FileExists(param))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        var data = sourceFs.GetFile(param).GetData().ToArray();

        // Use the game root version in this case
        if (!sourceFs.FileExists(param) || _pendingUpgrade)
        {
            data = gameFs.GetFile(param).GetData().ToArray();
        }

        BND4 regParams = SFUtil.DecryptAC6Regulation(data);


        if (ShouldWriteBinder(regParams))
        {
            OverwriteParamsAC6(regParams);
            WriteParamFile(sourceFs, writeFs, @"regulation.bin", regParams, ProjectType.AC6);
        }

        var sysParam = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");

        if (!sourceFs.FileExists(sysParam))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_System_Param_Path", Name));

            return false;
        }

        if (sourceFs.TryGetFile(sysParam, out var sysParamF))
        {
            using var sysParams = BND4.Read(sysParamF.GetData());

            if (ShouldWriteSecondaryBinder(sysParams, () => ParamUtils.IsSystemParamTouched(Project, this)))
            {
                OverwriteParamsAC6(sysParams);
                WriteParamFile(sourceFs, writeFs, sysParam, sysParams);
            }
        }

        var graphicsParam = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");

        if (!sourceFs.FileExists(sysParam))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Graphics_Param_Path", Name));

            return false;
        }

        if (sourceFs.TryGetFile(graphicsParam, out var graphicsParamF))
        {
            using var graphicsParams = BND4.Read(graphicsParamF.GetData());

            if (ShouldWriteSecondaryBinder(graphicsParams, () => ParamUtils.IsGraphicsParamTouched(Project, this)))
            {
                OverwriteParamsAC6(graphicsParams);
                WriteParamFile(sourceFs, writeFs, graphicsParam, graphicsParams);
            }
        }

        var eventParam = Path.Join("param", "eventparam", "eventparam.parambnd.dcx");

        if (!sourceFs.FileExists(eventParam))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Event_Param_Path", Name));

            return false;
        }

        if (sourceFs.TryGetFile(eventParam, out var eventParamF))
        {
            using var eventParams = BND4.Read(eventParamF.GetData());

            if (ShouldWriteSecondaryBinder(eventParams, () => ParamUtils.IsEventParamTouched(Project, this)))
            {
                OverwriteParamsAC6(eventParams);
                WriteParamFile(sourceFs, writeFs, eventParam, eventParams);
            }
        }


        return successfulSave;
    }
    #endregion

    #region Elden Ring: Nightreign
    private bool LoadParameters_NR()
    {
        var successfulLoad = true;

        var gameParamPath = $@"regulation.bin";
        var systemParamPath = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");
        var eventParamPath = Path.Join("param", "eventparam", "eventparam.parambnd.dcx");

        if (!TargetFS.FileExists(gameParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", gameParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(gameParamPath).GetData().ToArray();
                using BND4 bnd = SFUtil.DecryptNightreignRegulation(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", gameParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // System Param
        if (!TargetFS.FileExists(systemParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", systemParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(systemParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_SystemParam", systemParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // Event Param
        if (!TargetFS.FileExists(eventParamPath))
        {
            //Smithbox.LogError(this, $"[{Project.ProjectName}:Param Editor:{Name}] Failed to find {eventParamPath}", LogPriority.High);
            //successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(eventParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_EventParam", eventParamPath, Name), e);

                successfulLoad = false;
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_NR()
    {
        var successfulSave = true;

        void OverwriteParamsNR(BND4 paramBnd)
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    Param paramFile = Params[Path.GetFileNameWithoutExtension(p.Name)];
                    IReadOnlyList<Param.Row> backup = paramFile.Rows;

                    p.Bytes = paramFile.Write();
                    paramFile.Rows = backup;
                }
            }
        }

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);
        string param = @"regulation.bin";

        if (!fs.FileExists(param))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

            return false;
        }

        var sourceFs = Project.VFS.FS;
        var gameFs = Project.VFS.VanillaRealFS;
        var data = fs.GetFile(param).GetData().ToArray();

        // Use the game root version in this case
        if (!sourceFs.FileExists(param) || _pendingUpgrade)
        {
            data = gameFs.GetFile(param).GetData().ToArray();
        }

        BND4 regParams = SFUtil.DecryptNightreignRegulation(data);


        if (ShouldWriteBinder(regParams))
        {
            OverwriteParamsNR(regParams);

            WriteParamFile(fs, toFs, @"regulation.bin", regParams, ProjectType.NR);
        }

        // System Param
        var sysParam = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");

        if (!fs.FileExists(sysParam))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_System_Param_Path", Name));

            return false;
        }

        if (fs.TryGetFile(sysParam, out var sysParamF))
        {
            using var sysParams = BND4.Read(sysParamF.GetData());

            if (ShouldWriteSecondaryBinder(sysParams, () => ParamUtils.IsSystemParamTouched(Project, this)))
            {
                OverwriteParamsNR(sysParams);
                WriteParamFile(fs, toFs, Path.Join("param", "systemparam", "systemparam.parambnd.dcx"), sysParams);
            }
        }

        // Event Param
        var eventParam = Path.Join("param", "eventparam", "eventparam.parambnd.dcx");

        if (!Project.VFS.FS.FileExists(eventParam))
        {
            //Smithbox.LogError(this, $"[{Project.ProjectName}:Param Editor:{Name}] Cannot locate event param files. Save failed.", LogPriority.High);
            //return false;
        }

        if (fs.TryGetFile(eventParam, out var eventParamF))
        {
            using var eventParams = BND4.Read(eventParamF.GetData());

            if (ShouldWriteSecondaryBinder(eventParams, () => ParamUtils.IsEventParamTouched(Project, this)))
            {
                OverwriteParamsNR(eventParams);
                WriteParamFile(fs, toFs, eventParam, eventParams);
            }
        }


        return successfulSave;
    }

    #endregion

    #region The Duskbloods: Network Test
    private bool LoadParameters_DB_NT()
    {
        var successfulLoad = true;

        // Not supported yet as decryption key isn't known
        //var regPath = $@"regulation.bin";

        var gameParamPath = Path.Join("param", "gameparam", "gameparam_nt.parambnd.dcx");
        var systemParamPath = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");
        var graphicsConfigParamPath = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");

        // Game Param
        if (!TargetFS.FileExists(gameParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", gameParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(gameParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", gameParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // System Param
        if (!TargetFS.FileExists(systemParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", systemParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(systemParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_SystemParam", systemParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // Graphics Config Param
        if (!TargetFS.FileExists(graphicsConfigParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", graphicsConfigParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(graphicsConfigParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GraphicsParam", graphicsConfigParamPath, Name), e);

                successfulLoad = false;
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_DB_NT()
    {
        var successfulSave = true;

        void OverwriteParamsDB_NT(BND4 paramBnd)
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    Param paramFile = Params[Path.GetFileNameWithoutExtension(p.Name)];
                    IReadOnlyList<Param.Row> backup = paramFile.Rows;

                    p.Bytes = paramFile.Write();
                    paramFile.Rows = backup;
                }
            }
        }

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);

        // Regulation
        //string param = @"regulation.bin";

        //if (!fs.FileExists(param))
        //{
        //    Smithbox.LogError(this,
        //        LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

        //    return false;
        //}
        //var sourceFs = Project.VFS.FS;
        //var gameFs = Project.VFS.VanillaRealFS;
        //var data = fs.GetFile(param).GetData().ToArray();

        //// Use the game root version in this case
        //if (!sourceFs.FileExists(param) || _pendingUpgrade)
        //{
        //    data = gameFs.GetFile(param).GetData().ToArray();
        //}

        //BND4 regParams = SFUtil.DecryptNightreignRegulation(data);

        //if (CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_NR)
        //{
        //    RowNameHelper.RowNameStrip(Project);
        //}

        //OverwriteParamsNR(regParams);

        //WriteParamFile(fs, toFs, @"regulation.bin", regParams, ProjectType.NR);

        // Game Param
        var gameParamPath = Path.Join("param", "gameparam", "gameparam_nt.parambnd.dcx");

        if (!fs.FileExists(gameParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Game_Param_Path", Name));

            return false;
        }

        if (fs.TryGetFile(gameParamPath, out var gameParamF))
        {
            using var gameParams = BND4.Read(gameParamF.GetData());

            if (ShouldWriteBinder(gameParams))
            {
                OverwriteParamsDB_NT(gameParams);
                WriteParamFile(fs, toFs, Path.Join("param", "gameparam", "gameparam_nt.parambnd.dcx"), gameParams);
            }
        }

        // System Param
        var systemParamPath = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");

        if (!fs.FileExists(systemParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_System_Param_Path", Name));

            return false;
        }

        if (fs.TryGetFile(systemParamPath, out var sysParamF))
        {
            using var sysParams = BND4.Read(sysParamF.GetData());

            if (ShouldWriteSecondaryBinder(sysParams, () => ParamUtils.IsSystemParamTouched(Project, this)))
            {
                OverwriteParamsDB_NT(sysParams);
                WriteParamFile(fs, toFs, Path.Join("param", "systemparam", "systemparam.parambnd.dcx"), sysParams);
            }
        }

        // Graphics Param
        var graphicsConfigParamPath = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");

        if (!fs.FileExists(graphicsConfigParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Graphics_Param_Path", Name));

            return false;
        }

        if (fs.TryGetFile(graphicsConfigParamPath, out var graphicsParamF))
        {
            using var graphicsParams = BND4.Read(graphicsParamF.GetData());

            if (ShouldWriteSecondaryBinder(graphicsParams, () => ParamUtils.IsGraphicsParamTouched(Project, this)))
            {
                OverwriteParamsDB_NT(graphicsParams);
                WriteParamFile(fs, toFs, Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx"), graphicsParams);
            }
        }


        return successfulSave;
    }

    #endregion


    #region The Duskbloods
    private bool LoadParameters_DB()
    {
        var successfulLoad = true;

        // Not supported yet as decryption key isn't known
        //var regPath = $@"regulation.bin";

        var gameParamPath = Path.Join("param", "gameparam", "gameparam.parambnd.dcx");
        var systemParamPath = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");
        var graphicsConfigParamPath = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");

        // Game Param
        if (!TargetFS.FileExists(gameParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", gameParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(gameParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _paramVersion);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GameParam", gameParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // System Param
        if (!TargetFS.FileExists(systemParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", systemParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(systemParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_SystemParam", systemParamPath, Name), e);

                successfulLoad = false;
            }
        }

        // Graphics Config Param
        if (!TargetFS.FileExists(graphicsConfigParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Find_Param_Path", graphicsConfigParamPath, Name));

            successfulLoad = false;
        }
        else
        {
            try
            {
                var data = TargetFS.GetFile(graphicsConfigParamPath).GetData();
                using var bnd = BND4.Read(data);
                LoadParamFromBinder(bnd, ref _params, out _);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this,
                    LOC.Get("PARAM_Data_Failed_to_Load_GraphicsParam", graphicsConfigParamPath, Name), e);

                successfulLoad = false;
            }
        }

        return successfulLoad;
    }

    private bool SaveParameters_DB()
    {
        var successfulSave = true;

        void OverwriteParamsDB(BND4 paramBnd)
        {
            // Replace params with edited ones
            foreach (BinderFile p in paramBnd.Files)
            {
                if (Params.ContainsKey(Path.GetFileNameWithoutExtension(p.Name)))
                {
                    Param paramFile = Params[Path.GetFileNameWithoutExtension(p.Name)];
                    IReadOnlyList<Param.Row> backup = paramFile.Rows;

                    p.Bytes = paramFile.Write();
                    paramFile.Rows = backup;
                }
            }
        }

        var fs = Project.VFS.FS;
        var toFs = ProjectUtils.GetFilesystemForWrite(Project);

        // Regulation
        //string param = @"regulation.bin";

        //if (!fs.FileExists(param))
        //{
        //    Smithbox.LogError(this,
        //        LOC.Get("PARAM_Data_Failed_to_Locate_Param_Path", Name));

        //    return false;
        //}
        //var sourceFs = Project.VFS.FS;
        //var gameFs = Project.VFS.VanillaRealFS;
        //var data = fs.GetFile(param).GetData().ToArray();

        //// Use the game root version in this case
        //if (!sourceFs.FileExists(param) || _pendingUpgrade)
        //{
        //    data = gameFs.GetFile(param).GetData().ToArray();
        //}

        //BND4 regParams = SFUtil.DecryptNightreignRegulation(data);

        //if (CFG.Current.ParamEditor.ParamEditor_Row_Name_Strip_NR)
        //{
        //    RowNameHelper.RowNameStrip(Project);
        //}

        //OverwriteParamsNR(regParams);

        //WriteParamFile(fs, toFs, @"regulation.bin", regParams, ProjectType.NR);

        // Game Param
        var gameParamPath = Path.Join("param", "gameparam", "gameparam.parambnd.dcx");

        if (!fs.FileExists(gameParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Game_Param_Path", Name));

            return false;
        }

        if (fs.TryGetFile(gameParamPath, out var gameParamF))
        {
            using var gameParams = BND4.Read(gameParamF.GetData());

            if (ShouldWriteBinder(gameParams))
            {
                OverwriteParamsDB(gameParams);
                WriteParamFile(fs, toFs, Path.Join("param", "gameparam", "gameparam_nt.parambnd.dcx"), gameParams);
            }
        }

        // System Param
        var systemParamPath = Path.Join("param", "systemparam", "systemparam.parambnd.dcx");

        if (!fs.FileExists(systemParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_System_Param_Path", Name));

            return false;
        }

        if (fs.TryGetFile(systemParamPath, out var sysParamF))
        {
            using var sysParams = BND4.Read(sysParamF.GetData());

            if (ShouldWriteSecondaryBinder(sysParams, () => ParamUtils.IsSystemParamTouched(Project, this)))
            {
                OverwriteParamsDB(sysParams);
                WriteParamFile(fs, toFs, Path.Join("param", "systemparam", "systemparam.parambnd.dcx"), sysParams);
            }
        }

        // Graphics Param
        var graphicsConfigParamPath = Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx");

        if (!fs.FileExists(graphicsConfigParamPath))
        {
            Smithbox.LogError(this,
                LOC.Get("PARAM_Data_Failed_to_Locate_Graphics_Param_Path", Name));

            return false;
        }

        if (fs.TryGetFile(graphicsConfigParamPath, out var graphicsParamF))
        {
            using var graphicsParams = BND4.Read(graphicsParamF.GetData());

            if (ShouldWriteSecondaryBinder(graphicsParams, () => ParamUtils.IsGraphicsParamTouched(Project, this)))
            {
                OverwriteParamsDB(graphicsParams);
                WriteParamFile(fs, toFs, Path.Join("param", "graphicsconfig", "graphicsconfig.parambnd.dcx"), graphicsParams);
            }
        }


        return successfulSave;
    }

    #endregion

    #region Param Difference Cache
    public void ClearParamDiffCaches()
    {
        _vanillaDiffCache = new Dictionary<string, HashSet<Param.Row>>();
        _primaryDiffCache = new Dictionary<string, HashSet<Param.Row>>();

        foreach (var param in _params.Keys)
        {
            _vanillaDiffCache.Add(param, new HashSet<Param.Row>());
            _primaryDiffCache.Add(param, new HashSet<Param.Row>());
        }
    }

    /// <summary>
    /// Replaces diff cache entries with freshly computed ones. The caches are read by the UI every frame while the
    /// diff runs on a worker, so each cache is copied, updated, and swapped in by reference rather than changed in
    /// place. <paramref name="replaceAll"/> starts from an empty cache (a full refresh) instead of a copy.
    /// A null update leaves that cache as it is.
    /// </summary>
    internal void PublishDiffCaches(Dictionary<string, HashSet<Param.Row>> vanillaUpdates,
        Dictionary<string, HashSet<Param.Row>> primaryUpdates, bool replaceAll)
    {
        if (vanillaUpdates != null)
        {
            Volatile.Write(ref _vanillaDiffCache, MergeDiffCache(Volatile.Read(ref _vanillaDiffCache), vanillaUpdates, replaceAll));
        }

        if (primaryUpdates != null)
        {
            Volatile.Write(ref _primaryDiffCache, MergeDiffCache(Volatile.Read(ref _primaryDiffCache), primaryUpdates, replaceAll));
        }
    }

    private static Dictionary<string, HashSet<Param.Row>> MergeDiffCache(Dictionary<string, HashSet<Param.Row>> existing,
        Dictionary<string, HashSet<Param.Row>> updates, bool replaceAll)
    {
        var result = replaceAll || existing == null
            ? new Dictionary<string, HashSet<Param.Row>>()
            : new Dictionary<string, HashSet<Param.Row>>(existing);

        foreach (var (key, rows) in updates)
        {
            result[key] = rows;
        }

        return result;
    }

    /// <summary>
    /// The rows of <paramref name="rowArray"/> that have no identical row with the same ID in
    /// <paramref name="otherRowArray"/>. Both are snapshots taken on the UI thread, so the worker never enumerates
    /// a live row list. A null <paramref name="otherRowArray"/> means the other bank doesn't have the param, which
    /// gives an empty set (as before).
    /// </summary>
    internal static HashSet<Param.Row> ComputeParamDiff(Param.Row[] rowArray, Param.Row[] otherRowArray)
    {
        HashSet<Param.Row> cache = new();

        if (rowArray == null || otherRowArray == null)
        {
            return cache;
        }

        {
            Param.Row[] rows = rowArray.OrderBy(r => r.ID).ToArray();
            Param.Row[] vrows = otherRowArray.OrderBy(r => r.ID).ToArray();

            var vanillaIndex = 0;
            var lastID = -1;
            ReadOnlySpan<Param.Row> lastVanillaRows = default;

            for (var i = 0; i < rows.Length; i++)
            {
                var ID = rows[i].ID;
                if (ID == lastID)
                {
                    RefreshParamRowDiffCache(rows[i], lastVanillaRows, cache);
                }
                else
                {
                    lastID = ID;
                    while (vanillaIndex < vrows.Length && vrows[vanillaIndex].ID < ID)
                    {
                        vanillaIndex++;
                    }

                    if (vanillaIndex >= vrows.Length)
                    {
                        RefreshParamRowDiffCache(rows[i], Span<Param.Row>.Empty, cache);
                    }
                    else
                    {
                        var count = 0;
                        while (vanillaIndex + count < vrows.Length && vrows[vanillaIndex + count].ID == ID)
                        {
                            count++;
                        }

                        lastVanillaRows = new ReadOnlySpan<Param.Row>(vrows, vanillaIndex, count);
                        RefreshParamRowDiffCache(rows[i], lastVanillaRows, cache);
                        vanillaIndex += count;
                    }
                }
            }
        }

        return cache;
    }

    private static void RefreshParamRowDiffCache(Param.Row row, ReadOnlySpan<Param.Row> otherBankRows,
        HashSet<Param.Row> cache)
    {
        // Keyed by the row instance rather than row.ID: rows can legitimately share an ID
        // (e.g. the newer row-index-based param usage pattern), and keying by ID alone
        // caused later rows in a shared-ID group to overwrite/clear the diff status that
        // an earlier row in the same group had just recorded.
        if (IsChanged(row, otherBankRows))
        {
            cache.Add(row);
        }
        else
        {
            cache.Remove(row);
        }
    }

    public void RefreshParamRowDiffs(ParamEditorScreen editor, Param.Row row, string param)
    {
        if (param == null)
        {
            return;
        }

        if (editor.Project.Handler.ParamData.VanillaBank.Params.ContainsKey(param) && VanillaDiffCache != null && VanillaDiffCache.ContainsKey(param))
        {
            Param.Row[] otherBankRows = editor.Project.Handler.ParamData.VanillaBank.Params[param].Rows.Where(cell => cell.ID == row.ID).ToArray();
            RefreshParamRowDiffCache(row, otherBankRows, VanillaDiffCache[param]);
        }

        foreach (ParamBank aux in editor.Project.Handler.ParamData.AuxBanks.Values)
        {
            if (!aux.Params.ContainsKey(param) || aux.PrimaryDiffCache == null || !aux.PrimaryDiffCache.ContainsKey(param))
            {
                continue; // Don't try for now
            }

            // aux.PrimaryDiffCache stores rows belonging to the aux bank itself (see
            // GetParamDiff), so each matching aux row needs its own cache entry refreshed
            // against the primary bank's row(s) for this ID - inserting the primary `row`
            // here directly would put a foreign-bank row instance into the aux bank's cache.
            Param.Row[] auxRows = aux.Params[param].Rows.Where(cell => cell.ID == row.ID).ToArray();
            Param.Row[] primaryRows = Params[param].Rows.Where(cell => cell.ID == row.ID).ToArray();

            foreach (Param.Row auxRow in auxRows)
            {
                RefreshParamRowDiffCache(auxRow, primaryRows, aux.PrimaryDiffCache[param]);
            }
        }
    }

    private static bool IsChanged(Param.Row row, ReadOnlySpan<Param.Row> vanillaRows)
    {
        //List<Param.Row> vanils = vanilla.Rows.Where(cell => cell.ID == row.ID).ToList();
        if (vanillaRows.Length == 0)
        {
            return true;
        }

        foreach (Param.Row vrow in vanillaRows)
        {
            if (row.RowMatches(vrow))
            {
                return false; //if we find a matching vanilla row
            }
        }

        return true;
    }
    #endregion

    #region Utils
    public string GetChrIDForEnemy(long enemyID)
    {
        Param.Row enemy = EnemyParam?[(int)enemyID];
        return enemy != null ? $@"{enemy.GetCellHandleOrThrow("modelId").Value:D4}" : null;
    }

    public string GetKeyForParam(Param param)
    {
        if (Params == null)
        {
            return null;
        }

        foreach (KeyValuePair<string, Param> pair in Params)
        {
            if (param == pair.Value)
            {
                return pair.Key;
            }
        }

        return null;
    }

    public string GetTypeForParam(Param param)
    {
        if (Params == null)
        {
            return null;
        }

        foreach (KeyValuePair<string, Param> pair in Params)
        {
            if (param == pair.Value)
            {
                return pair.Value.ParamType;
            }
        }

        return null;
    }

    public Param GetParamFromName(string param)
    {
        if (Params == null)
        {
            return null;
        }

        foreach (KeyValuePair<string, Param> pair in Params)
        {
            if (param == pair.Key)
            {
                return pair.Value;
            }
        }

        return null;
    }

    public HashSet<Param.Row> GetVanillaDiffRows(string param)
    {
        IReadOnlyDictionary<string, HashSet<Param.Row>> allDiffs = VanillaDiffCache;

        if (allDiffs == null || !allDiffs.ContainsKey(param))
        {
            return EMPTYSET;
        }

        return allDiffs[param];
    }

    public HashSet<Param.Row> GetPrimaryDiffRows(string param)
    {
        IReadOnlyDictionary<string, HashSet<Param.Row>> allDiffs = PrimaryDiffCache;

        if (allDiffs == null || !allDiffs.ContainsKey(param))
        {
            return EMPTYSET;
        }

        return allDiffs[param];
    }
    #endregion

    #region Dispose
    public void Dispose()
    {
        _params.Clear();
        _params = null;

        EnemyParam = null;

        ClipboardRows.Clear();
        ClipboardRows = null;
        GC.SuppressFinalize(this);
    }
    #endregion
}