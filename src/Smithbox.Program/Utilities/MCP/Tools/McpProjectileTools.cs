using Andre.Formats;
using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Editors.ProjectileEditor;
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
/// MCP tools for the Projectile Editor, P6 of Claude/Documentation/MCP Analysis.md §11. Projectiles are bullet and
/// spell param rows: they are edited with the param tools (set_param_fields), and saved and undone as 'params'. These
/// tools read a projectile's relations and run the editor's flight simulation, which is pure maths and needs no
/// viewport.
/// </summary>
[McpServerToolType]
public static class McpProjectileTools
{
    private const int MaxTracks = 200;
    private const int MaxDamage = 200;

    [McpServerTool(Name = "list_projectiles", Title = "List projectiles", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Lists the projectile params (bullets, then spells) or, with param, that param's rows. Edit a row " +
                 "with set_param_fields; see it fly with simulate_projectile.")]
    public static Task<string> ListProjectiles(
        [Description("Optional: a param from the list, to list its rows.")] string param = null,
        [Description("Optional, with param: only rows whose ID or name contains this text.")] string filter = null,
        [Description("Skip this many rows. Default 0.")] int offset = 0,
        [Description("At most this many rows. Default 200.")] int limit = 200,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            RequireProjectileEditor(project);

            if (string.IsNullOrWhiteSpace(param))
            {
                return ToJson(new
                {
                    @params = ProjectileParams.GetProjectileParams(project).Select(p => new
                    {
                        param = p,
                        kind = ProjectileParams.IsSpellParam(project, p) ? "spell" : "bullet",
                        rows = ProjectileParams.GetParam(project, p)?.Rows.Count
                    }),
                    spellBullets = ProjectileParams.GetSpellParamName(project) != null ? ProjectileParamName(project) : null
                });
            }

            var (name, p) = RequireParam(project, param);
            var f = filter?.Trim();
            var rows = p.Rows
                .Where(r => string.IsNullOrEmpty(f) || r.ID.ToString(CultureInfo.InvariantCulture).Contains(f, StringComparison.Ordinal)
                            || r.Name?.Contains(f, StringComparison.OrdinalIgnoreCase) == true)
                .ToList();

            return ToJson(new
            {
                param = name,
                total = rows.Count,
                offset,
                rows = rows.Skip(Math.Max(0, offset)).Take(Math.Clamp(limit, 1, 1000))
                    .Select(r => new { id = r.ID, name = string.IsNullOrEmpty(r.Name) ? null : r.Name })
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "get_projectile", Title = "Read a projectile", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Reads a projectile row as the simulation sees it: for a bullet, its flight values (life, speed, " +
                 "gravity, homing, volleys…), attack, effects and child bullets (with whether each row exists); for " +
                 "a spell, the bullets it casts. Field values themselves are read with get_param_row.")]
    public static Task<string> GetProjectile(
        [Description("Projectile param from list_projectiles.")] string param,
        [Description("Row ID.")] int row,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            RequireProjectileEditor(project);
            var (name, p) = RequireParam(project, param);
            var r = p[row] ?? throw Error($"{name} has no row {row}.");

            if (ProjectileParams.IsSpellParam(project, name))
            {
                var bullets = ProjectileParams.GetSpellBulletParam(project);

                return ToJson(new
                {
                    param = name,
                    row = r.ID,
                    name = r.Name,
                    kind = "spell",
                    bulletParam = ProjectileParamName(project),
                    bullets = BulletDefinition.GetSpellBullets(r).Select(b => new
                    {
                        id = b.Id,
                        slot = b.Slot.ToString(),
                        exists = bullets?[b.Id] != null,
                        name = bullets?[b.Id]?.Name
                    })
                });
            }

            if (!BulletDefinition.IsReadable(r))
                throw Error($"The simulation can't read {name} rows in this game yet.");

            var definition = BulletDefinition.FromRow(r, id => FindAttack(project, id));
            var attackRow = ProjectileParams.FindAttackRow(project, ProjectileParams.GetAttackId(r), out var attackParam);

            return ToJson(new
            {
                param = name,
                row = r.ID,
                name = r.Name,
                kind = "bullet",
                attack = ProjectileParams.GetAttackId(r) is var a && a >= 0
                    ? new { id = a, param = attackParam, exists = attackRow != null, name = attackRow?.Name }
                    : null,
                flightEffect = ProjectileParams.GetFlightEffect(r) is var fe && fe > 0 ? fe : (int?)null,
                hitEffect = ProjectileParams.GetHitEffect(r) is var he && he > 0 ? he : (int?)null,
                children = ProjectileParams.GetChildBullets(r).Select(c => new
                {
                    field = c.Field,
                    id = c.Id,
                    exists = p[c.Id] != null,
                    name = p[c.Id]?.Name
                }),
                flight = definition
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "simulate_projectile", Title = "Simulate a projectile", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Runs the Projectile Editor's flight simulation for a bullet or spell row, including unsaved param " +
                 "edits: every projectile spawned (chains, intervals, volleys), when and how each ended, where it went, " +
                 "and the hits it did. The shooter stands at the origin facing +Z, Y up. Settings default to the " +
                 "editor's; any given here apply to this run only.")]
    public static Task<string> SimulateProjectile(
        [Description("Projectile param from list_projectiles.")] string param,
        [Description("Row ID.")] int row,
        [Description("Optional, for a spell: bullet IDs to leave out.")] int[] disabledBullets = null,
        [Description("Optional: launch height in metres.")] float? launchHeight = null,
        [Description("Optional: 'forward', 'down' or 'up'.")] string orientation = null,
        [Description("Optional: whether bullets hit the ground.")] bool? groundCollision = null,
        [Description("Optional: place a wall in front (true/false).")] bool? wall = null,
        [Description("Optional: the wall's distance in metres.")] float? wallDistance = null,
        [Description("Optional: place a target (true/false).")] bool? target = null,
        [Description("Optional: the target's position as 'x, y, z'.")] string targetPosition = null,
        [Description("Optional: 'still', 'strafe', 'advance' or 'circle'.")] string targetMotion = null,
        [Description("Optional: the target's speed in m/s.")] float? targetSpeed = null,
        [Description("Optional: what a hit lands on: 'map', 'character' or 'water'.")] string surface = null,
        [Description("Optional: the random seed (spread, random life and angles).")] int? seed = null,
        [Description("Optional: the weapon's range multiplier.")] float? distanceScale = null,
        [Description("Optional: also list each projectile's position every this many seconds (at least 0.1).")] float? sampleEvery = null,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            RequireProjectileEditor(project);
            var (name, p) = RequireParam(project, param);
            var r = p[row] ?? throw Error($"{name} has no row {row}.");
            var isSpell = ProjectileParams.IsSpellParam(project, name);

            var bulletParam = isSpell ? ProjectileParams.GetSpellBulletParam(project) : p;
            if (bulletParam == null)
                throw Error("The project has no bullet param for spells to cast.");

            var disabled = new HashSet<int>(disabledBullets ?? Array.Empty<int>());
            IReadOnlyList<int> roots = isSpell
                ? BulletDefinition.GetSpellBullets(r).Select(b => b.Id).Where(id => !disabled.Contains(id)).Distinct().ToArray()
                : new[] { r.ID };

            if (roots.Count == 0)
                throw Error($"{name} {row} casts no bullets{(disabled.Count > 0 ? " that aren't left out" : "")}.");
            if (!isSpell && !BulletDefinition.IsReadable(r))
                throw Error($"The simulation can't read {name} rows in this game yet.");

            var settings = ProjectileSimulator.CurrentSettings;
            settings = settings with
            {
                LaunchHeight = launchHeight ?? settings.LaunchHeight,
                Orientation = Parse(orientation, settings.Orientation, nameof(orientation)),
                GroundCollision = groundCollision ?? settings.GroundCollision,
                SimulateWall = wall ?? settings.SimulateWall,
                WallDistance = wallDistance ?? settings.WallDistance,
                SimulateTarget = target ?? settings.SimulateTarget,
                TargetPosition = targetPosition != null ? ParseVector(targetPosition) : settings.TargetPosition,
                Motion = Parse(targetMotion, settings.Motion, nameof(targetMotion)),
                TargetSpeed = targetSpeed ?? settings.TargetSpeed,
                Surface = Parse(surface, settings.Surface, nameof(surface)),
                Seed = seed ?? settings.Seed,
                DistanceScale = distanceScale ?? settings.DistanceScale
            };

            var result = ProjectileSimulation.Run(roots, id =>
            {
                var bullet = bulletParam[id];
                return bullet != null ? BulletDefinition.FromRow(bullet, x => FindAttack(project, x)) : null;
            }, settings);

            var step = sampleEvery is { } s ? Math.Max(0.1f, s) : 0;

            return ToJson(new
            {
                param = name,
                row = r.ID,
                name = r.Name,
                duration = Round(result.Duration),
                projectiles = result.Tracks.Count,
                warnings = result.Warnings == 0 ? null : result.Warnings.ToString(),
                notSimulated = result.Ignored == 0 ? null : result.Ignored.ToString(),
                bounds = new { min = Format(result.BoundsMin), max = Format(result.BoundsMax) },
                settings = new
                {
                    launchHeight = settings.LaunchHeight,
                    orientation = settings.Orientation.ToString(),
                    groundCollision = settings.GroundCollision,
                    wall = settings.SimulateWall ? $"{settings.WallDistance} m" : null,
                    target = settings.SimulateTarget ? $"{Format(settings.TargetPosition)}, {settings.Motion}" : null,
                    surface = settings.Surface.ToString(),
                    seed = settings.Seed
                },
                tracks = result.Tracks.Take(MaxTracks).Select((t, i) => new
                {
                    index = i,
                    row = t.RowId,
                    name = string.IsNullOrEmpty(t.Name) ? null : t.Name,
                    origin = t.Origin.ToString(),
                    parent = t.Parent >= 0 ? t.Parent : (int?)null,
                    generation = t.Generation,
                    spawn = Round(t.SpawnTime),
                    end = Round(t.EndTime),
                    ended = t.End.ToString(),
                    chainWithheld = t.ChainWithheld ? true : (bool?)null,
                    from = t.Samples.Count > 0 ? Format(t.Samples[0].Position) : null,
                    to = t.Samples.Count > 0 ? Format(t.Samples[^1].Position) : null,
                    travelled = Round(Travelled(t)),
                    radius = t.RadiusMax != t.Radius ? $"{Round(t.Radius)} to {Round(t.RadiusMax)}" : Round(t.Radius).ToString(CultureInfo.InvariantCulture),
                    attack = t.Attack?.RowId,
                    path = step > 0 ? Path(t, step) : null
                }),
                hits = result.Damage.Take(MaxDamage).Select(d => new
                {
                    time = Round(d.Time),
                    track = d.Track,
                    attack = d.Attack.RowId,
                    flat = Damage(d.Flat)
                }),
                totalHits = result.Damage.Count,
                note = result.Tracks.Count > MaxTracks || result.Damage.Count > MaxDamage
                    ? $"Lists are cut at {MaxTracks} projectiles and {MaxDamage} hits." : null
            });
        }, cancellationToken);
    }

    [McpServerTool(Name = "select_projectile", Title = "Show a projectile", ReadOnly = true, Idempotent = true, OpenWorld = false)]
    [Description("Opens a bullet or spell row in the Projectile Editor, to show its flight to the user. Changes no data.")]
    public static Task<string> SelectProjectile(
        [Description("Projectile param from list_projectiles.")] string param,
        [Description("Row ID.")] int row,
        CancellationToken cancellationToken = default)
    {
        return McpMainThread.Run(() =>
        {
            var project = RequireProject();
            var view = RequireProjectileEditor(project);
            var (name, p) = RequireParam(project, param);

            if (p[row] == null || !view.Select(name, row))
                throw Error($"{name} has no row {row}.");

            return ToJson(new { selected = $"{name} {row}", note = "Shown in the Projectile Editor." });
        }, cancellationToken);
    }

    #region Helpers
    private static ProjectileEditorView RequireProjectileEditor(ProjectEntry project)
    {
        var editor = project.Handler?.ProjectileEditor;
        if (editor?.View == null || ProjectileParams.GetParams(project) == null)
            throw Error("The Projectile Editor is not enabled for this project, or its params aren't loaded.");

        return editor.View;
    }

    private static (string Name, Param Param) RequireParam(ProjectEntry project, string param)
    {
        var names = ProjectileParams.GetProjectileParams(project);
        var name = names.FirstOrDefault(n => n.Equals(param?.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw Error($"'{param}' is not a projectile param. Use one of: {string.Join(", ", names)}.");

        return (name, ProjectileParams.GetParam(project, name) ?? throw Error($"{name} isn't loaded."));
    }

    private static string ProjectileParamName(ProjectEntry project)
    {
        var bullets = ProjectileParams.GetSpellBulletParam(project);
        return ProjectileParams.GetParams(project)?.FirstOrDefault(kv => kv.Value == bullets).Key;
    }

    private static AttackDefinition FindAttack(ProjectEntry project, int id)
    {
        var row = ProjectileParams.FindAttackRow(project, id, out _);
        return row != null ? AttackDefinition.FromRow(row) : null;
    }

    private static T Parse<T>(string text, T fallback, string what) where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(text))
            return fallback;

        return Enum.TryParse<T>(text.Trim(), true, out var value) && Enum.IsDefined(value)
            ? value
            : throw Error($"{what} must be one of: {string.Join(", ", Enum.GetNames<T>().Select(n => n.ToLowerInvariant()))}.");
    }

    private static Vector3 ParseVector(string text)
    {
        var parts = text.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
        var v = new float[3];

        if (parts.Length != 3 || !Enumerable.Range(0, 3).All(i => float.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out v[i])))
            throw Error("targetPosition must be 'x, y, z'.");

        return new Vector3(v[0], v[1], v[2]);
    }

    private static float Travelled(ProjectileTrack t)
    {
        var d = 0f;
        for (var i = 1; i < t.Samples.Count; i++)
            d += Vector3.Distance(t.Samples[i - 1].Position, t.Samples[i].Position);
        return d;
    }

    private static List<string> Path(ProjectileTrack t, float step)
    {
        var points = new List<string>();
        if (t.Samples.Count == 0)
            return points;

        for (var time = t.SpawnTime; time < t.EndTime && points.Count < 120; time += step)
            points.Add($"{Round(time)}s: {Format(t.GetPosition(time))}");

        points.Add($"{Round(t.EndTime)}s: {Format(t.Samples[^1].Position)}");
        return points;
    }

    private static object Damage(AttackDamage d) => d.IsZero ? null : new
    {
        physical = d.Physical != 0 ? Round(d.Physical) : (float?)null,
        magic = d.Magic != 0 ? Round(d.Magic) : (float?)null,
        fire = d.Fire != 0 ? Round(d.Fire) : (float?)null,
        lightning = d.Lightning != 0 ? Round(d.Lightning) : (float?)null,
        dark = d.Dark != 0 ? Round(d.Dark) : (float?)null,
        stamina = d.Stamina != 0 ? Round(d.Stamina) : (float?)null
    };

    private static float Round(float v) => MathF.Round(v, 3);

    private static string Format(Vector3 v) =>
        string.Create(CultureInfo.InvariantCulture, $"{Round(v.X)}, {Round(v.Y)}, {Round(v.Z)}");
    #endregion
}
