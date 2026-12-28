#nullable enable
using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.FileBrowser;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Editors.AnimationEditor;

/// <summary>
/// The Convert tool (Animation Editor Analysis.md §15): the open character's clips written as another game's Havok
/// files, for porting a moveset out (ER into DS3, say). The Retarget tool the other way round: the open character is
/// the source, and the target is a character of a vanilla game or another stored project, opened read-only. Bones are
/// matched as Retarget matches them (<see cref="SkeletonRetarget.AutoMap" />), with hand picks kept per pair
/// (<see cref="AnimationRetargetPreset.PathForConvert" />). Each clip is written through a clip of the target
/// character (its binding, in that game's Havok version and file format) as a loose HKX file in a folder; nothing in
/// the target game or project is changed.
/// </summary>
public class AnimationConvertTool
{
    private readonly AnimationEditorView View;

    // ---- target
    private string? TargetKey;
    private Task<AnimationRetargetProject>? ProjectLoading;
    private AnimationRetargetProject? TargetProject;
    private string? TargetProjectError;

    // A character of the open one's name (or set) is opened by itself once the project has loaded
    private bool PickCharacterOnLoad;

    private string CharacterFilter = "";
    private readonly Dictionary<string, string> CharacterAliases = new(StringComparer.OrdinalIgnoreCase);
    private Task<(AnimationRetargetCharacter? Character, string? Reason)>? CharacterLoading;
    private string? CharacterLoadingName;
    private AnimationRetargetCharacter? Target;
    private string? TargetError;

    // The target's clips by animation ID in its own game, for the template of each converted clip
    private Dictionary<long, AnimationEntry> TargetById = new();

    // ---- map, for the open character and the target it was made for
    private RetargetMap? Map;
    private AnimationCharacter? MapSource;
    private AnimationRetargetCharacter? MapTarget;
    private AnimationRetargetPreset Preset = new();
    private string PresetPath = "";
    private float AutoScale = 1;
    private float TypedScale = 1;
    private Vector3 TypedOffset;

    private readonly AnimationRetargetMapTable MapTable = new("animationConvert");

    // ---- settings
    private AnimationEntry? Template;
    private string TemplateFilter = "";

    // The template's clip, read once per template (on the main thread, as the Retarget tool reads its own)
    private AnimationEntry? TemplateReadFor;
    private EditableClip? TemplateClip;

    private HavokClipFormat Format = HavokClipFormat.Auto;

    // ---- clips
    private readonly HashSet<AnimationClipSource> Picked = new();
    private string ClipFilter = "";
    private readonly Dictionary<AnimationClipSource, string> ClipAliases = new();

    // ---- output
    private string OutputFolder = "";
    private bool OutputTyped;

    // ---- a conversion being worked out
    private Task<List<ConvertJob>>? Running;
    private string RunningFolder = "";
    private int RunningDone;
    private int RunningTotal;

    private const int MaxShown = 300;

    private sealed class ConvertJob
    {
        public AnimationClipSource Clip = null!;

        /// <summary>The clip's name in the target game (a01_3000 for DS1R)</summary>
        public string Name = "";

        /// <summary>The clip as it plays now, for an edited or new clip; else read from <see cref="SourceBytes" /></summary>
        public EditableClip? Working;

        public byte[]? SourceBytes;
        public Havok.HavokCompendium? SourceCompendium;

        /// <summary>The target's clip the file is written through</summary>
        public AnimationEntry Template = null!;

        public HavokClipWriteResult? Result;
        public string? Error;
    }

    public AnimationConvertTool(AnimationEditorView view)
    {
        View = view;
    }

    /// <summary>Closes the target's binders and its project's files</summary>
    public void Dispose()
    {
        // A conversion still running reads the target's binders: let it finish first
        try
        {
            Running?.Wait();
        }
        catch (AggregateException)
        {
            // Logged nowhere: the editor is closing
        }

        Running = null;

        DropTarget();
        TargetProject?.Dispose();
        TargetProject = null;
    }

    /// <summary>As a tool of the Tools window</summary>
    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("ANIM_Tool_Convert")}##animationConvertToolHeader"))
            return;

        ImGui.BeginChild("AnimationConvertToolSection", ImGuiChildFlags.Borders);
        Display();
        ImGui.EndChild();
    }

    /// <summary>Every frame, whether or not the tool is shown: takes in what was read or converted on the side</summary>
    public void Update()
    {
        FinishLoading();
        FinishRunning();
    }

    private void Display()
    {
        var source = View.Bank.Character;
        if (source == null)
        {
            GUI.WrappedText(LOC.Get("ANIM_Convert_Hint"));
            return;
        }

        DisplayTarget();

        if (Target == null)
            return;

        UpdateMap(source);
        if (Map == null)
            return;

        GUI.Spacer();
        MapTable.Display(View, Map, source.Skeleton, Target.Skeleton, Preset.Bones, PickBone, () =>
        {
            Preset.Bones.Clear();
            SavePreset();
            Remap();
        }, targetIsOpen: false, tooltip: LOC.Get("ANIM_Convert_Map_TT"));
        GUI.Spacer();
        DisplaySettings();
        GUI.Spacer();
        DisplayClips(source);
        GUI.Spacer();
        DisplayOutput(source);
    }

    // ---- target

    private void DisplayTarget()
    {
        GUI.SimpleHeader(LOC.Get("ANIM_Convert_Target"), LOC.Get("ANIM_Convert_Target_TT"));

        // Target: a vanilla game or another stored project, of a game whose Havok files can be written
        var stored = Smithbox.Orchestrator?.Projects.Where(p => p != null).ToList() ?? new List<ProjectEntry>();
        var projects = stored
            .Where(p => p != View.Project && CanWrite(p.Descriptor.ProjectType))
            .ToList();
        var games = AnimationRetargetProject.VanillaGames(stored).Where(g => CanWrite(g.Type)).ToList();

        var chosen = projects.Find(p => p.Descriptor.ProjectGUID.ToString() == TargetKey);
        var chosenGame = games.FindIndex(g => VanillaKey(g.Type) == TargetKey);
        var preview = TargetKey == null ? LOC.Get("ANIM_Convert_Pick_Target")
            : chosenGame >= 0 ? VanillaLabel(games[chosenGame].Type)
            : chosen != null ? ProjectLabel(chosen) : LOC.Get("ANIM_Retarget_Project_Missing");

        ImGui.SetNextItemWidth(-1);
        ImGui.BeginDisabled(ProjectLoading != null || Running != null);
        if (ImGui.BeginCombo("##animationConvertProject", preview, ImGuiComboFlags.HeightLarge))
        {
            ImGui.TextDisabled(LOC.Get("ANIM_Retarget_Vanilla_Games"));
            if (games.Count == 0)
                ImGui.TextDisabled(AnimationRetargetProject.FindingVanillaGames ? LOC.Get("ANIM_Retarget_Vanilla_Finding") : LOC.Get("ANIM_Retarget_Vanilla_None"));

            foreach (var (type, path) in games)
            {
                var key = VanillaKey(type);
                if (ImGui.Selectable($"{VanillaLabel(type)}##animationConvertVanilla_{type}", key == TargetKey))
                    ChooseTarget(key, AnimationRetargetProject.VanillaDescriptor(type, path, VanillaLabel(type)));
                GUI.Tooltip(path);
            }

            ImGui.Separator();
            ImGui.TextDisabled(LOC.Get("ANIM_Retarget_Projects"));
            if (projects.Count == 0)
                ImGui.TextDisabled(LOC.Get("ANIM_Convert_No_Projects"));

            foreach (var project in projects)
            {
                var guid = project.Descriptor.ProjectGUID.ToString();
                if (ImGui.Selectable($"{ProjectLabel(project)}##animationConvertProject_{guid}", guid == TargetKey))
                    ChooseTarget(guid, project.Descriptor);
            }

            ImGui.EndCombo();
        }
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("ANIM_Retarget_Project_TT"));

        if (ProjectLoading != null)
        {
            ImGui.TextDisabled(LOC.Get("ANIM_Retarget_Project_Loading"));
            return;
        }

        if (TargetProjectError != null)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, TargetProjectError);
            return;
        }

        if (TargetProject == null)
            return;

        // Character
        var label = CharacterLoadingName != null ? LOC.Get("ANIM_Retarget_Character_Loading", CharacterLoadingName)
            : Target != null ? WithAlias(Target.Name, CharacterAliasOf(TargetProject, Target.Name)) : LOC.Get("ANIM_Retarget_Pick_Character");
        ImGui.SetNextItemWidth(-1);
        ImGui.BeginDisabled(CharacterLoading != null || Running != null);
        if (ImGui.BeginCombo("##animationConvertCharacter", label, ImGuiComboFlags.HeightLarge))
        {
            if (ImGui.IsWindowAppearing())
                ImGui.SetKeyboardFocusHere();
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##animationConvertCharacterFilter", LOC.Get("ANIM_Filter_Hint"), ref CharacterFilter, 64);

            var shown = 0;
            foreach (var name in TargetProject.Characters)
            {
                var alias = CharacterAliasOf(TargetProject, name);
                if (CharacterFilter.Length > 0 && !name.Contains(CharacterFilter, StringComparison.OrdinalIgnoreCase) &&
                    alias?.Contains(CharacterFilter, StringComparison.OrdinalIgnoreCase) != true)
                    continue;

                if (++shown > MaxShown)
                {
                    ImGui.TextDisabled(LOC.Get("ANIM_Weapons_More"));
                    break;
                }

                if (ImGui.Selectable($"{WithAlias(name, alias)}##animationConvertCharacter_{name}", Target?.Name == name))
                    LoadCharacter(name);
            }

            ImGui.EndCombo();
        }
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("ANIM_Convert_Character_TT"));

        if (TargetError != null)
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, TargetError);
        else if (Target != null)
            ImGui.TextDisabled(LOC.Get("ANIM_Convert_Target_Info", Target.Project.Game, Target.SetName, Target.Skeleton.BoneCount,
                Target.Package.Animations.Count, SdkName(Target.Project.Game)));
    }

    /// <summary>Whether a game's Havok class set can write a clip (the games the Animation Editor opens)</summary>
    private static bool CanWrite(ProjectType game) => EditorConditions.SupportsAnimationEditor(game);

    private static Havok.HavokSdk? SdkOf(ProjectType game) => Havok.HavokProfile.FromGame(game.ToString())?.Sdk;

    private static string SdkName(ProjectType game) => SdkOf(game) switch
    {
        Havok.HavokSdk.Hk5x => "Havok 5.5",
        Havok.HavokSdk.Hk2014 => "Havok 2014",
        Havok.HavokSdk.Hk2015 => "Havok 2015",
        Havok.HavokSdk.Hk2016 => "Havok 2016",
        Havok.HavokSdk.Hk2018 => "Havok 2018",
        Havok.HavokSdk.Hk2019 => "Havok 2019",
        { } other => other.ToString(),
        null => "?"
    };

    private string CharacterAliasOf(AnimationRetargetProject project, string name)
    {
        if (!CharacterAliases.TryGetValue(name, out var alias))
            CharacterAliases[name] = alias = project.CharacterAlias(View.Project, name);
        return alias;
    }

    private static string WithAlias(string name, string alias) => string.IsNullOrEmpty(alias) ? name : $"{name}  {alias}";

    private static string ProjectLabel(ProjectEntry project) =>
        $"{project.Descriptor.ProjectName} ({project.Descriptor.ProjectType})";

    private static string VanillaKey(ProjectType type) => $"vanilla:{type}";

    private static string VanillaLabel(ProjectType type) => LOC.Get("ANIM_Retarget_Vanilla_Label", LOC.Get(type.GetDisplayName()));

    private void ChooseTarget(string key, ProjectDescriptor descriptor)
    {
        if (key == TargetKey && (TargetProject != null || ProjectLoading != null))
            return;

        DropTarget();
        TargetProject?.Dispose();
        TargetProject = null;
        TargetProjectError = null;
        CharacterAliases.Clear();
        TargetKey = key;
        PickCharacterOnLoad = true;
        ProjectLoading = Task.Run(() => AnimationRetargetProject.Open(descriptor));
    }

    private void LoadCharacter(string name)
    {
        if (TargetProject is not { } project)
            return;

        DropTarget();
        CharacterLoadingName = name;
        CharacterLoading = Task.Run(() =>
        {
            var character = AnimationRetargetCharacter.Load(project, name, out var reason);
            return (character, reason);
        });
    }

    private void DropTarget()
    {
        Target?.Dispose();
        Target = null;
        TargetError = null;
        TargetById = new Dictionary<long, AnimationEntry>();
        Map = null;
        MapTarget = null;
        Template = null;
        TemplateReadFor = null;
        TemplateClip = null;
    }

    private void FinishLoading()
    {
        if (ProjectLoading is { IsCompleted: true } projectTask)
        {
            ProjectLoading = null;
            if (projectTask.IsCompletedSuccessfully)
            {
                TargetProject = projectTask.Result;

                // The open character's own ID, else its set's, when the target game has it (c0000 into c0000)
                if (PickCharacterOnLoad && View.Bank.Character is { } open)
                {
                    var same = TargetProject.Characters.Find(n => n.Equals(open.Name, StringComparison.OrdinalIgnoreCase)) ??
                               TargetProject.Characters.Find(n => n.Equals(open.SetName, StringComparison.OrdinalIgnoreCase));
                    if (same != null)
                        LoadCharacter(same);
                }
            }
            else
            {
                TargetProjectError = LOC.Get("ANIM_Retarget_Project_Failed", projectTask.Exception?.GetBaseException().Message ?? "");
                Smithbox.LogError(this, TargetProjectError, projectTask.Exception?.GetBaseException());
            }

            PickCharacterOnLoad = false;
        }

        if (CharacterLoading is { IsCompleted: true } characterTask)
        {
            CharacterLoading = null;
            var name = CharacterLoadingName;
            CharacterLoadingName = null;

            if (!characterTask.IsCompletedSuccessfully)
            {
                TargetError = characterTask.Exception?.GetBaseException().Message;
                Smithbox.LogError(this, LOC.Get("ANIM_Open_Failed", name), characterTask.Exception?.GetBaseException());
            }
            else if (characterTask.Result.Character is { } character && character.Project == TargetProject)
            {
                Target = character;
                TargetById = new Dictionary<long, AnimationEntry>();
                foreach (var entry in character.Package.Animations)
                {
                    if (AnimationEditorBank.ParseAnimationId(character.Project.Game, entry.Name) is { } id)
                        TargetById.TryAdd(id, entry);
                }
            }
            else
            {
                characterTask.Result.Character?.Dispose();
                TargetError = characterTask.Result.Reason;
            }
        }
    }

    // ---- map

    /// <summary>Matches the bones again when the open character or the target has changed, with the stored hand picks</summary>
    private void UpdateMap(AnimationCharacter source)
    {
        if (Target == null || (Map != null && MapSource == source && MapTarget == Target))
            return;

        // Picks are the open character's clips: kept when only the target changes
        if (MapSource != source)
        {
            Picked.Clear();
            ClipAliases.Clear();
        }

        MapSource = source;
        MapTarget = Target;
        PresetPath = AnimationRetargetPreset.PathForConvert(View.Project, source.SetName, Target.Project.Game, Target.SetName);
        Preset = AnimationRetargetPreset.Load(PresetPath);
        Remap();

        if (!OutputTyped)
            OutputFolder = DefaultOutput();
    }

    private void Remap()
    {
        if (Target == null || MapSource == null)
            return;

        Map = SkeletonRetarget.AutoMap(MapSource.Skeleton, Target.Skeleton, Preset.Bones);
        AutoScale = SkeletonRetarget.AutoScale(MapSource.Skeleton, Target.Skeleton, Map);
        TypedScale = Preset.Scale ?? AutoScale;
        TypedOffset = Preset.Offset;
    }

    private void SavePreset() => Preset.Save(PresetPath);

    private void PickBone(string targetBone, string sourceBone)
    {
        Preset.Bones[targetBone] = sourceBone;
        SavePreset();
        Remap();
    }

    // ---- settings

    private void DisplaySettings()
    {
        var target = Target!;
        GUI.SimpleHeader(LOC.Get("ANIM_Retarget_Settings"), LOC.Get("ANIM_Convert_Settings_TT"));

        // Scale
        var auto = Preset.Scale == null;
        if (ImGui.Checkbox($"{LOC.Get("ANIM_Retarget_Auto_Scale", AutoScale.ToString("F3"))}##animationConvertAutoScale", ref auto))
        {
            Preset.Scale = auto ? null : AutoScale;
            TypedScale = Preset.Scale ?? AutoScale;
            SavePreset();
        }
        GUI.Tooltip(LOC.Get("ANIM_Convert_Auto_Scale_TT"));

        if (!auto)
        {
            ImGui.SetNextItemWidth(ImGui.GetContentRegionAvail().X * 0.5f);
            ImGui.InputFloat($"{LOC.Get("ANIM_Retarget_Scale")}##animationConvertScale", ref TypedScale, 0.05f, 0.25f, "%.3f");
            TypedScale = Math.Clamp(TypedScale, 0.01f, 100f);
            if (GUI.InputCommitted())
            {
                Preset.Scale = TypedScale;
                SavePreset();
            }
        }

        var rootMotion = Preset.RootMotion;
        if (ImGui.Checkbox($"{LOC.Get("ANIM_Retarget_Root_Motion")}##animationConvertRootMotion", ref rootMotion))
        {
            Preset.RootMotion = rootMotion;
            SavePreset();
        }
        GUI.Tooltip(LOC.Get("ANIM_Retarget_Root_Motion_TT"));

        ImGui.Text(LOC.Get("ANIM_Retarget_Master_Offset"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputFloat3("##animationConvertMasterOffset", ref TypedOffset, "%.3f");
        if (GUI.InputCommitted())
        {
            Preset.MasterOffset = new[] { TypedOffset.X, TypedOffset.Y, TypedOffset.Z };
            SavePreset();
        }
        GUI.Tooltip(LOC.Get("ANIM_Convert_Master_Offset_TT"));

        var level = Preset.LevelFirstFrame;
        if (ImGui.Checkbox($"{LOC.Get("ANIM_Retarget_Level_First")}##animationConvertLevelFirst", ref level))
        {
            Preset.LevelFirstFrame = level;
            SavePreset();
        }
        GUI.Tooltip(LOC.Get("ANIM_Retarget_Level_First_TT"));

        ImGui.BeginDisabled(TypedOffset == Vector3.Zero);
        if (ImGui.Button($"{LOC.Get("ANIM_Retarget_Master_Reset")}##animationConvertMasterReset"))
        {
            TypedOffset = Vector3.Zero;
            Preset.MasterOffset = new float[3];
            SavePreset();
        }
        ImGui.EndDisabled();

        // Template: the target's clip a converted clip is written through when the target has no clip of its ID
        var templates = target.Package.Animations;
        Template ??= templates.FirstOrDefault();

        ImGui.Text(LOC.Get("ANIM_Retarget_Template"));
        ImGui.SetNextItemWidth(-1);
        ImGui.BeginDisabled(Running != null);
        if (ImGui.BeginCombo("##animationConvertTemplate", Template?.Name ?? "", ImGuiComboFlags.HeightLarge))
        {
            if (ImGui.IsWindowAppearing())
                ImGui.SetKeyboardFocusHere();
            ImGui.SetNextItemWidth(-1);
            ImGui.InputTextWithHint("##animationConvertTemplateFilter", LOC.Get("ANIM_Filter_Hint"), ref TemplateFilter, 64);

            var shown = 0;
            foreach (var entry in templates)
            {
                if (TemplateFilter.Length > 0 && !entry.Name.Contains(TemplateFilter, StringComparison.OrdinalIgnoreCase))
                    continue;
                if (++shown > MaxShown)
                {
                    ImGui.TextDisabled(LOC.Get("ANIM_Weapons_More"));
                    break;
                }

                if (ImGui.Selectable($"{entry.Name}##animationConvertTemplate_{entry.Id}", entry == Template))
                    Template = entry;
            }

            ImGui.EndCombo();
        }
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("ANIM_Convert_Template_TT"));

        // What the picked template animates (read once; not while a conversion reads the same binders on the side)
        if (Template != null && TemplateReadFor != Template && Running == null)
        {
            TemplateReadFor = Template;
            TemplateClip = null;
            try
            {
                TemplateClip = target.Read(Template);
            }
            catch (Exception e)
            {
                Smithbox.LogError(this, LOC.Get("ANIM_Op_Failed", Template.Name, e.Message), e);
            }
        }

        if (Template != null && TemplateReadFor == Template && TemplateClip == null)
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ANIM_Convert_Template_Unreadable"));
        else if (TemplateClip != null)
        {
            ImGui.TextDisabled(LOC.Get("ANIM_Retarget_Template_Info", TemplateClip.TrackCount, target.Skeleton.BoneCount));
            if (SkeletonRetarget.MasterBones(TemplateClip, target.Skeleton).Count == 0)
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ANIM_Retarget_Master_None"));

            var untracked = SkeletonRetarget.UntrackedMatches(Map!, TemplateClip, target.Skeleton.BoneCount);
            if (untracked.Count > 0)
            {
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ANIM_Retarget_Template_Untracked", untracked.Count));
                GUI.Tooltip(string.Join(", ", untracked.Take(40).Select(b => target.Skeleton.Names[b])));
            }
        }

        // Format: what the target game's class set can hold (DeS: interleaved only; DS1R: spline only)
        var sdk = SdkOf(target.Project.Game);
        var spline = sdk != Havok.HavokSdk.Hk5x;
        var interleaved = sdk != Havok.HavokSdk.Hk2015;
        if (Format == HavokClipFormat.Spline && !spline || Format == HavokClipFormat.Interleaved && !interleaved)
            Format = HavokClipFormat.Auto;

        ImGui.Text(LOC.Get("ANIM_Convert_Format"));
        if (ImGui.RadioButton($"{LOC.Get("ANIM_Convert_Format_Auto")}##animationConvertFormatAuto", Format == HavokClipFormat.Auto))
            Format = HavokClipFormat.Auto;
        ImGui.SameLine();
        ImGui.BeginDisabled(!spline);
        if (ImGui.RadioButton($"{LOC.Get("ANIM_Convert_Format_Spline")}##animationConvertFormatSpline", Format == HavokClipFormat.Spline))
            Format = HavokClipFormat.Spline;
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.BeginDisabled(!interleaved);
        if (ImGui.RadioButton($"{LOC.Get("ANIM_Convert_Format_Interleaved")}##animationConvertFormatInterleaved", Format == HavokClipFormat.Interleaved))
            Format = HavokClipFormat.Interleaved;
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("ANIM_Convert_Format_TT"));

        if (!spline || !interleaved)
            ImGui.TextDisabled(LOC.Get(spline ? "ANIM_Convert_Format_Spline_Only" : "ANIM_Convert_Format_Interleaved_Only", target.Project.Game));
    }

    // ---- clips

    private void DisplayClips(AnimationCharacter source)
    {
        var target = Target!;
        var targetGame = target.Project.Game;
        GUI.SimpleHeader(LOC.Get("ANIM_Retarget_Clips"), LOC.Get("ANIM_Convert_Clips_TT"));

        ImGui.SetNextItemWidth(-1);
        ImGui.InputTextWithHint("##animationConvertClipFilter", LOC.Get("ANIM_Filter_Hint"), ref ClipFilter, 64);

        var shown = source.Clips
            .Where(c => ClipFilter.Length == 0 || c.Name.Contains(ClipFilter, StringComparison.OrdinalIgnoreCase) ||
                        AliasOf(source, c).Contains(ClipFilter, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (ImGui.Button($"{LOC.Get("ANIM_Retarget_Pick_Shown", shown.Count)}##animationConvertPickShown"))
            Picked.UnionWith(shown);
        ImGui.SameLine();
        ImGui.BeginDisabled(Picked.Count == 0);
        if (ImGui.Button($"{LOC.Get("ANIM_Retarget_Pick_None")}##animationConvertPickNone"))
            Picked.Clear();
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.BeginDisabled(View.SelectedClip is not { } sel || !source.Clips.Contains(sel));
        if (ImGui.Button($"{LOC.Get("ANIM_Convert_Pick_Selected")}##animationConvertPickSelected") && View.SelectedClip is { } selected)
            Picked.Add(selected);
        ImGui.EndDisabled();

        if (ImGui.BeginChild("animationConvertClipList", new Vector2(0, 200), ImGuiChildFlags.Borders))
        {
            var clipper = new ImGuiListClipper();
            clipper.Begin(shown.Count);
            while (clipper.Step())
            {
                for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                {
                    var clip = shown[i];
                    var picked = Picked.Contains(clip);
                    var edited = View.Bank.IsEdited(clip) || clip.IsNew ? "*" : "";
                    if (ImGui.Checkbox($"{clip.Name}{edited}##animationConvertClip_{clip.Name}", ref picked))
                    {
                        if (picked)
                            Picked.Add(clip);
                        else
                            Picked.Remove(clip);
                    }

                    // The name it gets in the target game, and whether the target has that clip
                    ImGui.SameLine();
                    if (AnimationRetargetPreset.TargetId(clip.Name, targetGame) is { } id)
                    {
                        var name = AnimationEditorBank.FormatAnimationName(targetGame, id);
                        ImGui.TextDisabled(TargetById.ContainsKey(id)
                            ? LOC.Get("ANIM_Convert_Clip_As_Exists", name)
                            : LOC.Get("ANIM_Convert_Clip_As", name));
                    }
                    else
                    {
                        ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ANIM_Convert_Clip_No_Id"));
                    }

                    GUI.DisplayAlias(AliasOf(source, clip));
                }
            }
            clipper.End();
        }
        ImGui.EndChild();
    }

    private string AliasOf(AnimationCharacter character, AnimationClipSource clip)
    {
        if (!ClipAliases.TryGetValue(clip, out var alias))
            ClipAliases[clip] = alias = AliasHelper.GetAnimationAlias(View.Project, character.Name, clip.Name);
        return alias;
    }

    // ---- output

    private string DefaultOutput() => Target == null ? "" :
        Path.Join(View.Project.Descriptor.ProjectPath, ".smithbox", "Animations", "Converted", Target.Project.Game.ToString(), Target.SetName);

    private void DisplayOutput(AnimationCharacter source)
    {
        GUI.SimpleHeader(LOC.Get("ANIM_Convert_Output"), LOC.Get("ANIM_Convert_Output_TT"));

        ImGui.SetNextItemWidth(-1);
        ImGui.InputText("##animationConvertOutput", ref OutputFolder, 512);
        if (GUI.InputCommitted())
        {
            OutputFolder = OutputFolder.Trim();
            OutputTyped = OutputFolder.Length > 0;
            if (!OutputTyped)
                OutputFolder = DefaultOutput();
        }

        if (ImGui.Button($"{LOC.Get("ANIM_Convert_Browse")}##animationConvertBrowse"))
        {
            if (PlatformUtils.Instance.OpenFolderDialog(LOC.Get("ANIM_Convert_Browse_Title"), out var path) && !string.IsNullOrEmpty(path))
            {
                OutputFolder = path;
                OutputTyped = true;
            }
        }
        ImGui.SameLine();
        ImGui.BeginDisabled(!OutputTyped);
        if (ImGui.Button($"{LOC.Get("ANIM_Convert_Default_Folder")}##animationConvertDefaultFolder"))
        {
            OutputTyped = false;
            OutputFolder = DefaultOutput();
        }
        ImGui.EndDisabled();
        ImGui.SameLine();
        ImGui.BeginDisabled(!Directory.Exists(OutputFolder));
        if (ImGui.Button($"{LOC.Get("ANIM_Convert_Open_Folder")}##animationConvertOpenFolder"))
            FileBrowserScreen.OpenInExplorer(OutputFolder);
        ImGui.EndDisabled();

        GUI.Spacer();

        if (Running != null)
        {
            ImGui.TextDisabled(LOC.Get("ANIM_Convert_Running", Volatile.Read(ref RunningDone), RunningTotal));
            return;
        }

        var ready = Picked.Count > 0 && Template != null && OutputFolder.Length > 0;
        ImGui.BeginDisabled(!ready);
        if (ImGui.Button($"{LOC.Get("ANIM_Convert_Run", Picked.Count, Target!.Project.Game)}##animationConvertRun", new Vector2(-1, 0)))
            Start(source);
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("ANIM_Convert_Run_TT"));
    }

    // ---- running

    /// <summary>
    /// Gathers each picked clip (on the main thread, where the bank is read: an edit as it plays, else its file's bytes)
    /// and its template, then converts and writes them on the side
    /// </summary>
    private void Start(AnimationCharacter source)
    {
        if (Target == null || Map == null || Template == null || OutputFolder.Length == 0)
            return;

        var target = Target;
        var targetGame = target.Project.Game;
        var bank = View.Bank;
        var jobs = new List<ConvertJob>();
        var passed = new List<string>();

        foreach (var clip in source.Clips.Where(Picked.Contains))
        {
            if (AnimationRetargetPreset.TargetId(clip.Name, targetGame) is not { } id)
            {
                passed.Add(clip.Name);
                continue;
            }

            var job = new ConvertJob
            {
                Clip = clip,
                Name = AnimationEditorBank.FormatAnimationName(targetGame, id),
                Template = TemplateFor(id, targetGame)
            };

            if (bank.IsEdited(clip) || clip.IsNew)
            {
                job.Working = bank.Get(clip);
            }
            else
            {
                job.SourceBytes = bank.ReadSourceBytes(clip);
                job.SourceCompendium = clip.Compendium;
            }

            if (job.Working == null && job.SourceBytes == null)
            {
                passed.Add(clip.Name);
                continue;
            }

            jobs.Add(job);
        }

        if (passed.Count > 0)
            Smithbox.Log(this, LOC.Get("ANIM_Convert_Passed", passed.Count, string.Join(", ", passed.Take(20))));

        if (jobs.Count == 0)
            return;

        var sourceGame = bank.Game;
        var sourceSkeleton = source.Skeleton;
        var targetSkeleton = target.Skeleton;
        var map = Map.Clone();
        var settings = new RetargetSettings
        {
            Scale = Preset.Scale == null ? AutoScale : TypedScale,
            RootMotion = Preset.RootMotion,
            MasterOffset = TypedOffset,
            LevelFirstFrame = Preset.LevelFirstFrame
        };
        var format = Format;
        var folder = OutputFolder;

        RunningFolder = folder;
        RunningDone = 0;
        RunningTotal = jobs.Count;
        Running = Task.Run(() =>
        {
            Directory.CreateDirectory(folder);

            // Each template is read once: its file (written through) and its clip (the binding retargeted onto)
            var templates = new Dictionary<AnimationEntry, (byte[] Bytes, EditableClip? Clip)>();

            foreach (var job in jobs)
            {
                try
                {
                    var clip = job.Working ?? EditableClip.Read(sourceGame, job.SourceBytes!, job.SourceCompendium, sourceSkeleton);
                    if (clip == null)
                    {
                        job.Error = LOC.Get("ANIM_Retarget_Unreadable");
                    }
                    else if (clip.BlendMode != HavokBlendMode.Normal)
                    {
                        job.Error = LOC.Get("ANIM_Convert_Additive");
                    }
                    else
                    {
                        if (!templates.TryGetValue(job.Template, out var template))
                        {
                            var bytes = job.Template.Binder.ReadFile(job.Template.Header).ToArray();
                            var raw = DCX.Is(bytes) ? DCX.Decompress(bytes, out _) : bytes;
                            templates[job.Template] = template =
                                (bytes, EditableClip.Read(targetGame, raw, job.Template.Compendium, targetSkeleton));
                        }

                        if (template.Clip == null)
                        {
                            job.Error = LOC.Get("ANIM_Convert_Template_Unreadable_Named", job.Template.Name);
                        }
                        else
                        {
                            var converted = SkeletonRetarget.Retarget(clip, sourceSkeleton, targetSkeleton, map, template.Clip, settings);

                            // In the template's own form: a DCX file stays DCX, of the same kind
                            var wasDcx = DCX.Is(template.Bytes);
                            var dcxType = DCX.Type.None;
                            var raw = wasDcx ? DCX.Decompress(template.Bytes, out dcxType) : template.Bytes;
                            var hkx = converted.Write(targetGame, raw, job.Template.Compendium, out var result, format);
                            var output = wasDcx ? DCX.Compress(hkx, dcxType) : hkx;

                            var extension = Path.GetExtension(job.Template.Header.Name ?? "");
                            if (string.IsNullOrEmpty(extension))
                                extension = ".hkx";
                            else if (extension.Equals(".dcx", StringComparison.OrdinalIgnoreCase))
                                extension = Path.GetExtension(Path.GetFileNameWithoutExtension(job.Template.Header.Name!)) + extension;

                            File.WriteAllBytes(Path.Join(folder, job.Name + extension), output);
                            job.Result = result;
                        }
                    }
                }
                catch (Exception e)
                {
                    job.Error = e.Message;
                }

                Interlocked.Increment(ref RunningDone);
            }

            return jobs;
        });
    }

    /// <summary>
    /// The target clip a converted clip is written through: the target's clip of the same ID (it keeps that clip's
    /// binding and annotations), else the picked template when it is of the ID's category, else the target's first clip
    /// of that category (the anibnds of c0000 are split by category), else the picked template
    /// </summary>
    private AnimationEntry TemplateFor(long id, ProjectType targetGame)
    {
        if (TargetById.TryGetValue(id, out var same))
            return same;

        var size = AnimationEditorBank.CategorySize(targetGame);
        var category = id / size;
        if (Template != null && AnimationEditorBank.ParseAnimationId(targetGame, Template.Name) is { } templateId &&
            templateId / size == category)
            return Template;

        foreach (var (otherId, entry) in TargetById.OrderBy(p => p.Key))
        {
            if (otherId / size == category)
                return entry;
        }

        return Template!;
    }

    private void FinishRunning()
    {
        if (Running is not { IsCompleted: true } task)
            return;

        Running = null;

        if (!task.IsCompletedSuccessfully)
        {
            Smithbox.LogError(this, LOC.Get("ANIM_Convert_Failed", task.Exception?.GetBaseException().Message ?? ""), task.Exception?.GetBaseException());
            return;
        }

        var written = 0;
        var failed = 0;
        var overTolerance = new List<string>();
        foreach (var job in task.Result)
        {
            if (job.Result == null)
            {
                failed++;
                Smithbox.LogError(this, LOC.Get("ANIM_Op_Failed", job.Clip.Name, job.Error ?? ""));
                continue;
            }

            written++;
            if (job.Result.Format == HavokClipFormat.Spline && job.Result.WorstErrorRatio > 1)
                overTolerance.Add(job.Name);
        }

        if (overTolerance.Count > 0)
            Smithbox.Log(this, LOC.Get("ANIM_Convert_Over_Tolerance", overTolerance.Count, string.Join(", ", overTolerance.Take(20))));

        Smithbox.Log(this, LOC.Get("ANIM_Convert_Done", written, failed, Target?.Project.Game.ToString() ?? "", Target?.Name ?? "", RunningFolder));
    }
}
