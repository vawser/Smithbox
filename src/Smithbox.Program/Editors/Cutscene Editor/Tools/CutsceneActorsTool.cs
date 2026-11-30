#nullable enable
using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Actors (Tools window, Transform): the cut's actors, with removal, and adding one. A cut's character actor stands for
/// an Enemy or DummyEnemy part of the map (its look comes from it, <see cref="CutsceneCast" />), so an actor is added
/// for one of the map's, or for a new DummyEnemy made in the map through the Map Editor, as FromSoftware places
/// DummyEnemies for its own cutscenes. Its animation is one of the character's own
/// (<see cref="CutsceneActorBuilder" />, <see cref="CutsceneActorOps.Add" />), read and built in the background, and
/// the actor is added as one undo step when ready. Several inputs, so only the Add button applies them.
/// </summary>
public class CutsceneActorsTool : IDisposable
{
    private readonly CutsceneEditorView Editor;

    private static readonly Regex NameShape = new(@"^c\d{4}_\d{4}$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private enum Source { Map, NewDummy, Character }

    private Source Mode = Source.Map;

    /// <summary>An Enemy or DummyEnemy part of the map: what an actor stands for</summary>
    private sealed record MapEnemy(string Name, string Kind, string Model, Vector3 Position, float Facing, int CharaInit, int NpcParam);

    private string PartFilter = "";
    private bool PartExact;
    private MapEnemy? Part;

    // Characters of the project (chrbnds), read once
    private List<(string Name, string Path)>? Characters;
    private string CharacterFilter = "";

    // The character and its animations, read in the background
    private string? Character;
    private Task<(AnimationPackage? Package, string? Reason)>? PackageTask;
    private string? PackageFor;
    private AnimationPackage? Package;
    private string? PackageError;

    // A new c0000 DummyEnemy's equipment and NpcParam (-1: none)
    private int CharaInitId = -1;
    private int NpcParamId = -1;
    private string CharaInitFilter = "";
    private string NpcParamFilter = "";

    // What a c0000 wears where the format has equipDispType: 0 the player's equipment, 2 none
    private int EquipDisp;

    private string AnimationFilter = "";
    private AnimationEntry? Animation;
    private bool Loop = true;

    // Where the actor stands (and a new DummyEnemy is put): map space, degrees
    private Vector3 Position;
    private float Facing;
    private CutsceneScene? PlacedFor;

    // The actor being built, and what it is for
    private Task<BuildResult>? BuildTask;
    private BuildRequest? Building;

    private sealed record BuildRequest(CutsceneFile File, MQB.Cut Cut, MQB.Resource Hkt, MQB.Event HktEvent, string Name,
        CutsceneActorOps.ActorTemplate Template, int? EquipDispType);

    private sealed record BuildResult(byte[]? Havok, byte[]? Base, string? Error, HavokClipWriteResult? Written);

    public CutsceneActorsTool(CutsceneEditorView editor)
    {
        Editor = editor;
    }

    public void Dispose()
    {
        Package?.Dispose();
        Package = null;
        GC.SuppressFinalize(this);
    }

    private ProjectEntry Project => Editor.Project;

    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("CUTSCENE_ActorsTool_Header")}##cutsceneActorsToolHeader"))
            return;

        ImGui.BeginChild("CutsceneActorsToolSection", ImGuiChildFlags.Borders);

        Display();

        ImGui.EndChild();
    }

    private void Display()
    {
        Editor.ViewportPick.KeepAlive(this);
        PollTasks();

        if (Editor.Scene is not { } scene || Editor.SelectedFile?.Mqb is not { } mqb)
        {
            CancelOwnPick();
            GUI.WrappedText(LOC.Get("CUTSCENE_Tool_No_Cut"));
            return;
        }

        // In This Cut
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_ActorsTool_In_Cut_Header"), LOC.Get("CUTSCENE_ActorsTool_In_Cut_Header_TT"));
        DisplayActors(scene);

        // The HKT an actor goes under: the player's, else the cut's first
        var hktIndex = HktFor(scene);
        var hktEvent = hktIndex >= 0 ? scene.Cut.Timelines.SelectMany(t => t.Events).FirstOrDefault(e => e.ResourceIndex == hktIndex) : null;
        if (hktEvent == null)
        {
            GUI.WrappedText(LOC.Get("CUTSCENE_Actor_Add_No_Hkt"));
            return;
        }

        if (PlacedFor != scene)
        {
            PlacedFor = scene;
            InFrontOfPlayer(scene);
        }

        // Add Actor: from the map, or a new DummyEnemy
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_ActorsTool_Add_Header"), LOC.Get("CUTSCENE_ActorsTool_Add_Header_TT"));

        if (ImGui.RadioButton($"{LOC.Get("CUTSCENE_ActorsTool_From_Map")}##cutsceneActorSourceMap", Mode == Source.Map))
            Mode = Source.Map;
        GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_From_Map_TT"));
        ImGui.SameLine();
        if (ImGui.RadioButton($"{LOC.Get("CUTSCENE_ActorsTool_New_Dummy")}##cutsceneActorSourceDummy", Mode == Source.NewDummy))
            Mode = Source.NewDummy;
        GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_New_Dummy_TT"));
        ImGui.SameLine();
        if (ImGui.RadioButton($"{LOC.Get("CUTSCENE_ActorsTool_Character_Only")}##cutsceneActorSourceCharacter", Mode == Source.Character))
            Mode = Source.Character;
        GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_Character_Only_TT"));

        var equipField = HasEquipField(scene, mqb);
        var mapId = Editor.Backdrop.LoadedMapId;
        if (mapId == null && Mode != Source.Character)
        {
            CancelOwnPick();
            GUI.WrappedText(LOC.Get("CUTSCENE_ActorsTool_No_Map"));
            return;
        }

        string? name;
        MapContainer? container = null;
        if (Mode == Source.Character)
        {
            // A character no map part stands for, as ER's story characters are (c2180 Melina, c89xx): named freely
            DisplayCharacter(forDummy: false, equipField);
            name = Character != null
                ? CutsceneActorBuilder.SuggestName(mqb, scene.Actors.Select(a => a.Name).Concat(scene.Cameras.Select(c => c.Name)), Character)
                : null;
        }
        else if (Mode == Source.Map)
        {
            DisplayMapParts(mqb, mapId!, equipField);
            name = Part != null ? ActorNameFor(mqb, Part.Name) : null;
            if (Part != null && IsC0000(Part.Model) && equipField)
                DisplayEquipDisp();
        }
        else
        {
            container = LoadedInMapEditor(mapId);
            if (container == null)
            {
                CancelOwnPick();
                GUI.WrappedText(LOC.Get("CUTSCENE_ActorsTool_Map_Editor_Needed", mapId));
                if (Project.Handler.MapEditor != null)
                    GUI.MultiButtonInput("cutsceneActorLoadMap",
                        "cutsceneActorLoadMapButton", LOC.Get("CUTSCENE_ActorsTool_Load_Map", mapId), LOC.Get("CUTSCENE_ActorsTool_Load_Map_TT"),
                        () => EditorCommandQueue.AddCommand($"map/load/{mapId}"));
                return;
            }

            DisplayCharacter(forDummy: true, equipField);
            name = null;
        }

        // Where
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Place_Position"), LOC.Get(Mode == Source.Map ? "CUTSCENE_Actor_Add_Position_TT" : "CUTSCENE_ActorsTool_Dummy_Position_TT"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputFloat3("##cutsceneActorPos", ref Position, "%.3f");
        GUI.Tooltip(LOC.Get("CUTSCENE_Actor_Add_Position_TT"));

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Place_Facing"), LOC.Get("CUTSCENE_Actor_Add_Facing_TT"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputFloat("##cutsceneActorFacing", ref Facing, 0, 0, "%.1f");
        GUI.Tooltip(LOC.Get("CUTSCENE_Actor_Add_Facing_TT"));

        var canPick = Editor.Backdrop.HasCollision;
        if (!canPick)
            CancelOwnPick();
        var picking = Editor.ViewportPick.IsPickingFor(this);

        GUI.ConditionalMultiButtonInput("cutsceneActorPlace",
            "cutsceneActorFront", LOC.Get("CUTSCENE_Actor_Add_Front"), LOC.Get("CUTSCENE_Actor_Add_Front_TT"),
            () => InFrontOfPlayer(scene), true,
            "cutsceneActorPick", LOC.Get(picking ? "CUTSCENE_Place_Picking" : "CUTSCENE_Place_Pick"),
            LOC.Get(canPick ? "CUTSCENE_Actor_Add_Pick_TT" : "CUTSCENE_Place_Pick_No_Collision_TT"),
            () =>
            {
                if (picking)
                    Editor.ViewportPick.Cancel();
                else
                    Editor.ViewportPick.Start(this, hit => Position = hit);
            }, canPick);

        // Animation
        DisplayAnimation();

        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_ActorsTool_Actions_Header"), LOC.Get("CUTSCENE_ActorsTool_Actions_Header_TT"));

        string? refusal = null;
        if (name != null)
        {
            refusal = NameRefusal(mqb, name);
            GUI.WrappedText(LOC.Get("CUTSCENE_ActorsTool_Actor_Name", name));
            if (refusal != null)
                GUI.WrappedTextColored(UI.Current.ImGui_Invalid_Text_Color, LOC.Get(refusal, name));
        }

        if (Character != null && Character.Equals("c0000", StringComparison.OrdinalIgnoreCase))
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_Actor_Add_C0000_Warning"));

        var building = BuildTask != null;
        var ready = !building && Package != null && Animation != null && refusal == null &&
                    (Mode == Source.NewDummy || name != null);

        // What a c0000 wears, where the format sets it on the timeline
        int? equip = equipField && Character != null && IsC0000(Character) ? EquipDisp : null;

        GUI.ConditionalMultiButtonInput("cutsceneActorActions",
            "cutsceneActorGo", LOC.Get(building ? "CUTSCENE_Actor_Add_Building" : Mode == Source.NewDummy ? "CUTSCENE_ActorsTool_Add_Dummy" : "CUTSCENE_Actor_Add"),
            LOC.Get(Mode == Source.NewDummy ? "CUTSCENE_ActorsTool_Add_Dummy_TT" : Mode == Source.Map ? "CUTSCENE_Actor_Add_TT" : "CUTSCENE_ActorsTool_Character_Add_TT"),
            () =>
            {
                if (Mode == Source.NewDummy && container != null)
                    AddDummyThenActor(scene, mqb, hktIndex, hktEvent, container, equipField, equip);
                else if (name != null)
                    StartBuild(scene, mqb, hktIndex, hktEvent, name, equip);
            }, ready);
    }

    // ---- in this cut

    private void DisplayActors(CutsceneScene scene)
    {
        if (scene.Actors.Count == 0)
        {
            GUI.WrappedText(LOC.Get("CUTSCENE_ActorsTool_None"));
            return;
        }

        CutsceneActor? removing = null;
        if (ImGui.BeginTable("##cutsceneActorsToolTable", 4, ImGuiTableFlags.RowBg | ImGuiTableFlags.Borders | ImGuiTableFlags.Resizable))
        {
            ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthFixed, 22 * DPI.UIScale());
            ImGui.TableSetupColumn(LOC.Get("CUTSCENE_Properties_Name"));
            ImGui.TableSetupColumn(LOC.Get("CUTSCENE_Properties_Model"));
            ImGui.TableSetupColumn(LOC.Get("CUTSCENE_ActorsTool_Part"));
            ImGui.TableHeadersRow();

            foreach (var a in scene.Actors)
            {
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                if (ImGui.Button($"{Icons.Times}##cutsceneActorRemove{a.ResourceIndex}"))
                    removing = a;
                GUI.Tooltip(LOC.Get("CUTSCENE_Actor_Remove_TT", a.Name));

                ImGui.TableNextColumn();
                ImGui.Text(a.Name);
                ImGui.TableNextColumn();
                ImGui.Text(a.Model?.ModelName ?? "-");
                ImGui.TableNextColumn();
                if (a.IsComposite && a.EquipDispType is { } equip)
                {
                    // Where the format has equipDispType, it is what a c0000 wears: chosen here
                    ImGui.SetNextItemWidth(-1);
                    var shown = equip == CutsceneActor.EquipDispNone ? 1 : 0;
                    string[] choices = [LOC.Get("CUTSCENE_ActorsTool_Equip_Player"), LOC.Get("CUTSCENE_ActorsTool_Equip_None")];
                    if (ImGui.Combo($"##cutsceneActorEquip{a.ResourceIndex}", ref shown, choices, choices.Length)
                        && Editor.SelectedFile is { } file
                        && CutsceneActorOps.SetEquipDispType(file, a.ResourceIndex, shown == 1 ? CutsceneActor.EquipDispNone : 0) is { } action)
                        Editor.Execute(action);
                    GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_Equip_TT", equip));
                }
                else if (a.IsPlayer)
                    ImGui.Text(LOC.Get("CUTSCENE_ActorsTool_Player"));
                else if (a.Cast is { } cast)
                    ImGui.Text(a.IsComposite ? $"{cast.PartName}  {LOC.Get("CUTSCENE_ActorsTool_CharaInit_Short", cast.CharaInitId)}" : cast.PartName);
                else if (a.IsComposite)
                {
                    ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_ActorsTool_Unresolved"));
                    GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_Unresolved_TT", a.Name));
                }
                else
                    ImGui.Text("-");
            }

            ImGui.EndTable();
        }

        // After the table, as removing rebuilds the scene its rows came from
        if (removing != null)
            Remove(scene, removing);
    }

    /// <summary>Takes an actor out of the shown cut (one undo step)</summary>
    private void Remove(CutsceneScene scene, CutsceneActor actor)
    {
        if (Editor.SelectedFile is not { } file || CutsceneActorOps.Remove(file, scene.Cut, actor.ResourceIndex) is not { } action)
            return;

        Editor.SelectedEvent = null;
        Editor.SelectedTimeline = -1;
        Editor.SelectedPlacement = null;
        Editor.Execute(action);
    }

    // ---- the map's enemies

    /// <summary>The map as the Map Editor has it loaded (so a new part can be made in it), or null</summary>
    private MapContainer? LoadedInMapEditor(string? mapId)
    {
        var entry = Project.Handler.MapData?.PrimaryBank?.Maps?.FirstOrDefault(e => e.Key.Filename.Equals(mapId, StringComparison.OrdinalIgnoreCase));
        return entry?.Value?.MapContainer is { LoadState: MapContentLoadState.Loaded } container ? container : null;
    }

    private static bool IsEnemyKind(object part) => part.GetType().Name is "Enemy" or "DummyEnemy";

    /// <summary>
    /// The map's Enemy and DummyEnemy parts, as the actor lookup sees them (<see cref="CutsceneCast.Parts" />): the
    /// Map Editor's, unsaved changes included, when it has the map open, else the saved file's
    /// </summary>
    private List<MapEnemy> MapEnemies(string mapId) =>
        CutsceneCast.Parts(Project, mapId).Where(IsEnemyKind)
            .Select(p => new MapEnemy(p.Name, p.GetType().Name, p.ModelName ?? "", p.Position, p.Rotation.Y,
                IntOf(p, "CharaInitID", "CharaInitParamId"), IntOf(p, "NPCParamID", "NpcParamId")))
            .ToList();

    private static int IntOf(object part, params string[] names)
    {
        foreach (var name in names)
            if (part.GetType().GetProperty(name)?.GetValue(part) is int v)
                return v;
        return -1;
    }

    private static bool IsC0000(string model) => CharacterComposition.IsComposite(model);

    /// <summary>
    /// Whether the cutscene's actor timelines have equipDispType (ER on), which then sets what a c0000 wears in place
    /// of its part's CharaInit: the cut's actors say, else an actor event to copy from
    /// </summary>
    private bool HasEquipField(CutsceneScene scene, MQB mqb)
    {
        if (scene.Actors.Count > 0)
            return scene.Actors.Any(a => a.EquipDispType != null);

        if (EquipFieldFor.Mqb != mqb)
        {
            var template = CutsceneActorOps.FindTemplate(Editor.Data, mqb, scene.Cut);
            EquipFieldFor = (mqb, template?.TimelineParameters.Any(p => p.Name.Equals("equipDispType", StringComparison.OrdinalIgnoreCase)) == true);
        }

        return EquipFieldFor.Has;
    }

    private (MQB? Mqb, bool Has) EquipFieldFor;

    /// <summary>What a new c0000 actor wears, where the format sets it on the timeline (equipDispType)</summary>
    private void DisplayEquipDisp()
    {
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_ActorsTool_Equip_Header"), LOC.Get("CUTSCENE_ActorsTool_Equip_Header_TT"));

        var shown = EquipDisp == CutsceneActor.EquipDispNone ? 1 : 0;
        string[] choices = [LOC.Get("CUTSCENE_ActorsTool_Equip_Player"), LOC.Get("CUTSCENE_ActorsTool_Equip_None")];
        ImGui.SetNextItemWidth(-1);
        if (ImGui.Combo("##cutsceneActorEquipNew", ref shown, choices, choices.Length))
            EquipDisp = shown == 1 ? CutsceneActor.EquipDispNone : 0;
        GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_Equip_Header_TT"));
    }

    private void DisplayMapParts(MQB mqb, string mapId, bool equipField)
    {
        var enemies = MapEnemies(mapId);
        if (enemies.Count == 0)
        {
            GUI.WrappedText(LOC.Get("CUTSCENE_ActorsTool_No_Enemies", mapId));
            return;
        }

        // The parts some actor of the cutscene already stands for
        var used = mqb.Resources.Where(r => r.Type == CutsceneResourceTypes.Model)
            .SelectMany(r => CutsceneCast.PartNames(r.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        EditorFilters.DisplayFramedListFilter("cutsceneActorParts", ref PartFilter, ref PartExact);

        ImGui.BeginChild("##cutsceneActorPartList", new Vector2(0, 180 * DPI.UIScale()), ImGuiChildFlags.Borders | ImGuiChildFlags.ResizeY);
        foreach (var p in enemies)
        {
            if (!EditorFilters.IsMatch(PartFilter, p.Name, PartExact, rawSecondaryText: p.Model))
                continue;

            var inUse = used.Contains(p.Name);
            ImGui.BeginDisabled(inUse);
            // A c0000's equipment is its CharaInit where the format has no equipDispType, so it is shown beside it
            var look = IsC0000(p.Model) && !equipField ? $"  {LOC.Get("CUTSCENE_ActorsTool_CharaInit_Short", p.CharaInit)}" : "";
            if (ImGui.Selectable($"{p.Name}  {p.Model}  ({p.Kind}){look}##cutsceneActorPart_{p.Name}", Part?.Name == p.Name))
                ChoosePart(p);
            ImGui.EndDisabled();
            if (inUse)
                GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_Part_In_Use", p.Name));
            else if (IsC0000(p.Model) && !equipField && p.CharaInit < 0)
                GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_Part_No_CharaInit", p.Name));
        }
        ImGui.EndChild();
    }

    private void ChoosePart(MapEnemy part)
    {
        Part = part;
        Position = part.Position;
        Facing = part.Facing;
        if (!string.IsNullOrEmpty(part.Model))
            ChooseCharacter(part.Model, PathOf(part.Model));
    }

    /// <summary>
    /// The actor's name for a part: the part's own, which every game's lookup finds (ER's cutscenes name 6 of theirs so,
    /// the rest by the 9000-block twin, <see cref="CutsceneCast.PartNames" />)
    /// </summary>
    private static string ActorNameFor(MQB mqb, string partName) => partName;

    // ---- a new DummyEnemy

    private string PathOf(string character) =>
        (Characters ??= ReadCharacters()).FirstOrDefault(c => c.Name.Equals(character, StringComparison.OrdinalIgnoreCase)).Path
        ?? $"/chr/{character}.chrbnd.dcx";

    private List<(string Name, string Path)> ReadCharacters() => Project.Locator.FileDictionary.Entries
        .Where(e => e.Extension == "chrbnd" && Regex.IsMatch(e.Filename, @"^c\d{4}$", RegexOptions.IgnoreCase))
        .GroupBy(e => e.Filename, StringComparer.OrdinalIgnoreCase)
        .Select(g => (g.Key, g.First().Path))
        .OrderBy(c => c.Key, StringComparer.OrdinalIgnoreCase)
        .ToList();

    private void DisplayCharacter(bool forDummy, bool equipField)
    {
        Characters ??= ReadCharacters();

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Actor_Add_Character"), LOC.Get("CUTSCENE_ActorsTool_Character_TT"));

        // One character read at a time
        ImGui.BeginDisabled(PackageTask != null);
        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##cutsceneActorChr", Character ?? LOC.Get("CUTSCENE_Actor_Add_Character_None")))
        {
            ImGui.SetNextItemWidth(-1);
            if (ImGui.IsWindowAppearing())
                ImGui.SetKeyboardFocusHere();
            ImGui.InputTextWithHint("##cutsceneActorChrFilter", LOC.Get("CUTSCENE_List_Filter_Hint"), ref CharacterFilter, 32);

            var aliases = Project.Handler.ProjectData?.Aliases.TryGetValue(ProjectAliasType.Characters, out var entries) == true
                ? entries.GroupBy(e => e.ID, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key, g => g.First().Name, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var (name, path) in Characters)
            {
                var label = aliases.TryGetValue(name, out var alias) ? $"{name}  {alias}" : name;
                if (CharacterFilter.Length > 0 && !label.Contains(CharacterFilter, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (ImGui.Selectable($"{label}##cutsceneActorChr_{name}", name == Character))
                    ChooseCharacter(name, path);
            }

            ImGui.EndCombo();
        }
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_Character_TT"));

        // What a c0000 wears: the timeline's equipDispType where the format has it, else (for a new DummyEnemy) its
        // part's CharaInit, chosen here
        if (Character != null && IsC0000(Character))
        {
            if (equipField)
            {
                DisplayEquipDisp();
            }
            else if (forDummy)
            {
                GUI.Spacer();
                GUI.SimpleHeader(LOC.Get("CUTSCENE_ActorsTool_CharaInit_Header"), LOC.Get("CUTSCENE_ActorsTool_CharaInit_Header_TT"));
                ParamRowCombo("CharaInitParam", "cutsceneActorCharaInit", ref CharaInitId, ref CharaInitFilter);
                GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_CharaInit_Header_TT"));
                if (CharaInitId < 0)
                    GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_ActorsTool_CharaInit_None_Warning"));
            }
            else
            {
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_ActorsTool_C0000_No_Part_Warning"));
            }
        }

        // A DummyEnemy's NpcParam (an actor of no part has none)
        if (forDummy)
        {
            GUI.Spacer();
            GUI.SimpleHeader(LOC.Get("CUTSCENE_ActorsTool_NpcParam_Header"), LOC.Get("CUTSCENE_ActorsTool_NpcParam_Header_TT"));
            ParamRowCombo("NpcParam", "cutsceneActorNpcParam", ref NpcParamId, ref NpcParamFilter);
            GUI.Tooltip(LOC.Get("CUTSCENE_ActorsTool_NpcParam_Header_TT"));
        }
    }

    /// <summary>A row of a param by ID and name (filtered, the first 500 matches), or None (-1)</summary>
    private void ParamRowCombo(string paramName, string id, ref int value, ref string filter)
    {
        var param = Project.Handler.ParamData?.PrimaryBank?.Params is { } bank && bank.TryGetValue(paramName, out var p) ? p : null;
        string Label(int rowId)
        {
            if (rowId < 0)
                return LOC.Get("CUTSCENE_ActorsTool_Row_None");
            var name = param != null && param.ContainsRow(rowId) ? param[rowId]?.Name : null;
            return string.IsNullOrEmpty(name) ? rowId.ToString() : $"{rowId}  {name}";
        }

        ImGui.SetNextItemWidth(-1);
        if (!ImGui.BeginCombo($"##{id}", Label(value)))
            return;

        ImGui.SetNextItemWidth(-1);
        if (ImGui.IsWindowAppearing())
            ImGui.SetKeyboardFocusHere();
        ImGui.InputTextWithHint($"##{id}Filter", LOC.Get("CUTSCENE_List_Filter_Hint"), ref filter, 64);

        if (ImGui.Selectable($"{LOC.Get("CUTSCENE_ActorsTool_Row_None")}##{id}_none", value < 0))
            value = -1;

        if (param == null)
        {
            ImGui.TextDisabled(LOC.Get("CUTSCENE_ActorsTool_No_Param", paramName));
        }
        else
        {
            var shown = 0;
            foreach (var row in param.Rows)
            {
                var label = string.IsNullOrEmpty(row.Name) ? row.ID.ToString() : $"{row.ID}  {row.Name}";
                if (filter.Length > 0 && !label.Contains(filter, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (++shown > 500)
                {
                    ImGui.TextDisabled(LOC.Get("CUTSCENE_Actor_Add_Animation_More"));
                    break;
                }

                if (ImGui.Selectable($"{label}##{id}_{row.ID}", row.ID == value))
                    value = row.ID;
            }
        }

        ImGui.EndCombo();
    }

    /// <summary>
    /// Makes a DummyEnemy of the character in the map through the Map Editor (named as it names parts, at the position
    /// and facing; undone and saved there), then builds the actor for it
    /// </summary>
    private void AddDummyThenActor(CutsceneScene scene, MQB mqb, int hktIndex, MQB.Event hktEvent, MapContainer container,
        bool equipField, int? equipDispType)
    {
        if (Character == null || container.OwnerView?.CreateAction is not { } create)
            return;

        // Its look: the CharaInit (a c0000's equipment) and the NpcParam (model masks, and the rest of what it is)
        var ints = new List<(string[] Names, int Value)>
        {
            (new[] { "NPCParamID", "NpcParamId" }, NpcParamId)
        };
        if (IsC0000(Character) && !equipField)
            ints.Add((new[] { "CharaInitID", "CharaInitParamId" }, CharaInitId));

        var created = create.CreatePartAt(container, "DummyEnemy", Character, Position, new Vector3(0, Facing, 0), ints);
        if (created == null)
        {
            Smithbox.LogError(this, LOC.Get("CUTSCENE_ActorsTool_Dummy_Failed", Character, container.Name));
            return;
        }

        Smithbox.Log(this, LOC.Get("CUTSCENE_ActorsTool_Dummy_Created", created.Name, container.Name));

        var name = ActorNameFor(mqb, created.Name);
        if (NameRefusal(mqb, name) is { } refusal)
        {
            Smithbox.LogError(this, LOC.Get(refusal, name));
            return;
        }

        StartBuild(scene, mqb, hktIndex, hktEvent, name, equipDispType);
    }

    // ---- animation

    private void DisplayAnimation()
    {
        if (PackageTask != null)
        {
            GUI.WrappedText(LOC.Get("CUTSCENE_Actor_Add_Reading", Character ?? ""));
            return;
        }

        if (PackageError != null)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, PackageError);
            return;
        }

        if (Package == null)
            return;

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("CUTSCENE_Actor_Add_Animation"), LOC.Get("CUTSCENE_Actor_Add_Animation_TT"));

        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##cutsceneActorAnim", Animation?.Name ?? LOC.Get("CUTSCENE_Actor_Add_Animation_None")))
        {
            ImGui.SetNextItemWidth(-1);
            if (ImGui.IsWindowAppearing())
                ImGui.SetKeyboardFocusHere();
            ImGui.InputTextWithHint("##cutsceneActorAnimFilter", LOC.Get("CUTSCENE_List_Filter_Hint"), ref AnimationFilter, 32);

            // A character can have thousands (c0000): the first matches only
            var shown = 0;
            foreach (var a in Package.Animations)
            {
                if (AnimationFilter.Length > 0 && !a.Name.Contains(AnimationFilter, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (++shown > 500)
                {
                    ImGui.TextDisabled(LOC.Get("CUTSCENE_Actor_Add_Animation_More"));
                    break;
                }

                if (ImGui.Selectable($"{a.Name}##cutsceneActorAnim_{a.Id}", a == Animation))
                    Animation = a;
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("CUTSCENE_Actor_Add_Animation_TT"));

        ImGui.Checkbox($"{LOC.Get("CUTSCENE_Actor_Add_Loop")}##cutsceneActorLoop", ref Loop);
        GUI.Tooltip(LOC.Get("CUTSCENE_Actor_Add_Loop_TT"));
    }

    private void ChooseCharacter(string name, string path)
    {
        if (name == Character && (Package != null || PackageTask != null))
            return;

        Character = name;
        Animation = null;
        PackageError = null;
        Package?.Dispose();
        Package = null;

        var fs = Project.VFS.FS;
        var game = Project.Descriptor.ProjectType;
        PackageFor = name;
        PackageTask = Task.Run(() =>
        {
            try
            {
                var package = AnimationPackage.Load(fs, game, AnimatedModelKind.Character, name, path);
                if (package?.Skeleton == null || package.Animations.Count == 0)
                {
                    package?.Dispose();
                    return ((AnimationPackage?)null, (string?)LOC.Get("CUTSCENE_Actor_Add_No_Animations", name));
                }

                return (package, null);
            }
            catch (Exception e)
            {
                return (null, e.Message);
            }
        });
    }

    private void PollTasks()
    {
        if (PackageTask is { IsCompleted: true } read)
        {
            PackageTask = null;
            var (package, reason) = read.IsCompletedSuccessfully ? read.Result : (null, read.Exception?.GetBaseException().Message);

            // Another character chosen meanwhile: this one is let go
            if (!string.Equals(PackageFor, Character, StringComparison.OrdinalIgnoreCase))
            {
                package?.Dispose();
            }
            else
            {
                Package = package;
                PackageError = reason;
                Animation = package?.Animations.FirstOrDefault(a => a.Name.StartsWith("a000_000000", StringComparison.OrdinalIgnoreCase))
                            ?? package?.Animations.FirstOrDefault();
            }
        }

        if (BuildTask is { IsCompleted: true } build && Building is { } request)
        {
            BuildTask = null;
            Building = null;
            var result = build.IsCompletedSuccessfully ? build.Result : new BuildResult(null, null, build.Exception?.GetBaseException().Message, null);
            Apply(request, result);
        }
    }

    // ---- placing

    private static int HktFor(CutsceneScene scene)
    {
        if (CutscenePlayerPlacement.Player(scene) is { } player && scene.Placements.ContainsKey(player.Resource.ParentIndex))
            return player.Resource.ParentIndex;
        return scene.Placements.Keys.DefaultIfEmpty(-1).Min();
    }

    /// <summary>Two units in front of the player at its first frame, facing it; the cut's origin without a player</summary>
    private void InFrontOfPlayer(CutsceneScene scene)
    {
        if (CutscenePlayerPlacement.Player(scene) is { } player)
        {
            var (position, facing) = CutscenePlayerPlacement.Pose(scene, player);
            var radians = facing * (MathF.PI / 180f);
            Position = position + new Vector3(MathF.Sin(radians), 0, MathF.Cos(radians)) * 2f;
            Facing = CutscenePlayerPlacement.NormalizeDegrees(facing + 180f);
            return;
        }

        var hkt = HktFor(scene);
        Position = hkt >= 0 && scene.Placements.TryGetValue(hkt, out var p) ? p.At(0).Translation : Vector3.Zero;
        Facing = 0;
    }

    private void CancelOwnPick()
    {
        if (Editor.ViewportPick.IsPickingFor(this))
            Editor.ViewportPick.Cancel();
    }

    private static string? NameRefusal(MQB mqb, string name)
    {
        if (!NameShape.IsMatch(name))
            return "CUTSCENE_Actor_Add_Name_Shape";
        if (mqb.Resources.Any(r => string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase)))
            return "CUTSCENE_Actor_Add_Name_Taken";
        return null;
    }

    // ---- building

    private void StartBuild(CutsceneScene scene, MQB mqb, int hktIndex, MQB.Event hktEvent, string name, int? equipDispType)
    {
        if (Editor.SelectedFile is not { } file || Package?.Skeleton is not { } skeleton || Animation is not { } animation || Character == null)
            return;

        var hkt = mqb.Resources[hktIndex];
        var havok = file.GetHavokFile(hkt);
        var baseHavok = file.GetBaseHavokFile(Project, hkt) ?? havok;
        if (havok == null || baseHavok == null)
        {
            Smithbox.LogError(this, LOC.Get("CUTSCENE_Actor_Add_No_Havok", hkt.Path ?? hkt.Name));
            return;
        }

        if (CutsceneActorOps.FindTemplate(Editor.Data, mqb, scene.Cut) is not { } template)
        {
            Smithbox.LogError(this, LOC.Get("CUTSCENE_Actor_Add_No_Template"));
            return;
        }

        // The cut's clips' length and rate under this HKT (else the HKT event's frames at the cutscene's rate)
        var clips = scene.Cameras.Where(c => c.Resource.ParentIndex == hktIndex).Select(c => c.Clip)
            .Concat(scene.Actors.Where(a => a.Resource.ParentIndex == hktIndex).Select(a => a.Clip))
            .OfType<HavokClip>().ToList();
        var frameCount = clips.Count > 0 ? clips.Max(c => c.FrameCount) : Math.Max(2, hktEvent.Duration);
        var frameDuration = clips.Count > 0 ? clips[0].FrameDuration : 1f / (scene.Framerate > 0 ? scene.Framerate : 30f);

        // The target, in the HKT's space at the HKT's first frame
        var placement = scene.Placements.TryGetValue(hktIndex, out var p) ? p.At(hktEvent.StartFrame) : Matrix4x4.Identity;
        Matrix4x4.Invert(placement, out var toHkt);
        var target = Vector3.Transform(Position, toHkt);
        var facing = Facing - CutscenePlayerPlacement.FacingOf(placement);

        var package = Package;
        var game = Project.Descriptor.ProjectType;
        var loop = Loop;
        var chr = Character;

        Building = new BuildRequest(file, scene.Cut, hkt, hktEvent, name, template, equipDispType);
        BuildTask = Task.Run(() =>
        {
            try
            {
                if (package.GetClip(animation) is not { } clip)
                    return new BuildResult(null, null, LOC.Get("CUTSCENE_Actor_Add_No_Clip", animation.Name), null);

                var actor = new CutsceneNewActor(name, chr, skeleton, clip, animation.Name, loop);
                var place = CutsceneActorBuilder.Solve(actor, 0, frameDuration, target, facing);
                var built = CutsceneActorBuilder.AddToHavok(game, havok, actor, place, frameCount, frameDuration, out var written);
                var builtBase = ReferenceEquals(baseHavok, havok) || baseHavok.AsSpan().SequenceEqual(havok)
                    ? built
                    : CutsceneActorBuilder.AddToHavok(game, baseHavok, actor, place, frameCount, frameDuration, out _);
                return new BuildResult(built, builtBase, null, written);
            }
            catch (Exception e)
            {
                return new BuildResult(null, null, e.Message, null);
            }
        });
    }

    private void Apply(BuildRequest request, BuildResult result)
    {
        if (result.Error != null || result.Havok == null || result.Base == null)
        {
            Smithbox.LogError(this, LOC.Get("CUTSCENE_Actor_Add_Failed", request.Name, result.Error ?? ""));
            return;
        }

        // The cut may have changed while the actor was built: its HKT must still be where it was
        var mqb = request.File.Mqb;
        var hktIndex = mqb?.Resources.IndexOf(request.Hkt) ?? -1;
        if (mqb == null || hktIndex < 0 || !mqb.Cuts.Contains(request.Cut) || CutsceneMqbOps.TimelineOf(request.Cut, request.HktEvent) < 0
            || NameRefusal(mqb, request.Name) != null)
        {
            Smithbox.LogError(this, LOC.Get("CUTSCENE_Actor_Add_Changed", request.Name));
            return;
        }

        Editor.Execute(CutsceneActorOps.Add(Project, request.File, request.Cut, hktIndex, request.HktEvent, request.Name,
            request.Template, result.Havok, result.Base, request.EquipDispType));

        var written = result.Written is { } w
            ? w.Format == HavokClipFormat.Spline
                ? LOC.Get("CUTSCENE_Camera_Format_Spline")
                : LOC.Get("CUTSCENE_Camera_Format_Interleaved")
            : "";
        Smithbox.Log(this, LOC.Get("CUTSCENE_Actor_Added", request.Name, request.File.Name, request.Cut.Name, written));

        Part = null;
    }
}
