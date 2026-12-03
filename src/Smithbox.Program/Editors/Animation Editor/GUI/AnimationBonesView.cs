#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using static StudioCore.Editors.AnimationEditor.AnimationToolLayout;

namespace StudioCore.Editors.AnimationEditor;

/// <summary>
/// Offsets copied in the Bones tool (W9): by bone name, at a frame of a clip, for pasting as keys on any clip
/// </summary>
public sealed record AnimationOffsetClipboard(string From, int Frame, IReadOnlyList<(string Bone, BoneOffsetKey Offset)> Offsets);

/// <summary>
/// The Bones window: the skeleton as a tree, and the selected bone's offset keys. Selecting a bone puts the viewport
/// gizmo on it; a drag adds or changes the key at the playing frame. Bones the clip has no track for are dimmed: the
/// clip's binding fixes which bones it animates, so they can't be keyed.
/// </summary>
public class AnimationBonesView
{
    private readonly AnimationEditorView View;
    private string Filter = "";

    // Children of each bone, for the tree, made once per skeleton
    private HavokSkeletonData? TreeFor;
    private List<int>[] Children = Array.Empty<List<int>>();
    private List<int> Roots = new();

    private readonly AnimationSelectionSets Sets;

    /// <summary>The selection sets, for the Layers tool's masks</summary>
    public AnimationSelectionSets SelectionSets => Sets;

    public AnimationBonesView(AnimationEditorView view)
    {
        View = view;
        Sets = new AnimationSelectionSets(view);
    }

    /// <summary>As a tool of the Tools window</summary>
    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("ANIM_Tool_Bones")}##animationBonesToolHeader"))
            return;

        ImGui.BeginChild("AnimationBonesToolSection", ImGuiChildFlags.Borders);
        Display();
        ImGui.EndChild();
    }

    public void Display()
    {
        if (View.Bank.Character is not { } character)
        {
            GUI.WrappedText(LOC.Get("ANIM_Clips_No_Character"));
            return;
        }

        var skeleton = character.Skeleton;
        BuildTree(skeleton);

        var clip = View.SelectedClip is { } source ? View.Bank.Get(source) : null;
        var boneToTrack = clip?.BoneToTrack(skeleton.BoneCount);

        if (View.RootSelected)
            DisplaySelectedRoot(clip);
        else
            DisplaySelectedBone(skeleton, clip, boneToTrack);

        // The skeleton: named groups of bones, the filter, the tree
        Group(LOC.Get("ANIM_Bones_Tree_Header"), LOC.Get("ANIM_Bones_Tree_Header_TT"));
        Sets.Display(skeleton);

        DisplayTreeHeader(skeleton);

        if (!ImGui.BeginChild("animationBoneTree", default, ImGuiChildFlags.Borders))
        {
            ImGui.EndChild();
            return;
        }

        // The root motion, keyed and moved as a bone is
        var rootLabel = clip?.HasRootKeys == true ? $"{LOC.Get("ANIM_Bones_Root")} *" : LOC.Get("ANIM_Bones_Root");
        if (ImGui.Selectable($"{rootLabel}##animationBoneRoot", View.RootSelected))
            View.SelectBone(AnimationEditorView.RootBone);
        GUI.Tooltip(LOC.Get("ANIM_Bones_Root_TT"));
        ImGui.Separator();

        if (Filter.Length > 0)
        {
            // A flat list of the matches
            for (var b = 0; b < skeleton.BoneCount; b++)
            {
                if (skeleton.Names[b].Contains(Filter, StringComparison.OrdinalIgnoreCase))
                    BoneRow(skeleton, b, clip, boneToTrack, leaf: true);
            }
        }
        else
        {
            foreach (var root in Roots)
                BoneNode(skeleton, root, clip, boneToTrack);
        }

        ImGui.EndChild();
    }

    /// <summary>The tree's header: the cog menu, the filter, then Show All / Hide All for the viewport</summary>
    private void DisplayTreeHeader(HavokSkeletonData skeleton)
    {
        AnimationQuickBar.BeginHeader("animationBoneTree");

        if (AnimationQuickBar.CogMenu("animationBonesCogMenu"))
        {
            if (ImGui.MenuItem($"{LOC.Get("ANIM_Bones_Show_All")}##animationBonesShowAllMenu", "", false, View.AnyBoneHidden))
                View.ShowAllBones();
            GUI.Tooltip(LOC.Get("ANIM_Bones_Show_All_TT"));

            if (ImGui.MenuItem($"{LOC.Get("ANIM_Bones_Hide_All")}##animationBonesHideAllMenu"))
                HideAllBones(skeleton);
            GUI.Tooltip(LOC.Get("ANIM_Bones_Hide_All_TT"));

            ImGui.EndPopup();
        }

        // The filter takes the room the three buttons after it leave
        ImGui.SameLine();
        var buttons = (DPI.IconButtonSize.X + ImGui.GetStyle().ItemSpacing.X) * 3;
        ImGui.SetNextItemWidth(-buttons);
        ImGui.InputTextWithHint("##animationBoneFilter", LOC.Get("ANIM_Filter_Hint"), ref Filter, 64);

        ImGui.SameLine();
        AnimationQuickBar.ClearSearch("animationBoneFilterClear", ref Filter);

        ImGui.SameLine();
        if (AnimationQuickBar.Button(Icons.Eye, "animationBonesShowAll", LOC.Get("ANIM_Bones_Show_All_TT"), View.AnyBoneHidden))
            View.ShowAllBones();

        ImGui.SameLine();
        if (AnimationQuickBar.Button(Icons.EyeSlash, "animationBonesHideAll", LOC.Get("ANIM_Bones_Hide_All_TT")))
            HideAllBones(skeleton);

        AnimationQuickBar.EndHeader();
    }

    private void HideAllBones(HavokSkeletonData skeleton) =>
        View.SetBonesHidden(Enumerable.Range(0, skeleton.BoneCount), true);

    private void BuildTree(HavokSkeletonData skeleton)
    {
        if (TreeFor == skeleton)
            return;

        TreeFor = skeleton;
        Children = Enumerable.Range(0, skeleton.BoneCount).Select(_ => new List<int>()).ToArray();
        Roots = new List<int>();
        for (var b = 0; b < skeleton.BoneCount; b++)
        {
            var parent = skeleton.Parents[b];
            if (parent >= 0 && parent < skeleton.BoneCount && parent != b)
                Children[parent].Add(b);
            else
                Roots.Add(b);
        }
    }

    private void BoneNode(HavokSkeletonData skeleton, int bone, EditableClip? clip, int[]? boneToTrack)
    {
        if (Children[bone].Count == 0)
        {
            BoneRow(skeleton, bone, clip, boneToTrack, leaf: true);
            return;
        }

        var open = BoneRow(skeleton, bone, clip, boneToTrack, leaf: false);
        if (!open)
            return;

        foreach (var child in Children[bone])
            BoneNode(skeleton, child, clip, boneToTrack);

        ImGui.TreePop();
    }

    /// <summary>One bone's row; for a node with children, whether it is open (then TreePop is owed)</summary>
    private bool BoneRow(HavokSkeletonData skeleton, int bone, EditableClip? clip, int[]? boneToTrack, bool leaf)
    {
        var track = boneToTrack != null ? boneToTrack[bone] : -1;
        var keyed = track >= 0 && clip?.Offsets.ContainsKey(track) == true;
        var name = keyed ? $"{skeleton.Names[bone]} *" : skeleton.Names[bone];

        var flags = ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.SpanAvailWidth | ImGuiTreeNodeFlags.DefaultOpen;
        if (leaf)
            flags |= ImGuiTreeNodeFlags.Leaf | ImGuiTreeNodeFlags.NoTreePushOnOpen;
        if (View.IsBoneSelected(bone))
            flags |= ImGuiTreeNodeFlags.Selected;

        DisplayVisibilityButton(bone);

        var dim = clip != null && track < 0;
        if (dim)
            ImGui.PushStyleColor(ImGuiCol.Text, ImGui.GetStyle().Colors[(int)ImGuiCol.TextDisabled]);

        var open = ImGui.TreeNodeEx($"{name}##animationBone_{bone}", flags);

        if (dim)
            ImGui.PopStyleColor();

        // Ctrl+click adds to (or takes out of) the selection, which is keyed together
        if (ImGui.IsItemClicked() && !ImGui.IsItemToggledOpen())
            View.SelectBone(bone, ImGui.GetIO().KeyCtrl);

        if (dim && ImGui.IsItemHovered())
            GUI.Tooltip(LOC.Get("ANIM_Bones_No_Track"));

        return open && !leaf;
    }

    /// <summary>
    /// The eye before a bone: hides it in the viewport (its line to its parent, its joint), or shows it again. Alt+click
    /// does the same to every bone under it.
    /// </summary>
    private void DisplayVisibilityButton(int bone)
    {
        var hidden = View.IsBoneHidden(bone);

        ImGui.PushItemFlag(ImGuiItemFlags.NoNav, true);
        ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, Vector4.Zero);
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, Vector4.Zero);
        ImGui.PushStyleColor(ImGuiCol.Border, Vector4.Zero);

        if (ImGui.Button($"{(hidden ? Icons.EyeSlash : Icons.Eye)}##animationBoneVisibility_{bone}", DPI.InlineIconButtonSize))
            View.SetBonesHidden(ImGui.GetIO().KeyAlt ? WithDescendants(bone) : new[] { bone }, !hidden);

        ImGui.PopStyleColor(4);
        ImGui.PopItemFlag();
        GUI.Tooltip(LOC.Get("ANIM_Bones_Visibility_TT"));
        ImGui.SameLine();
    }

    /// <summary>A bone and every bone under it</summary>
    private IEnumerable<int> WithDescendants(int bone)
    {
        var stack = new Stack<int>();
        stack.Push(bone);
        while (stack.Count > 0)
        {
            var b = stack.Pop();
            yield return b;
            foreach (var child in Children[b])
                stack.Push(child);
        }
    }

    // ---- the selected bone's keys

    private void DisplaySelectedBone(HavokSkeletonData skeleton, EditableClip? clip, int[]? boneToTrack)
    {
        var bone = View.SelectedBone;
        if (bone < 0 || bone >= skeleton.BoneCount)
        {
            GUI.WrappedText(LOC.Get("ANIM_Bones_None_Selected"));
            GUI.Spacer();
            return;
        }

        GUI.SimpleHeader(skeleton.Names[bone], LOC.Get("ANIM_Bones_Header_TT"));

        if (clip == null || View.SelectedClip is not { } source)
        {
            GUI.WrappedText(LOC.Get("ANIM_Clip_None"));
            GUI.Spacer();
            return;
        }

        var track = boneToTrack![bone];
        if (track < 0)
        {
            GUI.WrappedText(LOC.Get("ANIM_Bones_No_Track"));
            GUI.Spacer();
            return;
        }

        DisplayKeyed(source, clip, skeleton.Names[bone], track);
    }

    /// <summary>The root motion's keys, as a bone's are, when it is selected in the tree</summary>
    private void DisplaySelectedRoot(EditableClip? clip)
    {
        GUI.SimpleHeader(LOC.Get("ANIM_Bones_Root"), LOC.Get("ANIM_Bones_Root_TT"));

        if (clip == null || View.SelectedClip is not { } source)
        {
            GUI.WrappedText(LOC.Get("ANIM_Clip_None"));
            GUI.Spacer();
            return;
        }

        if (clip.EffectiveRootMotion == null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ANIM_Bones_Root_None"));

        AnimationGravityWarning.Display(View, source, clip);

        DisplayKeyed(source, clip, LOC.Get("ANIM_Bones_Root"), EditableClip.RootTrack);
    }

    // ---- tween (breakdown)

    // Percent from the previous key (0) to the next (100); past either end it overshoots
    private float TweenPercent = 50;

    // The clip as it was when the slider was taken hold of: previews are made from it, and it is put back before the
    // step is made, so the step's undo has it
    private EditableClip? TweenStart;
    private bool TweenStartEdited;
    private AnimationClipSource? TweenSource;

    /// <summary>
    /// The Tween slider: keys every selected bone at the playing frame at a point between its previous and next keys
    /// (the playing frame's own key, if any, is not one of them). Previews while dragged; one undo step on release.
    /// </summary>
    private void DisplayTween(AnimationClipSource source, EditableClip clip, string name, int track)
    {
        var frame = View.ViewportWindow.CurrentWholeFrame;
        var basis = TweenStart ?? clip;
        var tracks = KeyTracks(basis, track).Where(t => TweenNeighbours(basis, t, frame) != null).ToList();

        ImGui.BeginDisabled(tracks.Count == 0 && TweenStart == null);
        ImGui.SetNextItemWidth(-1);
        var changed = ImGui.SliderFloat("##animationBoneTween", ref TweenPercent, -50, 150, LOC.Get("ANIM_Bones_Tween_Format"));

        if (ImGui.IsItemActivated())
        {
            TweenStart = clip;
            TweenStartEdited = View.Bank.IsEdited(source);
            TweenSource = source;
            basis = clip;
        }

        if (TweenStart != null && ImGui.IsItemActive() && changed)
            View.Bank.SetEdited(source, Tweened(TweenStart, tracks, frame, TweenPercent / 100));

        if (TweenStart != null && ImGui.IsItemDeactivated())
        {
            var start = TweenStart;
            var edited = ImGui.IsItemDeactivatedAfterEdit();
            View.Bank.SetEdited(TweenSource!, TweenStartEdited ? start : null);
            TweenStart = null;

            if (edited && tracks.Count > 0)
                View.Execute(new AnimationClipEditAction(View.Bank, source, Tweened(start, tracks, frame, TweenPercent / 100),
                    LOC.Get("ANIM_Action_Tween", ActionName(name, tracks.Count), TweenPercent.ToString("0"), frame)));
        }

        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get(tracks.Count == 0 ? "ANIM_Bones_Tween_None_TT" : "ANIM_Bones_Tween_TT"));
    }

    /// <summary>A track's keys before and after a frame (not at it), or null when it lacks either</summary>
    private static (BoneOffsetKey Previous, BoneOffsetKey Next)? TweenNeighbours(EditableClip clip, int track, int frame)
    {
        if (!clip.Offsets.TryGetValue(track, out var keys))
            return null;

        var previous = keys.FindLastIndex(k => k.Frame < frame);
        var next = keys.FindIndex(k => k.Frame > frame);
        return previous >= 0 && next >= 0 ? (keys[previous], keys[next]) : null;
    }

    /// <summary>The clip with a key at the frame on each track, <paramref name="t" /> of the way between its neighbours</summary>
    private static EditableClip Tweened(EditableClip clip, List<int> tracks, int frame, float t)
    {
        var result = clip;
        foreach (var track in tracks)
        {
            if (TweenNeighbours(clip, track, frame) is not { } around)
                continue;

            var (a, b) = around;

            var rb = Quaternion.Dot(a.Rotation, b.Rotation) < 0 ? -b.Rotation : b.Rotation;
            result = result.WithKey(track, new BoneOffsetKey(frame, Quaternion.Normalize(Quaternion.Slerp(a.Rotation, rb, t)),
                Vector3.Lerp(a.Translation, b.Translation, t)));
        }

        return result;
    }

    /// <summary>A key's ease choices: the clip's default (null), then each ease</summary>
    public static readonly BoneOffsetEase?[] EaseChoices =
        [null, BoneOffsetEase.Linear, BoneOffsetEase.Smooth, BoneOffsetEase.Hold];

    /// <summary>An ease as shown: its name, or "Default (name)" for null</summary>
    public static string EaseLabel(EditableClip clip, BoneOffsetEase? ease) => ease is { } own
        ? LOC.Get($"ANIM_Bones_Ease_{own}")
        : LOC.Get("ANIM_Bones_Ease_Default", LOC.Get($"ANIM_Bones_Ease_{clip.OffsetEase}"));

    /// <summary>The gizmo mode, the exact entry, the ease and the keys of a track (a bone's, or the root's)</summary>
    private void DisplayKeyed(AnimationClipSource source, EditableClip clip, string name, int track)
    {
        // Which layer the keys go on, and a warning when it does nothing to this bone
        if (clip.ActiveWeight(track) < 1e-4f)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("ANIM_Layers_Not_Acting", clip.Active.Name, name));
        else if (clip.Layers.Count > 1)
            ImGui.TextDisabled(LOC.Get("ANIM_Layers_Keying", clip.Active.Name));

        // The gizmo's mode
        Group(LOC.Get("ANIM_Bones_Gizmo_Header"), LOC.Get(track == EditableClip.RootTrack ? "ANIM_Bones_Root_Gizmo_Hint" : "ANIM_Bones_Gizmo_Hint"));
        DisplayGizmoMode();

        DisplayExactEntry(source, clip, name, track);

        // Keys: the clip's default ease, the tween, the key list and the key actions
        Group(LOC.Get("ANIM_Bones_Keys_Header", name), LOC.Get("ANIM_Bones_Keys_Header_TT"));

        if (BeginForm("animationKeysForm"))
        {
            var ease = clip.OffsetEase;
            FormRow(LOC.Get("ANIM_Bones_Ease"), LOC.Get("ANIM_Bones_Ease_TT"));
            if (ImGui.BeginCombo("##animationBoneEase", LOC.Get($"ANIM_Bones_Ease_{ease}")))
            {
                foreach (var option in Enum.GetValues<BoneOffsetEase>())
                {
                    if (ImGui.Selectable($"{LOC.Get($"ANIM_Bones_Ease_{option}")}##animationBoneEase_{option}", option == ease) && option != ease)
                        View.Execute(new AnimationClipEditAction(View.Bank, source, clip.WithEase(option),
                            LOC.Get("ANIM_Action_Ease", source.Name, LOC.Get($"ANIM_Bones_Ease_{option}"))));
                }

                ImGui.EndCombo();
            }
            GUI.Tooltip(LOC.Get("ANIM_Bones_Ease_TT"));

            FormRow(LOC.Get("ANIM_Bones_Tween"), LOC.Get("ANIM_Bones_Tween_TT"));
            DisplayTween(source, clip, name, track);
            ImGui.EndTable();
        }

        var frame = View.ViewportWindow.CurrentWholeFrame;
        var keys = clip.Offsets.TryGetValue(track, out var list) ? list : new List<BoneOffsetKey>();

        // Keys of this bone
        if (keys.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("ANIM_Bones_No_Keys"));
        }
        else if (ImGui.BeginTable("animationBoneKeys", 5, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingStretchProp))
        {
            ImGui.TableSetupColumn(LOC.Get("ANIM_Bones_Key_Frame"));
            ImGui.TableSetupColumn(LOC.Get("ANIM_Bones_Key_Rotation"));
            ImGui.TableSetupColumn(LOC.Get("ANIM_Bones_Key_Move"));
            ImGui.TableSetupColumn(LOC.Get("ANIM_Bones_Key_Ease"));
            ImGui.TableSetupColumn("", ImGuiTableColumnFlags.WidthFixed);
            ImGui.TableHeadersRow();

            foreach (var key in keys)
            {
                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                if (ImGui.Selectable($"{key.Frame}##animationKeyFrame_{key.Frame}", key.Frame == frame))
                    View.ViewportWindow.SeekFrame(key.Frame);

                ImGui.TableNextColumn();
                ImGui.Text($"{AngleDegrees(key.Rotation):F1}°");

                ImGui.TableNextColumn();
                ImGui.Text($"{key.Translation.Length():F3}");

                // How the offset goes into this key: its own ease, or the clip's default
                ImGui.TableNextColumn();
                ImGui.SetNextItemWidth(-1);
                if (ImGui.BeginCombo($"##animationKeyEase_{key.Frame}", EaseLabel(clip, key.Ease)))
                {
                    foreach (var option in EaseChoices)
                    {
                        if (ImGui.Selectable($"{EaseLabel(clip, option)}##animationKeyEase_{key.Frame}_{option}", option == key.Ease) && option != key.Ease)
                            View.Execute(new AnimationClipEditAction(View.Bank, source, clip.WithKeyEase([(track, key.Frame)], option),
                                LOC.Get("ANIM_Action_Key_Ease", name, key.Frame, EaseLabel(clip, option))));
                    }

                    ImGui.EndCombo();
                }
                GUI.Tooltip(LOC.Get("ANIM_Bones_Key_Ease_TT"));

                ImGui.TableNextColumn();
                if (ImGui.SmallButton($"{LOC.Get("ANIM_Bones_Key_Delete")}##animationKeyDelete_{key.Frame}"))
                    View.Execute(new AnimationClipEditAction(View.Bank, source, clip.WithoutKey(track, key.Frame),
                        LOC.Get("ANIM_Action_Delete_Key", name, key.Frame)));
            }

            ImGui.EndTable();
        }

        // Keys made by hand (a zero key bounds an offset to a range), and Clear Keys, on every selected bone
        var selectedTracks = KeyTracks(clip, track);
        var zeroTip = $"{LOC.Get("ANIM_Bones_Add_Zero_Key_TT")}\n" + ShortcutHint(KeybindID.AnimationEditor_Zero_Key_First_Frame,
            KeybindID.AnimationEditor_Zero_Key_Current_Frame, KeybindID.AnimationEditor_Zero_Key_Last_Frame);
        switch (ButtonRow("animationKeyActions",
                    (LOC.Get("ANIM_Bones_Add_Zero_Key", frame), true, zeroTip),
                    (LOC.Get("ANIM_Bones_Clear_Keys"), selectedTracks.Any(clip.Offsets.ContainsKey), LOC.Get("ANIM_Bones_Clear_Keys_TT"))))
        {
            case 0:
                AddZeroKey(source, clip, name, track, frame);
                break;
            case 1:
                var cleared = clip;
                foreach (var t in selectedTracks)
                    cleared = cleared.WithoutOffsets(t);
                View.Execute(new AnimationClipEditAction(View.Bank, source, cleared,
                    LOC.Get("ANIM_Action_Clear_Keys", ActionName(name, selectedTracks.Count))));
                break;
        }

        if (selectedTracks.Count > 1)
            GUI.WrappedTextColored(ImGui.GetStyle().Colors[(int)ImGuiCol.TextDisabled], LOC.Get("ANIM_Bones_Several_Note", selectedTracks.Count));

        if (track != EditableClip.RootTrack)
            DisplayMirrorKeys(source, clip);

        DisplayClipboard(source, clip, name, track, frame);

        if (track != EditableClip.RootTrack)
            DisplayIk(source, clip);
    }

    // ---- IK (P8)

    private int PlantFrom;
    private int PlantTo;
    private int PlantBlend = 3;
    private bool PlantKeepTurn = true;

    /// <summary>
    /// IK for the selected bone when it ends a limb (<see cref="LimbIk.ChainOf" />): Reach with IK makes a move drag
    /// key the limb so the bone follows the gizmo; Plant pins the bone in the world over a range of frames.
    /// </summary>
    private void DisplayIk(AnimationClipSource source, EditableClip clip)
    {
        if (View.Bank.Character is not { } character || View.SelectedBone < 0)
            return;

        var skeleton = character.Skeleton;
        var bone = View.SelectedBone;
        var chain = LimbIk.ChainOf(clip, skeleton, bone);

        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("ANIM_Ik_Header"), LOC.Get("ANIM_Ik_Header_TT"), ref ShowIk);

        // Why there is no IK here shows with the section hidden too
        if (chain is not { } limb)
        {
            GUI.WrappedTextColored(ImGui.GetStyle().Colors[(int)ImGuiCol.TextDisabled], LOC.Get("ANIM_Ik_No_Chain", skeleton.Names[bone]));
            return;
        }

        if (ShowIk)
        {
            ImGui.TextDisabled(LOC.Get("ANIM_Ik_Chain", skeleton.Names[limb.Upper], skeleton.Names[limb.Lower], skeleton.Names[limb.End]));

            ImGui.Checkbox($"{LOC.Get("ANIM_Ik_Reach")}##animationIkReach", ref View.IkReach);
            GUI.Tooltip(LOC.Get("ANIM_Ik_Reach_TT"));
            if (View.IkReach && Viewport.GizmoState.Mode != Viewport.GizmoState.GizmosMode.Translate)
            {
                ImGui.SameLine();
                ImGui.TextDisabled(LOC.Get("ANIM_Ik_Reach_Move_Only"));
            }

            ImGui.Checkbox($"{LOC.Get("ANIM_Ik_Keep_End", skeleton.Names[limb.End])}##animationIkKeepEnd", ref View.IkKeepEnd);
            GUI.Tooltip(LOC.Get("ANIM_Ik_Keep_End_TT"));
        }

        DisplayPlant(source, clip, skeleton, limb);
        DisplayContacts(source, clip, skeleton, limb);
    }

    // The IK, Plant and Find Contacts sections shown (eye toggles on their headers; for the session)
    private bool ShowIk = true;
    private bool ShowPlant = true;
    private bool ShowContacts = true;

    /// <summary>Plant: the limb's end bone held still in the world over a range of frames</summary>
    private void DisplayPlant(AnimationClipSource source, EditableClip clip, HavokSkeletonData skeleton, IkChain limb)
    {
        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("ANIM_Ik_Plant"), LOC.Get("ANIM_Ik_Plant_TT"), ref ShowPlant);
        if (!ShowPlant)
            return;

        var frame = View.ViewportWindow.CurrentWholeFrame;
        var last = Math.Max(clip.FrameCount - 1, 0);
        if (BeginForm("animationPlantForm"))
        {
            FormRow(LOC.Get("ANIM_Ik_Plant_From"), LOC.Get("ANIM_Ik_Plant_TT"));
            if (FrameWithHere("animationIkPlantFrom", ref PlantFrom, frame))
                PlantFrom = frame;
            FormRow(LOC.Get("ANIM_Ik_Plant_To"), LOC.Get("ANIM_Ik_Plant_TT"));
            if (FrameWithHere("animationIkPlantTo", ref PlantTo, frame))
                PlantTo = frame;
            FormRow(LOC.Get("ANIM_Ik_Plant_Blend"), LOC.Get("ANIM_Ik_Plant_Blend_TT"));
            ImGui.InputInt("##animationIkPlantBlend", ref PlantBlend, 1);
            ImGui.EndTable();
        }

        PlantFrom = Math.Clamp(PlantFrom, 0, last);
        PlantTo = Math.Clamp(PlantTo, 0, last);
        PlantBlend = Math.Clamp(PlantBlend, 0, 30);

        ImGui.Checkbox($"{LOC.Get("ANIM_Ik_Plant_Keep_Turn")}##animationIkPlantKeepTurn", ref PlantKeepTurn);
        GUI.Tooltip(LOC.Get("ANIM_Ik_Plant_Keep_Turn_TT"));

        if (WideButton(LOC.Get("ANIM_Ik_Plant_Button", skeleton.Names[limb.End], PlantFrom, PlantTo), "animationIkPlant",
                PlantTo >= PlantFrom, LOC.Get("ANIM_Ik_Plant_TT")))
        {
            var planted = LimbIk.Plant(clip, skeleton, limb, PlantFrom, PlantTo, PlantBlend, PlantKeepTurn);
            View.Execute(new AnimationClipEditAction(View.Bank, source, planted,
                LOC.Get("ANIM_Action_Plant", skeleton.Names[limb.End], PlantFrom, PlantTo)));
        }
    }

    /// <summary>A frame field with a Here button beside it (inside a form row); true when Here is pressed</summary>
    private static bool FrameWithHere(string id, ref int value, int frame)
    {
        var here = LOC.Get("ANIM_Ik_Here");
        var buttonWidth = ImGui.CalcTextSize(here).X + ImGui.GetStyle().FramePadding.X * 2;
        ImGui.SetNextItemWidth(-(buttonWidth + ImGui.GetStyle().ItemSpacing.X));
        ImGui.InputInt($"##{id}", ref value, 0);
        ImGui.SameLine();
        var pressed = ImGui.Button($"{here}##{id}Here", new Vector2(buttonWidth, 0));
        GUI.Tooltip(LOC.Get("ANIM_Ik_Here_TT", frame));
        return pressed;
    }

    // ---- foot contacts (§13.3 item 8)

    private float ContactHeight = 0.05f;
    private float ContactSpeed = 0.3f;
    private int ContactMinFrames = 4;

    // The contacts found, for the clip and bone they were found on
    private List<(int First, int Last)>? Contacts;
    private EditableClip? ContactsFor;
    private int ContactsBone = -1;

    /// <summary>
    /// Find Contacts: the frame ranges where the limb's end bone is low and still in the world, each to put in Plant's
    /// fields or plant at once, or all planted in one undo step
    /// </summary>
    private void DisplayContacts(AnimationClipSource source, EditableClip clip, HavokSkeletonData skeleton, IkChain limb)
    {
        GUI.Spacer();
        GUI.ConditionalHeader(LOC.Get("ANIM_Contacts_Header"), LOC.Get("ANIM_Contacts_Find_TT"), ref ShowContacts);
        if (!ShowContacts)
            return;

        if (BeginForm("animationContactsForm"))
        {
            FormRow(LOC.Get("ANIM_Contacts_Height"), LOC.Get("ANIM_Contacts_Height_TT"));
            ImGui.InputFloat("##animationContactHeight", ref ContactHeight, 0.01f, 0.05f, "%.3f");
            FormRow(LOC.Get("ANIM_Contacts_Speed"), LOC.Get("ANIM_Contacts_Speed_TT"));
            ImGui.InputFloat("##animationContactSpeed", ref ContactSpeed, 0.05f, 0.25f, "%.2f");
            FormRow(LOC.Get("ANIM_Contacts_Min_Frames"), LOC.Get("ANIM_Contacts_Min_Frames_TT"));
            ImGui.InputInt("##animationContactMin", ref ContactMinFrames, 1);
            ImGui.EndTable();
        }

        ContactHeight = Math.Clamp(ContactHeight, 0.001f, 2f);
        ContactSpeed = Math.Clamp(ContactSpeed, 0.01f, 20f);
        ContactMinFrames = Math.Clamp(ContactMinFrames, 1, 1000);

        if (WideButton(LOC.Get("ANIM_Contacts_Find", skeleton.Names[limb.End]), "animationContactsFind", true, LOC.Get("ANIM_Contacts_Find_TT")))
        {
            Contacts = LimbIk.FindContacts(clip, skeleton, limb.End, ContactHeight, ContactSpeed, ContactMinFrames);
            ContactsFor = clip;
            ContactsBone = limb.End;
        }

        if (Contacts == null || ContactsBone != limb.End)
            return;

        if (!ReferenceEquals(ContactsFor, clip))
            ImGui.TextDisabled(LOC.Get("ANIM_Contacts_Stale"));

        if (Contacts.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("ANIM_Contacts_None"));
            return;
        }

        // The ranges, wrapping onto as many lines as they need
        var right = ImGui.GetCursorScreenPos().X + ImGui.GetContentRegionAvail().X;
        for (var i = 0; i < Contacts.Count; i++)
        {
            var (first, last) = Contacts[i];
            var label = LOC.Get("ANIM_Contacts_Range", first, last);
            if (i > 0)
            {
                ImGui.SameLine();
                var width = ImGui.CalcTextSize(label).X + ImGui.GetStyle().FramePadding.X * 2;
                if (ImGui.GetCursorScreenPos().X + width > right)
                    ImGui.NewLine();
            }

            if (ImGui.Button($"{label}##animationContact_{first}"))
            {
                (PlantFrom, PlantTo) = (first, last);
                View.ViewportWindow.SeekFrame(first);
            }
            GUI.Tooltip(LOC.Get("ANIM_Contacts_Range_TT"));
        }

        if (WideButton(LOC.Get("ANIM_Contacts_Plant_All", Contacts.Count), "animationContactsPlantAll", true, LOC.Get("ANIM_Contacts_Plant_All_TT")))
        {
            var planted = LimbIk.PlantAll(clip, skeleton, limb, Contacts, PlantBlend, PlantKeepTurn);

            View.Execute(new AnimationClipEditAction(View.Bank, source, planted,
                LOC.Get("ANIM_Action_Plant_All", skeleton.Names[limb.End], Contacts.Count)));
        }
    }

    // ---- mirror keys (W11)

    /// <summary>
    /// Mirror Keys to the pair: each selected bone's keys put on its L/R pair as their mirror image, replacing the
    /// pair's keys (<see cref="EditableClipOperations.MirrorKeys" />), as one undo step. A bone without a pair (a centre
    /// bone), without keys, whose pair the clip doesn't animate, or whose pair is selected too, is passed over.
    /// </summary>
    private void DisplayMirrorKeys(AnimationClipSource source, EditableClip clip)
    {
        if (View.Bank.Character is not { } character)
            return;

        var skeleton = character.Skeleton;
        var boneToTrack = clip.BoneToTrack(skeleton.BoneCount);
        var byName = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var b = 0; b < skeleton.BoneCount; b++)
            byName.TryAdd(skeleton.Names[b], b);

        var selected = View.SelectedBones;
        var pairs = new List<(int From, int To)>();
        foreach (var bone in selected)
        {
            if (!byName.TryGetValue(EditableClipOperations.MirrorBoneName(skeleton.Names[bone]), out var pair) || pair == bone ||
                selected.Contains(pair) || boneToTrack[pair] < 0 || !clip.Offsets.ContainsKey(boneToTrack[bone]))
                continue;

            pairs.Add((bone, pair));
        }

        var primaryPair = byName.TryGetValue(EditableClipOperations.MirrorBoneName(skeleton.Names[View.SelectedBone]), out var p) &&
                          p != View.SelectedBone ? skeleton.Names[p] : null;

        var label = pairs.Count > 1
            ? LOC.Get("ANIM_Mirror_Keys_Several", pairs.Count)
            : primaryPair != null ? LOC.Get("ANIM_Mirror_Keys", primaryPair) : LOC.Get("ANIM_Mirror_Keys_None");
        var tip = pairs.Count > 0
            ? LOC.Get("ANIM_Mirror_Keys_TT")
            : primaryPair == null ? LOC.Get("ANIM_Mirror_Keys_No_Pair") : LOC.Get("ANIM_Mirror_Keys_Nothing", primaryPair);

        if (WideButton(label, "animationMirrorKeys", pairs.Count > 0, tip))
        {
            var result = clip;
            foreach (var (from, to) in pairs)
                result = EditableClipOperations.MirrorKeys(result, skeleton, from, to) ?? result;

            View.Execute(new AnimationClipEditAction(View.Bank, source, result,
                LOC.Get("ANIM_Action_Mirror_Keys", ActionName(skeleton.Names[pairs[0].From], pairs.Count), source.Name)));
        }
    }

    // ---- offset clipboard (W9)

    /// <summary>The name the root motion's offset goes by on the clipboard (not a bone name any skeleton has)</summary>
    private const string RootName = "<root>";

    /// <summary>
    /// Copy Offset (the selected bone's, at the playing frame), Copy Pose (every keyed bone's and the root's, at the
    /// playing frame) and Paste (as keys at the playing frame of the selected clip, by bone name, one undo step). The
    /// clipboard outlives the clip and the character, so a fix can go onto another clip (the _hi / _md / _lo variants,
    /// a moveset). An offset is what the keys add to the clip's own pose, so pasting it onto another clip adds the same
    /// change to that clip's pose.
    /// </summary>
    private void DisplayClipboard(AnimationClipSource source, EditableClip clip, string name, int track, int frame)
    {
        Group(LOC.Get("ANIM_Clipboard_Header"), LOC.Get("ANIM_Clipboard_Header_TT"));

        var copied = View.OffsetClipboard;
        var copyPoseTip = LOC.Get("ANIM_Clipboard_Copy_Pose_TT", frame) + "\n" +
                          LOC.Get("ANIM_Clipboard_Shortcut", InputManager.GetHint(KeybindID.AnimationEditor_Copy_Pose));
        var pasteTip = (copied != null
                           ? LOC.Get("ANIM_Clipboard_Paste_TT", copied.From, copied.Frame, string.Join(", ", copied.Offsets.Take(8).Select(o => o.Bone)), frame)
                           : LOC.Get("ANIM_Clipboard_Empty")) + "\n" +
                       LOC.Get("ANIM_Clipboard_Shortcut", InputManager.GetHint(KeybindID.AnimationEditor_Paste_Offsets));

        switch (ButtonRow("animationClipboard",
                    (LOC.Get("ANIM_Clipboard_Copy_Offset"), true, LOC.Get("ANIM_Clipboard_Copy_Offset_TT", name, frame)),
                    (LOC.Get("ANIM_Clipboard_Copy_Pose"), clip.HasOffsets, copyPoseTip),
                    (LOC.Get("ANIM_Clipboard_Paste", copied?.Offsets.Count ?? 0), copied != null, pasteTip)))
        {
            case 0:
                CopyOffsets(source, clip, frame, KeyTracks(clip, track));
                break;
            case 1:
                CopyOffsets(source, clip, frame, clip.Offsets.Keys);
                break;
            case 2:
                PasteOffsets(source, clip, frame);
                break;
        }
    }

    /// <summary>Puts the offsets of some tracks at a frame on the clipboard, by bone name</summary>
    private void CopyOffsets(AnimationClipSource source, EditableClip clip, int frame, IEnumerable<int> tracks)
    {
        if (View.Bank.Character is not { } character)
            return;

        var names = character.Skeleton.Names;
        var offsets = new List<(string, BoneOffsetKey)>();
        foreach (var track in tracks.OrderBy(t => t))
        {
            string? bone = track == EditableClip.RootTrack ? RootName
                : track >= 0 && track < clip.TrackToBone.Length && clip.TrackToBone[track] is var b && b >= 0 && b < names.Length
                    ? names[b]
                    : null;

            if (bone != null)
                offsets.Add((bone, clip.OffsetAt(track, frame)));
        }

        if (offsets.Count == 0)
            return;

        View.OffsetClipboard = new AnimationOffsetClipboard(source.Name, frame, offsets);
        Smithbox.Log(this, LOC.Get("ANIM_Clipboard_Copied", offsets.Count, source.Name, frame));
    }

    /// <summary>
    /// Keys the clipboard's offsets at a frame of a clip, each on the bone of the same name (the root's on the root
    /// motion), as one undo step. Bones the clip has no track for are skipped, and named in the log.
    /// </summary>
    private void PasteOffsets(AnimationClipSource source, EditableClip clip, int frame)
    {
        var skipped = new List<string>();
        if (Pasted(clip, frame, skipped, out var pasted) is { } result)
            View.Execute(new AnimationClipEditAction(View.Bank, source, result,
                LOC.Get("ANIM_Action_Paste_Offsets", pasted, source.Name, frame)));

        if (skipped.Count > 0)
            Smithbox.LogError(this, LOC.Get("ANIM_Clipboard_Skipped", skipped.Count, source.Name, string.Join(", ", skipped)));
    }

    /// <summary>
    /// The clip with the clipboard's offsets keyed at a frame, each on the bone of the same name (the root's on the
    /// root motion); null when none could be. Bones the clip has no track for go in <paramref name="skipped" />.
    /// Used by Paste and by the Batch tool.
    /// </summary>
    public EditableClip? Pasted(EditableClip clip, int frame, List<string> skipped, out int pasted)
    {
        pasted = 0;
        if (View.OffsetClipboard is not { } copied || View.Bank.Character is not { } character)
            return null;

        var skeleton = character.Skeleton;
        var boneToTrack = clip.BoneToTrack(skeleton.BoneCount);
        var byName = new Dictionary<string, int>(StringComparer.Ordinal);
        for (var b = 0; b < skeleton.BoneCount; b++)
            byName.TryAdd(skeleton.Names[b], b);

        var result = clip;
        foreach (var (bone, offset) in copied.Offsets)
        {
            int track;
            if (bone == RootName)
                track = EditableClip.RootTrack;
            else if (byName.TryGetValue(bone, out var b) && boneToTrack[b] >= 0)
                track = boneToTrack[b];
            else
            {
                skipped.Add(bone);
                continue;
            }

            result = result.WithKey(track, offset with { Frame = frame });
            pasted++;
        }

        return pasted > 0 ? result : null;
    }

    // ---- gizmo mode

    /// <summary>Move or Rotate for the viewport gizmo (the shared gizmo mode; Shift+W / Shift+E do the same)</summary>
    private static void DisplayGizmoMode()
    {
        var mode = Viewport.GizmoState.Mode;
        var width = (ImGui.GetContentRegionAvail().X - ImGui.GetStyle().ItemSpacing.X) / 2;

        ModeButton(LOC.Get("ANIM_Bones_Mode_Move"), Viewport.GizmoState.GizmosMode.Translate, mode,
            Keybinds.InputManager.GetHint(Keybinds.KeybindID.Cycle_Gizmo_Translation_Mode), width);
        ImGui.SameLine();
        ModeButton(LOC.Get("ANIM_Bones_Mode_Rotate"), Viewport.GizmoState.GizmosMode.Rotate, mode,
            Keybinds.InputManager.GetHint(Keybinds.KeybindID.Cycle_Gizmo_Rotation_Mode), width);
    }

    private static void ModeButton(string label, Viewport.GizmoState.GizmosMode target, Viewport.GizmoState.GizmosMode current, string hint, float width)
    {
        var active = current == target;
        if (active)
            ImGui.PushStyleColor(ImGuiCol.Button, ImGui.GetStyle().Colors[(int)ImGuiCol.ButtonActive]);

        if (ImGui.Button($"{label}##animationGizmoMode_{target}", new Vector2(width, 0)))
            Viewport.GizmoState.Mode = target;

        if (active)
            ImGui.PopStyleColor();

        GUI.Tooltip(LOC.Get("ANIM_Bones_Mode_TT", label, hint));
    }

    // ---- shortcuts

    /// <summary>
    /// The key shortcuts, on the selected bone, anywhere in the Animation Editor (called every frame by the view, so
    /// they work whether or not the Bones tool is shown): a zero key, or a key with the exact entry's Turn and Move, at
    /// the first, the playing or the last frame. Shift+J/K/L by default are checked before J/K/L, as a binding also
    /// matches with more modifiers held.
    /// </summary>
    public void Shortcuts()
    {
        if (!FocusManager.IsInAnimationEditor() || ImGui.GetIO().WantTextInput)
            return;

        // The whole pose, whatever bone is selected
        if (View.SelectedClip is { } pasteTo && View.Bank.Get(pasteTo) is { FrameCount: > 0 } pasteClip)
        {
            var at = View.ViewportWindow.CurrentWholeFrame;
            if (InputManager.IsPressed(KeybindID.AnimationEditor_Copy_Pose) && pasteClip.HasOffsets)
            {
                CopyOffsets(pasteTo, pasteClip, at, pasteClip.Offsets.Keys);
                return;
            }

            if (InputManager.IsPressed(KeybindID.AnimationEditor_Paste_Offsets))
            {
                PasteOffsets(pasteTo, pasteClip, at);
                return;
            }
        }

        (bool Zero, int Frame)? pressed =
            InputManager.IsPressed(KeybindID.AnimationEditor_Zero_Key_First_Frame) ? (true, First) :
            InputManager.IsPressed(KeybindID.AnimationEditor_Zero_Key_Current_Frame) ? (true, Current) :
            InputManager.IsPressed(KeybindID.AnimationEditor_Zero_Key_Last_Frame) ? (true, Last) :
            InputManager.IsPressed(KeybindID.AnimationEditor_Apply_Key_First_Frame) ? (false, First) :
            InputManager.IsPressed(KeybindID.AnimationEditor_Apply_Key_Current_Frame) ? (false, Current) :
            InputManager.IsPressed(KeybindID.AnimationEditor_Apply_Key_Last_Frame) ? (false, Last) :
            null;

        if (pressed is not { } action || View.Bank.Character is not { } character ||
            View.SelectedClip is not { } source || View.Bank.Get(source) is not { } clip || clip.FrameCount < 1)
            return;

        // The root motion, or a bone the clip has a track for
        string name;
        int track;
        if (View.RootSelected)
        {
            name = LOC.Get("ANIM_Bones_Root");
            track = EditableClip.RootTrack;
        }
        else
        {
            var skeleton = character.Skeleton;
            var bone = View.SelectedBone;
            if (bone < 0 || bone >= skeleton.BoneCount)
                return;

            track = clip.BoneToTrack(skeleton.BoneCount)[bone];
            if (track < 0)
                return;

            name = skeleton.Names[bone];
        }

        var frame = action.Frame switch
        {
            First => 0,
            Last => clip.FrameCount - 1,
            _ => View.ViewportWindow.CurrentWholeFrame
        };

        if (action.Zero)
            AddZeroKey(source, clip, name, track, frame);
        else
            ApplyEntryKey(source, clip, name, track, frame);
    }

    private const int First = 0;
    private const int Current = 1;
    private const int Last = 2;

    /// <summary>"Shortcuts: first frame X, this frame Y, last frame Z" for a tooltip</summary>
    private static string ShortcutHint(KeybindID first, KeybindID current, KeybindID last)
    {
        return LOC.Get("ANIM_Bones_Key_Shortcuts", InputManager.GetHint(first), InputManager.GetHint(current),
            InputManager.GetHint(last));
    }

    /// <summary>
    /// The tracks a keying action acts on (W10): the primary track, and for a skeleton bone the tracks of the other
    /// selected bones the clip animates. The root motion is keyed on its own.
    /// </summary>
    private List<int> KeyTracks(EditableClip clip, int track)
    {
        var tracks = new List<int> { track };
        if (track == EditableClip.RootTrack || View.Bank.Character is not { } character)
            return tracks;

        var boneToTrack = clip.BoneToTrack(character.Skeleton.BoneCount);
        foreach (var bone in View.OtherSelectedBones)
        {
            if (bone >= 0 && bone < boneToTrack.Length && boneToTrack[bone] >= 0 && !tracks.Contains(boneToTrack[bone]))
                tracks.Add(boneToTrack[bone]);
        }

        return tracks;
    }

    /// <summary>The name an action goes by: the bone's, or "bone and N more" for several</summary>
    private static string ActionName(string name, int count)
    {
        return count > 1 ? LOC.Get("ANIM_Bones_Several", name, count - 1) : name;
    }

    private void AddZeroKey(AnimationClipSource source, EditableClip clip, string name, int track, int frame)
    {
        var tracks = KeyTracks(clip, track);
        var result = clip;
        foreach (var t in tracks)
            result = result.WithKey(t, BoneOffsetKey.Identity(frame));

        View.Execute(new AnimationClipEditAction(View.Bank, source, result,
            LOC.Get("ANIM_Action_Zero_Key", ActionName(name, tracks.Count), frame)));
    }

    /// <summary>
    /// A key at a frame with the exact entry's Turn and Move (as the Bones tool shows them for the playing frame).
    /// The fields keep their values afterwards, so the same offset can be keyed at the first and the last frame.
    /// </summary>
    private void ApplyEntryKey(AnimationClipSource source, EditableClip clip, string name, int track, int frame)
    {
        var current = View.ViewportWindow.CurrentWholeFrame;
        RefreshEntry(clip, track, current);

        var rotation = track == EditableClip.RootTrack
            ? Quaternion.CreateFromAxisAngle(clip.UpAxis, EntryRootTurn * (MathF.PI / 180))
            : FromEulerDegrees(EntryTurn);
        var key = new BoneOffsetKey(frame, rotation, EntryMove);

        // The same Turn and Move on every selected bone, each in its own parent's space
        var tracks = KeyTracks(clip, track);
        var result = clip;
        foreach (var t in tracks)
            result = result.WithKey(t, key);

        View.Execute(new AnimationClipEditAction(View.Bank, source, result,
            LOC.Get("ANIM_Action_Exact_Key", ActionName(name, tracks.Count), frame)));

        // The fields now stand for the clip as edited, so they aren't filled again from it
        if (View.Bank.Get(source) is { } edited)
            EntryFor = (edited, track, current);
    }

    // ---- exact entry

    // The fields, and what they were filled from: they are filled again when the clip, bone or frame changes. The
    // root has a turn about the clip's up axis, so one angle.
    private Vector3 EntryTurn;
    private float EntryRootTurn;
    private Vector3 EntryMove;
    private (EditableClip? Clip, int Track, int Frame) EntryFor = (null, NoTrack, -1);

    // Not a track (-1 is the root's)
    private const int NoTrack = int.MinValue;

    /// <summary>Fills the fields from the offset at a frame, unless they were filled for this clip, track and frame</summary>
    private void RefreshEntry(EditableClip clip, int track, int frame)
    {
        if (EntryFor.Clip == clip && EntryFor.Track == track && EntryFor.Frame == frame)
            return;

        var offset = clip.OffsetAt(track, frame);
        EntryTurn = ToEulerDegrees(offset.Rotation);
        EntryRootTurn = EditableClip.TwistAngle(offset.Rotation, clip.UpAxis) * (180 / MathF.PI);
        EntryMove = offset.Translation;
        EntryFor = (clip, track, frame);
    }

    /// <summary>
    /// The offset at the playing frame in numbers: a turn (degrees about the parent's X, then Y, then Z; for the root,
    /// degrees about the up axis) and a move (in the parent's space; for the root, model space), set as the key at
    /// that frame with Apply. Several fields, so only Apply applies them.
    /// </summary>
    private void DisplayExactEntry(AnimationClipSource source, EditableClip clip, string name, int track)
    {
        var frame = View.ViewportWindow.CurrentWholeFrame;
        RefreshEntry(clip, track, frame);
        var root = track == EditableClip.RootTrack;

        Group(LOC.Get("ANIM_Bones_Exact_Header", frame), LOC.Get("ANIM_Bones_Exact_Header_TT"));

        if (BeginForm("animationExactForm"))
        {
            if (root)
            {
                FormRow(LOC.Get("ANIM_Bones_Exact_Turn"), LOC.Get("ANIM_Bones_Root_Exact_Turn_TT"));
                ImGui.InputFloat("##animationExactRootTurn", ref EntryRootTurn, 5f, 45f, "%.2f");
                GUI.Tooltip(LOC.Get("ANIM_Bones_Root_Exact_Turn_TT"));
            }
            else
            {
                FormRow(LOC.Get("ANIM_Bones_Exact_Turn"), LOC.Get("ANIM_Bones_Exact_Turn_TT"));
                ImGui.InputFloat3("##animationExactTurn", ref EntryTurn, "%.2f");
                GUI.Tooltip(LOC.Get("ANIM_Bones_Exact_Turn_TT"));
            }

            FormRow(LOC.Get("ANIM_Bones_Exact_Move"), LOC.Get(root ? "ANIM_Bones_Root_Exact_Move_TT" : "ANIM_Bones_Exact_Move_TT"));
            ImGui.InputFloat3("##animationExactMove", ref EntryMove, "%.4f");
            GUI.Tooltip(LOC.Get(root ? "ANIM_Bones_Root_Exact_Move_TT" : "ANIM_Bones_Exact_Move_TT"));
            ImGui.EndTable();
        }

        var applyTip = $"{LOC.Get("ANIM_Bones_Exact_Apply_TT")}\n" + ShortcutHint(KeybindID.AnimationEditor_Apply_Key_First_Frame,
            KeybindID.AnimationEditor_Apply_Key_Current_Frame, KeybindID.AnimationEditor_Apply_Key_Last_Frame);
        switch (ButtonRow("animationExactActions",
                    (LOC.Get("ANIM_Bones_Exact_Apply", frame), true, applyTip),
                    (LOC.Get("ANIM_Bones_Exact_Reset"), true, LOC.Get("ANIM_Bones_Exact_Reset_TT"))))
        {
            case 0:
                ApplyEntryKey(source, clip, name, track, frame);
                break;
            case 1:
                EntryFor = (null, NoTrack, -1);
                break;
        }
    }

    /// <summary>A rotation turned about X, then Y, then Z (q = Rz · Ry · Rx), in degrees</summary>
    internal static Quaternion FromEulerDegrees(Vector3 degrees)
    {
        var r = degrees * (MathF.PI / 180);
        return Quaternion.Normalize(Quaternion.CreateFromAxisAngle(Vector3.UnitZ, r.Z) *
                                    Quaternion.CreateFromAxisAngle(Vector3.UnitY, r.Y) *
                                    Quaternion.CreateFromAxisAngle(Vector3.UnitX, r.X));
    }

    /// <summary>The angles of <see cref="FromEulerDegrees" /> back from a rotation</summary>
    internal static Vector3 ToEulerDegrees(Quaternion q)
    {
        q = Quaternion.Normalize(q);
        var x = MathF.Atan2(2 * (q.W * q.X + q.Y * q.Z), 1 - 2 * (q.X * q.X + q.Y * q.Y));
        var y = MathF.Asin(Math.Clamp(2 * (q.W * q.Y - q.X * q.Z), -1f, 1f));
        var z = MathF.Atan2(2 * (q.W * q.Z + q.X * q.Y), 1 - 2 * (q.Y * q.Y + q.Z * q.Z));
        return new Vector3(x, y, z) * (180 / MathF.PI);
    }

    private static float AngleDegrees(Quaternion q)
    {
        var w = Math.Clamp(Math.Abs(q.W), 0f, 1f);
        return 2 * MathF.Acos(w) * 180 / MathF.PI;
    }
}
