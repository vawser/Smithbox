using Andre.Formats;
using Grpc.Core;
using SoapstoneLib;
using SoapstoneLib.Proto;
using PropertySearch = SoapstoneLib.PropertySearch;
using SoapstoneLib.Proto.Internal;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Utilities.MCP;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static SoapstoneLib.SoulsFmg;

#pragma warning disable CS1998 // Async method lacks 'await'. Return without Task is convenient, though

namespace StudioCore.Utilities;

/// <summary>
///     Implementation of RPC server for cross-editor communication.
///     For the most part, this does not intentionally return errors when an operation cannot be
///     completed. This may change in the future.
/// </summary>
public class SoapstoneService : SoapstoneServiceV1
{
    private static readonly Dictionary<ProjectType, FromSoftGame> gameMapping = new()
    {
        [ProjectType.DES] = FromSoftGame.DemonsSouls,
        [ProjectType.DS1] = FromSoftGame.DarkSoulsPtde,
        [ProjectType.DS1R] = FromSoftGame.DarkSoulsRemastered,
        [ProjectType.DS2] = FromSoftGame.DarkSouls2,
        [ProjectType.DS2S] = FromSoftGame.DarkSouls2Sotfs,
        [ProjectType.DS3] = FromSoftGame.DarkSouls3,
        [ProjectType.BB] = FromSoftGame.Bloodborne,
        [ProjectType.SDT] = FromSoftGame.Sekiro,
        [ProjectType.ER] = FromSoftGame.EldenRing,
        [ProjectType.AC6] = FromSoftGame.ArmoredCore6
    };

    private static readonly Dictionary<MsbEntityType, KeyNamespace> mapNamespaces = new()
    {
        [MsbEntityType.Event] = KeyNamespace.MapEvent,
        [MsbEntityType.Region] = KeyNamespace.MapRegion,
        [MsbEntityType.Part] = KeyNamespace.MapPart
    };

    private static readonly Dictionary<KeyNamespace, MsbEntityType> revMapNamespaces =
        mapNamespaces.ToDictionary(e => e.Value, e => e.Key);

    private readonly string Version;

    public SoapstoneService(string version)
    {
        Version = version;
    }

    #region UI thread
    // Every call runs on the UI thread, between frames (McpMainThread, shared with the MCP server). gRPC answers on
    // Kestrel's thread pool, while the project, banks, maps and selection are changed by the UI each frame, so a read
    // there could see a row list mid-change, and the Open* calls drive the editors' UI state.
    // The ...OnUiThread bodies have no awaits, so each one completes inside its frame; their results are already
    // lists, built there.

    public override async Task<ServerInfoResponse> GetServerInfo(ServerCallContext context)
        => await McpMainThread.RunAsync(() => GetServerInfoOnUiThread(context), context.CancellationToken);

    public override async Task<IEnumerable<SoulsObject>> GetObjects(
        ServerCallContext context,
        EditorResource resource,
        List<SoulsKey> keys,
        RequestedProperties properties)
        => await McpMainThread.RunAsync(() => GetObjectsOnUiThread(context, resource, keys, properties), context.CancellationToken);

    public override async Task<IEnumerable<SoulsObject>> SearchObjects(
        ServerCallContext context,
        EditorResource resource,
        SoulsKeyType resultType,
        PropertySearch search,
        RequestedProperties properties,
        SearchOptions options)
        => await McpMainThread.RunAsync(
            () => SearchObjectsOnUiThread(context, resource, resultType, search, properties, options), context.CancellationToken);

    public override async Task OpenResource(ServerCallContext context, EditorResource resource)
        => await RunOnUiThread(() => OpenResourceOnUiThread(context, resource), context);

    public override async Task OpenObject(
        ServerCallContext context,
        EditorResource resource,
        SoulsKey key)
        => await RunOnUiThread(() => OpenObjectOnUiThread(context, resource, key), context);

    public override async Task OpenSearch(
        ServerCallContext context,
        EditorResource resource,
        SoulsKeyType resultType,
        PropertySearch search,
        bool openFirstResult)
        => await RunOnUiThread(() => OpenSearchOnUiThread(context, resource, resultType, search, openFirstResult), context);

    public override async Task<ListParamsResponse> ListParams(ServerCallContext context)
        => await McpMainThread.RunAsync(() => ListParamsOnUiThread(context), context.CancellationToken);

    public override async Task<DescribeParamResponse> DescribeParam(ServerCallContext context, string paramName)
        => await McpMainThread.RunAsync(() => DescribeParamOnUiThread(context, paramName), context.CancellationToken);

    public override async Task<GetParamRowResponse> GetParamRow(ServerCallContext context, string paramName, int rowIndex, bool vanilla = false)
        => await McpMainThread.RunAsync(() => GetParamRowOnUiThread(context, paramName, rowIndex, vanilla), context.CancellationToken);

    public override async Task<GetParamRowsResponse> GetParamRows(ServerCallContext context, string paramName, int rowId, bool vanilla = false)
        => await McpMainThread.RunAsync(() => GetParamRowsOnUiThread(context, paramName, rowId, vanilla), context.CancellationToken);

    public override async Task<ListParamRowsResponse> ListParamRows(ServerCallContext context, string paramName, bool vanilla = false)
        => await McpMainThread.RunAsync(() => ListParamRowsOnUiThread(context, paramName, vanilla), context.CancellationToken);

    private static async Task RunOnUiThread(Func<Task> body, ServerCallContext context)
    {
        await McpMainThread.RunAsync(async () =>
        {
            await body();
            return true;
        }, context.CancellationToken);
    }
    #endregion

    private async Task<ServerInfoResponse> GetServerInfoOnUiThread(ServerCallContext context)
    {
        ServerInfoResponse response = new()
        {
            Id = "Smithbox",
            Version = Version,
            ServerPath = Process.GetCurrentProcess().MainModule?.FileName
        };

        if (Smithbox.Orchestrator.SelectedProject != null)
        {
            var curProject = Smithbox.Orchestrator.SelectedProject;

            if (curProject.Descriptor.DataPath != null
                && gameMapping.TryGetValue(curProject.Descriptor.ProjectType, out FromSoftGame gameType))
            {
                EditorResource projectResource = new()
                {
                    Type = EditorResourceType.Project,
                    ProjectJsonPath = Path.Combine(curProject.Descriptor.ProjectPath, "project.json"),
                    Game = gameType
                };
                response.Resources.Add(projectResource);

                if (curProject.Handler.MapEditor != null)
                {
                    var activeView = curProject.Handler.MapEditor.ViewHandler.ActiveView;

                    if (activeView != null)
                    {
                        if (activeView.Selection.IsAnyMapLoaded())
                        {
                            foreach (var entry in curProject.Handler.MapData.PrimaryBank.Maps)
                            {
                                if (entry.Value.MapContainer != null)
                                {
                                    EditorResource mapResource = new()
                                    {
                                        Type = EditorResourceType.Map,
                                        ProjectJsonPath = projectResource.ProjectJsonPath,
                                        Game = projectResource.Game,
                                        Name = entry.Key.Filename
                                    };
                                    response.Resources.Add(mapResource);
                                }
                            }
                        }
                    }
                }

                if (curProject.Handler.ParamEditor != null)
                {
                    if (curProject.Handler.ParamData.PrimaryBank?.Params != null && curProject.Handler.ParamData.PrimaryBank?.Params.Count > 0)
                    {
                        EditorResource paramResource = new()
                        {
                            Type = EditorResourceType.Param,
                            ProjectJsonPath = projectResource.ProjectJsonPath,
                            Game = projectResource.Game
                        };
                        response.Resources.Add(paramResource);
                    }
                }

                if (curProject.Handler.TextEditor != null)
                {
                    FmgLanguage lang;

                    SoulsFmg.TryGetFmgLanguageEnum(projectResource.Game, CFG.Current.TextEditor.TextEditor_Primary_Category.ToString(), out lang);

                    EditorResource textResource = new()
                    {
                        Type = EditorResourceType.Fmg,
                        ProjectJsonPath = projectResource.ProjectJsonPath,
                        Game = projectResource.Game,
                        // At the moment, this is limited to known languages, as otherwise FmgKey cannot be constructed.
                        Name = lang.ToString()
                    };
                    response.Resources.Add(textResource);
                }
            }
        }

        return response;
    }

    private static object AccessParamFile(SoulsKey.GameParamKey p, string key)
    {
        switch (key)
        {
            case "Param":
                return p.Param;
        }

        return null;
    }

    private static object AccessParamProperty(string paramName, Param.Row row, string key)
    {
        switch (key)
        {
            case "Param":
                return paramName;
            case "ID":
                return row.ID;
            case "Name":
                return row.Name;
        }

        // This should be safe to do even if key does not exist as a valid column name.
        // For more optimization, could precalculate a Column for a given param lookup.
        if (row[key] is Param.Cell cell)
        {
            return cell.Value;
        }

        return null;
    }

    private static object AccessMapFile(SoulsKey.MsbKey m, string key)
    {
        switch (key)
        {
            case "Map":
                return m.Map;
        }

        return null;
    }

    private static object AccessMapProperty(MsbEntity e, string key)
    {
        switch (key)
        {
            case "Map":
                return e.MapID;
            case "Type":
                return e.WrappedObject?.GetType()?.Name;
            case "Namespace":
                if (mapNamespaces.ContainsKey(e.Type))
                {
                    return e.Type.ToString();
                }

                return null;
        }

        var val = e.GetPropertyValue(key);
        if (val == null)
        {
            return null;
        }

        // It is okay if this is an invalid property type, as it will be filtered out in AddRequestedProperties.
        return val;
    }

    private static object AccessFmgFile(SoulsKey.FmgKey fmgKey, SoulsFmg.FmgKeyInfo keyInfo, string key)
    {
        switch (key)
        {
            case "Language":
                return fmgKey.Language.ToString();
            case "FMG":
                return keyInfo.Type.ToString();
            case "BaseFMG":
                return keyInfo.BaseType.ToString();
            case "Category":
                return keyInfo.Category.ToString();
        }

        return null;
    }

    private static object AccessFmgProperty(SoulsKey.FmgKey fmgKey, SoulsFmg.FmgKeyInfo keyInfo, FMG.Entry entry,
        string key)
    {
        switch (key)
        {
            case "ID":
                return entry.ID;
            case "Text":
                return entry.Text;
        }

        return AccessFmgFile(fmgKey, keyInfo, key);
    }

    /*
    private static bool GetFmgKey(
        FromSoftGame game,
        SoulsFmg.FmgLanguage lang,
        FMGInfo info,
        out SoulsKey.FmgKey key)
    {
        // FileCategory is used to distinguish between name-keyed FMGs (DS2) and binder-keyed FMGs (item/menu bnds)
        if (info.FileCategory == FmgFileCategory.Loose)
        {
            if (SoulsFmg.TryGetFmgNameType(game, info.Name, out List<SoulsFmg.FmgType> types))
            {
                key = new SoulsKey.FmgKey(lang, types[0]);
                return true;
            }
        }
        else
        {
            if (SoulsFmg.TryGetFmgBinderType(game, (int)info.FmgID, out List<SoulsFmg.FmgType> types))
            {
                key = new SoulsKey.FmgKey(lang, types[0]);
                return true;
            }
        }

        key = null;
        return false;
    }
    */

    private static bool MatchesResource(EditorResource resource, string key)
    {
        return string.IsNullOrEmpty(resource.Name) || key == resource.Name;
    }

    private async Task<IEnumerable<SoulsObject>> GetObjectsOnUiThread(
        ServerCallContext context,
        EditorResource resource,
        List<SoulsKey> keys,
        RequestedProperties properties)
    {
        List<SoulsObject> results = new();

        if (Smithbox.Orchestrator.SelectedProject == null)
        {
            return results;
        }

        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (!gameMapping.TryGetValue(curProject.Descriptor.ProjectType, out FromSoftGame game) || resource.Game != game)
        {
            return results;
        }

        if (curProject.Handler.ParamEditor != null)
        {
            if (resource.Type == EditorResourceType.Param
                && curProject.Handler.ParamData.PrimaryBank?.Params is IReadOnlyDictionary<string, Param> paramDict)
            {
                foreach (SoulsKey getKey in keys)
                {
                    if (getKey.File is not SoulsKey.GameParamKey fileKey
                        || paramDict.TryGetValue(fileKey.Param, out Param param))
                    {
                        continue;
                    }

                    if (getKey is SoulsKey.GameParamKey gameParamKey)
                    {
                        SoulsObject obj = new(gameParamKey);
                        obj.AddRequestedProperties(properties, key => AccessParamFile(gameParamKey, key));
                        results.Add(obj);
                    }
                    else if (getKey is SoulsKey.GameParamRowKey gameParamRowKey)
                    {
                        // This ignores DataIndex for now
                        Param.Row row = param[gameParamRowKey.ID];
                        if (row != null)
                        {
                            SoulsObject obj = new(gameParamRowKey);
                            obj.AddRequestedProperties(properties, key => AccessParamProperty(fileKey.Param, row, key));
                            results.Add(obj);
                        }
                    }
                }
            }
        }

        /*
        if (resource.Type == EditorResourceType.Fmg
            && Locator.ActiveProject.FMGBank.IsLoaded
            && !string.IsNullOrEmpty(Locator.ActiveProject.FMGBank.LanguageFolder)
            && SoulsFmg.TryGetFmgLanguageEnum(game, Locator.ActiveProject.FMGBank.LanguageFolder, out SoulsFmg.FmgLanguage lang)
            && MatchesResource(resource, lang.ToString()))
        {
            foreach (SoulsKey getKey in keys)
            {
                if (getKey.File is not SoulsKey.FmgKey fileKey
                    || !SoulsFmg.TryGetFmgInfo(game, fileKey, out SoulsFmg.FmgKeyInfo keyInfo))
                {
                    continue;
                }

                FMGInfo info = Locator.ActiveProject.FMGBank.FmgInfoBank
                    .FirstOrDefault(info =>
                        GetFmgKey(game, lang, info, out SoulsKey.FmgKey infoKey) && infoKey.Equals(fileKey));
                if (info == null)
                {
                    continue;
                }

                if (getKey is SoulsKey.FmgKey fmgKey)
                {
                    SoulsObject obj = new(fmgKey);
                    obj.AddRequestedProperties(properties, key => AccessFmgFile(fmgKey, keyInfo, key));
                    results.Add(obj);
                }
                else if (getKey is SoulsKey.FmgEntryKey fmgEntryKey)
                {
                    FMG.Entry entry = info.Fmg.Entries.Find(entry => entry.ID == fmgEntryKey.ID);
                    if (entry != null)
                    {
                        SoulsObject obj = new(fmgEntryKey);
                        obj.AddRequestedProperties(properties,
                            key => AccessFmgProperty(fileKey, keyInfo, entry, key));
                        results.Add(obj);
                    }
                }
            }
        }
        */

        if (curProject.Handler.MapEditor != null)
        {
            var activeView = curProject.Handler.MapEditor.ViewHandler.ActiveView;

            if (activeView != null)
            {
                if (resource.Type == EditorResourceType.Map)
                {
                    foreach (SoulsKey getKey in keys)
                    {
                        if (getKey.File is not SoulsKey.MsbKey fileKey ||
                            activeView.Selection.GetMapContainerFromMapID(fileKey.Map) == null || !MatchesResource(resource, fileKey.Map))
                        {
                            continue;
                        }

                        var targetContainer = activeView.Selection.GetMapContainerFromMapID(fileKey.Map);

                        if (getKey is SoulsKey.MsbKey msbKey)
                        {
                            SoulsObject obj = new(msbKey);
                            obj.AddRequestedProperties(properties, key => AccessMapFile(fileKey, key));
                            results.Add(obj);
                        }
                        else if (getKey is SoulsKey.MsbEntryKey msbEntryKey && targetContainer != null)
                        {
                            foreach (Entity ob in targetContainer.GetObjectsByName(msbEntryKey.Name))
                            {
                                if (ob is not MsbEntity e || !mapNamespaces.TryGetValue(e.Type, out KeyNamespace ns) ||
                                    ns != msbEntryKey.Namespace)
                                {
                                    continue;
                                }

                                SoulsObject obj = new(msbEntryKey);
                                obj.AddRequestedProperties(properties, key => AccessMapProperty(e, key));
                                results.Add(obj);
                            }
                        }
                    }
                }
            }
        }

        return results;
    }

    private async Task<IEnumerable<SoulsObject>> SearchObjectsOnUiThread(
        ServerCallContext context,
        EditorResource resource,
        SoulsKeyType resultType,
        PropertySearch search,
        RequestedProperties properties,
        SearchOptions options)
    {
        List<SoulsObject> results = new();

        if (Smithbox.Orchestrator.SelectedProject == null)
        {
            return results;
        }

        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (!gameMapping.TryGetValue(curProject.Descriptor.ProjectType, out FromSoftGame game) || resource.Game != game)
        {
            return results;
        }

        var maxResults = options.MaxResults;

        bool addResult(SoulsObject obj)
        {
            results.Add(obj);
            return maxResults > 0 && results.Count >= maxResults;
        }

        // Some of the iterations below may have interference with concurrent modification issues,
        // but transient errors are basically acceptable here. If not, use concurrent collections instead.
        if(curProject.Handler.ParamEditor != null)
        {
            if (resource.Type == EditorResourceType.Param)
            {
                Predicate<object> fileFilter = search.GetKeyFilter("Param");
                foreach (KeyValuePair<string, Param> entry in curProject.Handler.ParamData.PrimaryBank?.Params ??
                                                              new Dictionary<string, Param>())
                {
                    if (!fileFilter(entry.Key))
                    {
                        continue;
                    }

                    SoulsKey.GameParamKey fileKey = new(entry.Key);
                    if (resultType.Matches(typeof(SoulsKey.GameParamKey)))
                    {
                        // The only property of GameParamKey has already been filtered, so no need to check IsMatch.
                        SoulsObject obj = new(fileKey);
                        obj.AddRequestedProperties(properties, key => AccessParamFile(fileKey, key));
                        if (addResult(obj))
                        {
                            goto limitReached;
                        }
                    }

                    if (resultType.Matches(typeof(SoulsKey.GameParamRowKey)))
                    {
                        foreach (Param.Row row in entry.Value.Rows)
                        {
                            if (search.IsMatch(key => AccessParamProperty(entry.Key, row, key)))
                            {
                                // Currently, Param doesn't expose DataIndex.
                                // If there is a way to do that without breaking abstractions, we should add it here,
                                // since Soapstone does support identical param rows having indices.
                                SoulsObject obj = new(new SoulsKey.GameParamRowKey(fileKey, row.ID));
                                obj.AddRequestedProperties(properties, key => AccessParamProperty(entry.Key, row, key));
                                if (addResult(obj))
                                {
                                    goto limitReached;
                                }
                            }
                        }
                    }
                }
            }
        }

        /*
        if (resource.Type == EditorResourceType.Fmg
            && Locator.ActiveProject.FMGBank.IsLoaded
            && !string.IsNullOrEmpty(Locator.ActiveProject.FMGBank.LanguageFolder)
            && SoulsFmg.TryGetFmgLanguageEnum(game, Locator.ActiveProject.FMGBank.LanguageFolder, out SoulsFmg.FmgLanguage lang)
            // Language applies to all FMGs at once currently, so filter it here if requested
            && MatchesResource(resource, lang.ToString())
            && search.GetKeyFilter("Language")(lang.ToString()))
        {
            Predicate<object> fmgFilter = search.GetKeyFilter("FMG");
            Predicate<object> baseFmgFilter = search.GetKeyFilter("BaseFMG");
            Predicate<object> categoryFilter = search.GetKeyFilter("Category");
            foreach (FMGInfo info in Locator.ActiveProject.FMGBank.FmgInfoBank)
            {
                if (!GetFmgKey(game, lang, info, out SoulsKey.FmgKey fileKey)
                    || !SoulsFmg.TryGetFmgInfo(game, fileKey, out SoulsFmg.FmgKeyInfo keyInfo))
                {
                    continue;
                }

                if (!fmgFilter(keyInfo.Type.ToString())
                    || !baseFmgFilter(keyInfo.BaseType.ToString())
                    || !categoryFilter(keyInfo.Category.ToString()))
                {
                    continue;
                }

                if (resultType.Matches(typeof(SoulsKey.FmgKey)))
                {
                    // All properties of FmgKey have already been filtered, so no need to check IsMatch.
                    SoulsObject obj = new(fileKey);
                    obj.AddRequestedProperties(properties, key => AccessFmgFile(fileKey, keyInfo, key));
                    if (addResult(obj))
                    {
                        goto limitReached;
                    }
                }

                if (resultType.Matches(typeof(SoulsKey.FmgEntryKey)))
                {
                    foreach (FMG.Entry entry in info.Fmg.Entries)
                    {
                        if (search.IsMatch(key => AccessFmgProperty(fileKey, keyInfo, entry, key)))
                        {
                            SoulsObject obj = new(new SoulsKey.FmgEntryKey(fileKey, entry.ID));
                            obj.AddRequestedProperties(properties,
                                key => AccessFmgProperty(fileKey, keyInfo, entry, key));
                            if (addResult(obj))
                            {
                                goto limitReached;
                            }
                        }
                    }
                }
            }
        }
        */

        if (curProject.Handler.MapEditor != null)
        {
            if (resource.Type == EditorResourceType.Map)
            {
                Predicate<object> fileFilter = search.GetKeyFilter("Map");
                // LoadedObjectContainers is never null, starts out an empty dictionary
                foreach (var entry in curProject.Handler.MapData.PrimaryBank.Maps)
                {
                    if (!fileFilter(entry.Key) || !MatchesResource(resource, entry.Key.Filename))
                    {
                        continue;
                    }

                    SoulsKey.MsbKey fileKey = new(entry.Key.Filename);
                    // For MsbKey, we don't care about the container actually being loaded or not.
                    // Just include it if it's not been filtered.
                    if (resultType.Matches(typeof(SoulsKey.MsbKey)))
                    {
                        // The only property of MsbKey has already been filtered, so no need to check IsMatch.
                        SoulsObject obj = new(fileKey);
                        // For now, don't include a map alias property here, as it's not part of ObjectContainer directly.
                        // We could also use a separate EditorResourceType.Alias for that.
                        obj.AddRequestedProperties(properties, key => AccessMapFile(fileKey, key));
                        if (addResult(obj))
                        {
                            goto limitReached;
                        }
                    }

                    if (resultType.Matches(typeof(SoulsKey.MsbEntryKey)) && entry.Value.MapContainer != null)
                    {
                        // Use similar enumeration as SearchProperties
                        foreach (Entity ob in entry.Value.MapContainer.Objects)
                        {
                            if (ob is not MsbEntity e || !mapNamespaces.TryGetValue(e.Type, out KeyNamespace ns))
                            {
                                continue;
                            }

                            if (search.IsMatch(key => AccessMapProperty(e, key)))
                            {
                                SoulsObject obj = new(new SoulsKey.MsbEntryKey(fileKey, ns, e.Name));
                                obj.AddRequestedProperties(properties, key => AccessMapProperty(e, key));
                                if (addResult(obj))
                                {
                                    goto limitReached;
                                }
                            }
                        }
                    }
                }
            }
        }

    limitReached:
        return results;
    }

    private async Task OpenResourceOnUiThread(ServerCallContext context, EditorResource resource)
    {
        var curProject = Smithbox.Orchestrator.SelectedProject;

        // At the moment, only loading maps is supported.
        // This could be extended to switching FMG language, or adding a param view, or opening a model to view.
        if (!gameMapping.TryGetValue(curProject.Descriptor.ProjectType, out FromSoftGame game) || resource.Game != game)
        {
            return;
        }

        if (resource.Type == EditorResourceType.Map && resource.Name != null)
        {
            EditorCommandQueue.AddCommand(new[] { "map", "load", resource.Name });
            EditorCommandQueue.AddCommand("windowFocus");
        }
    }

    private async Task OpenObjectOnUiThread(
        ServerCallContext context,
        EditorResource resource,
        SoulsKey key)
    {
        if (Smithbox.Orchestrator.SelectedProject == null)
            return;

        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (!gameMapping.TryGetValue(curProject.Descriptor.ProjectType, out FromSoftGame game) || resource.Game != game)
        {
            return;
        }

        if (resource.Type == EditorResourceType.Map)
        {
            if (key is SoulsKey.MsbKey msbKey && MatchesResource(resource, msbKey.Map))
            {
                EditorCommandQueue.AddCommand(new[] { "map", "select", msbKey.Map });
                EditorCommandQueue.AddCommand("windowFocus");
            }
            else if (key is SoulsKey.MsbEntryKey msbEntryKey && MatchesResource(resource, msbEntryKey.File.Map)
                                                             && revMapNamespaces.TryGetValue(msbEntryKey.Namespace,
                                                                 out MsbEntityType entityType))
            {
                EditorCommandQueue.AddCommand(new[]
                {
                    "map", "select", msbEntryKey.File.Map, msbEntryKey.Name, entityType.ToString()
                });
                EditorCommandQueue.AddCommand("windowFocus");
            }
        }
        else if (resource.Type == EditorResourceType.Param)
        {
            if (key is SoulsKey.GameParamKey paramKey)
            {
                EditorCommandQueue.AddCommand(new[] { "param", "select", "-1", paramKey.Param });
                EditorCommandQueue.AddCommand("windowFocus");
            }
            else if (key is SoulsKey.GameParamRowKey paramRowKey)
            {
                EditorCommandQueue.AddCommand(new[]
                {
                    "param", "select", "-1", paramRowKey.File.Param, paramRowKey.ID.ToString()
                });
                EditorCommandQueue.AddCommand("windowFocus");
            }
        }
        else if (resource.Type == EditorResourceType.Fmg
                 && key.File is SoulsKey.FmgKey fmgKey
                 && SoulsFmg.TryGetFmgInfo(game, fmgKey, out SoulsFmg.FmgKeyInfo fmgKeyInfo))
        {
            var commandKey = fmgKeyInfo.BinderID >= 0 ? fmgKeyInfo.BinderID.ToString() : fmgKeyInfo.FmgName;
            if (key is SoulsKey.FmgKey)
            {
                EditorCommandQueue.AddCommand(new[] { "text", "select", commandKey });
                EditorCommandQueue.AddCommand("windowFocus");
            }
            else if (key is SoulsKey.FmgEntryKey fmgEntryKey)
            {
                EditorCommandQueue.AddCommand(new[] { "text", "select", commandKey, fmgEntryKey.ID.ToString() });
                EditorCommandQueue.AddCommand("windowFocus");
            }
        }
    }

    private async Task OpenSearchOnUiThread(
        ServerCallContext context,
        EditorResource resource,
        SoulsKeyType resultType,
        PropertySearch search,
        bool openFirstResult)
    {
        if (Smithbox.Orchestrator.SelectedProject == null)
            return;

        var curProject = Smithbox.Orchestrator.SelectedProject;

        // At the moment, just map properties, since there are some multi-keyed things like entity groups
        // Params are also possible; FMG might require a new command
        if (!gameMapping.TryGetValue(curProject.Descriptor.ProjectType, out FromSoftGame game) || resource.Game != game)
        {
            return;
        }

        if (resource.Type == EditorResourceType.Map)
        {
            if (resultType.Matches(typeof(SoulsKey.MsbEntryKey)))
            {
                // Single property equality is supported.
                // Just opening the search interface without a property name is currently not supported.
                PropertySearch.Condition cond = search.FirstCondition;
                if (cond != null && cond.Type == PropertyComparisonType.Equal)
                {
                    List<string> cmd = new() { "map", "propsearch", cond.Key, cond.Value.ToString() };
                    if (openFirstResult)
                    {
                        cmd.Add("selectFirstResult");
                    }

                    EditorCommandQueue.AddCommand(cmd);
                    EditorCommandQueue.AddCommand("windowFocus");
                }
            }
        }
    }

    /// <summary>
    /// Runs a mass edit on the UI thread (the edit itself is already undoable: MassEdit pushes a child ActionManager).
    /// </summary>
    public override async Task<ExecuteMassEditResponse> ExecuteMassEdit(ServerCallContext context, string script)
    {
        try
        {
            return await McpMainThread.Run(() => ExecuteMassEditOnUiThread(script), context.CancellationToken);
        }
        catch (Exception ex)
        {
            return new ExecuteMassEditResponse { Success = false, Result = $"Error executing mass edit: {ex.Message}", Changes = 0 };
        }
    }

    private static ExecuteMassEditResponse ExecuteMassEditOnUiThread(string script)
    {
        ExecuteMassEditResponse response = new()
        {
            Success = false,
            Result = "No project is currently loaded.",
            Changes = 0
        };

        if (Smithbox.Orchestrator.SelectedProject == null)
        {
            return response;
        }

        var curProject = Smithbox.Orchestrator.SelectedProject;

        try
        {
            if (curProject.Handler.ParamEditor == null)
            {
                response.Result = "Param Editor is not available.";
                return response;
            }

            var activeView = curProject.Handler.ParamEditor.ViewHandler.ActiveView;
            if (activeView == null)
            {
                response.Result = "No active param editor view.";
                return response;
            }

            var bank = activeView.GetPrimaryBank();
            if (bank == null || bank.Params == null || bank.Params.Count == 0)
            {
                response.Result = "No params are loaded.";
                return response;
            }

            // Execute the mass edit script. Success only when it ran: a parse or operation error used to be reported
            // as success, with the error text as the result.
            var result = activeView.MassEdit.ExecuteMassEdit(script, bank, activeView.Selection);

            response.Success = result?.Type == ParamMassEditResultType.SUCCESS;
            response.Result = result?.Information ?? activeView.MassEdit.State.MassEditResult ?? "Script executed.";
            response.Changes = 0; // MassEdit doesn't expose exact change count, but result string has info
        }
        catch (Exception ex)
        {
            response.Result = $"Error executing mass edit: {ex.Message}";
            response.Success = false;
        }

        return response;
    }

    /// <summary>
    /// Checks the params and starts the reload on the UI thread, then waits for the reload here, on the gRPC thread:
    /// waiting on the UI thread would stop the frames for as long as the game write takes.
    /// </summary>
    public override async Task<ReloadParamsResponse> ReloadParams(ServerCallContext context, string[] paramNames)
    {
        var (response, waitForReload) = await McpMainThread.Run(() => ReloadParamsOnUiThread(paramNames), context.CancellationToken);

        if (waitForReload)
        {
            TaskManager.WaitAll();
        }

        return response;
    }

    private (ReloadParamsResponse Response, bool WaitForReload) ReloadParamsOnUiThread(string[] paramNames)
    {
        ReloadParamsResponse response = new();
        var waitForReload = false;

        if (Smithbox.Orchestrator.SelectedProject == null)
        {
            return (response, waitForReload);
        }

        var curProject = Smithbox.Orchestrator.SelectedProject;

        try
        {
            if (curProject.Handler.ParamEditor == null)
            {
                return (response, waitForReload);
            }

            var activeView = curProject.Handler.ParamEditor.ViewHandler.ActiveView;
            if (activeView == null)
            {
                return (response, waitForReload);
            }

            var reloader = curProject.Handler.ParamEditor.ViewHandler.ActiveView.ToolMenu.ParamReloader;

            if (!reloader.CanReloadMemoryParams(activeView.GetPrimaryBank()))
            {
                response.FailedParams.AddRange(paramNames ?? Array.Empty<string>());
                return (response, waitForReload);
            }

            var reloadableParams = reloader.GetReloadableParams();
            var bank = activeView.GetPrimaryBank();

            // If no specific params requested, reload all reloadable params
            if (paramNames == null || paramNames.Length == 0)
            {
                var allParams = reloadableParams
                    .Where(p => bank.Params.ContainsKey(p))
                    .ToArray();
                reloader.ReloadMemoryParams(bank, allParams);
                response.ReloadedParams.AddRange(allParams);
            }
            else
            {
                foreach (var name in paramNames)
                {
                    if (reloadableParams.Contains(name) && bank.Params.ContainsKey(name))
                    {
                        response.ReloadedParams.Add(name);
                    }
                    else
                    {
                        response.FailedParams.Add(name);
                    }
                }

                if (response.ReloadedParams.Count > 0)
                {
                    reloader.ReloadMemoryParams(bank, response.ReloadedParams.ToArray());
                    // Waited for by ReloadParams, off the UI thread
                    waitForReload = true;
                }
            }
        }
        catch (Exception ex)
        {
            // Log and continue — reload failed params already tracked
            Smithbox.LogError(this, $"ReloadParams error: {ex.Message}");
        }

        return (response, waitForReload);
    }

    private async Task<ListParamsResponse> ListParamsOnUiThread(ServerCallContext context)
    {
        ListParamsResponse response = new();

        if (Smithbox.Orchestrator.SelectedProject == null)
        {
            return response;
        }

        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (curProject.Handler.ParamData?.PrimaryBank?.Params != null)
        {
            foreach (var key in curProject.Handler.ParamData.PrimaryBank.Params.Keys)
            {
                response.ParamNames.Add(key);
            }
        }

        return response;
    }

    private async Task<DescribeParamResponse> DescribeParamOnUiThread(ServerCallContext context, string paramName)
    {
        DescribeParamResponse response = new()
        {
            ParamName = paramName
        };

        if (Smithbox.Orchestrator.SelectedProject == null || string.IsNullOrEmpty(paramName))
        {
            return response;
        }

        var curProject = Smithbox.Orchestrator.SelectedProject;

        if (curProject.Handler.ParamData?.PrimaryBank?.Params == null)
        {
            return response;
        }

        if (!curProject.Handler.ParamData.PrimaryBank.Params.TryGetValue(paramName, out Param param))
        {
            return response;
        }

        response.ParamType = param.ParamType ?? "";
        response.RowCount = param.Rows?.Count ?? 0;

        if (param.Columns != null)
        {
            foreach (var col in param.Columns)
            {
                var field = new ParamFieldInfo
                {
                    DisplayName = col.Def.DisplayName ?? "",
                    InternalName = col.Def.InternalName ?? "",
                    DefType = col.Def.DisplayType.ToString(),
                    BitSize = col.Def.BitSize,
                    ArrayLength = (int)(col.Def.ArrayLength),
                    Description = col.Def.Description ?? "",
                    SortId = col.Def.SortID
                };
                response.Fields.Add(field);
            }
        }

        return response;
    }

    private GetParamRowResponse BuildRowResponse(Param param, Param.Row row, int index)
    {
        GetParamRowResponse resp = new()
        {
            ParamName = param.ParamType ?? "",
            RowId = row.ID,
            RowIndex = index,
            RowName = row.Name ?? ""
        };

        foreach (var col in param.Columns)
        {
            try
            {
                var cell = row[col];
                resp.Values.Add(new ParamFieldValue
                {
                    InternalName = col.Def.InternalName ?? "",
                    DefType = col.Def.DisplayType.ToString(),
                    Value = cell.Value?.ToString() ?? ""
                });
            }
            catch
            {
                // Skip fields that can't be read
            }
        }

        return resp;
    }

    private ParamBank GetTargetBank(bool vanilla)
    {
        var curProject = Smithbox.Orchestrator.SelectedProject;
        if (curProject == null) return null;
        return vanilla
            ? curProject.Handler.ParamData?.VanillaBank
            : curProject.Handler.ParamData?.PrimaryBank;
    }

    private async Task<GetParamRowResponse> GetParamRowOnUiThread(ServerCallContext context, string paramName, int rowIndex, bool vanilla = false)
    {
        GetParamRowResponse response = new()
        {
            ParamName = paramName,
            RowIndex = rowIndex
        };

        var bank = GetTargetBank(vanilla);
        if (bank?.Params == null || string.IsNullOrEmpty(paramName))
            return response;
        if (!bank.Params.TryGetValue(paramName, out Param param))
            return response;
        if (rowIndex < 0 || rowIndex >= param.Rows.Count)
            return response;

        return BuildRowResponse(param, param.Rows[rowIndex], rowIndex);
    }

    private async Task<GetParamRowsResponse> GetParamRowsOnUiThread(ServerCallContext context, string paramName, int rowId, bool vanilla = false)
    {
        GetParamRowsResponse response = new()
        {
            ParamName = paramName,
            RowId = rowId
        };

        var bank = GetTargetBank(vanilla);
        if (bank?.Params == null || string.IsNullOrEmpty(paramName))
            return response;
        if (!bank.Params.TryGetValue(paramName, out Param param))
            return response;

        for (int i = 0; i < param.Rows.Count; i++)
        {
            var row = param.Rows[i];
            if (row.ID == rowId)
            {
                response.Rows.Add(BuildRowResponse(param, row, i));
            }
        }
        response.Count = response.Rows.Count;

        return response;
    }

    private async Task<ListParamRowsResponse> ListParamRowsOnUiThread(ServerCallContext context, string paramName, bool vanilla = false)
    {
        ListParamRowsResponse response = new()
        {
            ParamName = paramName
        };

        var bank = GetTargetBank(vanilla);
        if (bank?.Params == null || string.IsNullOrEmpty(paramName))
            return response;
        if (!bank.Params.TryGetValue(paramName, out Param param))
            return response;

        for (int i = 0; i < param.Rows.Count; i++)
        {
            var row = param.Rows[i];
            response.Rows.Add(new ParamRowSummary
            {
                Id = row.ID,
                Name = row.Name ?? "",
                Index = i
            });
        }

        return response;
    }

    /// <summary>
    /// Sets one cell, as an edit made in the Param Editor would: on the UI thread (between frames, so it never races
    /// the editor drawing the row), as a PropertiesChangedAction on the editor's ActionManager (so it shows in History,
    /// can be undone, and marks the param modified for the unsaved-changes prompt and the save).
    /// </summary>
    public override async Task<SetParamCellResponse> SetParamCell(
        ServerCallContext context, string paramName, int rowIndex, string fieldName, string value)
    {
        try
        {
            return await McpMainThread.Run(() => SetParamCellOnUiThread(paramName, rowIndex, fieldName, value),
                context.CancellationToken);
        }
        catch (Exception ex)
        {
            return new SetParamCellResponse { Message = $"Error: {ex.Message}" };
        }
    }

    private static SetParamCellResponse SetParamCellOnUiThread(string paramName, int rowIndex, string fieldName, string value)
    {
        SetParamCellResponse response = new();

        if (Smithbox.Orchestrator.SelectedProject == null || string.IsNullOrEmpty(paramName))
        {
            response.Message = "No project loaded";
            return response;
        }

        var curProject = Smithbox.Orchestrator.SelectedProject;
        if (curProject.Handler.ParamData?.PrimaryBank?.Params == null)
        {
            response.Message = "No params loaded";
            return response;
        }

        var editor = curProject.Handler.ParamEditor;
        if (editor == null)
        {
            response.Message = "Param Editor is not available";
            return response;
        }

        if (!curProject.Handler.ParamData.PrimaryBank.Params.TryGetValue(paramName, out Param param))
        {
            response.Message = $"Param '{paramName}' not found";
            return response;
        }
        if (rowIndex < 0 || rowIndex >= param.Rows.Count)
        {
            response.Message = $"Row index {rowIndex} out of range (0-{param.Rows.Count - 1})";
            return response;
        }

        try
        {
            Param.Row row = param.Rows[rowIndex];
            Param.Cell? nullableCell = row[fieldName];
            if (!nullableCell.HasValue)
            {
                response.Message = $"Field '{fieldName}' not found";
                return response;
            }

            Param.Cell cell = nullableCell.Value;
            object typedValue = ConvertValue(value, cell.Def.DisplayType);

            if (Equals(cell.Value, typedValue))
            {
                response.Success = true;
                response.Message = $"{paramName}[{rowIndex}].{fieldName} is already {value}";
                return response;
            }

            // Boxed: the action sets Value on this cell, which writes through to the row
            var action = new PropertiesChangedAction(typeof(Param.Cell).GetProperty("Value"), (object)cell, typedValue)
            {
                DisplayName = $"Soapstone edit: {fieldName} ({paramName} row {row.ID})"
            };

            // Refused only by the save guard
            if (!editor.ActionManager.ExecuteAction(action))
            {
                response.Message = "Edit refused: a save is in progress";
                return response;
            }

            response.Success = true;
            response.Message = $"Set {paramName}[{rowIndex}].{fieldName} = {value}";
        }
        catch (Exception ex)
        {
            response.Message = $"Error: {ex.Message}";
        }

        return response;
    }

    private static object ConvertValue(string strValue, PARAMDEF.DefType defType)
    {
        var inv = CultureInfo.InvariantCulture;

        return defType switch
        {
            PARAMDEF.DefType.s8 => sbyte.Parse(strValue, inv),
            PARAMDEF.DefType.u8 => byte.Parse(strValue, inv),
            PARAMDEF.DefType.s16 => short.Parse(strValue, inv),
            PARAMDEF.DefType.u16 => ushort.Parse(strValue, inv),
            PARAMDEF.DefType.s32 or PARAMDEF.DefType.b32 => int.Parse(strValue, inv),
            PARAMDEF.DefType.u32 => uint.Parse(strValue, inv),
            PARAMDEF.DefType.f32 or PARAMDEF.DefType.angle32 => float.Parse(strValue, NumberStyles.Float, inv),
            PARAMDEF.DefType.f64 => double.Parse(strValue, NumberStyles.Float, inv),
            PARAMDEF.DefType.fixstr or PARAMDEF.DefType.fixstrW => strValue,
            // dummy8 (byte[]) would fail in the action with a string; refuse it plainly
            _ => throw new FormatException($"{defType} fields can't be set through Soapstone")
        };
    }
}
