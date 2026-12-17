#nullable enable
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors.CutsceneEditor;

/// <summary>What the cut's clips do over a new length (Cutscene Cut Length Plan.md, D1)</summary>
public enum CutsceneLengthMode
{
    // Played at their speed, holding their last pose when lengthened, cut off when shortened
    Hold,

    // Played at their speed, starting over when lengthened, cut off when shortened
    Loop,

    // Played over the new length: slower when lengthened, faster when shortened. Events and keys move with them.
    Stretch
}

/// <summary>What a cut length change does, for the dialog's preview and the log</summary>
public sealed class CutsceneLengthPreview
{
    public int OldLast;
    public int NewLast;

    // Events ending with the cut, which follow its new end
    public int Extended;

    // Events cut to end at the new end
    public List<MQB.Event> Trimmed = new();

    // Events starting past the new end, which go (D2)
    public List<MQB.Event> Removed = new();

    // Transform keys and sequence points past their event's new end
    public int KeysDropped;

    // Camera keys past the new end
    public int CameraKeysDropped;
}

/// <summary>
/// A cut length change worked out and ready to apply: its Havok files already re-encoded (the slow part, safe on a
/// worker thread), its MQB edits made when the action runs.
/// </summary>
public sealed class CutsceneLengthChange
{
    public required CutsceneFile File;
    public required MQB.Cut Cut;
    public required int OldLast;
    public required int NewLast;
    public required float Fps;
    public required StudioCore.Application.ProjectType Game;
    public required CutsceneLengthMode Mode;
    public required CutsceneLengthPreview Preview;
    public List<string> Folders = new();
    // The Havok files as they are (working, base), and as re-encoded
    public List<(string Key, byte[] Working, byte[] Base)> Sources = new();
    public List<(string Key, byte[] Working, byte[] Base)> Havok = new();

    // Bindings left as they were, and what was written, for the log
    public List<string> Problems = new();
    public List<string> Written = new();
}

/// <summary>
/// Changing a cut's length (Claude/Documentation/Cutscene Cut Length Plan.md). From the survey (§2.1):
/// <list type="bullet">
/// <item><c>Cut.Duration</c> is the cut's last frame D: it plays frames 0..D, and the events that span it run
/// <c>0 + (D + 1)</c>. An event "ends with the cut" when <c>StartFrame + Duration == D + 1</c>.</item>
/// <item>Every item that ends with the cut keeps its own offset to D, so one rule serves every game: a moving clip
/// has D + 1 frames in ER, AC6 and NR and D + 2 in SDT and DS3, a still clip is 2 frames over the cut's time, and
/// offset.sib's last key sits on the clip's last frame. With Δ = new D - old D, each moves by Δ (a clip by Δ × its
/// own fps / the cutscene's).</item>
/// <item>Transform keys and sequence points are in frames from their event's start.</item>
/// </list>
/// </summary>
public static class CutsceneLength
{
    public static bool EndsWithCut(MQB.Event e, int last) => e.StartFrame + e.Duration == last + 1;

    /// <summary>The cut folders (cutNNNN) its HKT events name: where its Havok files are</summary>
    public static List<string> Folders(MQB mqb, MQB.Cut cut) =>
        cut.Timelines.SelectMany(t => t.Events)
            .Where(e => e.ResourceIndex >= 0 && e.ResourceIndex < mqb.Resources.Count
                        && mqb.Resources[e.ResourceIndex].Type == CutsceneResourceTypes.Animation)
            .Select(e => CutsceneFile.CutFolderOf(mqb.Resources[e.ResourceIndex].Path))
            .OfType<string>()
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

    /// <summary>
    /// Works out a length change, on the UI thread: previews the MQB edits and takes the cut's Havok files (working and
    /// base) to re-encode. Then <see cref="Encode" /> (slow, safe on a worker) and <see cref="ToAction" />.
    /// </summary>
    public static CutsceneLengthChange Gather(ProjectEntry project, CutsceneFile file, MQB.Cut cut, int newLast,
        CutsceneLengthMode mode)
    {
        var mqb = file.Mqb ?? throw new InvalidOperationException($"{file.Name} isn't loaded.");
        if (newLast < 1)
            throw new ArgumentOutOfRangeException(nameof(newLast), "A cut needs at least 2 frames.");

        var change = new CutsceneLengthChange
        {
            File = file,
            Cut = cut,
            OldLast = cut.Duration,
            NewLast = newLast,
            Mode = mode,
            Fps = mqb.Framerate > 0 ? mqb.Framerate : 30,
            Game = project.Descriptor.ProjectType,
            Preview = PreviewMqb(cut, newLast, mode),
            Folders = Folders(mqb, cut)
        };

        foreach (var folder in change.Folders)
        {
            if (mode != CutsceneLengthMode.Stretch)
                foreach (var (_, keys) in file.CameraKeysIn(folder))
                    change.Preview.CameraKeysDropped += keys.Keys.Count(k => k.Frame > newLast);

            change.Sources.AddRange(file.FolderFiles(project, folder));
        }

        return change;
    }

    /// <summary>Re-encodes the gathered Havok files over the new length. Throws if one can't be read or written.</summary>
    public static void Encode(CutsceneLengthChange change)
    {
        change.Havok.Clear();
        foreach (var (key, working, baseFile) in change.Sources)
        {
            var newWorking = Resample(change.Game, working, change.OldLast, change.NewLast, change.Fps, change.Mode,
                key, change.Problems, change.Written);
            var newBase = ReferenceEquals(baseFile, working) || baseFile.AsSpan().SequenceEqual(working)
                ? newWorking
                : Resample(change.Game, baseFile, change.OldLast, change.NewLast, change.Fps, change.Mode, key + " (base)",
                    change.Problems, null);
            change.Havok.Add((key, newWorking, newBase));
        }
    }

    /// <summary>
    /// The undoable action that applies a prepared change: the MQB edits, the camera keys, and the Havok files, as one
    /// step. The shown cut is built again (<see cref="CutsceneFile.RebuildVersion" />).
    /// </summary>
    public static CutsceneEditAction ToAction(ProjectEntry project, CutsceneLengthChange change)
    {
        var file = change.File;
        var cut = change.Cut;
        var mqbBefore = MqbState.Capture(cut);
        var foldersBefore = change.Folders.Select(f => file.CaptureFolder(project, f)).ToList();

        return new CutsceneEditAction(file,
            () =>
            {
                var oldLast = cut.Duration;
                ApplyMqb(cut, change.NewLast, change.Mode);
                foreach (var folder in change.Folders)
                    foreach (var (_, keys) in file.CameraKeysIn(folder))
                        ApplyCameraKeys(keys, oldLast, change.NewLast, change.Mode);
                file.KeysChanged();
                file.SetFolderFiles(change.Havok);
                file.RebuildVersion++;
            },
            () =>
            {
                mqbBefore.Restore(cut);
                foreach (var state in foldersBefore)
                    file.RestoreFolder(state);
                file.RebuildVersion++;
            });
    }

    // ---- MQB

    /// <summary>What <see cref="ApplyMqb" /> would do, run on a copy of the cut</summary>
    public static CutsceneLengthPreview PreviewMqb(MQB.Cut cut, int newLast, CutsceneLengthMode mode)
    {
        var copy = new MQB.Cut
        {
            Name = cut.Name,
            Duration = cut.Duration,
            Timelines = cut.Timelines.Select(t => new MQB.Timeline
            {
                ParentIndex = t.ParentIndex,
                Events = t.Events.Select(CutsceneMqbOps.Clone).ToList(),
                Parameters = t.Parameters.Select(CutsceneMqbOps.Clone).ToList()
            }).ToList()
        };

        // Copies back to the cut's own events, by place
        var original = new Dictionary<MQB.Event, MQB.Event>(ReferenceEqualityComparer.Instance);
        for (var t = 0; t < cut.Timelines.Count; t++)
            for (var i = 0; i < cut.Timelines[t].Events.Count; i++)
                original[copy.Timelines[t].Events[i]] = cut.Timelines[t].Events[i];

        var preview = ApplyMqb(copy, newLast, mode);
        preview.Trimmed = preview.Trimmed.Select(e => original[e]).ToList();
        preview.Removed = preview.Removed.Select(e => original[e]).ToList();
        return preview;
    }

    /// <summary>Sets the cut's last frame and moves its events and keys as the mode says</summary>
    public static CutsceneLengthPreview ApplyMqb(MQB.Cut cut, int newLast, CutsceneLengthMode mode)
    {
        var oldLast = cut.Duration;
        var preview = new CutsceneLengthPreview { OldLast = oldLast, NewLast = newLast };

        foreach (var timeline in cut.Timelines)
        {
            // Timeline parameters belong to its event when it has just one (98% of vanilla timelines)
            var timelineSequences = timeline.Events.Count == 1 ? timeline.Parameters.SelectMany(p => p.Sequences).ToList() : [];

            foreach (var e in timeline.Events.ToList())
            {
                var sequences = e.Parameters.SelectMany(p => p.Sequences).Concat(timelineSequences).ToList();
                var start = e.StartFrame;
                var oldDuration = e.Duration;
                var end = start + oldDuration;

                if (mode == CutsceneLengthMode.Stretch)
                {
                    var newStart = Scale(start, oldLast, newLast);
                    var newEnd = end == oldLast + 1 ? newLast + 1 : Math.Max(newStart + 1, Scale(end, oldLast, newLast));
                    e.StartFrame = newStart;
                    CutsceneMqbOps.SetDuration(e, newEnd - newStart);
                    if (end == oldLast + 1)
                        preview.Extended++;

                    foreach (var key in e.Transforms)
                        key.Frame = Scale(start + key.Frame, oldLast, newLast) - newStart;
                    foreach (var s in sequences)
                        foreach (var p in s.Points)
                            p.Unk08 = (int)MathF.Round(Scale(start + p.Unk08, oldLast, newLast)) - newStart;
                    continue;
                }

                // Already past the end (vanilla has 10-72 per game): keeps its offset to the end, so it plays as it did
                if (start > oldLast)
                {
                    e.StartFrame = start + (newLast - oldLast);
                    continue;
                }

                // Was in the cut, and now starts after it (D2)
                if (start > newLast)
                {
                    timeline.Events.Remove(e);
                    preview.Removed.Add(e);
                    continue;
                }

                // Ending with the cut, or running past its end (sounds and effects cut off by it): the end keeps its
                // offset to the cut's
                int newDuration;
                if (end >= oldLast + 1)
                {
                    newDuration = oldDuration + (newLast - oldLast);
                    preview.Extended++;
                }
                else if (end > newLast + 1 && newLast < oldLast)
                {
                    newDuration = newLast + 1 - start;
                    preview.Trimmed.Add(e);
                }
                else
                {
                    continue;
                }

                if (newDuration == oldDuration)
                    continue;

                CutsceneMqbOps.SetDuration(e, newDuration);
                preview.KeysDropped += FitTransforms(e.Transforms, oldDuration, newDuration);
                foreach (var s in sequences)
                    preview.KeysDropped += FitPoints(s.Points, oldDuration, newDuration);
            }
        }

        cut.Duration = newLast;
        return preview;
    }

    private static float Scale(float frame, int oldLast, int newLast) =>
        oldLast <= 0 ? frame : frame * newLast / oldLast;

    private static int Scale(int frame, int oldLast, int newLast) =>
        (int)MathF.Round(Scale((float)frame, oldLast, newLast));

    /// <summary>
    /// An event's transform keys over its new duration (Hold, Loop). A last key at or past the event's last frame
    /// keeps its offset to the end: lengthening adds a copy of it that far past the new end (the value holds), and
    /// shortening drops the keys past that point, with one at it taken from the keys around it if none was there.
    /// Shortening back after lengthening gives the keys as they were. Returns the keys dropped.
    /// </summary>
    private static int FitTransforms(List<MQB.Transform> keys, int oldDuration, int newDuration)
    {
        if (keys.Count == 0)
            return 0;

        keys.Sort((a, b) => a.Frame.CompareTo(b.Frame));
        var last = keys[^1];
        var over = Math.Max(0, last.Frame - (oldDuration - 1));

        if (newDuration > oldDuration)
        {
            if (last.Frame >= oldDuration - 1)
            {
                var copy = CutsceneMqbOps.Clone(last);
                copy.Frame = last.Frame + (newDuration - oldDuration);
                keys.Add(copy);
            }

            return 0;
        }

        var limit = newDuration - 1 + over;
        var firstPast = keys.FindIndex(k => k.Frame > limit);
        if (firstPast < 0)
            return 0;

        var past = keys[firstPast];
        var before = firstPast > 0 ? keys[firstPast - 1] : null;
        var dropped = keys.Count - firstPast;
        keys.RemoveRange(firstPast, dropped);

        if (before == null || before.Frame < limit)
        {
            var at = before == null ? CutsceneMqbOps.Clone(past) : Lerp(before, past, (limit - before.Frame) / (past.Frame - before.Frame));
            at.Frame = limit;
            keys.Add(at);
        }

        return dropped;
    }

    private static MQB.Transform Lerp(MQB.Transform a, MQB.Transform b, float t) => new()
    {
        Translation = Vector3.Lerp(a.Translation, b.Translation, t),
        Unk10 = Vector3.Lerp(a.Unk10, b.Unk10, t),
        Unk1C = Vector3.Lerp(a.Unk1C, b.Unk1C, t),
        Rotation = Vector3.Lerp(a.Rotation, b.Rotation, t),
        Unk34 = Vector3.Lerp(a.Unk34, b.Unk34, t),
        Unk40 = Vector3.Lerp(a.Unk40, b.Unk40, t),
        Scale = Vector3.Lerp(a.Scale, b.Scale, t),
        Unk58 = Vector3.Lerp(a.Unk58, b.Unk58, t),
        Unk64 = Vector3.Lerp(a.Unk64, b.Unk64, t)
    };

    /// <summary>As <see cref="FitTransforms" />, for a parameter sequence's points (frame in <c>Unk08</c>)</summary>
    private static int FitPoints(List<MQB.Parameter.Sequence.Point> points, int oldDuration, int newDuration)
    {
        if (points.Count == 0)
            return 0;

        points.Sort((a, b) => a.Unk08.CompareTo(b.Unk08));
        var last = points[^1];
        var over = Math.Max(0, last.Unk08 - (oldDuration - 1));

        if (newDuration > oldDuration)
        {
            if (last.Unk08 >= oldDuration - 1)
                points.Add(Copy(last, last.Unk08 + (newDuration - oldDuration)));
            return 0;
        }

        var limit = newDuration - 1 + over;
        var firstPast = points.FindIndex(p => p.Unk08 > limit);
        if (firstPast < 0)
            return 0;

        var past = points[firstPast];
        var before = firstPast > 0 ? points[firstPast - 1] : null;
        var dropped = points.Count - firstPast;
        points.RemoveRange(firstPast, dropped);

        if (before == null || before.Unk08 < limit)
        {
            var at = Copy(before ?? past, limit);
            if (before != null && before.Value is float a && past.Value is float b)
                at.Value = a + (b - a) * (limit - before.Unk08) / (past.Unk08 - before.Unk08);
            points.Add(at);
        }

        return dropped;
    }

    private static MQB.Parameter.Sequence.Point Copy(MQB.Parameter.Sequence.Point p, int frame) => new()
    {
        Value = p.Value,
        Unk08 = frame,
        Unk10 = p.Unk10,
        Unk14 = p.Unk14
    };

    /// <summary>A camera's keys over the new length: past the end dropped (Hold, Loop), or scaled (Stretch)</summary>
    public static void ApplyCameraKeys(CutsceneCameraKeys keys, int oldLast, int newLast, CutsceneLengthMode mode)
    {
        if (mode == CutsceneLengthMode.Stretch)
        {
            foreach (var key in keys.Keys)
                key.Frame = Scale(key.Frame, oldLast, newLast);

            // Keys scaled onto one frame: the later wins, as a key set on a frame replaces the one there
            keys.Keys = keys.Keys.GroupBy(k => k.Frame).Select(g => g.Last()).ToList();
        }
        else
        {
            keys.Keys.RemoveAll(k => k.Frame > newLast);
        }

        keys.Sort();
    }

    /// <summary>The cut's events, their frames, keys and sequence points as they are, for undo</summary>
    private sealed class MqbState
    {
        private int Duration;
        private readonly List<(MQB.Timeline Timeline, List<MQB.Event> Events)> Timelines = new();
        private readonly List<EventState> Events = new();

        private sealed record EventState(MQB.Event Event, int Start, int Duration, int Unk18, int Unk1C,
            List<MQB.Transform> Transforms, List<(MQB.Parameter.Sequence Sequence, List<MQB.Parameter.Sequence.Point> Points)> Points);

        public static MqbState Capture(MQB.Cut cut)
        {
            var state = new MqbState { Duration = cut.Duration };
            foreach (var timeline in cut.Timelines)
            {
                state.Timelines.Add((timeline, timeline.Events.ToList()));
                var timelineSequences = timeline.Parameters.SelectMany(p => p.Sequences);

                foreach (var e in timeline.Events)
                {
                    var sequences = e.Parameters.SelectMany(p => p.Sequences).Concat(timelineSequences);
                    state.Events.Add(new EventState(e, e.StartFrame, e.Duration, e.Unk18, e.Unk1C,
                        e.Transforms.Select(CutsceneMqbOps.Clone).ToList(),
                        sequences.Select(s => (s, s.Points.Select(p => Copy(p, p.Unk08)).ToList())).ToList()));
                }
            }

            return state;
        }

        public void Restore(MQB.Cut cut)
        {
            cut.Duration = Duration;
            foreach (var (timeline, events) in Timelines)
                timeline.Events = events.ToList();

            foreach (var s in Events)
            {
                s.Event.StartFrame = s.Start;
                s.Event.Duration = s.Duration;
                s.Event.Unk18 = s.Unk18;
                s.Event.Unk1C = s.Unk1C;
                s.Event.Transforms = s.Transforms.Select(CutsceneMqbOps.Clone).ToList();
                foreach (var (sequence, points) in s.Points)
                    sequence.Points = points.Select(p => Copy(p, p.Unk08)).ToList();
            }
        }
    }

    // ---- Havok

    /// <summary>
    /// A cut Havok file with every bound clip over the new length. A moving clip gets Δ × its own fps / the
    /// cutscene's frames more (or fewer), its poses taken as the mode says; a still clip (2 frames over the cut's time)
    /// keeps its 2 poses over a duration Δ / fps longer. Interleaved clips stay interleaved; spline and quantized ones
    /// are encoded as spline where it holds them within tolerance, else interleaved. A binding with no skeleton or no
    /// readable clip is left as it is and named in <paramref name="problems" />.
    /// </summary>
    public static byte[] Resample(ProjectType game, byte[] hkx, int oldLast, int newLast, float fps,
        CutsceneLengthMode mode, string where, List<string> problems, List<string>? written)
    {
        var delta = newLast - oldLast;
        var tracks = new Dictionary<string, HavokSceneTrack>(StringComparer.Ordinal);
        foreach (var track in HavokAnimationReader.ReadScene(game, hkx, null))
            tracks.TryAdd(track.Skeleton.Name, track);

        var document = Havok.Files.HavokFile.Read(hkx, HavokAnimationReader.ProfileOf(game));
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var binding in document.ObjectsOf<Havok.Shared.IHavokAnimationBinding>().ToList())
        {
            var name = binding.OriginalSkeletonName;
            if (binding.Animation is not { } animation)
                continue;

            if (name == null || !tracks.TryGetValue(name, out var track) || track.Clip is not { } clip)
            {
                problems.Add($"{where}: {name ?? "(unnamed)"} has no skeleton or readable clip, left at its old length");
                continue;
            }

            // ReplaceClip and ReadScene both take the first binding of a name: a second (SDT s11_01_0000 cut0010 has one, a
            // 1-bone prop) can be neither read nor written by it
            if (!seen.Add(name))
            {
                problems.Add($"{where}: a second {name} binding (sharing its skeleton name) left at its old length");
                continue;
            }

            var skeleton = track.Skeleton;
            var trackCount = animation.TransformTrackCount;
            var floatCount = animation.FloatTrackCount;
            var oldFrames = Math.Max(1, clip.FrameCount);
            var frameDuration = clip.FrameDuration;
            var still = oldFrames == 2 && frameDuration > 1.5f / fps;

            int newFrames;
            float newFrameDuration;
            Func<float, float> map;
            if (still)
            {
                newFrames = 2;
                newFrameDuration = mode == CutsceneLengthMode.Stretch && oldLast > 0
                    ? frameDuration * newLast / oldLast
                    : frameDuration + delta / fps;
                newFrameDuration = Math.Max(newFrameDuration, 1 / fps);
                map = f => f;
            }
            else
            {
                newFrames = Math.Max(2, oldFrames + (int)MathF.Round(delta * (1 / frameDuration) / fps));
                newFrameDuration = frameDuration;
                var oldLastFrame = oldFrames - 1;
                var newLastFrame = newFrames - 1;
                map = mode switch
                {
                    CutsceneLengthMode.Loop => f => f % oldFrames,
                    CutsceneLengthMode.Stretch => f => f * oldLastFrame / newLastFrame,
                    _ => f => MathF.Min(f, oldLastFrame)
                };
            }

            // The skeleton slot each float track drives, for its reference value where the track has none
            var trackToSlot = new int[floatCount];
            Array.Fill(trackToSlot, -1);
            for (var slot = 0; slot < clip.SlotToFloatTrack.Length; slot++)
                if (clip.SlotToFloatTrack[slot] is var t && t >= 0 && t < floatCount)
                    trackToSlot[t] = slot;

            HavokTransformData Sample(int t, float f)
            {
                var x = clip.Sample(t, map(f));
                return new HavokTransformData { Translation = x.Translation, Rotation = x.Rotation, Scale = x.Scale };
            }

            float SampleFloat(int t, float f) => clip.SampleFloat(t, map(f))
                                                 ?? (trackToSlot[t] >= 0 && trackToSlot[t] < skeleton.ReferenceFloats.Length
                                                     ? skeleton.ReferenceFloats[trackToSlot[t]]
                                                     : 0);

            var format = animation is Havok.Shared.IHavokInterleavedAnimation ? HavokClipFormat.Interleaved : HavokClipFormat.Auto;
            try
            {
                var result = HavokClipWriter.ReplaceClip(document, name, newFrames, trackCount, floatCount, Sample,
                    SampleFloat, newFrameDuration, format);
                written?.Add($"{where}: {name} {oldFrames} -> {newFrames} frames{(still ? " (still)" : "")}, {result.Format} {result.DataBytes} bytes");
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or NotSupportedException)
            {
                problems.Add($"{where}: {name} couldn't be written ({ex.Message}), left at its old length");
            }
        }

        return Havok.Files.HavokFile.Write(document);
    }
}
