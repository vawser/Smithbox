using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Editors.TextEditor;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// What an arg's value refers to (EmevdArgDef.Role, from the layouts' roles), described and linked to the editor that
/// owns it:
/// - Entity → the Map Editor, in the event file's own map (common files have no map, so no link: use Search);
/// - Param → the Param Editor row (the param can depend on another arg, e.g. Item Type for Item ID);
/// - Text → the Text Editor entry;
/// - EventFlag → the Search tool, for every use of the flag;
/// - MapId / MapPart → the Map Editor, loading the map.
/// Names are looked up in the other editors' data when it's loaded, and left out when it isn't.
/// </summary>
public class EmevdRoleLinks
{
    private readonly EmevdEditorView View;

    public EmevdRoleLinks(EmevdEditorView view)
    {
        View = view;
    }

    private ProjectEntry Project => View.Project;

    /// <summary>The value an arg holds, as used by its role (-1 for "none" in either signedness)</summary>
    public static long ValueOf(EmevdArg arg) => arg.Type == EmevdArgType.U32 && arg.Int == uint.MaxValue ? -1 : arg.Int;

    /// <summary>The param an arg's value is a row of, given the line (for args whose param another arg picks)</summary>
    public static string ParamOf(EmevdLine line, EmevdArg arg)
    {
        var def = arg.Def;
        if (def.Role != EmevdArgRole.Param)
            return null;

        if (def.RoleSelector < 0)
            return def.RoleType;

        // The arg picking the param is set by the event's caller: which param isn't known here
        if (line.Params.ContainsKey(def.RoleSelector))
            return null;

        var selector = line.Decoded.Args.FirstOrDefault(a => a.Offset == def.RoleSelector);
        return selector.Def != null ? def.ParamFor(selector.Int) : null;
    }

    /// <summary>The map an EMEVD file belongs to (its name for a map file), or null for common files</summary>
    public static string MapOf(EmevdFileWrapper file)
    {
        return file != null && Regex.IsMatch(file.Name, @"^m\d\d_\d\d_\d\d_\d\d$") ? file.Name : null;
    }

    /// <summary>The map named by a MapId value (AABBCCDD) or by a line's Area/Block/Region/Index args</summary>
    /// <param name="value">The arg's value when it comes from elsewhere (an Initialize Event's caller); null: the arg's own</param>
    public static string MapName(EmevdLine line, EmevdArg arg, long? value = null)
    {
        if (arg.Def.Role == EmevdArgRole.MapId)
        {
            var v = value ?? ValueOf(arg);
            return v < 0 ? null : $"m{v / 1000000 % 100:D2}_{v / 10000 % 100:D2}_{v / 100 % 100:D2}_{v % 100:D2}";
        }

        if (arg.Def.Role == EmevdArgRole.MapPart)
        {
            // Another part set by a parameter: its value isn't in the line
            if (line.Decoded.Args.Any(x => x.Def.Role == EmevdArgRole.MapPart && x.Offset != arg.Offset && line.Params.ContainsKey(x.Offset)))
                return null;

            long Part(string name)
            {
                if (value != null && name == arg.Def.RoleType)
                    return value.Value;
                var a = line.Decoded.Args.FirstOrDefault(x => x.Def.Role == EmevdArgRole.MapPart && x.Def.RoleType == name);
                return a.Def != null ? ValueOf(a) : 0;
            }

            var area = Part("Area");
            return area < 0 ? null : $"m{area:D2}_{Math.Max(0, Part("Block")):D2}_{Math.Max(0, Part("Region")):D2}_{Math.Max(0, Part("Index")):D2}";
        }

        return null;
    }

    /// <summary>A short description of what the value refers to, for tooltips and the Properties window; null if none</summary>
    public string Describe(EmevdLine line, EmevdArg arg)
    {
        var def = arg.Def;
        if (def.Role == EmevdArgRole.None)
            return null;

        if (line.Params.ContainsKey(arg.Offset))
            return LOC.Get("EMEVD_Role_Set_By_Parameter", RoleName(def.Role));

        return DescribeValue(line, arg, ValueOf(arg), View.Selection.SelectedFile);
    }

    /// <summary>
    /// What a value means in an arg's role, with the value given: the arg's own, or one an Initialize Event passes to
    /// the event the arg is in (EmevdValueRoles). mapFile is the file whose map entities are meant (the caller's, for a
    /// value passed into a common event). Null if the arg has no role.
    /// </summary>
    public string DescribeValue(EmevdLine line, EmevdArg arg, long v, EmevdFileWrapper mapFile)
    {
        var def = arg.Def;
        if (def.Role == EmevdArgRole.None)
            return null;

        switch (def.Role)
        {
            case EmevdArgRole.Entity:
                if (v == 0 || v == -1)
                    return LOC.Get("EMEVD_Role_Entity_None");
                if (EntityName(MapOf(mapFile), v) is { } entity)
                    return LOC.Get("EMEVD_Role_Entity_Named", entity.Name, entity.Kind);
                return def.RoleType != null && def.RoleSelector < 0
                    ? LOC.Get("EMEVD_Role_Entity_Kinds", def.RoleType.Replace(",", ", "))
                    : LOC.Get("EMEVD_Role_Entity");

            case EmevdArgRole.EventFlag:
                // ER: an offset from the event's own flag, or no flag at all, depending on the line's target type
                if (Project.Handler.ProjectData?.EventFlags != null)
                {
                    switch (EmevdChecks.FlagTargetType(line))
                    {
                        case 1:
                            return LOC.Get("EMEVD_Role_EventFlag_Event_Id");
                        case 2:
                            return LOC.Get("EMEVD_Role_EventFlag_Own_Offset", v);
                        case null:
                            return LOC.Get("EMEVD_Role_EventFlag");
                    }
                }

                // ER: whether the game stores the flag, its range and what that range is for
                return EventFlagDisplay.Summary(Project, v) is { } summary
                    ? $"{LOC.Get("EMEVD_Role_EventFlag")}: {summary}"
                    : LOC.Get("EMEVD_Role_EventFlag");

            case EmevdArgRole.Param:
            {
                var param = ParamOf(line, arg);
                if (param == null)
                    return LOC.Get("EMEVD_Role_Param_Unknown");
                if (v < 0)
                    return LOC.Get("EMEVD_Role_Param_None", param);

                var row = FindRow(param, v);
                return row == null ? LOC.Get("EMEVD_Role_Param_Row", param, v)
                    : string.IsNullOrEmpty(row.Name) ? LOC.Get("EMEVD_Role_Param_Row", param, v)
                    : LOC.Get("EMEVD_Role_Param_Named", param, v, row.Name);
            }

            case EmevdArgRole.Text:
            {
                if (v < 0)
                    return LOC.Get("EMEVD_Role_Text_None", def.RoleType);

                var text = FindText(def.RoleType, v);
                return text?.Entry?.Text is { Length: > 0 } t
                    ? LOC.Get("EMEVD_Role_Text_Entry", def.RoleType, Shorten(t))
                    : LOC.Get("EMEVD_Role_Text_Id", def.RoleType, v);
            }

            case EmevdArgRole.MapId:
            case EmevdArgRole.MapPart:
                return MapName(line, arg, v) is { } map ? LOC.Get("EMEVD_Role_Map", map) : null;

            case EmevdArgRole.Cutscene:
                return v is 0 or -1 ? LOC.Get("REF_SCR_Role_Cutscene_None") : LOC.Get("REF_SCR_Role_Cutscene_Id", v);
        }

        return null;
    }

    // Entity names by map, from the Map Editor's loaded maps, read again at most once a second
    private readonly Dictionary<string, (double Time, Dictionary<long, EmevdMapEntity> ById)> EntityCache = new();

    /// <summary>The entity with an ID in a map loaded in the Map Editor (null: none, or the map isn't loaded)</summary>
    public EmevdMapEntity? EntityName(string map, long id)
    {
        if (map == null)
            return null;

        var now = ImGui.GetTime();
        if (!EntityCache.TryGetValue(map, out var cached) || now - cached.Time > 1.0)
        {
            var list = EmevdMapEntities.Read(Project, map);
            var byId = new Dictionary<long, EmevdMapEntity>();
            foreach (var e in list ?? new())
                byId.TryAdd(e.Id, e);
            cached = (now, byId);
            EntityCache[map] = cached;
        }

        return cached.ById.TryGetValue(id, out var entity) ? entity : null;
    }

    /// <summary>
    /// The link button for an arg's role, if it has one: a small icon button with a tooltip, as on list rows
    /// </summary>
    public void Button(string id, EmevdLine line, EmevdArg arg)
    {
        var (go, tooltip) = Link(line, arg);

        if (go == null)
            return;

        var def = arg.Def;
        var v = ValueOf(arg);

        if (ImGui.Button($"{Icons.ExternalLink}##{id}"))
            go();
        GUI.Tooltip(tooltip);

        // A flag's uses in talk / character scripts: the ESD Editor's Search (esd/search)
        if (def.Role == EmevdArgRole.EventFlag && v > 0 && Project.Descriptor.EnableEsdEditor)
        {
            ImGui.SameLine();
            if (ImGui.Button($"{Icons.CommentO}##{id}_esd"))
                EditorCommandQueue.AddCommand($"esd/search/{v}");
            GUI.Tooltip(LOC.Get("EMEVD_Role_Link_Flag_Esd_TT", v));
        }
    }

    /// <summary>
    /// Where an arg's value leads and the link's tooltip: the action the link button and the Properties window's
    /// right-click menu run. Null when the value has no link (none, a parameter sets it, or the editor isn't open).
    /// </summary>
    public (Action go, string tooltip) Link(EmevdLine line, EmevdArg arg)
    {
        var def = arg.Def;
        if (def.Role == EmevdArgRole.None || line.Params.ContainsKey(arg.Offset))
            return (null, null);

        var v = ValueOf(arg);
        string tooltip = null;
        Action go = null;

        switch (def.Role)
        {
            case EmevdArgRole.Entity when v != 0 && v != -1:
            {
                var map = MapOf(View.Selection.SelectedFile);
                if (map != null && Project.Handler.MapEditor != null)
                {
                    var kind = def.RoleType?.Contains("Enemy") == true ? "enemy" : "any";
                    tooltip = LOC.Get("EMEVD_Role_Link_Entity_TT", v, map);
                    go = () =>
                    {
                        EditorCommandQueue.AddCommand($"map/load/{map}");
                        EditorCommandQueue.AddCommand($"map/idselect/{kind}/{map}/{v}");
                    };
                }
                else
                {
                    tooltip = LOC.Get("EMEVD_Role_Link_Entity_Search_TT", v);
                    go = () => View.ToolWindow.SearchTool.SearchValue(v);
                }
                break;
            }

            case EmevdArgRole.EventFlag when v > 0:
                tooltip = LOC.Get("EMEVD_Role_Link_Flag_TT", v);
                go = () => View.ToolWindow.SearchTool.SearchValue(v);
                break;

            case EmevdArgRole.Param when v >= 0 && Project.Handler.ParamEditor != null:
            {
                var param = ParamOf(line, arg);
                if (param != null)
                {
                    tooltip = LOC.Get("EMEVD_Role_Link_Param_TT", param, v);
                    go = () => EditorCommandQueue.AddCommand($"param/select/-1/{param}/{v}");
                }
                break;
            }

            case EmevdArgRole.Text when v >= 0:
            {
                var text = FindText(def.RoleType, v);
                if (text?.ContainerWrapper != null)
                {
                    tooltip = LOC.Get("EMEVD_Role_Link_Text_TT", def.RoleType, v);
                    go = () => EditorCommandQueue.AddCommand(
                        $"text/select/{text.ContainerWrapper.ContainerDisplayCategory}/{text.ContainerWrapper.FileEntry.Filename}/{text.FmgName}/{text.Entry.ID}");
                }
                break;
            }

            case EmevdArgRole.MapId:
            case EmevdArgRole.MapPart:
            {
                // One button per line for a split map ID: on its Area arg
                if (def.Role == EmevdArgRole.MapPart && def.RoleType != "Area")
                    break;

                var map = MapName(line, arg);
                if (map != null && Project.Handler.MapEditor != null)
                {
                    tooltip = LOC.Get("EMEVD_Role_Link_Map_TT", map);
                    go = () => EditorCommandQueue.AddCommand($"map/load/{map}");
                }
                break;
            }

            case EmevdArgRole.Cutscene when v is not (0 or -1):
            {
                // The cutscene's default action (open it in the Cutscene Editor), when it has one
                var action = RefActions.For(Project, RefTarget.Cutscene(v)).FirstOrDefault(a => a.Enabled);
                if (action != null)
                {
                    tooltip = action.Tooltip;
                    go = action.Run;
                }
                break;
            }
        }

        return (go, tooltip);
    }

    /// <summary>A warning icon for an event flag arg the game doesn't store (same line; nothing otherwise)</summary>
    public void FlagMarker(EmevdLine line, EmevdArg arg)
    {
        if (arg.Def.Role == EmevdArgRole.EventFlag && !line.Params.ContainsKey(arg.Offset) && EmevdChecks.FlagTargetType(line) is -1 or 0)
            EventFlagDisplay.Marker(Project, ValueOf(arg));
    }

    public static string RoleName(EmevdArgRole role) => role == EmevdArgRole.Cutscene
        ? LOC.Get("REF_SCR_Role_Cutscene")
        : LOC.Get($"EMEVD_Role_{role}");

    /// <summary>A role's plural name, as the Mass Edit and Templates tools list it ("Map entities")</summary>
    public static string RolePluralName(EmevdArgRole role) => role == EmevdArgRole.Cutscene
        ? LOC.Get("REF_SCR_Role_Cutscene_Plural")
        : LOC.Get($"EMEVD_MassEditTool_Role_{role}");

    //------------------------------
    // Shared references (Editors/Common/References): what a value is, for RefUi and the usage search
    //------------------------------

    /// <summary>
    /// The references a value is in an arg's role (usually one; none for "nothing" values, an unknown param, or an ER
    /// flag arg that holds an event ID or an offset from the event's own flag). mapFile is the file whose map the
    /// entities are in (the caller's, for a value passed into a common event); null: no map known.
    /// </summary>
    public static List<RefTarget> Targets(EmevdLine line, EmevdArg arg, long v, EmevdFileWrapper mapFile)
    {
        var list = new List<RefTarget>();
        var def = arg.Def;
        if (def == null)
            return list;

        switch (def.Role)
        {
            case EmevdArgRole.Entity when v is not (0 or -1):
                list.Add(new RefTarget(RefKind.Entity, v, MapOf(mapFile), def.RoleType?.Contains("Enemy") == true ? "enemy" : null));
                break;

            case EmevdArgRole.EventFlag when v > 0 && EmevdChecks.FlagTargetType(line) is not (1 or 2):
                list.Add(RefTarget.Flag(v));
                break;

            case EmevdArgRole.Param when v >= 0:
                if (ParamOf(line, arg) is { } param)
                    list.Add(RefTarget.Row(param, v));
                break;

            case EmevdArgRole.Text when v >= 0 && def.RoleType != null:
                list.Add(RefTarget.Text(def.RoleType, v));
                break;

            case EmevdArgRole.MapId:
            case EmevdArgRole.MapPart:
                if (MapName(line, arg, v) is { } map)
                    list.Add(RefTarget.Map(map));
                break;

            case EmevdArgRole.Cutscene when v is not (0 or -1):
                list.Add(RefTarget.Cutscene(v));
                break;
        }

        return list;
    }

    /// <summary>The event an Initialize Event in a file starts (own file, then the shared files)</summary>
    public (object File, SoulsFormats.EMEVD.Event Event) Resolve(object from, long id)
    {
        var bank = Project.Handler.EmevdData?.PrimaryBank;
        var (file, ev) = bank?.ResolveEvent(from as EmevdFileWrapper, id) ?? (null, null);
        return (file, ev);
    }

    /// <summary>
    /// The references an arg's value is: through its own role, or for an Initialize Event's passed arg, the roles it
    /// is used with in the started event (EmevdValueRoles). Empty for an arg a parameter sets (its value comes from the
    /// event's caller).
    /// </summary>
    public List<RefTarget> ArgTargets(EmevdFileWrapper file, EmevdLine line, EmevdArg arg)
    {
        var list = new List<RefTarget>();
        var catalog = Project.Handler.EmevdData?.Catalog;
        if (file == null || catalog == null || arg.Def == null || line.Params.ContainsKey(arg.Offset))
            return list;

        foreach (var use in EmevdValueRoles.Uses(catalog, file, line, arg, Resolve))
        {
            var value = use.Path.Count == 0 ? ValueOf(arg) : EmevdValueRoles.ValueAt(use, arg.Int);
            foreach (var t in Targets(use.Line, use.Arg, value, file))
                if (!list.Contains(t))
                    list.Add(t);
        }

        return list;
    }

    /// <summary>Every reference of an instruction line: the event an Initialize Event starts, then each arg's</summary>
    public List<RefTarget> LineTargets(EmevdFileWrapper file, EmevdLine line)
    {
        var list = new List<RefTarget>();
        if (file == null || line == null || !line.Decoded.Fits)
            return list;

        if (line.Kind == EmevdBlockKind.Call && !line.CallTargetIsParam && line.CallTarget >= 0
            && Resolve(file, line.CallTarget) is { File: EmevdFileWrapper target, Event: not null })
            list.Add(RefTarget.EmevdEvent(target.Name, line.CallTarget));

        foreach (var arg in line.Decoded.Args)
            foreach (var t in ArgTargets(file, line, arg))
                if (!list.Contains(t))
                    list.Add(t);

        return list;
    }

    private Andre.Formats.Param.Row FindRow(string param, long id)
    {
        var bank = Project.Handler.ParamEditor?.ViewHandler?.ActiveView?.GetPrimaryBank();
        if (bank?.Params == null || id > int.MaxValue || !bank.Params.TryGetValue(param, out var p))
            return null;

        return p[(int)id];
    }

    private TextResult FindText(string fmg, long id)
    {
        var view = Project.Handler.TextEditor?.ViewHandler?.ActiveView;
        if (view == null || fmg == null || id > int.MaxValue)
            return null;

        return TextFinder.GetTextResult(view, fmg, (int)id);
    }

    private static string Shorten(string text)
    {
        var oneLine = text.Replace("\r", "").Replace('\n', ' ');
        return oneLine.Length > 60 ? oneLine[..57] + "..." : oneLine;
    }
}
