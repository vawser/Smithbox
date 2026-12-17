#nullable enable
using StudioCore.Application;
using StudioCore.Interface;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

namespace StudioCore.Editors.Common;

/// <summary>
/// One moment of a recorded camera clip: where the viewport camera was and how it was turned, at a time in seconds
/// from the clip's start. The rotation is the viewport camera's: it looks along its +Z with its +Y up.
/// </summary>
public struct CameraClipSample
{
    public float Time;
    public Vector3 Position;
    public Quaternion Rotation;

    public Vector3 Forward => Vector3.Normalize(Vector3.Transform(Vector3.UnitZ, Rotation));
    public Vector3 Up => Vector3.Normalize(Vector3.Transform(Vector3.UnitY, Rotation));
}

/// <summary>
/// A clip of the viewport camera's movement, recorded in the Map Editor (Record Camera tool) and used by the Cutscene
/// Editor as a camera's motion. Positions are in the space of the map the Map Editor showed (map-local, as MSB parts
/// are placed), so a clip fits cutscenes shown over the same map. Clips are kept in the Smithbox install folder
/// (<see cref="CameraClipStore" />), so every project of a game can use them.
/// </summary>
public sealed class CameraClip
{
    public string Name = "";

    /// <summary>The project type the clip was recorded in (a <see cref="ProjectType" /> name)</summary>
    public string Game = "";

    /// <summary>The map the clip was recorded over, if one was known</summary>
    public string MapId = "";

    public DateTime Created = DateTime.Now;

    /// <summary>Samples per second the clip was recorded at</summary>
    public float CaptureRate = 30;

    /// <summary>The viewport's vertical field of view (degrees) and width over height while recording</summary>
    public float FovDegrees = 60;
    public float Aspect = 16f / 9f;

    /// <summary>Whether the clip was smoothed when it was saved, and over how many seconds</summary>
    public float SmoothedSeconds;

    /// <summary>In time order, the first at time 0</summary>
    public List<CameraClipSample> Samples = new();

    /// <summary>The path the clip was read from or last written to (not saved in the file)</summary>
    public string FilePath = "";

    public float Duration => Samples.Count > 0 ? Samples[^1].Time : 0;

    /// <summary>
    /// The camera at a time (seconds): position between the samples either side, rotation turned between them along
    /// the shortest way. Before the start or after the end, the first or last sample.
    /// </summary>
    public CameraClipSample Sample(float time)
    {
        if (Samples.Count == 0)
            return new CameraClipSample { Rotation = Quaternion.Identity };

        if (Samples.Count == 1 || time <= Samples[0].Time)
            return Samples[0];

        if (time >= Samples[^1].Time)
            return Samples[^1];

        // Binary search for the last sample at or before the time
        int lo = 0, hi = Samples.Count - 1;
        while (hi - lo > 1)
        {
            var mid = (lo + hi) / 2;
            if (Samples[mid].Time <= time)
                lo = mid;
            else
                hi = mid;
        }

        var a = Samples[lo];
        var b = Samples[hi];
        var span = b.Time - a.Time;
        var u = span > 0 ? (time - a.Time) / span : 0;

        return new CameraClipSample
        {
            Time = time,
            Position = Vector3.Lerp(a.Position, b.Position, u),
            Rotation = Quaternion.Normalize(Quaternion.Slerp(a.Rotation, b.Rotation, u))
        };
    }

    /// <summary>
    /// Smooths the clip in place: each sample becomes the average of the samples within half of
    /// <paramref name="seconds" /> either side (fewer near the ends, so the first and last samples stay where they
    /// are). Rotations are smoothed as their forward and up directions, which are averaged and made square again.
    /// </summary>
    public void Smooth(float seconds)
    {
        if (seconds <= 0 || Samples.Count < 3)
            return;

        var radius = seconds / 2;
        var source = Samples.ToArray();
        var result = new List<CameraClipSample>(source.Length);

        for (var i = 0; i < source.Length; i++)
        {
            var t = source[i].Time;

            // Symmetric about the sample, and no wider than the clip allows on either side
            var reach = MathF.Min(radius, MathF.Min(t - source[0].Time, source[^1].Time - t));

            var position = Vector3.Zero;
            var forward = Vector3.Zero;
            var up = Vector3.Zero;
            var count = 0;

            for (var j = i; j >= 0 && t - source[j].Time <= reach; j--)
            {
                position += source[j].Position;
                forward += source[j].Forward;
                up += source[j].Up;
                count++;
            }

            for (var j = i + 1; j < source.Length && source[j].Time - t <= reach; j++)
            {
                position += source[j].Position;
                forward += source[j].Forward;
                up += source[j].Up;
                count++;
            }

            var sample = source[i];
            sample.Position = position / count;
            sample.Rotation = RotationFromView(forward, up, source[i].Rotation);
            result.Add(sample);
        }

        Samples = result;
        SmoothedSeconds = seconds;
    }

    /// <summary>
    /// The viewport rotation that looks along <paramref name="forward" /> with <paramref name="up" /> up (made square
    /// to it). Directions that cancel out fall back to <paramref name="fallback" />.
    /// </summary>
    public static Quaternion RotationFromView(Vector3 forward, Vector3 up, Quaternion fallback)
    {
        if (forward.LengthSquared() < 1e-8f)
            return fallback;

        var z = Vector3.Normalize(forward);
        var x = Vector3.Cross(up, z);
        if (x.LengthSquared() < 1e-8f)
            return fallback;

        x = Vector3.Normalize(x);
        var y = Vector3.Cross(z, x);

        var basis = new Matrix4x4(
            x.X, x.Y, x.Z, 0,
            y.X, y.Y, y.Z, 0,
            z.X, z.Y, z.Z, 0,
            0, 0, 0, 1);

        return Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(basis));
    }
}

/// <summary>
/// The recorded camera clips, kept in the Smithbox install folder under .smithbox/Camera Clips/&lt;game&gt;/, one
/// JSON file per clip, so they apply to every project of that game. Read again when the folder changes.
/// </summary>
public static class CameraClipStore
{
    public static string RootFolder => Path.Join(AppContext.BaseDirectory, ".smithbox", "Camera Clips");

    public static string FolderFor(ProjectType game) => Path.Join(RootFolder, game.ToString());

    private static readonly Dictionary<ProjectType, List<CameraClip>> Cache = new();

    // Bumped on every write, rename and delete, so lists made from the clips know to refresh
    public static int Generation { get; private set; }

    /// <summary>The clips of a game, newest first. Read from disk the first time, and again after <see cref="Refresh" />.</summary>
    public static IReadOnlyList<CameraClip> Clips(ProjectType game)
    {
        if (Cache.TryGetValue(game, out var cached))
            return cached;

        var clips = new List<CameraClip>();
        var folder = FolderFor(game);

        if (Directory.Exists(folder))
        {
            foreach (var path in Directory.EnumerateFiles(folder, "*.json"))
            {
                if (Load(path) is { } clip)
                    clips.Add(clip);
            }
        }

        clips.Sort((a, b) => b.Created.CompareTo(a.Created));
        Cache[game] = clips;
        return clips;
    }

    /// <summary>Forgets the clips read so far, so the next <see cref="Clips" /> reads the folder again.</summary>
    public static void Refresh()
    {
        Cache.Clear();
        Generation++;
    }

    /// <summary>A name not yet used by a clip of the game, from <paramref name="wanted" /></summary>
    public static string UniqueName(ProjectType game, string wanted)
    {
        var name = SafeName(wanted);
        var folder = FolderFor(game);
        var candidate = name;
        for (var i = 2; File.Exists(Path.Join(folder, candidate + ".json")); i++)
            candidate = $"{name}_{i}";
        return candidate;
    }

    /// <summary>Writes a clip to its game's folder, under its name. Throws on failure.</summary>
    public static void Save(ProjectType game, CameraClip clip)
    {
        clip.Game = game.ToString();
        clip.Name = SafeName(clip.Name);
        var path = Path.Join(FolderFor(game), clip.Name + ".json");

        var dto = new ClipDto
        {
            Name = clip.Name,
            Game = clip.Game,
            MapId = clip.MapId,
            Created = clip.Created,
            CaptureRate = clip.CaptureRate,
            FovDegrees = clip.FovDegrees,
            Aspect = clip.Aspect,
            SmoothedSeconds = clip.SmoothedSeconds,
            Samples = clip.Samples.Select(s => new[]
            {
                s.Time, s.Position.X, s.Position.Y, s.Position.Z, s.Rotation.X, s.Rotation.Y, s.Rotation.Z, s.Rotation.W
            }).ToList()
        };

        ConfigFiles.Write(path, JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = false }));
        clip.FilePath = path;
        Refresh();
    }

    /// <summary>Gives a clip a new name, moving its file. False (and logged) if the name is taken or the move fails.</summary>
    public static bool Rename(ProjectType game, CameraClip clip, string newName)
    {
        newName = SafeName(newName);
        if (string.IsNullOrEmpty(newName) || newName == clip.Name)
            return false;

        var target = Path.Join(FolderFor(game), newName + ".json");
        if (File.Exists(target))
        {
            Smithbox.LogWarning(typeof(CameraClipStore), LOC.Get("CAMERA_CLIP_Rename_Taken", newName));
            return false;
        }

        var oldName = clip.Name;
        try
        {
            clip.Name = newName;
            Save(game, clip);
            var old = Path.Join(FolderFor(game), oldName + ".json");
            if (File.Exists(old))
                File.Delete(old);
            Refresh();
            return true;
        }
        catch (Exception e)
        {
            clip.Name = oldName;
            Smithbox.LogError(typeof(CameraClipStore), LOC.Get("CAMERA_CLIP_Save_Failed", target), e);
            return false;
        }
    }

    /// <summary>Removes a clip's file (the user asked to delete it).</summary>
    public static void Delete(CameraClip clip)
    {
        try
        {
            if (File.Exists(clip.FilePath))
                File.Delete(clip.FilePath);
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(CameraClipStore), LOC.Get("CAMERA_CLIP_Delete_Failed", clip.FilePath), e);
        }

        Refresh();
    }

    private static CameraClip? Load(string path)
    {
        try
        {
            var dto = JsonSerializer.Deserialize<ClipDto>(File.ReadAllText(path));
            if (dto == null)
                return null;

            var clip = new CameraClip
            {
                Name = string.IsNullOrEmpty(dto.Name) ? Path.GetFileNameWithoutExtension(path) : dto.Name,
                Game = dto.Game,
                MapId = dto.MapId,
                Created = dto.Created,
                CaptureRate = dto.CaptureRate,
                FovDegrees = dto.FovDegrees,
                Aspect = dto.Aspect,
                SmoothedSeconds = dto.SmoothedSeconds,
                FilePath = path
            };

            foreach (var s in dto.Samples)
            {
                if (s is not { Length: >= 8 })
                    continue;

                clip.Samples.Add(new CameraClipSample
                {
                    Time = s[0],
                    Position = new Vector3(s[1], s[2], s[3]),
                    Rotation = Quaternion.Normalize(new Quaternion(s[4], s[5], s[6], s[7]))
                });
            }

            clip.Samples.Sort((a, b) => a.Time.CompareTo(b.Time));
            return clip;
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(CameraClipStore), LOC.Get("CAMERA_CLIP_Load_Failed", path), e);
            return null;
        }
    }

    private static string SafeName(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = new string(name.Trim().Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        return string.IsNullOrEmpty(safe) ? "Clip" : safe;
    }

    private sealed class ClipDto
    {
        public int Version { get; set; } = 1;
        public string Name { get; set; } = "";
        public string Game { get; set; } = "";
        public string MapId { get; set; } = "";
        public DateTime Created { get; set; }
        public float CaptureRate { get; set; } = 30;
        public float FovDegrees { get; set; } = 60;
        public float Aspect { get; set; } = 16f / 9f;
        public float SmoothedSeconds { get; set; }

        // Each sample: time, position x y z, rotation quaternion x y z w
        public List<float[]> Samples { get; set; } = new();
    }
}
