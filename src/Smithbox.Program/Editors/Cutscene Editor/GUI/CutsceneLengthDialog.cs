#nullable enable
using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>
/// Change Length (Claude/Documentation/Cutscene Cut Length Plan.md, L3): the new length in frames or seconds, the mode
/// (Hold, Loop, Stretch), and what it will do (events extended, cut, removed; keys dropped) before Apply. Apply takes
/// the cut's Havok files, re-encodes them on a worker, then runs the change as one undo step. Opened from the cut's
/// properties, the cut list's menu, and by dragging the cut's end on the timeline.
/// </summary>
public class CutsceneLengthDialog
{
    private string PopupId => $"###cutsceneLengthDialog_{Editor.ViewIndex}";

    private readonly CutsceneEditorView Editor;

    private bool Opening;
    private CutsceneFile? File;
    private MQB.Cut? Cut;

    // The new length as a frame count (frames 0..Frames - 1), and how the clips fill it
    private int Frames;
    private CutsceneLengthMode Mode = CutsceneLengthMode.Hold;

    // The preview of the length and mode it was made for
    private CutsceneLengthPreview? Preview;
    private (int Frames, CutsceneLengthMode Mode) PreviewFor;

    // Re-encoding: the work, and the file's Havok version when it started (an edit meanwhile refuses the result)
    private Task<CutsceneLengthChange>? Encoding;
    private int EncodingHavokVersion;
    private string? Error;

    public CutsceneLengthDialog(CutsceneEditorView editor)
    {
        Editor = editor;
    }

    /// <summary>Opens the dialog on a cut, with a length to start from (its own if none)</summary>
    public void Open(CutsceneFile file, int cutIndex, int? frames = null)
    {
        if (file.Mqb is not { } mqb || cutIndex < 0 || cutIndex >= mqb.Cuts.Count || Encoding != null)
            return;

        File = file;
        Cut = mqb.Cuts[cutIndex];
        Frames = Math.Max(2, frames ?? Cut.Duration + 1);
        Mode = CutsceneLengthMode.Hold;
        Preview = null;
        Error = null;
        Opening = true;
    }

    public void Draw()
    {
        if (Opening)
        {
            ImGui.OpenPopup(PopupId);
            Opening = false;
        }

        if (!ImGui.BeginPopupModal($"{LOC.Get("CUTSCENE_Length_Title")}{PopupId}", ImGuiWindowFlags.AlwaysAutoResize))
            return;

        var file = File;
        var cut = Cut;
        if (file?.Mqb is not { } mqb || cut == null || !mqb.Cuts.Contains(cut))
        {
            Close();
            ImGui.EndPopup();
            return;
        }

        var fps = mqb.Framerate > 0 ? mqb.Framerate : 30;
        var oldFrames = cut.Duration + 1;
        ImGui.TextDisabled(LOC.Get("CUTSCENE_Length_Current", cut.Name, oldFrames, cut.Duration, (cut.Duration / fps).ToString("0.00")));

        var busy = Encoding != null;
        ImGui.BeginDisabled(busy);

        // Frames, or seconds (frame 0 to the last frame): either sets the other
        var frames = Frames;
        ImGui.SetNextItemWidth(140 * DPI.UIScale());
        if (ImGui.InputInt($"{LOC.Get("CUTSCENE_Length_Frames")}##cutsceneLengthFrames", ref frames, 1, (int)fps))
            Frames = Math.Clamp(frames, 2, 1_000_000);
        GUI.Tooltip(LOC.Get("CUTSCENE_Length_Frames_TT"));

        var seconds = (Frames - 1) / fps;
        ImGui.SetNextItemWidth(140 * DPI.UIScale());
        if (ImGui.InputFloat($"{LOC.Get("CUTSCENE_Length_Seconds")}##cutsceneLengthSeconds", ref seconds, 0.1f, 1f, "%.2f"))
            Frames = Math.Clamp((int)MathF.Round(seconds * fps) + 1, 2, 1_000_000);
        GUI.Tooltip(LOC.Get("CUTSCENE_Length_Seconds_TT"));

        ImGui.Spacing();
        ModeButton(CutsceneLengthMode.Hold, "CUTSCENE_Length_Mode_Hold");
        ImGui.SameLine();
        ModeButton(CutsceneLengthMode.Loop, "CUTSCENE_Length_Mode_Loop");
        ImGui.SameLine();
        ModeButton(CutsceneLengthMode.Stretch, "CUTSCENE_Length_Mode_Stretch");

        ImGui.EndDisabled();

        ImGui.Separator();
        var newLast = Frames - 1;
        var changes = newLast != cut.Duration;
        if (changes)
            DisplayPreview(file, mqb, cut, newLast);
        else
            ImGui.TextDisabled(LOC.Get("CUTSCENE_Length_No_Change"));

        if (Error != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Invalid_Text_Color, Error);

        if (busy)
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_Length_Encoding"));

        // The re-encode finished: apply it, unless the file changed meanwhile
        if (Encoding is { IsCompleted: true } done)
        {
            Encoding = null;
            if (done.IsFaulted)
            {
                Error = LOC.Get("CUTSCENE_Length_Failed", done.Exception?.GetBaseException().Message ?? "");
            }
            else if (file.HavokVersion != EncodingHavokVersion || cut.Duration != done.Result.OldLast)
            {
                Error = LOC.Get("CUTSCENE_Length_Changed_Meanwhile");
            }
            else
            {
                Apply(done.Result);
                Close();
                ImGui.CloseCurrentPopup();
                ImGui.EndPopup();
                return;
            }
        }

        ImGui.Spacing();
        ImGui.BeginDisabled(busy || !changes);
        if (ImGui.Button($"{LOC.Get("CUTSCENE_Length_Apply")}##cutsceneLengthApply"))
            Start(file, cut, newLast);
        ImGui.EndDisabled();

        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("CUTSCENE_Length_Cancel")}##cutsceneLengthCancel"))
        {
            // A re-encode under way is left to finish, unused
            Close();
            ImGui.CloseCurrentPopup();
        }

        ImGui.EndPopup();
    }

    private void ModeButton(CutsceneLengthMode mode, string key)
    {
        if (ImGui.RadioButton($"{LOC.Get(key)}##cutsceneLengthMode{mode}", Mode == mode))
            Mode = mode;
        GUI.Tooltip(LOC.Get(key + "_TT"));
    }

    private void DisplayPreview(CutsceneFile file, MQB mqb, MQB.Cut cut, int newLast)
    {
        if (Preview == null || PreviewFor != (Frames, Mode))
        {
            Preview = CutsceneLength.PreviewMqb(cut, newLast, Mode);
            if (Mode != CutsceneLengthMode.Stretch)
                foreach (var folder in CutsceneLength.Folders(mqb, cut))
                    foreach (var (_, keys) in file.CameraKeysIn(folder))
                        Preview.CameraKeysDropped += keys.Keys.Count(k => k.Frame > newLast);
            PreviewFor = (Frames, Mode);
        }

        var p = Preview;
        ImGui.Text(LOC.Get("CUTSCENE_Length_Preview_Extended", p.Extended));
        if (p.Trimmed.Count > 0)
            ImGui.Text(LOC.Get("CUTSCENE_Length_Preview_Trimmed", p.Trimmed.Count));

        if (p.Removed.Count > 0)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_Length_Preview_Removed", p.Removed.Count));
            foreach (var e in p.Removed.Take(12))
            {
                var name = e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count ? mqb.Resources[e.ResourceIndex].Name : "?";
                ImGui.BulletText(LOC.Get("CUTSCENE_Length_Preview_Event", name, e.ID, e.StartFrame, e.StartFrame + e.Duration));
            }

            if (p.Removed.Count > 12)
                ImGui.TextDisabled(LOC.Get("CUTSCENE_Length_Preview_More", p.Removed.Count - 12));
        }

        if (p.KeysDropped > 0)
            ImGui.Text(LOC.Get("CUTSCENE_Length_Preview_Keys", p.KeysDropped));
        if (p.CameraKeysDropped > 0)
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("CUTSCENE_Length_Preview_Camera_Keys", p.CameraKeysDropped));

        var folders = CutsceneLength.Folders(mqb, cut).Count;
        ImGui.TextDisabled(folders > 0 ? LOC.Get("CUTSCENE_Length_Preview_Havok", folders) : LOC.Get("CUTSCENE_Length_Preview_No_Havok"));
    }

    private void Start(CutsceneFile file, MQB.Cut cut, int newLast)
    {
        Error = null;
        CutsceneLengthChange change;
        try
        {
            // The files are taken here, on the UI thread; only the re-encode runs on the worker
            change = CutsceneLength.Gather(Editor.Project, file, cut, newLast, Mode);
        }
        catch (Exception e)
        {
            Error = LOC.Get("CUTSCENE_Length_Failed", e.Message);
            return;
        }

        EncodingHavokVersion = file.HavokVersion;
        Encoding = Task.Run(() =>
        {
            CutsceneLength.Encode(change);
            return change;
        });
    }

    private void Apply(CutsceneLengthChange change)
    {
        Editor.Execute(CutsceneLength.ToAction(Editor.Project, change));

        var p = change.Preview;
        Smithbox.Log(this, LOC.Get("CUTSCENE_Length_Applied", change.File.Name, change.Cut.Name, change.OldLast + 1, change.NewLast + 1,
            LOC.Get($"CUTSCENE_Length_Mode_{change.Mode}"), p.Extended, p.Trimmed.Count, p.Removed.Count, change.Havok.Count));
        foreach (var problem in change.Problems)
            Smithbox.LogError(this, problem);
    }

    private void Close()
    {
        File = null;
        Cut = null;
        Preview = null;
        Error = null;
        Encoding = null;
    }
}
