#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// Navigation files from before Havok AI. Dark Souls: navmeshes (NVM), the graph over them (MCG) and the rooms (MCP). Dark Souls II: all in one
/// file (NGP). The games turn offsets into pointers and use indices as they are, with no checks.
/// DS1R: NVM 140605010, 1406053E0, 140605550. MCG 1405FA250, 1405FA310. MCP 140604290, 140604350. DS2: NGP 140BB0810.
/// Evidence: Claude/Documentation/File Read Rules (ER)/12. Navmeshes (NVA, NVC, NGP, NVM, MCG and MCP).md
/// </summary>
public sealed class OldNavmeshGameReader : IGameFileReader
{
    private const string Crash = "The game doesn't check this and will likely crash.";

    private static bool Is(string name, string extension) => name.EndsWith(extension, StringComparison.OrdinalIgnoreCase);

    public bool Handles(string name, GameFile f) => Is(name, ".nvm") || Is(name, ".mcg") || Is(name, ".mcp") || Is(name, ".ngp");

    public void Check(string name, GameFile f, GameReadReport r)
    {
        if (Is(name, ".ngp"))
        {
            if (r.Game.Nav is { Graph: > 0 } own) Graph(f, r, own);
        }
        else if (r.Game.FirstGeneration)
        {
            if (Is(name, ".nvm")) Navmesh(f, r);
            else if (Is(name, ".mcg")) NodeGraph(f, r);
            else Rooms(f, r);
        }
    }

    /// <summary>Whether a list is in the file</summary>
    private static bool List(GameFile f, GameReadReport r, string rule, long offset, long count, int size, string what)
    {
        if (count >= 0 && (count == 0 || f.Has(offset, count * size))) return true;

        r.Fatal(rule, offset, $"The {what} are not in the file. {Crash}");
        return false;
    }

    /// <summary>A list of numbers, each below a limit</summary>
    private static void Indices(GameFile f, GameReadReport r, string rule, long offset, long count, long limit, string what, string of)
    {
        if (!List(f, r, rule, offset, count, 4, what)) return;

        for (var i = 0L; i < count; i++)
            if (f.U32(offset + i * 4) is var index && index >= limit)
            {
                r.Fatal(rule, offset + i * 4, $"The {what} include {(int)index}, but the file has {limit} {of}. {Crash}");
                return;
            }
    }

    private static void Navmesh(GameFile f, GameReadReport r)
    {
        if (!f.Has(0, 0x80) || f.U32(0) != 1)
        {
            r.Fatal("NVM-Format", 0, f.Has(0, 4) && f.U32(0) == 0x01000000 ? $"The navmesh is in the byte order of the consoles. {Crash}" : $"This is not a navmesh of this game. {Crash}");
            return;
        }

        long vertices = f.U32(4), triangles = f.U32(0xC), triangleAt = f.U32(0x10);
        if (!List(f, r, "NVM-Data", f.U32(8), vertices, 0xC, "vertices") || !List(f, r, "NVM-Data", triangleAt, triangles, 0x1C, "triangles")) return;

        for (var i = 0L; i < triangles; i++)
        {
            var at = triangleAt + i * 0x1C;

            for (var k = 0; k < 3; k++)
            {
                if (f.U32(at + k * 4) >= vertices)
                    r.Fatal("NVM-Index", at, $"Triangle {i} uses vertex {f.I32(at + k * 4)}, but the navmesh has {vertices}. {Crash}");
                if (f.I32(at + 0xC + k * 4) is var next && (next < -1 || next >= triangles))
                    r.Fatal("NVM-Index", at + 0xC, $"Triangle {i} lies next to triangle {next}, but the navmesh has {triangles}. {Crash}");
            }
        }

        if (f.U32(0x14) is var root && root != 0) Boxes(f, r, root, triangles);

        long entities = f.U32(0x1C), entityAt = f.U32(0x20);
        if (!List(f, r, "NVM-Data", entityAt, entities, 0x10, "event entities")) return;

        for (var i = 0L; i < entities; i++)
            Indices(f, r, "NVM-Index", f.U32(entityAt + i * 0x10 + 4), f.U32(entityAt + i * 0x10 + 8), triangles, $"triangles of entity {f.I32(entityAt + i * 0x10)}", "triangles");
    }

    /// <summary>The tree of boxes, which 140605550 and 140605620 go through with recursion</summary>
    private static void Boxes(GameFile f, GameReadReport r, long root, long triangles)
    {
        var seen = new HashSet<long>();
        var open = new Stack<long>([root]);

        while (open.TryPop(out var at))
        {
            if (!f.Has(at, 0x40))
            {
                r.Fatal("NVM-Data", 0x14, $"A box of the navmesh is not in the file. {Crash}");
                return;
            }
            if (!seen.Add(at))
            {
                r.Fatal("NVM-Boxes", at, "A box of the navmesh is inside itself or in two others. The game would change its offsets twice and crash.");
                return;
            }

            Indices(f, r, "NVM-Index", f.U32(at + 0x1C), f.U32(at + 0xC), triangles, "triangles of a box", "triangles");

            for (var k = 0; k < 4; k++)
                if (f.U32(at + 0x20 + k * 4) is var child && child != 0) open.Push(child);
        }
    }

    private static void NodeGraph(GameFile f, GameReadReport r)
    {
        if (!f.Has(0, 0x20) || f.U32(0) != 1)
        {
            r.Fatal("MCG-Format", 0, "This is not a navigation graph of this game. The game would leave its offsets as they are, and crash.");
            return;
        }

        long nodes = f.U32(8), nodeAt = f.U32(0xC), edges = f.U32(0x10), edgeAt = f.U32(0x14);
        if (!List(f, r, "MCG-Data", nodeAt, nodes, 0x20, "nodes") || !List(f, r, "MCG-Data", edgeAt, edges, 0x24, "edges")) return;

        for (var i = 0L; i < nodes; i++)
        {
            var at = nodeAt + i * 0x20;
            Indices(f, r, "MCG-Index", f.U32(at + 0x10), f.U32(at), nodes, $"nodes next to node {i}", "nodes");
            Indices(f, r, "MCG-Index", f.U32(at + 0x14), f.U32(at), edges, $"edges of node {i}", "edges");
        }

        for (var i = 0L; i < edges; i++)
        {
            var at = edgeAt + i * 0x24;
            if (f.U32(at) >= nodes || f.U32(at + 0xC) >= nodes)
                r.Fatal("MCG-Index", at, $"Edge {i} goes from node {f.I32(at)} to {f.I32(at + 0xC)}, but the graph has {nodes}. {Crash}");
            // Numbers of triangles in the navmesh of the room, which is another file
            List(f, r, "MCG-Data", f.U32(at + 8), f.U32(at + 4), 4, $"triangles of edge {i}");
            List(f, r, "MCG-Data", f.U32(at + 0x14), f.U32(at + 0x10), 4, $"triangles of edge {i}");
        }
    }

    private static void Rooms(GameFile f, GameReadReport r)
    {
        if (!f.Has(0, 0x10) || f.U32(0) != 2)
        {
            r.Fatal("MCP-Format", 0, "This is not a list of navigation rooms of this game. The game would leave its offsets as they are, and crash.");
            return;
        }

        long rooms = f.U32(8), roomAt = f.U32(0xC);
        if (!List(f, r, "MCP-Data", roomAt, rooms, 0x28, "rooms")) return;

        for (var i = 0L; i < rooms; i++)
            Indices(f, r, "MCP-Index", f.U32(roomAt + i * 0x28 + 0xC), f.U32(roomAt + i * 0x28 + 8), rooms, $"rooms next to room {i}", "rooms");
    }

    private static void Graph(GameFile f, GameReadReport r, NavRules own)
    {
        var wide = own.Graph == 2;
        int size = wide ? 8 : 4, header = wide ? 0x70 : 0x4C;

        if (!f.Has(0, 0x20 + 4 * size) || f.U32(0) != 0x3247564E || f.U16(4) != own.Graph)      // NVG2
        {
            r.Fatal("NGP-Format", 0, $"This is not a navigation file of this game, which takes version {own.Graph}. The game would leave its offsets as they are, and crash.");
            return;
        }

        long At(long at) => wide ? f.I64(at) : f.U32(at);

        long meshes = f.I32(8), gates = f.I32(0xC), links = f.I32(0x10), edges = f.I32(0x14), order = f.I32(0x18);
        long gateAt = At(0x20), linkAt = At(0x20 + size);

        if (!List(f, r, "NGP-Data", 0x20 + 4 * size, meshes, size, "meshes") || !List(f, r, "NGP-Data", gateAt, gates, 0x24, "gates")
            || !List(f, r, "NGP-Data", linkAt, links, 0xC, "links") || !List(f, r, "NGP-Data", At(0x20 + 2 * size), edges, 4, "gate edges")
            || !List(f, r, "NGP-Data", At(0x20 + 3 * size), order, 2, "gate numbers")) return;

        for (var i = 0L; i < gates; i++)
        {
            var at = gateAt + i * 0x24;
            int count = f.I32(at + 0x10), linkCount = f.I16(at + 0x20), firstLink = f.I16(at + 0x22);

            if (f.I16(at + 0x14) + (long)count > edges || f.I16(at + 0x16) + (long)count > edges)
                r.Fatal("NGP-Index", at + 0x10, $"Gate {i} uses edges the file doesn't have. {Crash}");
            if (linkCount > 0 && (firstLink < 0 || firstLink + linkCount > links))
                r.Fatal("NGP-Index", at + 0x20, $"Gate {i} uses links the file doesn't have. {Crash}");
        }

        for (var i = 0L; i < links; i++)
            if (f.U32(linkAt + i * 0xC + 4) >= gates)
                r.Fatal("NGP-Index", linkAt + i * 0xC + 4, $"Link {i} goes to gate {f.I32(linkAt + i * 0xC + 4)}, but the file has {gates}. {Crash}");

        for (var i = 0L; i < order; i++)
            if (f.U16(At(0x20 + 3 * size) + i * 2) >= gates)
                r.Fatal("NGP-Index", At(0x20 + 3 * size) + i * 2, $"A mesh uses gate {f.I16(At(0x20 + 3 * size) + i * 2)}, but the file has {gates}. {Crash}");

        for (var i = 0L; i < meshes; i++)
        {
            var at = At(0x20 + (4 + i) * size);
            if (!List(f, r, "NGP-Data", at, 1, header, $"values of mesh {i}")) continue;
            Mesh(f, r, i, at, wide, order);
        }
    }

    private static void Mesh(GameFile f, GameReadReport r, long mesh, long at, bool wide, long order)
    {
        var counts = at + (wide ? 0x28 : 0x24);
        int vertices = f.I32(counts), faces = f.I16(counts + 4), edges = f.I16(counts + 6), gates = f.I16(counts + 8), firstGate = f.I16(counts + 0xA);

        // 0x7FFF is none
        int Ref(long offset) => f.U16(offset);

        // Counted from the start of the file
        long Part(int k) => wide ? f.I64(at + 0x40 + k * 8) : f.U32(at + 0x34 + k * 4);

        if (!List(f, r, "NGP-Data", Part(0), vertices, 0xC, $"vertices of mesh {mesh}") || !List(f, r, "NGP-Data", Part(1), faces, 4, $"flags of mesh {mesh}")
            || !List(f, r, "NGP-Data", Part(2), faces, 0xC, $"faces of mesh {mesh}") || !List(f, r, "NGP-Data", Part(3), edges, 0x10, $"edges of mesh {mesh}")) return;

        if (gates > 0 && (firstGate < 0 || firstGate + gates > order))
            r.Fatal("NGP-Index", counts + 8, $"Mesh {mesh} uses gates the file doesn't have. {Crash}");

        for (var i = 0; i < faces; i++)
            for (var k = 0; k < 3; k++)
                if (f.U16(Part(2) + i * 0xC + k * 2) >= vertices || f.U16(Part(2) + i * 0xC + 6 + k * 2) >> 1 >= edges)
                {
                    r.Fatal("NGP-Index", Part(2) + i * 0xC, $"Face {i} of mesh {mesh} uses a vertex or an edge the mesh doesn't have. {Crash}");
                    break;
                }

        for (var i = 0; i < edges; i++)
        {
            var edge = Part(3) + i * 0x10;
            var fine = f.U16(edge) < vertices && f.U16(edge + 2) < vertices;
            for (var k = 4; k < 0xC; k += 2) fine &= Ref(edge + k) == 0x7FFF || Ref(edge + k) >> 1 < edges;
            for (var k = 0xC; k < 0x10; k += 2) fine &= Ref(edge + k) == 0x7FFF || Ref(edge + k) < faces;

            if (!fine) r.Fatal("NGP-Index", edge, $"Edge {i} of mesh {mesh} uses a vertex, an edge or a face the mesh doesn't have. {Crash}");
        }

        if (faces > 0) Tree(f, r, mesh, Part(4), Part(5), faces);
    }

    private static void Tree(GameFile f, GameReadReport r, long mesh, long nodes, long list, int faces)
    {
        var seen = new HashSet<int>();
        var open = new Stack<int>([0]);

        while (open.TryPop(out var node))
        {
            var at = nodes + node * 0xCL;
            if (node < 0 || !f.Has(at, 0xC) || !seen.Add(node))
            {
                r.Fatal("NGP-Tree", nodes, $"The search tree of mesh {mesh} is broken. The game would search without end or crash.");
                return;
            }

            int count = f.I16(at + 8);
            if (count == 0)
            {
                if (f.I16(at + 4) is >= 0 and var left) open.Push(left);
                if (f.I16(at + 6) is >= 0 and var right) open.Push(right);
                continue;
            }

            var first = list + f.U16(at + 0xA) * 2L;
            if (!List(f, r, "NGP-Tree", first, count, 2, $"faces in the search tree of mesh {mesh}")) return;

            for (var i = 0; i < count; i++)
                if (f.U16(first + i * 2) >= faces)
                {
                    r.Fatal("NGP-Tree", first + i * 2, $"The search tree of mesh {mesh} names face {f.I16(first + i * 2)}, but the mesh has {faces}. {Crash}");
                    return;
                }
        }
    }
}
