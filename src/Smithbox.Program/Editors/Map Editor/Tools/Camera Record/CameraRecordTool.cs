#nullable enable
using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Interface;
using StudioCore.Keybinds;
using System;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// Records the viewport camera's movement as a clip (Tools > Preview > Record Camera). In record mode, the toggle
/// shortcut (1 by default) starts a clip and pressing it again ends it; the camera's position and facing are sampled at
/// the capture rate while the user flies it, optionally smoothed, and the clip is saved to the install folder's
/// .smithbox/Camera Clips (<see cref="CameraClipStore" />), where the Cutscene Editor offers it as a camera's motion.
/// A saved clip can be played back in the viewport to check it.
/// </summary>
public class CameraRecordTool
{
    private readonly MapEditorView View;
    private readonly ProjectEntry Project;

    /// <summary>Whether the toggle shortcut starts and stops clips</summary>
    public bool RecordMode { get; private set; }

    public bool IsRecording => Recording != null;

    private CameraClip? Recording;
    private VulkanViewport? RecordingViewport;
    private float Elapsed;
    private float NextSample;

    // World to the recorded map's own space: ER and NR maps are moved to their place in the world when loaded,
    // and a clip keeps positions as the map's parts are placed, so it fits the cutscenes shown over that map
    private Matrix4x4 ToMapLocal = Matrix4x4.Identity;

    // Playing a saved clip back through the viewport camera
    private CameraClip? Playing;
    private VulkanViewport? PlayingViewport;
    private float PlayTime;
    private Matrix4x4 PlayToWorld = Matrix4x4.Identity;

    private string Status = "";

    // Renaming a clip in the list
    private CameraClip? Renaming;
    private string RenameText = "";
    private bool FocusRename;

    // A clip whose Delete was pressed once: the second press deletes it
    private CameraClip? ConfirmDelete;

    public CameraRecordTool(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    private ProjectType Game => Project.Descriptor.ProjectType;

    /// <summary>
    /// Takes the toggle shortcut, samples the camera while recording, and moves the camera while playing a clip
    /// back. Called every frame by the view; only the active view records.
    /// </summary>
    public void Update(bool isActiveView)
    {
        var dt = ImGui.GetIO().DeltaTime;

        if (Playing != null)
            UpdatePlayback(dt);

        if (!isActiveView)
            return;

        if (RecordMode && !ImGui.GetIO().WantTextInput && InputManager.IsPressed(KeybindID.MapEditor_Camera_Record_Toggle))
        {
            if (IsRecording)
                StopRecording();
            else
                StartRecording();
        }

        if (Recording != null)
            UpdateRecording(dt);

        if (RecordMode)
            DrawOverlay();
    }

    private VulkanViewport? ActiveViewport() => View.ViewportHandler.ActiveViewport?.Viewport as VulkanViewport;

    #region Recording

    public void SetRecordMode(bool on)
    {
        if (!on && IsRecording)
            StopRecording();

        RecordMode = on;
    }

    private void StartRecording()
    {
        var viewport = ActiveViewport();
        if (viewport == null)
        {
            Status = LOC.Get("MAP_CameraRecord_Status_No_Viewport");
            return;
        }

        StopPlayback();

        var camera = viewport.ViewportCamera;
        Recording = new CameraClip
        {
            Game = Game.ToString(),
            MapId = CurrentMapId(),
            Created = DateTime.Now,
            CaptureRate = Math.Clamp(CFG.Current.MapEditor.MapEditor_CameraRecord_Capture_Rate, 1f, 240f),
            FovDegrees = camera.FovOverrideDegrees ?? CFG.Current.Viewport.Viewport_Camera_FOV,
            Aspect = viewport.Height > 0 ? viewport.Width / (float)viewport.Height : 16f / 9f
        };

        ToMapLocal = Matrix4x4.Invert(MapToWorld(Recording.MapId), out var inverse) ? inverse : Matrix4x4.Identity;
        RecordingViewport = viewport;
        Elapsed = 0;
        NextSample = 0;
        TakeSample();

        Status = camera.ViewMode != ViewMode.Perspective
            ? LOC.Get("MAP_CameraRecord_Status_Not_Perspective")
            : LOC.Get("MAP_CameraRecord_Status_Recording");
    }

    private void UpdateRecording(float dt)
    {
        if (RecordingViewport == null || Recording == null)
            return;

        Elapsed += dt;

        // One sample per frame at most: the camera only moves once a frame, so more would repeat it. A slow frame
        // takes its sample late, at the time it was really taken.
        if (Elapsed >= NextSample)
        {
            TakeSample();
            var step = 1f / Recording.CaptureRate;
            while (NextSample <= Elapsed)
                NextSample += step;
        }
    }

    private void TakeSample()
    {
        if (RecordingViewport == null || Recording == null)
            return;

        Recording.Samples.Add(ToSample(RecordingViewport.ViewportCamera.CameraTransform, Elapsed));
    }

    private void StopRecording()
    {
        var clip = Recording;
        var viewport = RecordingViewport;
        Recording = null;
        RecordingViewport = null;

        if (clip == null)
            return;

        // The end as it was when the shortcut was pressed
        if (clip.Samples.Count > 0 && clip.Samples[^1].Time < Elapsed)
        {
            if (viewport != null)
                clip.Samples.Add(ToSample(viewport.ViewportCamera.CameraTransform, Elapsed));
        }

        if (clip.Samples.Count < 2 || clip.Duration <= 0)
        {
            Status = LOC.Get("MAP_CameraRecord_Status_Too_Short");
            return;
        }

        if (CFG.Current.MapEditor.MapEditor_CameraRecord_Auto_Smooth)
            clip.Smooth(CFG.Current.MapEditor.MapEditor_CameraRecord_Smooth_Seconds);

        var prefix = string.IsNullOrEmpty(clip.MapId) ? "Camera" : clip.MapId;
        clip.Name = CameraClipStore.UniqueName(Game, $"{prefix}_{clip.Created:yyyyMMdd_HHmmss}");

        try
        {
            CameraClipStore.Save(Game, clip);
            Status = LOC.Get("MAP_CameraRecord_Status_Saved", clip.Name, $"{clip.Duration:0.##}", clip.Samples.Count);
            Smithbox.Log(typeof(CameraRecordTool), Status);
        }
        catch (Exception e)
        {
            Status = LOC.Get("CAMERA_CLIP_Save_Failed", clip.Name);
            Smithbox.LogError(typeof(CameraRecordTool), Status, e);
        }
    }

    /// <summary>The viewport camera as a sample in the recorded map's own space</summary>
    private CameraClipSample ToSample(Renderer.Transform transform, float time)
    {
        var rotation = Quaternion.Normalize(transform.Rotation);
        var forward = Vector3.TransformNormal(Vector3.Transform(Vector3.UnitZ, rotation), ToMapLocal);
        var up = Vector3.TransformNormal(Vector3.Transform(Vector3.UnitY, rotation), ToMapLocal);

        return new CameraClipSample
        {
            Time = time,
            Position = Vector3.Transform(transform.Position, ToMapLocal),
            Rotation = CameraClip.RotationFromView(forward, up, rotation)
        };
    }

    /// <summary>Where a loaded map sits in the viewport's world (identity if it isn't loaded or isn't moved)</summary>
    private Matrix4x4 MapToWorld(string mapId)
    {
        if (string.IsNullOrEmpty(mapId))
            return Matrix4x4.Identity;

        return View.Selection.GetMapContainerFromMapID(mapId)?.RootObject?.GetWorldMatrix() ?? Matrix4x4.Identity;
    }

    /// <summary>The map the camera is over: the selected map if loaded, else the first loaded map, else none.</summary>
    private string CurrentMapId()
    {
        var selected = View.Selection.SelectedMapID;
        if (!string.IsNullOrEmpty(selected) && View.Selection.GetMapContainerFromMapID(selected) != null)
            return selected;

        foreach (var entry in Project.Handler.MapData.PrimaryBank.Maps)
        {
            if (entry.Value?.MapContainer != null)
                return entry.Key.Filename;
        }

        return "";
    }

    private void DrawOverlay()
    {
        var viewport = RecordingViewport ?? ActiveViewport();
        if (viewport == null || viewport.Width <= 0)
            return;

        var text = IsRecording
            ? LOC.Get("MAP_CameraRecord_Overlay_Recording", $"{Elapsed:0.0}", InputManager.GetHint(KeybindID.MapEditor_Camera_Record_Toggle))
            : LOC.Get("MAP_CameraRecord_Overlay_Ready", InputManager.GetHint(KeybindID.MapEditor_Camera_Record_Toggle));

        var scale = DPI.UIScale();
        var draw = ImGui.GetForegroundDrawList();
        var origin = new Vector2(viewport.X + 12 * scale, viewport.Y + viewport.Height - 32 * scale);
        var size = ImGui.CalcTextSize(text);
        var pad = new Vector2(6, 3) * scale;
        var dot = IsRecording ? 10 * scale : 0;

        draw.AddRectFilled(origin - pad, origin + size + pad + new Vector2(dot + (dot > 0 ? 4 * scale : 0), 0),
            ImGui.GetColorU32(new Vector4(0, 0, 0, 0.6f)), 4 * scale);

        var textStart = origin;
        if (IsRecording)
        {
            // A blinking red dot before the text
            var on = (int)(Elapsed * 2) % 2 == 0;
            if (on)
                draw.AddCircleFilled(origin + new Vector2(dot / 2, size.Y / 2), dot / 2, ImGui.GetColorU32(new Vector4(1, 0.15f, 0.15f, 1)));
            textStart += new Vector2(dot + 4 * scale, 0);
        }

        draw.AddText(textStart, ImGui.GetColorU32(new Vector4(1, 1, 1, 1)), text);
    }

    #endregion

    #region Playback

    private void StartPlayback(CameraClip clip)
    {
        if (IsRecording)
            return;

        StopPlayback();

        var viewport = ActiveViewport();
        if (viewport == null || clip.Samples.Count == 0)
            return;

        Playing = clip;
        PlayingViewport = viewport;
        PlayTime = 0;
        PlayToWorld = MapToWorld(clip.MapId);
        viewport.CameraInputLocked = true;

        if (!string.IsNullOrEmpty(clip.MapId) && View.Selection.GetMapContainerFromMapID(clip.MapId) == null)
            Status = LOC.Get("MAP_CameraRecord_Status_Map_Not_Loaded", clip.MapId);

        ApplySample(viewport, clip.Sample(0), PlayToWorld);
    }

    private void UpdatePlayback(float dt)
    {
        if (Playing == null || PlayingViewport == null)
            return;

        PlayTime += dt;
        ApplySample(PlayingViewport, Playing.Sample(PlayTime), PlayToWorld);

        if (PlayTime >= Playing.Duration)
            StopPlayback();
    }

    private void StopPlayback()
    {
        if (PlayingViewport != null)
            PlayingViewport.CameraInputLocked = false;

        Playing = null;
        PlayingViewport = null;
    }

    private static void ApplySample(VulkanViewport viewport, CameraClipSample sample, Matrix4x4 toWorld)
    {
        var forward = Vector3.TransformNormal(sample.Forward, toWorld);
        var up = Vector3.TransformNormal(sample.Up, toWorld);

        viewport.ViewportCamera.CameraTransform.Position = Vector3.Transform(sample.Position, toWorld);
        viewport.ViewportCamera.CameraTransform.Rotation = CameraClip.RotationFromView(forward, up, sample.Rotation);
    }

    #endregion

    #region Tool window

    public void OnToolWindow()
    {
        ImGui.BeginChild("mapCameraRecordToolSection", ImGuiChildFlags.Borders);

        GUI.WrappedText(LOC.Get("MAP_CameraRecord_Description"));

        // Record
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_CameraRecord_Record_Header"), LOC.Get("MAP_CameraRecord_Record_Header_TT"));

        var mode = RecordMode;
        if (ImGui.Checkbox($"{LOC.Get("MAP_CameraRecord_Record_Mode")}##mapCameraRecordMode", ref mode))
            SetRecordMode(mode);
        GUI.Tooltip(LOC.Get("MAP_CameraRecord_Record_Mode_TT", InputManager.GetHint(KeybindID.MapEditor_Camera_Record_Toggle)));

        if (IsRecording)
            GUI.WrappedTextColored(UI.Current.ImGui_Benefit_Text_Color, LOC.Get("MAP_CameraRecord_Status_Recording_Time", $"{Elapsed:0.0}", Recording!.Samples.Count));
        else if (!string.IsNullOrEmpty(Status))
            GUI.WrappedText(Status);

        // Settings
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_CameraRecord_Settings_Header"), LOC.Get("MAP_CameraRecord_Settings_Header_TT"));

        ImGui.BeginDisabled(IsRecording);

        ImGui.SetNextItemWidth(-1);
        ImGui.SliderFloat("##mapCameraRecordRate", ref CFG.Current.MapEditor.MapEditor_CameraRecord_Capture_Rate, 1f, 120f,
            LOC.Get("MAP_CameraRecord_Capture_Rate_Format"));
        CFG.Current.MapEditor.MapEditor_CameraRecord_Capture_Rate = Math.Clamp(CFG.Current.MapEditor.MapEditor_CameraRecord_Capture_Rate, 1f, 240f);
        GUI.Tooltip(LOC.Get("MAP_CameraRecord_Capture_Rate_TT"));

        ImGui.Checkbox($"{LOC.Get("MAP_CameraRecord_Auto_Smooth")}##mapCameraRecordSmooth", ref CFG.Current.MapEditor.MapEditor_CameraRecord_Auto_Smooth);
        GUI.Tooltip(LOC.Get("MAP_CameraRecord_Auto_Smooth_TT"));

        ImGui.BeginDisabled(!CFG.Current.MapEditor.MapEditor_CameraRecord_Auto_Smooth);
        ImGui.SetNextItemWidth(-1);
        ImGui.SliderFloat("##mapCameraRecordSmoothSeconds", ref CFG.Current.MapEditor.MapEditor_CameraRecord_Smooth_Seconds, 0.05f, 2f,
            LOC.Get("MAP_CameraRecord_Smooth_Seconds_Format"));
        CFG.Current.MapEditor.MapEditor_CameraRecord_Smooth_Seconds = Math.Clamp(CFG.Current.MapEditor.MapEditor_CameraRecord_Smooth_Seconds, 0.01f, 10f);
        GUI.Tooltip(LOC.Get("MAP_CameraRecord_Smooth_Seconds_TT"));
        ImGui.EndDisabled();

        ImGui.EndDisabled();

        // Clips
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("MAP_CameraRecord_Clips_Header"), LOC.Get("MAP_CameraRecord_Clips_Header_TT", CameraClipStore.FolderFor(Game)));

        DisplayClips();

        ImGui.EndChild();
    }

    private void DisplayClips()
    {
        var clips = CameraClipStore.Clips(Game);

        if (ImGui.Button($"{LOC.Get("MAP_CameraRecord_Refresh")}##mapCameraRecordRefresh"))
            CameraClipStore.Refresh();
        GUI.Tooltip(LOC.Get("MAP_CameraRecord_Refresh_TT"));

        if (Playing != null)
        {
            ImGui.SameLine();
            if (ImGui.Button($"{LOC.Get("MAP_CameraRecord_Stop_Playback")}##mapCameraRecordStopPlay"))
                StopPlayback();
        }

        if (clips.Count == 0)
        {
            GUI.WrappedText(LOC.Get("MAP_CameraRecord_No_Clips"));
            return;
        }

        if (!ImGui.BeginTable("##mapCameraRecordClips", 3, ImGuiTableFlags.RowBg | ImGuiTableFlags.Borders | ImGuiTableFlags.ScrollY,
                new Vector2(0, Math.Min(10, clips.Count + 1) * ImGui.GetFrameHeightWithSpacing())))
            return;

        var scale = DPI.UIScale();
        ImGui.TableSetupScrollFreeze(0, 1);
        ImGui.TableSetupColumn(LOC.Get("MAP_CameraRecord_Column_Name"));
        ImGui.TableSetupColumn(LOC.Get("MAP_CameraRecord_Column_Length"), ImGuiTableColumnFlags.WidthFixed, 60 * scale);
        ImGui.TableSetupColumn("##actions", ImGuiTableColumnFlags.WidthFixed, 150 * scale);
        ImGui.TableHeadersRow();

        // The list may change under the loop (rename, delete): act on a copy
        foreach (var clip in clips.ToList())
        {
            ImGui.PushID(clip.FilePath);
            ImGui.TableNextRow();

            ImGui.TableNextColumn();
            if (Renaming == clip)
            {
                ImGui.SetNextItemWidth(-1);
                if (FocusRename)
                {
                    ImGui.SetKeyboardFocusHere();
                    FocusRename = false;
                }
                ImGui.InputText("##rename", ref RenameText, 128);
                if (GUI.InputCommitted())
                {
                    CameraClipStore.Rename(Game, clip, RenameText);
                    Renaming = null;
                }
                else if (ImGui.IsItemDeactivated())
                {
                    Renaming = null;
                }
            }
            else
            {
                ImGui.TextUnformatted(clip.Name);
                if (ImGui.IsItemHovered())
                {
                    GUI.Tooltip(LOC.Get("MAP_CameraRecord_Clip_TT", string.IsNullOrEmpty(clip.MapId) ? "-" : clip.MapId,
                        clip.Created.ToString("g"), $"{clip.CaptureRate:0.#}", clip.Samples.Count,
                        clip.SmoothedSeconds > 0 ? $"{clip.SmoothedSeconds:0.##}" : "-"));
                }
            }

            ImGui.TableNextColumn();
            ImGui.TextUnformatted($"{clip.Duration:0.0} s");

            ImGui.TableNextColumn();
            ImGui.BeginDisabled(IsRecording);
            if (ImGui.SmallButton(Playing == clip ? LOC.Get("MAP_CameraRecord_Stop") : LOC.Get("MAP_CameraRecord_Play")))
            {
                if (Playing == clip)
                    StopPlayback();
                else
                    StartPlayback(clip);
            }
            ImGui.EndDisabled();
            GUI.Tooltip(LOC.Get("MAP_CameraRecord_Play_TT"));

            ImGui.SameLine();
            if (ImGui.SmallButton(LOC.Get("MAP_CameraRecord_Rename")))
            {
                Renaming = clip;
                RenameText = clip.Name;
                FocusRename = true;
            }

            ImGui.SameLine();
            var confirming = ConfirmDelete == clip;
            if (confirming)
                ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Invalid_Text_Color);
            if (ImGui.SmallButton(LOC.Get(confirming ? "MAP_CameraRecord_Delete_Confirm" : "MAP_CameraRecord_Delete")))
            {
                if (confirming)
                {
                    if (Playing == clip)
                        StopPlayback();
                    CameraClipStore.Delete(clip);
                    ConfirmDelete = null;
                }
                else
                {
                    ConfirmDelete = clip;
                }
            }
            if (confirming)
                ImGui.PopStyleColor();
            GUI.Tooltip(LOC.Get("MAP_CameraRecord_Delete_TT"));

            ImGui.PopID();
        }

        ImGui.EndTable();
    }

    #endregion
}
