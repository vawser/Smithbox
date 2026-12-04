using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;

namespace StudioCore.Editors.MapEditor;

/// <summary>What Auto Assign changes.</summary>
public enum DisplayGroupAutoMode
{
    /// <summary>Replace the groups of every collision and map object in scope, one group per collision.</summary>
    Rebuild,

    /// <summary>Keep the existing groups; give groups only to map objects (and collisions) that have none.</summary>
    FillUngrouped
}

public sealed class DisplayGroupAutoSettings
{
    public DisplayGroupAutoMode Mode = DisplayGroupAutoMode.Rebuild;

    /// <summary>The most sample points on one collision's floor.</summary>
    public int MaxSamples = 32;

    /// <summary>How far above the floor a sample point sits, in metres: about the camera's height.</summary>
    public float EyeHeight = 2.5f;

    /// <summary>
    /// A collision also counts what the collisions touching it see, so what lies past a boundary is drawn before
    /// the player crosses it. Retail DS3 groups agree far better with this on (High Wall: 77% of retail pairs seen,
    /// against 41% without).
    /// </summary>
    public bool IncludeNeighbours = true;

    /// <summary>Map objects farther than this from every sample point aren't seen; 0 for no limit.</summary>
    public float MaxDistance;

    /// <summary>
    /// ER, NR, DB_NT, DB: work on the groups as the game loads them by default (alternate groups merged in), and
    /// write the result to the alternate groups and masks too, so every loader state ends with the same groups.
    /// Read and written by the tool; the computation itself doesn't use it.
    /// </summary>
    public bool AlternateGroups = true;
}

/// <summary>
/// Assigns draw and display groups the way FromSoft's offline build did: each player collision owns a group and shows
/// it, and a map object is drawn with the groups of every collision it can be seen from. FromSoft filmed the map from
/// sample points on each collision (AutoDrawGroupPoint regions) and kept objects that passed a pixel count; here the
/// sample points are spread over the collision's floor at eye height, and an object is seen when a ray from a sample
/// point reaches its bounding box without hitting collision first (the First Person mode's collision world).
/// Retail structure (DS3, DS1R: <c>Claude/Tools/DisplayGroupStructure</c>): collisions show 1-2 groups each, most groups
/// are shown by one collision, and every group a map object draws with belongs to a collision.
/// Runs on a background task over a snapshot taken on the main thread; the result is applied as one undo step.
/// </summary>
public static class DisplayGroupAutoAssign
{
    private const int BitsPerWord = 32;

    /// <summary>A floor triangle counts when its normal is within ~45 degrees of vertical.</summary>
    private const float FloorNormalY = 0.7f;

    /// <summary>Floor area per sample point, in square metres, up to the maximum.</summary>
    private const float AreaPerSample = 10.0f;

    /// <summary>Collisions whose boxes are this close count as touching, in metres.</summary>
    private const float NeighbourGap = 1.0f;

    /// <summary>A sample point needs this much headroom; less means the triangle is the underside of a slab.</summary>
    private const float MinHeadroom = 0.5f;

    /// <summary>One map object as the job sees it, read on the main thread.</summary>
    public sealed class Target
    {
        /// <summary>The map object (the editor's Entity), handed back with the assignment.</summary>
        public object Owner;

        public string Name;
        public string MapId;

        /// <summary>World bounds: the mesh's, or the position when no mesh is loaded.</summary>
        public Vector3 Min;
        public Vector3 Max;

        public bool IsCollision;

        /// <summary>A collision the player stands on (its hit filter is the player's), sampled or not.</summary>
        public bool IsPlayerCollision;

        /// <summary>Its groups may be changed (it is in the chosen maps).</summary>
        public bool InScope;

        /// <summary>The live arrays, changed by the edit action.</summary>
        public uint[] Draw;
        public uint[] Display;

        /// <summary>Their values when the snapshot was taken.</summary>
        public uint[] DrawCopy;
        public uint[] DisplayCopy;

        /// <summary>A player collision's own triangles, where sample points go; null for anything else.</summary>
        public FirstPersonTriangleTree Floor;

        internal Vector3[] Samples;
    }

    /// <summary>Collisions filmed so far, out of all of them; written by the job, read with Volatile.Read.</summary>
    public sealed class Progress
    {
        public int Done;
        public int Total;
    }

    public sealed class Assignment
    {
        public Target Target;

        /// <summary>The new draw groups, or null to leave them.</summary>
        public uint[] Draw;

        /// <summary>The new display groups, or null to leave them.</summary>
        public uint[] Display;
    }

    public sealed class Result
    {
        public readonly List<Assignment> Assignments = new();

        /// <summary>Collisions with sample points.</summary>
        public int Samplers;

        /// <summary>In-scope collisions with no floor to sample (or no collision data).</summary>
        public int NoFloor;

        /// <summary>Groups used (Rebuild), or new groups given to new collisions (Fill).</summary>
        public int Groups;

        /// <summary>Rebuild: collisions sharing a group because there were more collisions than groups.</summary>
        public int Merged;

        /// <summary>Map objects given groups.</summary>
        public int Grouped;

        /// <summary>Map objects seen from no collision, left with no groups (always drawn).</summary>
        public int Unseen;

        /// <summary>Fill: new collisions given display groups.</summary>
        public int NewCollisions;

        /// <summary>
        /// Player collisions with no sample points (no floor, or no collision data) given the groups of the nearest
        /// collision that has them: the player standing on one must still show groups, and be drawn in them.
        /// </summary>
        public int Borrowed;
    }

    /// <summary>
    /// Works out the groups. <paramref name="occluders"/> are the collision meshes that block sight;
    /// <paramref name="words"/> the game's group words (4 or 8).
    /// </summary>
    public static Result Compute(List<Target> targets, IReadOnlyList<FirstPersonTriangleTree> occluders, int words,
        DisplayGroupAutoSettings settings, Progress progress, CancellationToken token)
    {
        var result = new Result();
        var fill = settings.Mode == DisplayGroupAutoMode.FillUngrouped;

        // Which collisions are filmed from: Rebuild, those in scope; Fill, those that show groups, and new ones in scope
        bool Sampled(Target t) => fill ? !IsZero(t.DisplayCopy) || t.InScope : t.InScope;

        // Who is looked for from each sampler
        bool Ungrouped(Target t) => IsZero(t.DrawCopy);
        bool IsNewCollision(Target t) => fill && t.InScope && IsZero(t.DisplayCopy);

        bool Receiver(Target sampler, Target t)
        {
            if (!fill)
                return t.InScope;

            if (t.InScope && Ungrouped(t))
                return true;

            // A new collision also needs to know which grouped objects it sees, to pick the groups it shows
            return IsNewCollision(sampler) && !Ungrouped(t);
        }

        var visible = Film(targets, occluders, settings, Sampled, Receiver, progress, token, out var samplers, out var noFloor);
        result.Samplers = samplers.Count;
        result.NoFloor = noFloor;

        if (settings.IncludeNeighbours)
            visible = Spread(targets, samplers, visible);

        if (fill)
            AssignFill(targets, samplers, visible, words, result);
        else
            AssignRebuild(targets, samplers, visible, words, result);

        return result;
    }

    /// <summary>
    /// The visibility step on its own: sample points for each collision <paramref name="sampled"/> accepts, then
    /// for each of them, which targets <paramref name="receiver"/> asks about are seen. Returns visible[s][t] for
    /// sampler s (an index into <paramref name="samplers"/>, which holds target indices) and target t; a sampler
    /// always sees itself. <paramref name="noFloor"/> counts in-scope collisions left without sample points.
    /// </summary>
    public static bool[][] Film(List<Target> targets, IReadOnlyList<FirstPersonTriangleTree> occluders,
        DisplayGroupAutoSettings settings, Func<Target, bool> sampled, Func<Target, Target, bool> receiver,
        Progress progress, CancellationToken token, out List<int> samplers, out int noFloor)
    {
        var occ = new Occluders(occluders);
        samplers = new List<int>();
        noFloor = 0;

        for (var i = 0; i < targets.Count; i++)
        {
            var t = targets[i];
            if (!t.IsCollision || !sampled(t))
                continue;

            t.Samples = t.Floor != null ? MakeSamples(t.Floor, occ, settings, StableSeed(t.Name, i)) : Array.Empty<Vector3>();

            if (t.Samples.Length > 0)
                samplers.Add(i);
            else if (t.InScope)
                noFloor++;
        }

        token.ThrowIfCancellationRequested();

        var samplerList = samplers;
        var Receiver = receiver;

        // visible[s][t]: target t is seen from sampler s
        var visible = new bool[samplers.Count][];
        progress.Total = samplers.Count;
        progress.Done = 0;

        Parallel.For(0, samplerList.Count, new ParallelOptions { CancellationToken = token }, s =>
        {
            var sampler = targets[samplerList[s]];
            var row = new bool[targets.Count];

            for (var t = 0; t < targets.Count; t++)
            {
                if (token.IsCancellationRequested)
                    break;

                var target = targets[t];

                if (target == sampler)
                {
                    row[t] = true;
                    continue;
                }

                if (!Receiver(sampler, target))
                    continue;

                if (settings.MaxDistance > 0 && BoxDistance(sampler, target) > settings.MaxDistance)
                    continue;

                row[t] = Visible(occ, sampler.Samples, target.Min, target.Max, settings.MaxDistance);
            }

            visible[s] = row;
            Interlocked.Increment(ref progress.Done);
        });

        token.ThrowIfCancellationRequested();
        return visible;
    }

    /// <summary>
    /// Each sampler also sees what the samplers whose boxes touch its own (within <see cref="NeighbourGap"/>) see.
    /// A sampler's own row (seeing itself) isn't passed on, so a collision doesn't draw in its neighbours' groups
    /// unless it is seen from them.
    /// </summary>
    public static bool[][] Spread(List<Target> targets, List<int> samplers, bool[][] visible)
    {
        var spread = new bool[samplers.Count][];

        Parallel.For(0, samplers.Count, s =>
        {
            var self = targets[samplers[s]];
            var row = (bool[])visible[s].Clone();

            for (var n = 0; n < samplers.Count; n++)
            {
                if (n == s || BoxDistance(self, targets[samplers[n]]) > NeighbourGap)
                    continue;

                var other = visible[n];
                for (var t = 0; t < row.Length; t++)
                {
                    if (other[t] && t != samplers[n])
                        row[t] = true;
                }
            }

            spread[s] = row;
        });

        return spread;
    }

    /// <summary>The sampler whose box is nearest the target's, or -1 when there are none.</summary>
    private static int NearestSampler(List<Target> targets, List<int> samplers, Target target)
    {
        int best = -1;
        float bestGap = float.MaxValue;

        for (var s = 0; s < samplers.Count; s++)
        {
            var gap = BoxDistance(target, targets[samplers[s]]);
            if (gap < bestGap)
            {
                bestGap = gap;
                best = s;
            }
        }

        return best;
    }

    /// <summary>A seed from a name that is the same in every run (string.GetHashCode is randomised per process).</summary>
    private static int StableSeed(string name, int fallback)
    {
        if (string.IsNullOrEmpty(name))
            return fallback;

        unchecked
        {
            int hash = 17;
            foreach (var ch in name)
                hash = hash * 31 + ch;
            return hash;
        }
    }

    /// <summary>The gap between two targets' boxes: 0 when they touch or overlap.</summary>
    private static float BoxDistance(Target a, Target b)
    {
        var gap = Vector3.Max(Vector3.Zero, Vector3.Max(a.Min - b.Max, b.Min - a.Max));
        return gap.Length();
    }

    #region Rebuild

    private static void AssignRebuild(List<Target> targets, List<int> samplers, bool[][] visible, int words, Result result)
    {
        int capacity = words * BitsPerWord;

        // Clusters of samplers, one group each; merged by what they see while there are more than groups
        var clusters = Cluster(targets, samplers, visible, capacity, out var merged);
        result.Merged = merged;
        result.Groups = clusters.Count;

        // Groups not used by map objects outside the chosen maps come first, so other loaded maps keep their meaning
        var bitOrder = BitOrder(targets.Where(t => !t.InScope), capacity);

        // Sampler -> cluster, and target -> sampler
        var clusterOf = new Dictionary<int, int>();
        for (var k = 0; k < clusters.Count; k++)
        {
            foreach (var s in clusters[k])
                clusterOf[s] = k;
        }

        var samplerOf = new Dictionary<int, int>();
        for (var s = 0; s < samplers.Count; s++)
            samplerOf[samplers[s]] = s;

        for (var t = 0; t < targets.Count; t++)
        {
            var target = targets[t];
            if (!target.InScope)
                continue;

            var draw = new uint[words];

            for (var k = 0; k < clusters.Count; k++)
            {
                if (clusters[k].Any(s => visible[s][t]))
                    SetBit(draw, bitOrder[k]);
            }

            uint[] display = null;

            if (target.IsCollision && target.Display != null)
            {
                display = new uint[words];

                // Its own group; a player collision with no sample points borrows the nearest sampled collision's
                int k = -1;
                if (samplerOf.TryGetValue(t, out var s))
                    k = clusterOf[s];
                else if (target.IsPlayerCollision && (s = NearestSampler(targets, samplers, target)) >= 0)
                {
                    k = clusterOf[s];
                    result.Borrowed++;
                }

                // The player is drawn in the groups of the collision under them: those must include what it shows
                if (k >= 0)
                {
                    SetBit(display, bitOrder[k]);
                    SetBit(draw, bitOrder[k]);
                }
            }

            if (IsZero(draw))
                result.Unseen++;
            else
                result.Grouped++;

            result.Assignments.Add(new Assignment { Target = target, Draw = draw, Display = display });
        }
    }

    /// <summary>
    /// Groups the samplers so there are at most <paramref name="capacity"/>: while there are too many, the two whose
    /// seen sets are most alike (Jaccard) are merged. Returns lists of indices into the samplers list.
    /// </summary>
    private static List<List<int>> Cluster(List<Target> targets, List<int> samplers, bool[][] visible, int capacity, out int merged)
    {
        merged = 0;
        var clusters = samplers.Select((_, s) => new List<int> { s }).ToList();

        if (clusters.Count <= capacity)
            return clusters;

        int n = clusters.Count;
        int longs = (targets.Count + 63) / 64;
        var sets = new ulong[n][];

        for (var s = 0; s < n; s++)
        {
            sets[s] = new ulong[longs];
            for (var t = 0; t < targets.Count; t++)
            {
                if (visible[s][t])
                    sets[s][t >> 6] |= 1ul << (t & 63);
            }
        }

        var alive = Enumerable.Repeat(true, n).ToArray();
        var sim = new float[n, n];

        for (var a = 0; a < n; a++)
            for (var b = a + 1; b < n; b++)
                sim[a, b] = Jaccard(sets[a], sets[b]);

        int count = n;
        while (count > capacity)
        {
            int ba = -1, bb = -1;
            float best = -1;

            for (var a = 0; a < n; a++)
            {
                if (!alive[a])
                    continue;

                for (var b = a + 1; b < n; b++)
                {
                    if (alive[b] && sim[a, b] > best)
                    {
                        best = sim[a, b];
                        ba = a;
                        bb = b;
                    }
                }
            }

            // bb into ba
            clusters[ba].AddRange(clusters[bb]);
            for (var i = 0; i < longs; i++)
                sets[ba][i] |= sets[bb][i];

            alive[bb] = false;
            count--;
            merged++;

            for (var o = 0; o < n; o++)
            {
                if (!alive[o] || o == ba)
                    continue;

                var j = Jaccard(sets[ba], sets[o]);
                if (o < ba) sim[o, ba] = j; else sim[ba, o] = j;
            }
        }

        return clusters.Where((_, i) => alive[i]).ToList();
    }

    private static float Jaccard(ulong[] a, ulong[] b)
    {
        int both = 0, either = 0;
        for (var i = 0; i < a.Length; i++)
        {
            both += BitOperations.PopCount(a[i] & b[i]);
            either += BitOperations.PopCount(a[i] | b[i]);
        }

        return either == 0 ? 1 : both / (float)either;
    }

    #endregion

    #region Fill

    private static void AssignFill(List<Target> targets, List<int> samplers, bool[][] visible, int words, Result result)
    {
        int capacity = words * BitsPerWord;

        // How many collisions show each group, and which groups anything uses
        var shownBy = new int[capacity];
        var used = new bool[capacity];

        foreach (var t in targets)
        {
            if (t.IsCollision && t.DisplayCopy != null)
            {
                foreach (var b in Bits(t.DisplayCopy, capacity))
                {
                    shownBy[b]++;
                    used[b] = true;
                }
            }

            foreach (var b in Bits(t.DrawCopy, capacity))
                used[b] = true;
        }

        // The groups each sampler shows: its own, or for a new collision, the fewest that draw the grouped objects it sees
        var shows = new uint[samplers.Count][];

        for (var s = 0; s < samplers.Count; s++)
        {
            var sampler = targets[samplers[s]];

            if (!IsZero(sampler.DisplayCopy))
            {
                shows[s] = sampler.DisplayCopy;
                continue;
            }

            shows[s] = Cover(targets, visible[s], words, capacity);

            // Sees only new map objects: a group of its own, so they can be drawn from it
            bool seesUngrouped = targets.Where((t, i) => visible[s][i] && t.InScope && IsZero(t.DrawCopy) && t != sampler).Any();
            if (IsZero(shows[s]) && seesUngrouped)
            {
                int free = Array.FindIndex(used, u => !u);
                if (free >= 0)
                {
                    used[free] = true;
                    SetBit(shows[s], free);
                    result.Groups++;
                }
            }

            foreach (var b in Bits(shows[s], capacity))
                shownBy[b]++;

            result.NewCollisions++;
        }

        // Per sampler, the one group an ungrouped object it sees draws with: the one fewest collisions show
        var pick = new int[samplers.Count];
        for (var s = 0; s < samplers.Count; s++)
        {
            pick[s] = -1;
            foreach (var b in Bits(shows[s], capacity))
            {
                if (pick[s] < 0 || shownBy[b] < shownBy[pick[s]])
                    pick[s] = b;
            }
        }

        var samplerOf = new Dictionary<int, int>();
        for (var s = 0; s < samplers.Count; s++)
            samplerOf[samplers[s]] = s;

        for (var t = 0; t < targets.Count; t++)
        {
            var target = targets[t];
            if (!target.InScope)
                continue;

            // The sampler whose groups a new collision shows: its own, or for a player collision with no sample
            // points, the nearest one's (the player standing on it must still show groups)
            int showsOf = -1;
            if (target.IsCollision && target.Display != null && IsZero(target.DisplayCopy))
            {
                if (samplerOf.TryGetValue(t, out var own))
                    showsOf = own;
                else if (target.IsPlayerCollision && (showsOf = NearestSampler(targets, samplers, target)) >= 0)
                {
                    if (IsZero(shows[showsOf]))
                        showsOf = -1;
                    else
                        result.Borrowed++;
                }
            }

            bool newCollision = showsOf >= 0;
            bool ungrouped = IsZero(target.DrawCopy);

            if (!ungrouped && !newCollision)
                continue;

            uint[] draw = null;

            if (ungrouped)
            {
                draw = new uint[words];
                for (var s = 0; s < samplers.Count; s++)
                {
                    if (visible[s][t] && pick[s] >= 0)
                        SetBit(draw, pick[s]);
                }

                // A collision draws in the groups it shows
                if (target.IsCollision)
                {
                    foreach (var b in Bits(target.DisplayCopy, capacity))
                        SetBit(draw, b);
                }
            }

            uint[] display = null;

            if (newCollision)
            {
                display = (uint[])shows[showsOf].Clone();

                // A collision draws in the groups it shows
                draw ??= (uint[])target.DrawCopy.Clone();
                for (var i = 0; i < words && i < display.Length; i++)
                    draw[i] |= display[i];
            }

            if (ungrouped)
            {
                if (IsZero(draw))
                    result.Unseen++;
                else
                    result.Grouped++;
            }

            result.Assignments.Add(new Assignment { Target = target, Draw = draw, Display = display });
        }
    }

    /// <summary>
    /// The groups a new collision shows: greedily, the group that draws the most of the grouped objects it sees,
    /// against how many objects it doesn't see the group would also draw, until all it sees are drawn.
    /// </summary>
    private static uint[] Cover(List<Target> targets, bool[] seen, int words, int capacity)
    {
        var result = new uint[words];
        var uncovered = new List<int>();

        for (var t = 0; t < targets.Count; t++)
        {
            if (seen[t] && !IsZero(targets[t].DrawCopy))
                uncovered.Add(t);
        }

        // Objects drawn with each group that it doesn't see
        var cost = new int[capacity];
        for (var t = 0; t < targets.Count; t++)
        {
            if (!seen[t])
            {
                foreach (var b in Bits(targets[t].DrawCopy, capacity))
                    cost[b]++;
            }
        }

        var gain = new int[capacity];

        while (uncovered.Count > 0)
        {
            Array.Clear(gain);
            foreach (var t in uncovered)
            {
                foreach (var b in Bits(targets[t].DrawCopy, capacity))
                    gain[b]++;
            }

            int best = -1;
            float bestScore = 0;
            for (var b = 0; b < capacity; b++)
            {
                if (gain[b] == 0)
                    continue;

                float score = gain[b] / (1.0f + cost[b]);
                if (score > bestScore)
                {
                    bestScore = score;
                    best = b;
                }
            }

            if (best < 0)
                break;

            SetBit(result, best);
            uncovered.RemoveAll(t => HasBit(targets[t].DrawCopy, best));
        }

        return result;
    }

    #endregion

    #region Visibility

    /// <summary>
    /// Sample points over a collision's floor triangles, by area (one per <see cref="AreaPerSample"/> mÂ², 2 to the
    /// maximum), raised to eye height, or less under a low ceiling. Triangles with no headroom (slab undersides) are
    /// skipped. Deterministic for a seed.
    /// </summary>
    private static Vector3[] MakeSamples(FirstPersonTriangleTree floor, Occluders occ, DisplayGroupAutoSettings settings, int seed)
    {
        var tris = new List<int>();
        var cumulative = new List<float>();
        float total = 0;
        var corners = floor.Corners;

        for (var t = 0; t < floor.TriangleCount; t++)
        {
            if (MathF.Abs(floor.Normal(t).Y) < FloorNormalY)
                continue;

            var a = corners[t * 3];
            var area = Vector3.Cross(corners[t * 3 + 1] - a, corners[t * 3 + 2] - a).Length() * 0.5f;
            if (area <= 0)
                continue;

            total += area;
            tris.Add(t);
            cumulative.Add(total);
        }

        if (tris.Count == 0)
            return Array.Empty<Vector3>();

        int count = Math.Clamp((int)MathF.Ceiling(total / AreaPerSample), Math.Min(2, settings.MaxSamples), Math.Max(1, settings.MaxSamples));
        var rng = new Random(seed);
        var samples = new List<Vector3>(count);

        for (var attempt = 0; attempt < count * 4 && samples.Count < count; attempt++)
        {
            // Stratified over the area, so the points spread out
            var u = (float)((samples.Count + rng.NextDouble()) / count) * total;
            int index = cumulative.BinarySearch(u);
            if (index < 0) index = ~index;
            index = Math.Min(index, tris.Count - 1);

            int t = tris[index];
            var r1 = (float)rng.NextDouble();
            var r2 = (float)rng.NextDouble();
            if (r1 + r2 > 1) { r1 = 1 - r1; r2 = 1 - r2; }

            var p = corners[t * 3] + (corners[t * 3 + 1] - corners[t * 3]) * r1 + (corners[t * 3 + 2] - corners[t * 3]) * r2;
            var start = p + Vector3.UnitY * 0.05f;

            float height = settings.EyeHeight;
            if (occ.Nearest(start, Vector3.UnitY, settings.EyeHeight + 0.05f, out var headroom))
            {
                if (headroom < MinHeadroom)
                    continue;

                height = MathF.Min(height, headroom * 0.8f);
            }

            samples.Add(start + Vector3.UnitY * height);
        }

        return samples.ToArray();
    }

    /// <summary>
    /// Whether a box is seen from any sample point: a ray to its centre, or to a point near one of its corners, reaches
    /// the box (grown a little) without hitting collision on the way. Collision inside the box is its own, so it
    /// doesn't block.
    /// </summary>
    private static bool Visible(Occluders occ, Vector3[] samples, Vector3 boxMin, Vector3 boxMax, float maxDistance)
    {
        var center = (boxMin + boxMax) * 0.5f;
        var half = (boxMax - boxMin) * 0.5f;
        var pad = new Vector3(0.1f + 0.02f * half.Length());
        var min = boxMin - pad;
        var max = boxMax + pad;

        // The centre, near each corner, and near each face's centre
        Span<Vector3> points = stackalloc Vector3[15];
        points[0] = center;
        for (var i = 0; i < 8; i++)
        {
            var sign = new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1);
            points[i + 1] = center + half * sign * 0.8f;
        }

        for (var axis = 0; axis < 3; axis++)
        {
            var offset = axis == 0 ? new Vector3(half.X, 0, 0) : axis == 1 ? new Vector3(0, half.Y, 0) : new Vector3(0, 0, half.Z);
            points[9 + axis * 2] = center + offset * 0.9f;
            points[10 + axis * 2] = center - offset * 0.9f;
        }

        foreach (var p in points)
        {
            foreach (var s in samples)
            {
                if (s.X >= min.X && s.X <= max.X && s.Y >= min.Y && s.Y <= max.Y && s.Z >= min.Z && s.Z <= max.Z)
                    return true;

                var d = p - s;
                var length = d.Length();

                if (length < 1e-3f)
                    return true;

                if (maxDistance > 0 && length > maxDistance)
                    continue;

                var dir = d / length;
                var inverse = new Vector3(1f / dir.X, 1f / dir.Y, 1f / dir.Z);

                // Up to where the ray enters the box
                FirstPersonTriangleTree.RayBox(s, inverse, min, max, length, out var entry);
                var limit = MathF.Min(entry, length) - 0.01f;

                if (limit <= 0 || !occ.AnyHit(s, dir, limit))
                    return true;
            }
        }

        return false;
    }

    /// <summary>A tree over the collision meshes' bounds, for rays through all of them.</summary>
    private sealed class Occluders
    {
        private const int LeafSize = 4;

        private readonly FirstPersonTriangleTree[] Trees;

        // Node i: bounds, and either a run of trees (Count > 0: Start, Count) or two children (Left, Right)
        private readonly List<Vector3> NodeMin = new();
        private readonly List<Vector3> NodeMax = new();
        private readonly List<int> NodeStart = new();
        private readonly List<int> NodeCount = new();
        private readonly List<int> NodeLeft = new();
        private readonly List<int> NodeRight = new();

        public Occluders(IReadOnlyList<FirstPersonTriangleTree> trees)
        {
            Trees = trees.Where(t => t != null && t.TriangleCount > 0).ToArray();
            if (Trees.Length > 0)
                Build(0, Trees.Length);
        }

        private int Build(int start, int count)
        {
            int node = NodeMin.Count;
            var min = new Vector3(float.MaxValue);
            var max = new Vector3(float.MinValue);

            for (var i = start; i < start + count; i++)
            {
                min = Vector3.Min(min, Trees[i].Min);
                max = Vector3.Max(max, Trees[i].Max);
            }

            NodeMin.Add(min);
            NodeMax.Add(max);
            NodeStart.Add(start);
            NodeCount.Add(count);
            NodeLeft.Add(-1);
            NodeRight.Add(-1);

            if (count <= LeafSize)
                return node;

            // Median split on the widest axis of the centres
            var extent = max - min;
            int axis = extent.X >= extent.Y && extent.X >= extent.Z ? 0 : extent.Y >= extent.Z ? 1 : 2;
            Array.Sort(Trees, start, count, Comparer<FirstPersonTriangleTree>.Create((a, b) =>
                Axis(a.Min + a.Max, axis).CompareTo(Axis(b.Min + b.Max, axis))));

            int half = count / 2;
            NodeCount[node] = 0;
            NodeLeft[node] = Build(start, half);
            NodeRight[node] = Build(start + half, count - half);

            return node;
        }

        private static float Axis(Vector3 v, int axis) => axis == 0 ? v.X : axis == 1 ? v.Y : v.Z;

        /// <summary>Whether the ray hits any collision within maxDistance (direction normalised).</summary>
        public bool AnyHit(Vector3 origin, Vector3 direction, float maxDistance)
        {
            return Cast(origin, direction, maxDistance, true, out _);
        }

        /// <summary>The nearest hit within maxDistance (direction normalised).</summary>
        public bool Nearest(Vector3 origin, Vector3 direction, float maxDistance, out float distance)
        {
            return Cast(origin, direction, maxDistance, false, out distance);
        }

        private bool Cast(Vector3 origin, Vector3 direction, float maxDistance, bool any, out float distance)
        {
            distance = maxDistance;
            if (Trees.Length == 0)
                return false;

            var inverse = new Vector3(1f / direction.X, 1f / direction.Y, 1f / direction.Z);
            Span<int> stack = stackalloc int[128];
            int top = 0;
            stack[top++] = 0;
            bool found = false;

            while (top > 0)
            {
                int node = stack[--top];

                if (!FirstPersonTriangleTree.RayBox(origin, inverse, NodeMin[node], NodeMax[node], distance, out _))
                    continue;

                if (NodeCount[node] > 0)
                {
                    int end = NodeStart[node] + NodeCount[node];
                    for (var i = NodeStart[node]; i < end; i++)
                    {
                        var tree = Trees[i];
                        if (!FirstPersonTriangleTree.RayBox(origin, inverse, tree.Min, tree.Max, distance, out _))
                            continue;

                        if (tree.RayCast(origin, direction, distance, out var hit, out _))
                        {
                            found = true;
                            distance = hit;
                            if (any)
                                return true;
                        }
                    }

                    continue;
                }

                if (top + 2 > stack.Length)
                    continue;

                stack[top++] = NodeRight[node];
                stack[top++] = NodeLeft[node];
            }

            return found;
        }
    }

    #endregion

    #region Bits

    public static bool IsZero(uint[] a)
    {
        if (a == null)
            return true;

        foreach (var w in a)
        {
            if (w != 0)
                return false;
        }

        return true;
    }

    private static void SetBit(uint[] a, int flat)
    {
        int word = flat / BitsPerWord;
        if (word < a.Length)
            a[word] |= 1u << (flat % BitsPerWord);
    }

    private static bool HasBit(uint[] a, int flat)
    {
        int word = flat / BitsPerWord;
        return a != null && word < a.Length && (a[word] >> (flat % BitsPerWord) & 1) != 0;
    }

    private static IEnumerable<int> Bits(uint[] a, int capacity)
    {
        if (a == null)
            yield break;

        // An all-ones array means "every group", not real membership
        if (a.All(w => w == 0xFFFFFFFF))
            yield break;

        for (var g = 0; g < a.Length; g++)
        {
            uint w = a[g];
            while (w != 0)
            {
                int bit = BitOperations.TrailingZeroCount(w);
                int flat = g * BitsPerWord + bit;
                if (flat < capacity)
                    yield return flat;
                w &= w - 1;
            }
        }
    }

    /// <summary>All groups, those the given map objects don't use first.</summary>
    private static List<int> BitOrder(IEnumerable<Target> keep, int capacity)
    {
        var taken = new bool[capacity];
        foreach (var t in keep)
        {
            foreach (var b in Bits(t.DrawCopy, capacity))
                taken[b] = true;
            foreach (var b in Bits(t.DisplayCopy, capacity))
                taken[b] = true;
        }

        return Enumerable.Range(0, capacity).OrderBy(b => taken[b] ? 1 : 0).ThenBy(b => b).ToList();
    }

    #endregion
}
