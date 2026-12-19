using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.AnimationEditor;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using static StudioCore.Utilities.MCP.McpTools;

namespace StudioCore.Utilities.MCP.Tools;

/// <summary>
/// Read tools for the Animation Editor, P7 of Claude/Documentation/MCP Analysis.md §11. A character's animations are
/// read with <see cref="AnimationEditorBank.Load"/>, which reads the files without opening the character in the
/// editor, on a worker thread (it is safe off the main thread). The last character read is kept, so a run of calls on
/// one character reads it once. Values are the game files' (the editor's unsaved and unexported edits are flagged,
/// not included).
/// </summary>
[McpServerToolType]
public static class McpAnimationTools
{
    private const int MaxListed = 500;

    private static readonly object CacheLock = new();
    private static (ProjectEntry Project, string Name, AnimationCharacter Character) _cache;

    [McpServerTool(Name = "list_animation_characters", Title = "List animated characters", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the characters that have animations (anibnd files), and the character open in the Animation " +
                 "Editor.")]
    public static Task<string> ListAnimationCharacters(
        [Description("Optional: only names containing this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var bank = RequireBank(RequireProject());
            var f = filter?.Trim();
            var names = bank.Characters.Where(n => string.IsNullOrEmpty(f) || n.Contains(f, StringComparison.OrdinalIgnoreCase)).ToList();

            return ToJson(new
            {
                total = names.Count,
                characters = names.Take(MaxListed),
                open = bank.Character?.Name,
                openHasUnsavedChanges = bank.Character != null && bank.HasUnsavedChanges ? true : (bool?)null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "list_animations", Title = "List a character's animations", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists a character's animations: name (e.g. a000_003000), ID, binder, whether its behavior uses it, " +
                 "how many time act events it has, and whether the Animation Editor has edits to it. Characters that " +
                 "share an animation set (e.g. c0000's) list that set's animations.")]
    public static async Task<string> ListAnimations(
        [Description("Character from list_animation_characters, e.g. c3000.")] string character,
        [Description("Optional: only names containing this text.")] string filter = null,
        [Description("Skip this many. Default 0.")] int offset = 0,
        [Description("At most this many. Default 300.")] int limit = 300,
        CancellationToken cancellationToken = default)
    {
        var (c, edited) = await LoadCharacter(character, cancellationToken);
        var f = filter?.Trim();

        lock (CacheLock)
        {
            var clips = c.Clips.Where(x => string.IsNullOrEmpty(f) || x.Name.Contains(f, StringComparison.OrdinalIgnoreCase)).ToList();

            return ToJson(new
            {
                character = c.Name,
                set = string.Equals(c.SetName, c.Name, StringComparison.OrdinalIgnoreCase) ? null : c.SetName,
                total = clips.Count,
                offset,
                animations = clips.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000)).Select(x => new
                {
                    name = x.Name,
                    id = x.AnimationId,
                    binder = System.IO.Path.GetFileName(x.BinderPath),
                    behavior = c.BehaviorClips == null ? (bool?)null : c.IsUsed(x.AnimationId) ? true : (bool?)null,
                    events = c.TimeActs?.For(x.AnimationId)?.Count is > 0 and var n ? n : (int?)null,
                    edited = edited.Contains(x.Name) ? true : (bool?)null
                })
            });
        }
    }

    [McpServerTool(Name = "get_animation", Title = "Read an animation", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads one animation of a character: duration, frame rate and count, blend mode, compression, how " +
                 "many bones it moves, root motion (where the character ends up, and how far it travels), and its time " +
                 "act events. With bones, also samples those bones' local transforms at the given times.")]
    public static async Task<string> GetAnimation(
        [Description("Character from list_animation_characters.")] string character,
        [Description("Animation name (a000_003000) or ID (3000).")] string animation,
        [Description("Optional: bone names to sample.")] string[] bones = null,
        [Description("Optional, with bones: times in seconds. Default the start, middle and end.")] float[] times = null,
        CancellationToken cancellationToken = default)
    {
        var (c, edited) = await LoadCharacter(character, cancellationToken);

        return await Task.Run(() =>
        {
            lock (CacheLock)
            {
                var source = RequireClip(c, animation);
                var entry = source.Entry ?? throw Error($"{source.Name} is new in the Animation Editor and has no file yet.");
                var clip = c.Package.GetClip(entry) ?? throw Error($"{source.Name} could not be read. Check the Smithbox log.");
                var skeleton = c.Skeleton;
                var frameRate = clip.FrameDuration > 0 ? 1 / clip.FrameDuration : 0;

                object rootMotion = null;
                if (clip.RootMotion is { } root)
                {
                    var end = root.Sample(clip.Duration);
                    var travelled = 0f;
                    var previous = root.SampleRaw(0);
                    for (var i = 1; i <= 60; i++)
                    {
                        var next = root.SampleRaw(clip.Duration * i / 60);
                        travelled += Vector3.Distance(new Vector3(previous.X, previous.Y, previous.Z), new Vector3(next.X, next.Y, next.Z));
                        previous = next;
                    }

                    rootMotion = new
                    {
                        end = Format(end.Translation),
                        turn = Round(MathF.Atan2(end.M13, end.M33) * 180 / MathF.PI),
                        travelled = Round(travelled)
                    };
                }

                List<object> samples = null;
                if (bones?.Length > 0)
                {
                    var at = times?.Length > 0 ? times : new[] { 0f, clip.Duration / 2, clip.Duration };
                    samples = new List<object>();

                    foreach (var bone in bones)
                    {
                        var index = Array.FindIndex(skeleton.Names, n => string.Equals(n, bone?.Trim(), StringComparison.OrdinalIgnoreCase));
                        if (index < 0)
                            throw Error($"{c.Name}'s skeleton has no bone '{bone}'. Use get_animation_skeleton.");

                        var track = index < clip.BoneToTrack.Length ? clip.BoneToTrack[index] : -1;
                        samples.Add(new
                        {
                            bone = skeleton.Names[index],
                            animated = track >= 0,
                            at = at.Take(32).Select(t =>
                            {
                                var frame = clip.FrameDuration > 0 ? Math.Clamp(t, 0, clip.Duration) / clip.FrameDuration : 0;
                                var x = track >= 0 ? clip.Sample(track, frame) : skeleton.ReferencePose[index].ToBlendable();
                                return new
                                {
                                    time = Round(t),
                                    translation = Format(x.Translation),
                                    rotation = Format(x.Rotation),
                                    scale = Format(x.Scale)
                                };
                            })
                        });
                    }
                }

                var events = c.TimeActs?.For(source.AnimationId);

                return ToJson(new
                {
                    character = c.Name,
                    animation = source.Name,
                    id = source.AnimationId,
                    binder = System.IO.Path.GetFileName(source.BinderPath),
                    duration = Round(clip.Duration),
                    frameRate = Round(frameRate),
                    frames = clip.FrameCount,
                    blend = clip.BlendMode.ToString(),
                    compression = clip switch
                    {
                        HavokSplineClip => "spline",
                        HavokInterleavedClip => "interleaved or quantized",
                        _ => clip.GetType().Name
                    },
                    animatedBones = clip.BoneToTrack.Count(t => t >= 0),
                    skeletonBones = skeleton.BoneCount,
                    rootMotion,
                    behavior = c.BehaviorClips == null ? (bool?)null : c.IsUsed(source.AnimationId),
                    importsEventsFrom = c.TimeActs?.ImportedFrom(source.AnimationId) is { } from ? AnimationEditorBank.FormatAnimationName(c.Package.Game, from) : null,
                    events = events?.Take(200).Select(e => new
                    {
                        type = e.Type,
                        name = c.TimeActs.NameOf(e.Type),
                        start = Round(e.Start),
                        end = e.OpenEnded ? (float?)null : Round(e.End)
                    }),
                    edited = edited.Contains(source.Name) ? true : (bool?)null,
                    note = edited.Contains(source.Name) ? "The Animation Editor has unsaved or unexported edits to this animation; these values are the files'." : null,
                    samples
                });
            }
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_animation_skeleton", Title = "Read a character's skeleton", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists a character's animation skeleton: each bone's index, name, parent and reference pose, and its " +
                 "float slots.")]
    public static async Task<string> GetAnimationSkeleton(
        [Description("Character from list_animation_characters.")] string character,
        [Description("Optional: only bones whose name contains this text.")] string filter = null,
        CancellationToken cancellationToken = default)
    {
        var (c, _) = await LoadCharacter(character, cancellationToken);
        var f = filter?.Trim();

        lock (CacheLock)
        {
            var s = c.Skeleton;
            var bones = Enumerable.Range(0, s.BoneCount)
                .Where(i => string.IsNullOrEmpty(f) || s.Names[i].Contains(f, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return ToJson(new
            {
                character = c.Name,
                skeleton = s.Name,
                total = bones.Count,
                bones = bones.Take(MaxListed).Select(i => new
                {
                    index = i,
                    name = s.Names[i],
                    parent = s.Parents[i] >= 0 ? s.Names[s.Parents[i]] : null,
                    translation = i < s.ReferencePose.Length ? Format(s.ReferencePose[i].ToBlendable().Translation) : null
                }),
                floatSlots = s.FloatSlotCount > 0 ? s.FloatSlots : null
            });
        }
    }

    #region Helpers
    private static AnimationEditorBank RequireBank(ProjectEntry project)
    {
        var bank = project.Handler?.AnimationEditor?.View?.Bank
            ?? throw Error("The Animation Editor is not enabled for this project.");

        if (!AnimationPackage.IsSupportedGame(bank.Game))
            throw Error($"The Animation Editor doesn't support {bank.Game}.");

        return bank;
    }

    /// <summary>The character's animations, read once (on a worker thread) and kept; and the clips the editor has edits to</summary>
    private static async Task<(AnimationCharacter Character, HashSet<string> Edited)> LoadCharacter(string character, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(character))
            throw Error("A character is required (e.g. c3000). Use list_animation_characters.");

        var (project, bank, name, edited) = await McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var bank = RequireBank(project);
            var name = bank.Characters.FirstOrDefault(n => n.Equals(character.Trim(), StringComparison.OrdinalIgnoreCase))
                ?? throw Error($"No animated character '{character}'. Use list_animation_characters.");

            var edited = bank.Character != null && bank.Character.Name.Equals(name, StringComparison.OrdinalIgnoreCase)
                ? bank.EditedClips.Select(x => x.Name).Concat(bank.DeletedClips.Select(x => x.Name)).ToHashSet(StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            return (project, bank, name, edited);
        }, ct);

        lock (CacheLock)
        {
            if (_cache.Character != null && _cache.Project == project && _cache.Name == name)
                return (_cache.Character, edited);
        }

        var loaded = await Task.Run(() => bank.Load(name, bank.KindOf(name), out var reason)
            ?? throw Error($"{name}'s animations could not be read: {reason ?? "see the Smithbox log"}."), ct);

        lock (CacheLock)
        {
            _cache.Character?.Dispose();
            _cache = (project, name, loaded);
            return (loaded, edited);
        }
    }

    private static AnimationClipSource RequireClip(AnimationCharacter c, string animation)
    {
        if (string.IsNullOrWhiteSpace(animation))
            throw Error("An animation (name or ID) is required. Use list_animations.");

        var t = animation.Trim();
        var clip = c.Clips.FirstOrDefault(x => x.Name.Equals(t, StringComparison.OrdinalIgnoreCase));

        if (clip == null && long.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            clip = c.Clips.FirstOrDefault(x => x.AnimationId == id);

        return clip ?? throw Error($"{c.Name} has no animation '{t}'. Use list_animations.");
    }

    private static float Round(float v) => MathF.Round(v, 4);

    private static string Format(Vector3 v) => string.Create(CultureInfo.InvariantCulture, $"{Round(v.X)}, {Round(v.Y)}, {Round(v.Z)}");

    private static string Format(Quaternion q) => string.Create(CultureInfo.InvariantCulture, $"{Round(q.X)}, {Round(q.Y)}, {Round(q.Z)}, {Round(q.W)}");
    #endregion
}
