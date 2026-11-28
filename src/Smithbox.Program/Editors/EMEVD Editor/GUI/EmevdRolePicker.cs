using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Editors.TextEditor;
using System.Globalization;
using System.Numerics;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The right-click menu on a linked arg's description in the Properties window, as the Param Editor has for param
/// references: a "Go to" entry, then a filtered list of the entries the value can refer to. Picking one writes it
/// into the arg. The lists:
/// - Param → the param's rows (Param Editor data);
/// - Text → the FMG's entries (Text Editor data);
/// - Entity → the entities of the event file's map, while the map is loaded in the Map Editor;
/// - EventFlag → the named event flags (the project's Event Flag aliases);
/// - MapId / MapPart → the project's maps, named by the Map Name aliases. A split map ID (Area, Block, Region,
///   Index args) is written whole, as one edit.
/// </summary>
public class EmevdRolePicker
{
    private readonly EmevdEditorView View;

    private string Filter = "";
    private bool ScrollToCurrent;

    // The source's entries, built once per opening (and again while the source is unavailable, e.g. until its map loads)
    private string SourceKey;
    private List<(long Id, string Name)> SourceEntries;

    // The filtered entries, rebuilt when the source or the filter changes
    private string MatchKey;
    private List<(long Id, string Name)> Matches = new();

    public EmevdRolePicker(EmevdEditorView view)
    {
        View = view;
    }

    private ProjectEntry Project => View.Project;

    /// <summary>Whether the arg's value can be picked from a list: a role with a list, set by the file itself</summary>
    public static bool CanPick(EmevdLine line, EmevdArg arg)
    {
        return arg.Def.Role is EmevdArgRole.Param or EmevdArgRole.Text or EmevdArgRole.Entity
                   or EmevdArgRole.EventFlag or EmevdArgRole.MapId or EmevdArgRole.MapPart
               && !arg.IsFloat
               && !line.Params.ContainsKey(arg.Offset)
               // ER: a flag arg that holds the event's ID or an offset from its own flag isn't an absolute flag
               && !(arg.Def.Role == EmevdArgRole.EventFlag && EmevdChecks.FlagTargetType(line) is 1 or 2);
    }

    /// <summary>
    /// Opens the menu when the last item is right-clicked, and draws it while it's open. Call right after the item.
    /// </summary>
    public void ContextMenu(string id, EmevdLine line, EmevdArg arg)
    {
        if (!CanPick(line, arg))
            return;

        var popupId = $"emevdRolePicker_{id}";

        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            Filter = "";
            SourceKey = null;
            MatchKey = null;
            ScrollToCurrent = true;
            ImGui.OpenPopup(popupId);
        }

        if (!ImGui.BeginPopup(popupId))
            return;

        DrawMenu(line, arg);

        ImGui.EndPopup();
    }

    //------------------------------
    // Menu
    //------------------------------

    /// <summary>
    /// Where a list comes from and how a pick is written.
    /// </summary>
    private sealed class PickSource
    {
        /// <summary>Identifies the list, so it's rebuilt when the source changes (e.g. Item Type picks another param)</summary>
        public string Key;
        /// <summary>The list's name, shown above it</summary>
        public string Title;
        /// <summary>Builds the entries; null when the owning editor's data isn't loaded</summary>
        public Func<List<(long Id, string Name)>> Build;
        /// <summary>Shown instead of the list when it can't be built</summary>
        public string Unavailable;
        /// <summary>A map the Map Editor can load to make the list available</summary>
        public string LoadMap;
        /// <summary>The entry the arg holds now</summary>
        public long Current;
        /// <summary>The arg bytes to write for an entry (offset, bytes), or null when the arg can't hold it</summary>
        public Func<long, (int Offset, byte[] Bytes)?> Encode;
    }

    private void DrawMenu(EmevdLine line, EmevdArg arg)
    {
        var width = 420f * DPI.UIScale();

        // Go to the current entry, as the link button does
        var (go, tooltip) = View.RoleLinks.Link(line, arg);
        if (go != null)
        {
            if (ImGui.Selectable(LOC.Get("EMEVD_Picker_Go_To", EmevdRoleLinks.ValueOf(arg))))
                go();
            GUI.Tooltip(tooltip);

            ImGui.Separator();
        }

        var source = Source(line, arg);

        if (source.Key != SourceKey || SourceEntries == null)
        {
            SourceKey = source.Key;
            SourceEntries = source.Build();
            MatchKey = null;
        }

        if (SourceEntries == null)
        {
            ImGui.TextDisabled(source.Unavailable);

            if (source.LoadMap != null && Project.Handler.MapEditor != null)
            {
                if (ImGui.Selectable(LOC.Get("EMEVD_Picker_Load_Map", source.LoadMap)))
                    EditorCommandQueue.AddCommand($"map/load/{source.LoadMap}");
                GUI.Tooltip(LOC.Get("EMEVD_Picker_Load_Map_TT"));
            }

            return;
        }

        ImGui.TextDisabled(LOC.Get("EMEVD_Picker_Title", source.Title));

        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();

        ImGui.SetNextItemWidth(width);
        ImGui.InputTextWithHint("##emevdPickerFilter", LOC.Get("EMEVD_Picker_Filter_Hint"), ref Filter, 255);
        GUI.Tooltip(LOC.Get("EMEVD_Picker_Filter_TT"));

        var matchKey = $"{SourceKey}|{Filter}";
        if (matchKey != MatchKey)
        {
            MatchKey = matchKey;
            Matches = SourceEntries
                .Where(e => EditorFilters.IsMatch(Filter, e.Name ?? "", false, e.Id.ToString()))
                .ToList();
        }

        (int Offset, byte[] Bytes)? picked = null;

        ImGui.BeginChild("##emevdPickerList", new Vector2(width, 300f * DPI.UIScale()), ImGuiChildFlags.Borders);

        // Open on the current entry
        if (ScrollToCurrent)
        {
            ScrollToCurrent = false;
            var index = Matches.FindIndex(m => m.Id == source.Current);
            if (index >= 0)
            {
                var rowHeight = ImGui.GetTextLineHeightWithSpacing();
                ImGui.SetScrollY(MathF.Max(0, index * rowHeight - ImGui.GetWindowHeight() / 2));
            }
        }

        var clipper = new ImGuiListClipper();
        clipper.Begin(Matches.Count);

        while (clipper.Step())
        {
            for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
            {
                var (id, name) = Matches[i];

                // An entry the arg's type can't hold (e.g. above 255 for a u8) can't be picked
                var encoded = source.Encode(id);
                if (encoded == null)
                    ImGui.BeginDisabled();

                var label = string.IsNullOrEmpty(name) ? id.ToString() : $"{id}: {name}";
                if (ImGui.Selectable($"{label}##emevdPick{i}", id == source.Current) && id != source.Current)
                    picked = encoded;

                if (encoded == null)
                    ImGui.EndDisabled();
            }
        }

        clipper.End();

        ImGui.EndChild();

        ImGui.TextDisabled(LOC.Get("EMEVD_Picker_Count", Matches.Count.ToString("N0"), SourceEntries.Count.ToString("N0")));

        if (picked is { } write)
            View.Edit(new EmevdArgChange(View.Selection.SelectedFile, line.Instr, write.Offset, write.Bytes));
    }

    //------------------------------
    // Sources
    //------------------------------
    private PickSource Source(EmevdLine line, EmevdArg arg)
    {
        var source = new PickSource
        {
            Current = EmevdRoleLinks.ValueOf(arg),
            Encode = v => EmevdDecoded.EncodeInt(arg.Type, v, out var b) ? (arg.Offset, b) : null
        };

        switch (arg.Def.Role)
        {
            case EmevdArgRole.Param:
            {
                var param = EmevdRoleLinks.ParamOf(line, arg);
                source.Key = $"param|{param}";
                source.Title = param;
                source.Build = () => param == null ? null : ParamRows(param);
                source.Unavailable = LOC.Get("EMEVD_Picker_No_Param", param ?? "-");
                break;
            }

            case EmevdArgRole.Text:
            {
                var fmg = arg.Def.RoleType;
                source.Key = $"text|{fmg}|{TextFinder.CurrentDataVersion}";
                source.Title = fmg;
                source.Build = () => fmg == null ? null : TextEntries(fmg);
                source.Unavailable = LOC.Get("EMEVD_Picker_No_Text", fmg ?? "-");
                break;
            }

            case EmevdArgRole.Entity:
            {
                var map = EmevdRoleLinks.MapOf(View.Selection.SelectedFile);
                source.Key = $"entity|{map}";
                source.Title = map;
                source.Build = () => map == null ? null : MapEntities(map);
                source.Unavailable = map == null
                    ? LOC.Get("EMEVD_Picker_No_Map_File")
                    : LOC.Get("EMEVD_Picker_Map_Not_Loaded", map);
                source.LoadMap = map;
                break;
            }

            case EmevdArgRole.EventFlag:
                source.Key = "flags";
                source.Title = LOC.Get("EMEVD_Picker_Flags_Title");
                source.Build = EventFlags;
                source.Unavailable = LOC.Get("EMEVD_Picker_No_Flags");
                break;

            case EmevdArgRole.MapId:
            case EmevdArgRole.MapPart:
                source.Key = "maps";
                source.Title = LOC.Get("EMEVD_Picker_Maps_Title");
                source.Build = Maps;
                source.Unavailable = LOC.Get("EMEVD_Picker_No_Maps");

                if (arg.Def.Role == EmevdArgRole.MapPart)
                {
                    // The current map as a whole, and every part written together
                    source.Current = MapValue(EmevdRoleLinks.MapName(line, arg)) ?? -1;
                    source.Encode = v => EncodeMapParts(line, v);
                }
                break;
        }

        return source;
    }

    private List<(long, string)> ParamRows(string param)
    {
        var bank = Project.Handler.ParamEditor?.ViewHandler?.ActiveView?.GetPrimaryBank();
        if (bank?.Params == null || !bank.Params.TryGetValue(param, out var p))
            return null;

        return p.Rows.Select(r => ((long)r.ID, r.Name)).ToList();
    }

    /// <summary>
    /// An FMG's entries as <see cref="TextFinder"/> resolves them: the primary language's containers the game reads
    /// first, then the unused ones, with the first entry of each ID winning
    /// </summary>
    private List<(long, string)> TextEntries(string fmgName)
    {
        var containers = Project.Handler.TextData?.PrimaryBank?.Containers;
        if (containers == null)
            return null;

        var found = new Dictionary<long, string>();

        foreach (var searchUnused in new[] { false, true })
        {
            foreach (var (fileEntry, entry) in containers)
            {
                if (entry.FmgWrappers == null || entry.IsContainerUnused() != searchUnused)
                    continue;

                if (entry.ContainerDisplayCategory != CFG.Current.TextEditor.TextEditor_Primary_Category)
                    continue;

                foreach (var fmg in entry.FmgWrappers)
                {
                    var matches = Project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S
                        ? fileEntry.Filename == fmgName
                        : TextUtils.GetFmgInternalName(Project, entry, fmg.ID, fmg.Name).Contains(fmgName);

                    if (!matches)
                        continue;

                    foreach (var fmgEntry in fmg.File.Entries)
                        found.TryAdd(fmgEntry.ID, OneLine(fmgEntry.Text));
                }
            }
        }

        return found.OrderBy(e => e.Key).Select(e => (e.Key, e.Value)).ToList();
    }

    /// <summary>
    /// The entities (objects with an entity ID) of a map loaded in the Map Editor, with their kind so a search for
    /// "enemy" or "region" finds them
    /// </summary>
    private List<(long, string)> MapEntities(string map)
    {
        var container = MapBankEntry(map)?.MapContainer;
        if (container == null)
            return null;

        var list = new List<(long, string)>();

        foreach (var ent in container.Objects)
        {
            if (ent.WrappedObject == null || !MsbEntityIds.TryGet(ent.WrappedObject, out var id) || id <= 0)
                continue;

            list.Add((id, $"{ent.Name} [{ent.WrappedObject.GetType().Name}]"));
        }

        return list.OrderBy(e => e.Item1).ToList();
    }

    /// <summary>The named event flags: the project's Event Flag aliases</summary>
    private List<(long, string)> EventFlags()
    {
        var aliases = Project.Handler.ProjectData?.Aliases;
        if (aliases == null || !aliases.TryGetValue(ProjectAliasType.EventFlags, out var list) || list.Count == 0)
            return null;

        var found = new Dictionary<long, string>();
        foreach (var entry in list)
        {
            if (long.TryParse(entry.ID, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
                found.TryAdd(id, entry.Name);
        }

        return found.OrderBy(e => e.Key).Select(e => (e.Key, e.Value)).ToList();
    }

    private static readonly Regex MapIdPattern = new(@"^m(\d\d)_(\d\d)_(\d\d)_(\d\d)$");

    /// <summary>The project's maps, as AABBCCDD values named "mAA_BB_CC_DD Alias"</summary>
    private List<(long, string)> Maps()
    {
        var maps = Project.Handler.MapData?.PrimaryBank?.Maps;
        if (maps == null || maps.Count == 0)
            return null;

        var names = new Dictionary<string, string>();
        var aliases = Project.Handler.ProjectData?.Aliases;
        if (aliases != null && aliases.TryGetValue(ProjectAliasType.MapNames, out var list))
        {
            foreach (var entry in list)
                names.TryAdd(entry.ID, entry.Name);
        }

        var found = new Dictionary<long, string>();
        foreach (var key in maps.Keys)
        {
            if (MapValue(key.Filename) is not { } value)
                continue;

            found.TryAdd(value, names.TryGetValue(key.Filename, out var alias) && !string.IsNullOrEmpty(alias)
                ? $"{key.Filename} {alias}"
                : key.Filename);
        }

        return found.OrderBy(e => e.Key).Select(e => (e.Key, e.Value)).ToList();
    }

    private MapWrapper MapBankEntry(string map)
    {
        var maps = Project.Handler.MapData?.PrimaryBank?.Maps;
        return maps?.FirstOrDefault(e => e.Key.Filename == map).Value;
    }

    /// <summary>mAA_BB_CC_DD as the MapId value AABBCCDD, or null for another name</summary>
    private static long? MapValue(string map)
    {
        var m = map == null ? null : MapIdPattern.Match(map);
        if (m == null || !m.Success)
            return null;

        return long.Parse(m.Groups[1].Value) * 1000000 + long.Parse(m.Groups[2].Value) * 10000
               + long.Parse(m.Groups[3].Value) * 100 + long.Parse(m.Groups[4].Value);
    }

    /// <summary>
    /// A map written over a line's Area / Block / Region / Index args at once: the whole arg data with each part
    /// replaced, so the change is one undo step. Null when a part doesn't fit its arg.
    /// </summary>
    private static (int, byte[])? EncodeMapParts(EmevdLine line, long value)
    {
        var data = (byte[])line.Instr.ArgData.Clone();

        foreach (var part in line.Decoded.Args.Where(a => a.Def.Role == EmevdArgRole.MapPart))
        {
            var partValue = part.Def.RoleType switch
            {
                "Area" => value / 1000000 % 100,
                "Block" => value / 10000 % 100,
                "Region" => value / 100 % 100,
                "Index" => value % 100,
                _ => -1
            };

            // A parameter writes this part when the event starts, so leave it as stored
            if (partValue < 0 || line.Params.ContainsKey(part.Offset))
                continue;

            if (!EmevdDecoded.EncodeInt(part.Type, partValue, out var bytes))
                return null;

            Array.Copy(bytes, 0, data, part.Offset, bytes.Length);
        }

        return (0, data);
    }

    private static string OneLine(string text)
    {
        if (string.IsNullOrEmpty(text))
            return "";

        var oneLine = text.Replace("\r", "").Replace('\n', ' ');
        return oneLine.Length > 80 ? oneLine[..77] + "..." : oneLine;
    }
}
