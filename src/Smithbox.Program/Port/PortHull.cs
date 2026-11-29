using System.Numerics;

namespace StudioCore.Port;

/// <summary>
/// The convex hull of a point set, as the polygons an hknp convex polytope stores (Game Port.md §5.3): its corner
/// vertices, and faces counter-clockwise seen from outside (as ER's own polytopes wind them: aeg099_200's box faces).
/// An incremental hull in double precision over the de-duplicated points gives a closed triangle mesh; neighbouring
/// triangles within a degree of each other are then merged into one face, walked round its outer edges, so faces still
/// meet edge to edge. Plane-by-plane hulls with a snapping tolerance left DS1R's convex vertex shapes (near-coplanar,
/// near-duplicate points) open or poking out. Inputs over 96 points are thinned to the 96 most spread first.
/// </summary>
public static class PortHull
{
    public sealed class Hull
    {
        public List<Vector3> Vertices = new();
        public List<(Vector3 Normal, float D, List<int> Face)> Faces = new();
    }

    private const int MaxInput = 96;

    /// <summary>
    /// Neighbouring triangles whose normals are this close (about 0.25 degrees) are one face. At 1.8 degrees, 115
    /// DS1R faces had vertices off their plane (PortHarness polycheck), which ER's own polytopes keep to a handful.
    /// </summary>
    private const double MergeCos = 0.99999;

    /// <summary>
    /// The hull, or null when the points don't span a volume (fewer than four, or flat). A hull that comes out open
    /// (round-off on dense near-coplanar sets: DS1R's o1162 and o1163, 114 and 140 points) is built again from the
    /// most spread half of its points, down to 16.
    /// </summary>
    public static Hull Build(IEnumerable<Vector3> input)
    {
        var points = input.Where(p => float.IsFinite(p.X) && float.IsFinite(p.Y) && float.IsFinite(p.Z)).ToList();
        var hull = BuildOnce(points);
        for (int count = Math.Min(points.Count, MaxInput) / 2; hull != null && !IsClosed(hull) && count >= 16; count /= 2)
            hull = BuildOnce(Spread(points, count)) ?? hull;
        return hull;
    }

    private static Hull BuildOnce(List<Vector3> all)
    {
        if (all.Count < 4) return null;
        var lo = all.Aggregate(new Vector3(float.MaxValue), Vector3.Min);
        var hi = all.Aggregate(new Vector3(float.MinValue), Vector3.Max);
        double size = MathF.Max(hi.X - lo.X, MathF.Max(hi.Y - lo.Y, hi.Z - lo.Z));
        if (size <= 0) return null;

        // Points closer than 1/10,000 of the size are one
        var merge = (float)(size * 1e-4);
        var unique = new List<Vector3>();
        foreach (var p in all)
            if (!unique.Any(q => (q - p).LengthSquared() < merge * merge)) unique.Add(p);
        if (unique.Count > MaxInput) unique = Spread(unique, MaxInput);
        if (unique.Count < 4) return null;
        var pts = unique.Select(p => new D3(p.X, p.Y, p.Z)).ToList();
        var eps = size * 1e-9;

        // The first tetrahedron: two far points, the farthest from their line, the farthest from their plane
        int i0 = 0;
        int i1 = Enumerable.Range(0, pts.Count).OrderByDescending(i => (pts[i] - pts[i0]).Length2).First();
        var dir = (pts[i1] - pts[i0]).Unit;
        int i2 = Enumerable.Range(0, pts.Count).OrderByDescending(i => D3.Cross(pts[i] - pts[i0], dir).Length2).First();
        if (D3.Cross(pts[i2] - pts[i0], dir).Length < size * 1e-5) return null;
        var n0 = D3.Cross(pts[i1] - pts[i0], pts[i2] - pts[i0]).Unit;
        int i3 = Enumerable.Range(0, pts.Count).OrderByDescending(i => Math.Abs(D3.Dot(pts[i] - pts[i0], n0))).First();
        if (Math.Abs(D3.Dot(pts[i3] - pts[i0], n0)) < size * 1e-5) return null;

        var inside = (pts[i0] + pts[i1] + pts[i2] + pts[i3]) * 0.25;
        var faces = new List<int[]>();
        void Add(int a, int b, int c)
        {
            var n = D3.Cross(pts[b] - pts[a], pts[c] - pts[a]);
            faces.Add(D3.Dot(n, pts[a] - inside) >= 0 ? [a, b, c] : [a, c, b]);
        }
        Add(i0, i1, i2); Add(i0, i1, i3); Add(i0, i2, i3); Add(i1, i2, i3);

        // Each other point, farthest first: the faces it sees go, the hole is closed with faces to it
        double Side(int[] f, D3 p) => D3.Dot(D3.Cross(pts[f[1]] - pts[f[0]], pts[f[2]] - pts[f[0]]).Unit, p - pts[f[0]]);
        var seed = new HashSet<int> { i0, i1, i2, i3 };
        foreach (var pi in Enumerable.Range(0, pts.Count).Where(i => !seed.Contains(i)).OrderByDescending(i => (pts[i] - inside).Length2))
        {
            var visible = faces.Where(f => Side(f, pts[pi]) > eps).ToList();
            if (visible.Count == 0) continue;
            var edges = new HashSet<(int, int)>();
            foreach (var f in visible)
                for (int e = 0; e < 3; e++) edges.Add((f[e], f[(e + 1) % 3]));
            var horizon = edges.Where(e => !edges.Contains((e.Item2, e.Item1))).ToList();
            foreach (var f in visible) faces.Remove(f);
            foreach (var (a, b) in horizon) faces.Add([a, b, pi]);
        }

        // Merge: regions of neighbouring triangles with near-equal normals, each walked round its outer edges
        var normals = faces.Select(f => D3.Cross(pts[f[1]] - pts[f[0]], pts[f[2]] - pts[f[0]])).ToList();
        var byEdge = new Dictionary<(int, int), int>();
        for (int t = 0; t < faces.Count; t++)
            for (int e = 0; e < 3; e++) byEdge[(faces[t][e], faces[t][(e + 1) % 3])] = t;
        var region = Enumerable.Repeat(-1, faces.Count).ToArray();
        var regions = new List<List<int>>();
        for (int t = 0; t < faces.Count; t++)
        {
            if (region[t] >= 0) continue;
            var seedNormal = normals[t].Unit;
            var members = new List<int> { t };
            region[t] = regions.Count;
            for (int m = 0; m < members.Count; m++)
            {
                var f = faces[members[m]];
                for (int e = 0; e < 3; e++)
                    if (byEdge.TryGetValue((f[(e + 1) % 3], f[e]), out var other) && region[other] < 0 && D3.Dot(normals[other].Unit, seedNormal) > MergeCos)
                    {
                        region[other] = regions.Count;
                        members.Add(other);
                    }
            }
            regions.Add(members);
        }

        var polygons = new List<(D3 Normal, List<int> Ring)>();
        foreach (var members in regions)
        {
            var set = members.ToHashSet();
            var next = new Dictionary<int, int>();
            var ok = true;
            foreach (var t in members)
                for (int e = 0; e < 3; e++)
                {
                    int a = faces[t][e], b = faces[t][(e + 1) % 3];
                    if (byEdge.TryGetValue((b, a), out var twin) && set.Contains(twin)) continue;
                    if (!next.TryAdd(a, b)) ok = false;
                }
            var ring = new List<int>();
            if (ok && next.Count >= 3)
            {
                var start = next.Keys.First();
                var v = start;
                do { ring.Add(v); v = next[v]; } while (v != start && ring.Count <= next.Count);
                ok = v == start && ring.Count == next.Count;
            }
            var normal = members.Aggregate(new D3(0, 0, 0), (s, t) => s + normals[t]).Unit;
            if (ok) polygons.Add((normal, ring));
            else foreach (var t in members) polygons.Add((normals[t].Unit, faces[t].ToList())); // a region with a hole: its triangles
        }

        var used = polygons.SelectMany(p => p.Ring).Distinct().OrderBy(i => i).ToList();
        var index = used.Select((p, i) => (p, i)).ToDictionary(x => x.p, x => x.i);
        var hull = new Hull { Vertices = used.Select(i => unique[i]).ToList() };
        foreach (var (normal, ring) in polygons)
        {
            // The plane through the face's outermost vertex, so every vertex is on or inside it
            var d = -ring.Max(i => D3.Dot(normal, pts[i]));
            hull.Faces.Add((normal.ToVector3(), (float)d, ring.Select(i => index[i]).ToList()));
        }
        return hull;
    }

    /// <summary>Whether every face edge has its twin, the other way round, on a neighbouring face.</summary>
    public static bool IsClosed(Hull hull)
    {
        var edges = hull.Faces.SelectMany(f => f.Face.Select((v, i) => (v, f.Face[(i + 1) % f.Face.Count]))).ToList();
        var set = edges.ToHashSet();
        return set.Count == edges.Count && set.All(e => set.Contains((e.Item2, e.Item1)));
    }

    private readonly record struct D3(double X, double Y, double Z)
    {
        public static D3 operator +(D3 a, D3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        public static D3 operator -(D3 a, D3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        public static D3 operator *(D3 a, double s) => new(a.X * s, a.Y * s, a.Z * s);
        public static double Dot(D3 a, D3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;
        public static D3 Cross(D3 a, D3 b) => new(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X);
        public double Length2 => Dot(this, this);
        public double Length => Math.Sqrt(Length2);
        public D3 Unit => Length > 0 ? this * (1 / Length) : this;
        public Vector3 ToVector3() => new((float)X, (float)Y, (float)Z);
    }

    /// <summary>Up to count points, each the farthest from those already picked.</summary>
    public static List<Vector3> Spread(List<Vector3> points, int count)
    {
        var picked = new List<Vector3> { points[0] };
        var distance = points.Select(p => (p - points[0]).LengthSquared()).ToArray();
        while (picked.Count < Math.Min(count, points.Count))
        {
            var next = Array.IndexOf(distance, distance.Max());
            picked.Add(points[next]);
            for (int i = 0; i < points.Count; i++) distance[i] = MathF.Min(distance[i], (points[i] - points[next]).LengthSquared());
        }
        return picked;
    }

    /// <summary>
    /// Volume, centre of mass and inertia tensor (about the centre of mass) of a hull of uniform density with this
    /// mass: tetrahedra from an interior point to each face's fan triangles.
    /// </summary>
    public static (float Volume, Vector3 Centre, double[,] Inertia) Mass(Hull hull, float mass)
    {
        var o = hull.Vertices.Aggregate(Vector3.Zero, (s, p) => s + p) / hull.Vertices.Count;
        double volume = 0;
        var first = Vector3.Zero;
        var second = new double[3, 3];
        foreach (var (_, _, face) in hull.Faces)
            for (int k = 1; k + 1 < face.Count; k++)
            {
                var a = hull.Vertices[face[0]] - o;
                var b = hull.Vertices[face[k]] - o;
                var c = hull.Vertices[face[k + 1]] - o;
                var det = (double)Vector3.Dot(a, Vector3.Cross(b, c));
                volume += det / 6;
                first += (float)(det / 24) * (a + b + c);
                // ∫ x xᵀ over the tetrahedron (0, a, b, c): det/120 (Σ v vᵀ + (Σ v)(Σ v)ᵀ)
                var s = a + b + c;
                double[] A = [a.X, a.Y, a.Z], B = [b.X, b.Y, b.Z], C = [c.X, c.Y, c.Z], S = [s.X, s.Y, s.Z];
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                        second[i, j] += det / 120 * (A[i] * A[j] + B[i] * B[j] + C[i] * C[j] + S[i] * S[j]);
            }

        if (volume <= 1e-12) return (0, o, new double[3, 3]);
        var com = first / (float)volume;
        double[] m = [com.X, com.Y, com.Z];
        var density = mass / volume;
        var inertia = new double[3, 3];
        // Second moment about the centre of mass, then I = tr(C) Id - C, times the density
        var cc = new double[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                cc[i, j] = second[i, j] - volume * m[i] * m[j];
        var trace = cc[0, 0] + cc[1, 1] + cc[2, 2];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                inertia[i, j] = density * ((i == j ? trace : 0) - cc[i, j]);
        return ((float)volume, com + o, inertia);
    }

    /// <summary>
    /// The principal moments of a symmetric 3x3 tensor and the rotation taking the principal axes into the tensor's
    /// frame (its columns the axes: Jacobi rotations), right-handed, W non-negative.
    /// </summary>
    public static (Vector3 Moments, Quaternion Axes) Principal(double[,] t)
    {
        var a = (double[,])t.Clone();
        var v = new double[3, 3] { { 1, 0, 0 }, { 0, 1, 0 }, { 0, 0, 1 } };
        for (int sweep = 0; sweep < 50; sweep++)
        {
            var off = Math.Abs(a[0, 1]) + Math.Abs(a[0, 2]) + Math.Abs(a[1, 2]);
            if (off < 1e-15) break;
            for (int p = 0; p < 2; p++)
                for (int q = p + 1; q < 3; q++)
                {
                    if (Math.Abs(a[p, q]) < 1e-18) continue;
                    var theta = (a[q, q] - a[p, p]) / (2 * a[p, q]);
                    var tt = Math.Sign(theta == 0 ? 1 : theta) / (Math.Abs(theta) + Math.Sqrt(theta * theta + 1));
                    var c = 1 / Math.Sqrt(tt * tt + 1);
                    var s = tt * c;
                    for (int k = 0; k < 3; k++)
                    {
                        var akp = a[k, p];
                        var akq = a[k, q];
                        a[k, p] = c * akp - s * akq;
                        a[k, q] = s * akp + c * akq;
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        var apk = a[p, k];
                        var aqk = a[q, k];
                        a[p, k] = c * apk - s * aqk;
                        a[q, k] = s * apk + c * aqk;
                    }
                    for (int k = 0; k < 3; k++)
                    {
                        var vkp = v[k, p];
                        var vkq = v[k, q];
                        v[k, p] = c * vkp - s * vkq;
                        v[k, q] = s * vkp + c * vkq;
                    }
                }
        }

        var x = new Vector3((float)v[0, 0], (float)v[1, 0], (float)v[2, 0]);
        var y = new Vector3((float)v[0, 1], (float)v[1, 1], (float)v[2, 1]);
        var z = Vector3.Cross(x, y);
        // System.Numerics rotates row vectors: a matrix's rows are the images of the basis vectors
        var rotation = new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1);
        var axes = Quaternion.Normalize(Quaternion.CreateFromRotationMatrix(rotation));
        if (axes.W < 0) axes = -axes;
        return (new Vector3((float)a[0, 0], (float)a[1, 1], (float)a[2, 2]), axes);
    }
}
