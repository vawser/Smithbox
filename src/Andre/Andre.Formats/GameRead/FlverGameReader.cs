#nullable enable

namespace Andre.Formats.GameRead;

/// <summary>
/// Reads a FLVER2 as the games do. Rules and evidence: Claude/Documentation/File Read Rules (ER)/1. Models (FLVER).md and
/// File Read Rules (NR).md and File Read Rules (DS1R).md. Addresses are eldenring.exe's unless marked NR or DSR.
/// </summary>
public sealed class FlverGameReader : IGameFileReader
{
    // 143C2B710, NR 143AB0D50: vertex type -> DXGI format. A type with no format gives the GPU an input it can't use. Types 0x30 and up
    // are past the end of the table.
    private static readonly IReadOnlyList<byte> TypeFormats =
    [
        0x29, 0x10, 0x06, 0x02, 0x2B, 0x12, 0x04, 0x2A, 0x11, 0x03, 0, 0, 0, 0, 0, 0,
        0x1C, 0x1E, 0x20, 0x1C, 0x1F, 0x26, 0x0E, 0x24, 0x0C, 0x25, 0x0D, 0x23, 0x0B, 0x19, 0, 0x18,
        0, 0x19, 0, 0x18, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0x22, 0x0A, 0x1E,
    ];

    public bool Handles(string name, GameFile f) => f.Has(0, 0x80) && f.Data.Span[..6].SequenceEqual("FLVER\0"u8);

    public void Check(string name, GameFile f, GameReadReport r)
    {
        // Byte 6 'B' makes the binder (141A9A5F0) swap a big endian file, which neither game needs
        if (f.U8(6) == 'B')
        {
            r.Notice("FLVER-Endian", 6, $"The model is big endian, which {r.Game.Name}'s own models never are, so it was not checked further.");
            return;
        }

        var version = f.U32(8);

        // 141A9A5F0 (upper bound), 141A9B7B0 (lower bound); NR 141C4F970, 141C50930
        if (version < 0x20000 || version > r.Game.FlverNewest || version == r.Game.FlverRefused)
        {
            r.Fatal("FLVER-Version", 8, $"Version 0x{version:X} is not one {r.Game.Name} loads (its own models use 0x{r.Game.FlverOwn:X}). The model will be missing in game.");
            return;
        }

        // 141A9B7B0 refuses the model unless both are set. From 0x2001E on the second is not needed (NR 141C50930).
        // DSR 14020D910 looks at neither.
        var plain = r.Game.FlverPlain;
        if (!plain && f.U8(0x49) == 0)
            r.Fatal("FLVER-Gate", 0x49, "The model's Unicode flag is off. The game refuses models without it, so it will be missing in game.");
        if (!plain && r.Game.FlverUnk68 && version < 0x2001E && (f.U8(0x68) & 4) == 0)
            r.Fatal("FLVER-Gate", 0x68, $"Header value Unk68 is {f.U32(0x68)}. The game refuses models of version 0x{version:X} without bit 4 in it, so the model will be missing in game.");

        // The tables follow each other, placed from the counts alone (141A9A5F0). Version 2001B moves the later ones.
        if (version < r.Game.FlverOldest || version > r.Game.FlverKnown)
        {
            r.Notice("FLVER-OldVersion", 8, $"Version 0x{version:X} is not one {r.Game.Name}'s own models use. The game loads it, but only the header was checked.");
            return;
        }

        // NR 141C4F970: extra tables inside the geometry block, which none of the game's own models have
        if (version >= 0x2001B && (f.U8(0x68) & 8) != 0)
            r.Notice("FLVER-ExtraTables", 0x68, $"Header value Unk68 is {f.U32(0x68)}, which adds tables none of {r.Game.Name}'s own models have. They were not checked.");

        long dataOffset = f.U32(0x0C), dataLength = f.U32(0x10);
        uint dummyCount = f.U32(0x14), materialCount = f.U32(0x18), nodeCount = f.U32(0x1C), meshCount = f.U32(0x20);
        uint bufferCount = f.U32(0x24), faceSetCount = f.U32(0x50), layoutCount = f.U32(0x54), textureCount = f.U32(0x58);
        // NR 141C4F970: no bone ranges from 2001B on, and no edges from 2001E on
        uint edgeCount = version < 0x2001E ? f.U32(0x60) : 0, boneRangeCount = version < 0x2001B && !plain ? f.U32(0x64) : 0;

        long dummies = 0x80, materials = dummies + dummyCount * 0x40L, nodes = materials + materialCount * 0x20L;
        long meshes = nodes + nodeCount * 0x80L, faceSets = meshes + meshCount * 0x30L, buffers = faceSets + faceSetCount * 0x20L;
        long layouts = buffers + bufferCount * 0x20L, textures = layouts + layoutCount * 0x10L, edges = textures + textureCount * 0x20L;
        long boneRanges = edges + edgeCount * 0x30L, skeletons = boneRanges + boneRangeCount * 4L;

        // The whole block goes to the GPU as one buffer of this size (141A9BE60). DSR 14022D340 and DS2 140B64110 take each part of it
        // on its own, up to wherever that ends.
        if (r.Game.FlverSeparateParts)
            dataLength = Math.Max(0, f.Length - dataOffset);
        else if (!f.Has(dataOffset, dataLength))
            r.Fatal("FLVER-DataBlock", 0x0C, $"The geometry block (0x{dataLength:X} bytes at 0x{dataOffset:X}) runs past the end of the file. The game will likely crash loading it.");

        CheckNodes(f, r, nodes, nodeCount);
        if (version >= 0x2001A)
            CheckSkeletons(f, r, skeletons, nodeCount);
        CheckDummies(f, r, dummies, dummyCount, nodeCount);
        CheckMaterials(f, r, materials, materialCount, textures, textureCount);
        if (!plain) // DSR never looks at them
            CheckLayouts(f, r, layouts, layoutCount);
        CheckMeshes(f, r, new Tables(dataOffset, dataLength, meshes, meshCount, materialCount, nodeCount, faceSets, faceSetCount,
            buffers, bufferCount, layouts, layoutCount, boneRanges, boneRangeCount, f.U8(0x5D), f.U8(0x48), version));
    }

    private static void CheckNodes(GameFile f, GameReadReport r, long nodes, uint count)
    {
        // 141B07D40 follows parents recursively, marking a node only once its parent is done
        var state = new byte[count];
        for (var i = 0; i < count; i++)
        {
            var o = nodes + i * 0x80L;
            f.Utf16(f.U32(o + 0x0C)); // 141B082B0 copies the name up to its terminator

            var parent = f.I16(o + 0x1C);
            if (parent >= count)
                r.Fatal("FLVER-NodeParent", o + 0x1C, $"Node {i} has parent {parent}, but there are only {count} nodes. The game will read outside the model and may crash.");
            // DSR 14022C600, DS2 140B61BD0 place the nodes one after another, each with what its parent's place is by then
            else if (r.Game.FlverFileOrder && parent >= i)
                r.Wrong("FLVER-NodeOrder", o + 0x1C, $"Node {i} comes before its parent {parent}. The game places the nodes in the order of the file, so this one ends up in the wrong place.");
        }

        if (r.Game.FlverFileOrder)
            return;

        for (var i = 0; i < count; i++)
        {
            // Walks up until a finished node, then marks the path
            int at = i;
            while (at >= 0 && at < count && state[at] == 0)
            {
                state[at] = 1;
                at = f.I16(nodes + at * 0x80L + 0x1C);
            }

            if (at >= 0 && at < count && state[at] == 1)
                r.Fatal("FLVER-NodeLoop", nodes + at * 0x80L + 0x1C, $"Node {at} is its own ancestor. The game follows parents until it crashes.");

            at = i;
            while (at >= 0 && at < count && state[at] == 1)
            {
                state[at] = 2;
                at = f.I16(nodes + at * 0x80L + 0x1C);
            }
        }
    }

    private static void CheckSkeletons(GameFile f, GameReadReport r, long at, uint nodeCount)
    {
        // 140B6D8A0: used only if the second list has one bone per node
        var count = f.U16(at + 2);
        if (nodeCount == 0)
            return;

        if (count != nodeCount)
        {
            r.Notice("FLVER-SkeletonCount", at + 2, $"The All Skeletons list has {count} bones and the model {nodeCount} nodes. The game ignores the list unless they match.");
            return;
        }

        long bones = f.U32(at + 8);
        for (var i = 0; i < count; i++)
        {
            var o = bones + i * 0x10L;
            var node = f.I16(o + 8);
            f.I16(o);

            // The node index is where the game writes the bone's parent
            if (node < 0 || node >= nodeCount)
                r.Fatal("FLVER-SkeletonNode", o + 8, $"All Skeletons bone {i} is for node {node}, but there are only {nodeCount} nodes. The game will overwrite unrelated memory and may crash.");
        }
    }

    private static void CheckDummies(GameFile f, GameReadReport r, long dummies, uint count, uint nodeCount)
    {
        for (var i = 0; i < count; i++)
        {
            var o = dummies + i * 0x40L;
            var parent = f.I16(o + 0x1E);

            // 141B08770: with the byte at +2E set, the position is taken from the parent node without a check
            if (f.U8(o + 0x2E) != 0 && (parent < 0 && !r.Game.FlverPlain || parent >= nodeCount)) // DSR 140224710 uses the first node below 0
                r.Fatal("FLVER-DummyParent", o + 0x1E, $"Dummy {i} (reference {f.I16(o + 0x1C)}) is placed relative to node {parent}, which doesn't exist. The game will read outside the model, so it is misplaced or crashes.");
        }
    }

    private static void CheckMaterials(GameFile f, GameReadReport r, long materials, uint count, long textures, uint textureCount)
    {
        for (var i = 0; i < count; i++)
        {
            var o = materials + i * 0x20L;
            f.Utf16(f.U32(o));     // 141A651D0, name
            f.Utf16(f.U32(o + 4)); // and MTD path

            uint used = f.U32(o + 8), first = f.U32(o + 0x0C);
            if (used > 0 && (long)first + used > textureCount)
                r.Fatal("FLVER-MaterialTextures", o + 8, $"Material {i} uses textures {first} to {(long)first + used - 1}, but there are only {textureCount}. The game will read outside the model and may crash.");
            else
                for (var t = 0; t < used; t++)
                {
                    f.Utf16(f.U32(textures + (first + t) * 0x20L));     // Path
                    f.Utf16(f.U32(textures + (first + t) * 0x20L + 4)); // Sampler name (141A9A510)
                }

            if (r.Game.FlverPlain) // no use of the list was found
                continue;

            // 141A9A400, 141B664B0: 0 = none, else items until ID 7FFFFFFF. No other ID ends the list, not even -1.
            long gx = f.U32(o + 0x14);
            if (gx == 0)
                continue;

            while (true)
            {
                if (!f.Has(gx, 0x0C))
                {
                    r.Fatal("FLVER-GxEnd", o + 0x14, $"Material {i}'s GX list has no end marker (0x7FFFFFFF). The game will read past the file and may crash.");
                    break;
                }

                if (f.U32(gx) == 0x7FFFFFFF || r.Game.FlverGxZeroEnds && f.U32(gx) == 0)
                    break;

                var size = f.I32(gx + 8);
                if (size <= 0)
                {
                    r.Fatal("FLVER-GxSize", gx + 8, $"Material {i} has a GX item with size {size}. The game will freeze or crash on it.");
                    break;
                }

                gx += size;
            }
        }
    }

    private static void CheckLayouts(GameFile f, GameReadReport r, long layouts, uint count)
    {
        for (var i = 0; i < count; i++)
        {
            uint members = f.U32(layouts + i * 0x10L), at = f.U32(layouts + i * 0x10L + 0x0C);
            f.Span(at, members * 0x14L);

            for (var m = 0; m < members; m++)
            {
                var o = at + m * 0x14L;
                uint type = f.U32(o + 8), semantic = f.U32(o + 0x0C);

                // 141B0E480
                var types = r.Game.FlverTypes ?? TypeFormats;
                if (type >= types.Count || types[(int)type] == 0)
                    r.Wrong("FLVER-LayoutType", o + 8, $"Buffer layout {i}, member {m} has type 0x{type:X}, which {r.Game.Name} has no format for. Meshes using it will be broken or missing.");
                if (semantic >= r.Game.FlverSemantics)
                    r.Wrong("FLVER-LayoutSemantic", o + 0x0C, $"Buffer layout {i}, member {m} has semantic {semantic}, which {r.Game.Name} doesn't know. Meshes using it will be broken or missing.");
            }
        }
    }

    private sealed record Tables(long DataOffset, long DataLength, long Meshes, uint MeshCount, uint MaterialCount, uint NodeCount,
        long FaceSets, uint FaceSetCount, long Buffers, uint BufferCount, long Layouts, uint LayoutCount, long BoneRanges,
        uint BoneRangeCount, byte BoundsKind, byte IndexSize, uint Version);

    private static void CheckMeshes(GameFile f, GameReadReport r, Tables t)
    {
        // Largest index of each face set, or -1 when it can't be read
        var largest = new long[t.FaceSetCount];
        for (var i = 0; i < t.FaceSetCount; i++)
            largest[i] = CheckFaceSet(f, r, t, i);

        for (var i = 0; i < t.BufferCount; i++)
            CheckBuffer(f, r, t, i);

        for (var i = 0; i < t.MeshCount; i++)
        {
            var o = t.Meshes + i * 0x30L;
            var material = f.U16(o + 4); // Read as 16 bits (141B0A8B0)
            if (material >= t.MaterialCount)
                r.Fatal("FLVER-MeshMaterial", o + 4, $"Mesh {i} uses material {material}, but there are only {t.MaterialCount}. The game will read outside the model and may crash.");

            // The counts are read as 16 bits, so a larger one is cut
            uint boneCount = f.U32(o + 0x14), faceSetCount = f.U32(o + 0x20), bufferCount = f.U32(o + 0x28);
            if ((t.BoneRangeCount == 0 && boneCount > 0xFFFF) || faceSetCount > 0xFFFF || bufferCount > 0xFFFF)
                r.Wrong("FLVER-MeshCounts", o + 0x14, $"Mesh {i} has more than 65,535 bones, face sets or vertex buffers. The game keeps only part of them.");

            long bones = f.U32(o + 0x1C);
            if (t.BoneRangeCount == 0)
                f.Span(bones, (boneCount & 0xFFFF) * 4L);

            // 0 = none. 1: minimum and maximum, 2: a third vector too (141B0A8B0)
            long bounds = f.U32(o + 0x18);
            if (r.Game.FlverMeshBounds && bounds != 0 && t.BoundsKind is 1 or 2)
                f.Span(bounds, t.BoundsKind == 2 ? 0x24 : 0x18);

            long bufferList = f.U32(o + 0x2C), faceSetList = f.U32(o + 0x24);
            var vertexCount = long.MaxValue;
            for (var b = 0; b < (bufferCount & 0xFFFF); b++)
            {
                var buffer = f.U32(bufferList + b * 4L);
                if (buffer >= t.BufferCount)
                {
                    r.Fatal("FLVER-MeshBuffer", bufferList + b * 4L, $"Mesh {i} uses vertex buffer {buffer}, but there are only {t.BufferCount}. The game will read outside the model and may crash.");
                    continue;
                }

                vertexCount = Math.Min(vertexCount, f.U32(t.Buffers + buffer * 0x20L + 0x0C));
                CheckVertexBones(f, r, t, i, (int)buffer, boneCount);
            }

            if (r.Game.FlverPlain && (bufferCount & 0xFFFF) > 4)
                r.Wrong("FLVER-MeshCounts", o + 0x28, $"Mesh {i} has {bufferCount} vertex buffers. The game has places for 4.");

            for (var s = 0; s < (faceSetCount & 0xFFFF); s++)
            {
                var set = f.U32(faceSetList + s * 4L);
                if (set >= t.FaceSetCount)
                    r.Fatal("FLVER-MeshFaceSet", faceSetList + s * 4L, $"Mesh {i} uses face set {set}, but there are only {t.FaceSetCount}. The game will read outside the model and may crash.");
                else if (vertexCount != long.MaxValue && largest[set] >= vertexCount)
                    r.Wrong("FLVER-VertexIndex", t.FaceSets + set * 0x20L + 0x0C, $"Mesh {i}'s face set {s} uses vertex {largest[set]}, but the mesh has {vertexCount}. Its triangles will stretch or vanish.");
            }
        }
    }

    private static long CheckFaceSet(GameFile f, GameReadReport r, Tables t, int i)
    {
        var o = t.FaceSets + i * 0x20L;
        uint count = f.U32(o + 8), at = f.U32(o + 0x0C);

        // 141B0C980: the header's size wins, else the face set's, and the start is divided by it
        var bits = t.IndexSize != 0 ? t.IndexSize : f.U8(o + 0x18);
        if (r.Game.FlverPlain)
        {
            // DSR 14022D4A7: 32 bits unless the header says 16, whatever the face set says
            if (bits != 32 && t.IndexSize != 16)
            {
                r.Wrong("FLVER-IndexSize", o + 0x18, $"Face set {i} has {bits}-bit indices, but the header says {t.IndexSize}. The game only looks at the header and reads them as 32-bit, so its triangles will be garbage.");
                return -1;
            }

            // 14022D47A: the count is in bytes then, and the data is unpacked first
            if ((f.U32(o) & 0x40000000) != 0)
            {
                if (at + (long)count > t.DataLength)
                    r.Fatal("FLVER-IndexRange", o + 0x0C, $"Face set {i}'s compressed indices run past the end of the file. The mesh will be garbage, or the game will crash.");
                return -1;
            }
        }
        // DS2 140B64110: the header's, a signed byte, whatever the face set says
        if (r.Game.FlverIndexLengths)
        {
            if (t.IndexSize != 0 && f.U8(o + 0x18) is var own && own != 0 && own != t.IndexSize)
            {
                r.Wrong("FLVER-IndexSize", o + 0x18, $"Face set {i} has {own}-bit indices, but the header says {t.IndexSize}. The game only looks at the header, so its triangles will be garbage.");
                return -1;
            }
            bits = t.IndexSize;
        }
        if (bits < 8)
        {
            r.Fatal("FLVER-IndexSize", o + 0x18, $"Face set {i} has index size {bits}. The game divides by it, so it will crash.");
            return -1;
        }

        // Anything but 16 is drawn as 32 bit
        if (bits is not (16 or 32))
        {
            r.Wrong("FLVER-IndexSize", o + 0x18, $"Face set {i} has {bits}-bit indices. The game reads them as 32-bit, so its triangles will be garbage.");
            return -1;
        }

        var bytes = bits / 8;
        if (!r.Game.FlverPlain && at % bytes != 0)
            r.Wrong("FLVER-IndexAlign", o + 0x0C, $"Face set {i}'s indices start at 0x{at:X}, which is not a multiple of {bytes}. The game rounds it down, so its triangles will be garbage.");

        // NR 141CC6220: from 0x2001E on every face set is drawn as separate triangles
        if (t.Version >= 0x2001E && f.U8(o + 4) != 0)
            r.Wrong("FLVER-StripIgnored", o + 4, $"Face set {i} is a triangle strip. {r.Game.Name} draws every face set of a version 0x{t.Version:X} model as separate triangles, so it will be garbled.");

        // Tables on the stack: topology 0..2 (141B0CB3D), culling 0..2 (141B0CB31)
        if (f.U8(o + 4) > r.Game.FlverTopologies || f.U8(o + 5) > 2)
            r.Wrong("FLVER-FaceSetMode", o + 4, $"Face set {i} has triangle strip value {f.U8(o + 4)} and cull value {f.U8(o + 5)}. The game knows only 0 to {r.Game.FlverTopologies} and 0 to 2.");

        // DS2 140B64110 copies as many bytes as are said here, and draws the count
        if (r.Game.FlverIndexLengths && f.U32(o + 0x10) < (long)count * bytes)
            r.Wrong("FLVER-IndexLength", o + 0x10, $"Face set {i} has {count} indices, but its stored length is only 0x{f.U32(o + 0x10):X} bytes. The game drops the rest, so triangles will be missing or garbage.");

        if (at + (long)count * bytes > t.DataLength)
        {
            r.Fatal("FLVER-IndexRange", o + 0x0C, $"Face set {i}'s indices run past the end of the geometry block. The mesh will be garbage, or the game will crash.");
            return -1;
        }

        long max = -1;
        var span = f.Span(t.DataOffset + at, (long)count * bytes);

        // The restart marker splits strips
        if (bits == 16)
        {
            foreach (var x in System.Runtime.InteropServices.MemoryMarshal.Cast<byte, ushort>(span))
                if (x != 0xFFFF && x > max) max = x;
        }
        else
        {
            foreach (var x in System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(span))
                if (x != 0xFFFFFFFF && x > max) max = x;
        }

        return max;
    }

    private static void CheckBuffer(GameFile f, GameReadReport r, Tables t, int i)
    {
        var o = t.Buffers + i * 0x20L;
        uint layout = f.U32(o + 4), stride = f.U32(o + 8), count = f.U32(o + 0x0C), length = f.U32(o + 0x18), at = f.U32(o + 0x1C);

        if (!r.Game.FlverPlain && layout >= t.LayoutCount)
            r.Fatal("FLVER-BufferLayout", o + 4, $"Vertex buffer {i} uses layout {layout}, but there are only {t.LayoutCount}. The game will read outside the model and may crash.");

        // 141B0D240: with this bit the last field is the buffer it shares, and the one before it where it starts there
        if ((f.U32(o) & 0x10000000) != 0)
        {
            if (!r.Game.FlverSharedBuffers) // NR 141CC6A00 looks at no bits
                r.Wrong("FLVER-BufferShared", o, $"Vertex buffer {i} is marked as sharing another one's data. {r.Game.Name} doesn't support that, so its mesh will be garbage.");
            else if (at >= t.BufferCount)
                r.Fatal("FLVER-BufferShared", o + 0x1C, $"Vertex buffer {i} shares buffer {at}, but there are only {t.BufferCount}. The game will read outside the model and may crash.");
            return;
        }

        if (at + (long)Math.Max(length, (long)stride * count) > t.DataLength)
            r.Fatal("FLVER-BufferRange", o + 0x1C, $"Vertex buffer {i} runs past the end of the geometry block. The mesh will be garbage, or the game will crash.");
        else if ((long)stride * count > length)
            r.Wrong("FLVER-BufferLength", o + 0x18, $"Vertex buffer {i} holds {count} vertices of {stride} bytes, but its stored length is 0x{length:X}. Copies the game makes of it will be cut short.");
    }

    private static void CheckVertexBones(GameFile f, GameReadReport r, Tables t, int mesh, int buffer, uint boneCount)
    {
        var o = t.Buffers + buffer * 0x20L;
        uint layout = f.U32(o + 4), stride = f.U32(o + 8), count = f.U32(o + 0x0C), at = f.U32(o + 0x1C);
        if (layout >= t.LayoutCount || (f.U32(o) & 0x10000000) != 0 || at + (long)stride * count > t.DataLength || t.BoneRangeCount != 0)
            return;

        uint members = f.U32(t.Layouts + layout * 0x10L), memberAt = f.U32(t.Layouts + layout * 0x10L + 0x0C);
        for (var m = 0; m < members; m++)
        {
            var mo = memberAt + m * 0x14L;
            uint type = f.U32(mo + 8), offset = f.U32(mo + 4);
            if (f.U32(mo + 0x0C) != 2 || type is not (0x11 or 0x2F or 0x18) || offset + (type == 0x18 ? 8 : 4) > stride)
                continue;

            // Not traced in the exe (a shader does it), so a notice only
            var limit = boneCount > 0 ? boneCount : t.NodeCount;
            // DSR 14022E1E2 drops the rest of the mesh's bones without a word
            var kept = r.Game.FlverMeshBones;
            var cut = kept > 0 && boneCount > kept;
            if (cut) limit = (uint)kept;
            var data = f.Span(t.DataOffset + at, (long)stride * count);
            int bad = 0, largest = 0;
            for (var v = 0; v < count; v++)
            {
                var p = (int)(v * stride + offset);
                for (var k = 0; k < 4; k++)
                {
                    int bone = type == 0x18 ? data[p + k * 2] | data[p + k * 2 + 1] << 8 : data[p + k];
                    if (bone < limit) continue;
                    bad++;
                    largest = Math.Max(largest, bone);
                }
            }

            if (bad > 0 && cut)
                r.Wrong("FLVER-MeshBones", o, $"Mesh {mesh} has {boneCount} bones, and {r.Game.Name} only keeps the first {kept}. {bad} bone slots of its vertices use the others (largest {largest}), so those vertices will stretch or stay behind.");
            else if (bad > 0)
                r.Notice("FLVER-VertexBone", o, $"Mesh {mesh} has {bad} bone slots past the {limit} bones it can use (largest {largest}). If they carry weight, those vertices will stretch.");
        }
    }
}
