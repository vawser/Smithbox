using SoulsFormats;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.MapEditor;

/// <summary>A template map piece, opened: its container (if it has one) and the FLVER in it.</summary>
public sealed class LightShellModel
{
    public IBinder Binder;
    public BinderFile FlverFile;
    public FLVER2 Flver2;
    public FLVER0 Flver0;
}

/// <summary>
/// The file level part of the Light Shell tool (<see cref="LightShellBuilder"/>): the FLVER rebuilt as the shell and
/// the black texture. Only SoulsFormats is used, so Claude/Tools/LightShellSurvey (build mode) compiles this file to
/// check it against each game's files.
/// </summary>
public static class LightShellFiles
{
    /// <summary>
    /// A map piece file opened as a template: a binder's own FLVER (not SDT's _S shadow FLVER beside it), or a loose
    /// FLVER. Null if it has no static mesh with faces to build on.
    /// </summary>
    public static LightShellModel Open(Memory<byte> bytes)
    {
        var model = new LightShellModel();

        // Binders are mounted files, read with Is and Read (their IsRead isn't implemented)
        var raw = bytes.ToArray();

        if (BND4.Is(raw))
            model.Binder = BND4.Read(bytes);
        else if (BND3.Is(raw))
            model.Binder = BND3.Read(bytes);

        if (model.Binder != null)
        {
            model.FlverFile = model.Binder.Files
                .Where(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f.Name.EndsWith("_S.flver", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
                .FirstOrDefault();

            if (model.FlverFile == null)
                return null;

            bytes = model.FlverFile.Bytes;
        }

        if (FLVER2.IsRead(bytes, out var flver2))
        {
            if (!flver2.Meshes.Any(IsUsable))
                return null;

            model.Flver2 = flver2;
            return model;
        }

        if (FLVER0.IsRead(bytes, out var flver0))
        {
            if (!flver0.Meshes.Any(m => m.Dynamic == 0 && m.Vertices.Count > 0))
                return null;

            model.Flver0 = flver0;
            return model;
        }

        return null;
    }

    /// <summary>Materials that aren't a plain opaque surface, by their name or shader: skies, water, glass, foliage...</summary>
    private static readonly Regex SpecialMaterial = new(@"sky|water|glass|translucent|decal|edge|fog|cloud|moon|ocean|foliage|grass|leaf|tree|_alp|\[.*?alp",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    /// <summary>
    /// Whether the mesh the shell would be built on has a plain opaque material, so it casts shadow as an ordinary
    /// surface does (a sky dome's or water's material may not). Used to choose among a map's own pieces.
    /// </summary>
    public static bool HasPlainMaterial(LightShellModel model)
    {
        var (name, mtd) = model.Flver2 is { } f2
            ? f2.Meshes.Where(IsUsable).Select(m => f2.Materials[Math.Clamp(m.MaterialIndex, 0, f2.Materials.Count - 1)]).Select(m => (m.Name, m.MTD)).First()
            : model.Flver0.Meshes.Where(m => m.Dynamic == 0 && m.Vertices.Count > 0)
                .Select(m => model.Flver0.Materials[Math.Clamp((int)m.MaterialIndex, 0, model.Flver0.Materials.Count - 1)]).Select(m => (m.Name, m.MTD)).First();

        return !SpecialMaterial.IsMatch(name ?? "") && !SpecialMaterial.IsMatch(mtd ?? "");
    }

    private static bool IsUsable(FLVER2.Mesh mesh) => mesh.Dynamic == 0 && mesh.Vertices.Count > 0 && mesh.FaceSets.Count > 0;

    /// <summary>
    /// The shell's file: the template rebuilt from the triangles (in the part's space, three corners each), renamed from
    /// the template's stem and map to the new ones (binder file name, FLVER node names), with only the FLVER kept in a
    /// binder. albedoName, if given, is the texture the material's albedo slot is pointed at, in the template's path
    /// style under the area's tex folder. Compression is the template's.
    /// </summary>
    public static byte[] Build(LightShellModel model, List<Vector3> triangles, string oldStem, string newStem, string oldMap, string newMap,
        string albedoName)
    {
        var area = newMap[..3].ToLowerInvariant();
        var sameArea = string.Equals(oldMap[..3], newMap[..3], StringComparison.OrdinalIgnoreCase);

        if (model.Flver2 != null)
            BuildFlver2(model.Flver2, triangles, albedoName, area, sameArea);
        else
            BuildFlver0(model.Flver0, triangles, albedoName, area, sameArea);

        foreach (var node in model.Flver2?.Nodes ?? model.Flver0.Nodes)
        {
            if (!string.IsNullOrEmpty(node.Name))
                node.Name = ReplaceIgnoreCase(node.Name, oldStem, newStem);
        }

        var flverBytes = model.Flver2 != null ? model.Flver2.Write() : model.Flver0.Write();

        if (model.Binder == null)
            return flverBytes;

        model.FlverFile.Bytes = flverBytes;
        model.FlverFile.Name = ReplaceIgnoreCase(ReplaceIgnoreCase(model.FlverFile.Name, oldStem, newStem), oldMap, newMap);

        // Only the FLVER: the template's other files (grass, SDT's _S shadow mesh and hkx) are its own
        model.Binder.Files.Clear();
        model.Binder.Files.Add(model.FlverFile);

        return model.Binder switch
        {
            BND4 bnd4 => bnd4.Write(),
            BND3 bnd3 => bnd3.Write(),
            _ => null
        };
    }

    private static string ReplaceIgnoreCase(string text, string oldValue, string newValue)
        => Regex.Replace(text, Regex.Escape(oldValue), newValue.Replace("$", "$$"), RegexOptions.IgnoreCase);

    /// <summary>
    /// The template's first static mesh rebuilt as the shell: one material, its GX list and the layouts it uses kept;
    /// each triangle given its own three corners with the face's normal (so it is flat-shaded), UVs at zero; drawn from
    /// both sides as the games' shells are. The mesh's bounding box follows the template's style (ER and SDT store it
    /// as centre and half extents, DS3 as min and max).
    /// </summary>
    private static void BuildFlver2(FLVER2 flver, List<Vector3> triangles, string albedoName, string area, bool sameArea)
    {
        var mesh = flver.Meshes.First(IsUsable);
        var material = flver.Materials[Math.Clamp(mesh.MaterialIndex, 0, flver.Materials.Count - 1)];

        if (material.GXIndex >= 0 && material.GXIndex < flver.GXLists.Count)
        {
            flver.GXLists = [flver.GXLists[material.GXIndex]];
            material.GXIndex = 0;
        }

        flver.Materials = [material];
        mesh.MaterialIndex = 0;

        var albedoSet = false;
        foreach (var texture in material.Textures)
            texture.Path = RetargetTexture(texture.ParamName, texture.Path, albedoName, area, sameArea, ref albedoSet);

        var layouts = mesh.VertexBuffers.Select(b => b.LayoutIndex).Distinct().OrderBy(i => i).ToList();
        flver.BufferLayouts = layouts.Select(i => flver.BufferLayouts[i]).ToList();

        foreach (var buffer in mesh.VertexBuffers)
            buffer.LayoutIndex = layouts.IndexOf(buffer.LayoutIndex);

        var templateBox = mesh.BoundingBox;
        var oriented = templateBox != null && (templateBox.Unk != Vector3.Zero || flver.Header.Version >= 0x2001A);

        mesh.Vertices = BuildVertices(mesh.Vertices[0], triangles);

        var faceSet = mesh.FaceSets[0];
        faceSet.Flags = FLVER2.FaceSet.FSFlags.None;
        faceSet.TriangleStrip = false;
        faceSet.CullBackfaces = false;
        faceSet.Indices = Enumerable.Range(0, mesh.Vertices.Count).ToList();
        mesh.FaceSets = [faceSet];

        flver.Meshes = [mesh];
        flver.Dummies?.Clear();

        var (min, max) = Bounds(triangles);

        if (templateBox != null)
        {
            mesh.BoundingBox = oriented
                ? new FLVER2.Mesh.BoundingBoxes { Unk = (min + max) / 2, Min = (max - min) / 2, Max = Vector3.Zero }
                : new FLVER2.Mesh.BoundingBoxes { Min = min, Max = max, Unk = Vector3.Zero };
        }

        flver.Header.BoundingBoxMin = min;
        flver.Header.BoundingBoxMax = max;

        foreach (var node in flver.Nodes)
        {
            node.BoundingBoxMin = min;
            node.BoundingBoxMax = max;
        }
    }

    /// <summary>As <see cref="BuildFlver2"/>, for DES's FLVER0.</summary>
    private static void BuildFlver0(FLVER0 flver, List<Vector3> triangles, string albedoName, string area, bool sameArea)
    {
        var mesh = flver.Meshes.First(m => m.Dynamic == 0 && m.Vertices.Count > 0);
        var material = flver.Materials[Math.Clamp((int)mesh.MaterialIndex, 0, flver.Materials.Count - 1)];

        flver.Materials = [material];
        mesh.MaterialIndex = 0;

        var albedoSet = false;
        foreach (var texture in material.Textures)
            texture.Path = RetargetTexture(texture.ParamName, texture.Path, albedoName, area, sameArea, ref albedoSet);

        mesh.Vertices = BuildVertices(mesh.Vertices[0], triangles);
        mesh.Indices = Enumerable.Range(0, mesh.Vertices.Count).ToList();
        mesh.TriangleStrip = false;
        mesh.CullBackfaces = false;

        flver.Meshes = [mesh];
        flver.Dummies?.Clear();

        var (min, max) = Bounds(triangles);
        flver.Header.BoundingBoxMin = min;
        flver.Header.BoundingBoxMax = max;

        foreach (var node in flver.Nodes)
        {
            node.BoundingBoxMin = min;
            node.BoundingBoxMax = max;
        }
    }

    /// <summary>Three corners per triangle, copies of the template's vertex with the face's normal and tangent.</summary>
    private static List<FLVER.Vertex> BuildVertices(FLVER.Vertex prototype, List<Vector3> triangles)
    {
        var vertices = new List<FLVER.Vertex>(triangles.Count);

        for (var t = 0; t + 2 < triangles.Count; t += 3)
        {
            var a = triangles[t];
            var b = triangles[t + 1];
            var c = triangles[t + 2];

            var normal = Vector3.Cross(b - a, c - a);
            normal = normal.LengthSquared() > 1e-12f ? Vector3.Normalize(normal) : Vector3.UnitY;

            var edge = b - a;
            var tangent = edge.LengthSquared() > 1e-12f ? Vector3.Normalize(edge) : Vector3.UnitX;
            var bitangent = Vector3.Cross(normal, tangent);

            foreach (var corner in new[] { a, b, c })
            {
                var vertex = new FLVER.Vertex(prototype)
                {
                    Position = corner,
                    Normal = normal,
                    Bitangent = new Vector4(bitangent, 1)
                };

                for (var i = 0; i < vertex.UVs.Count; i++)
                    vertex.UVs[i] = Vector3.Zero;

                for (var i = 0; i < vertex.Tangents.Count; i++)
                    vertex.Tangents[i] = new Vector4(tangent, 1);

                vertices.Add(vertex);
            }
        }

        return vertices;
    }

    private static (Vector3 Min, Vector3 Max) Bounds(List<Vector3> points)
    {
        var min = new Vector3(float.MaxValue);
        var max = new Vector3(float.MinValue);

        foreach (var p in points)
        {
            min = Vector3.Min(min, p);
            max = Vector3.Max(max, p);
        }

        return (min, max);
    }

    /// <summary>
    /// A material texture's path for the shell: the first albedo (diffuse) slot points at the black texture when one was
    /// made, in the template's own path style (N:\...\map\m30\tex\name.tif); a blend material's second albedo is left.
    /// Other slots naming a map texture of another area are emptied, as that area's binders aren't loaded with the map.
    /// </summary>
    private static string RetargetTexture(string param, string path, string albedoName, string area, bool sameArea, ref bool albedoSet)
    {
        param ??= "";
        path ??= "";

        var isAlbedo = param.Contains("Diffuse", StringComparison.OrdinalIgnoreCase)
            || param.Contains("Albedo", StringComparison.OrdinalIgnoreCase);

        if (isAlbedo && albedoName != null && !albedoSet)
        {
            albedoSet = true;
            return AlbedoPath(path, area, albedoName);
        }

        if (!sameArea && Regex.IsMatch(path, @"[\\/]map[\\/]m\d\d[\\/]", RegexOptions.IgnoreCase))
            return "";

        return path;
    }

    private static string AlbedoPath(string templatePath, string area, string name)
    {
        var m = Regex.Match(templatePath, @"^(.*[\\/])map[\\/]m\d\d[\\/]tex[\\/][^\\/]*?(\.\w+)?$", RegexOptions.IgnoreCase);

        if (m.Success)
        {
            var ext = m.Groups[2].Success ? m.Groups[2].Value : ".tif";
            return $"{m.Groups[1].Value}map\\{area}\\tex\\{name}{ext}";
        }

        var data = templatePath.IndexOf("\\data\\", StringComparison.OrdinalIgnoreCase);
        var root = data >= 0 ? templatePath[..(data + 6)] : "N:\\data\\";

        return $"{root}Model\\map\\{area}\\tex\\{name}.tif";
    }

    /// <summary>
    /// A TPF holding one black texture named name, made from the smallest BC1 texture of the area's binder files (so it
    /// has their platform, format and container settings) with its pixel data zeroed, which BC1 decodes as opaque
    /// black. On PC, without a BC1 texture to follow, a 4x4 DXT1 one in a container like the area's. Null if neither
    /// can be made. pattern is the binder file it was made from, for its compression.
    /// </summary>
    public static byte[] MakeBlackTpf(IEnumerable<BinderFile> areaFiles, string name, out BinderFile pattern)
    {
        pattern = null;
        var files = areaFiles.OrderBy(f => f.Bytes.Length).ToList();
        var tried = 0;

        foreach (var file in files)
        {
            if (tried++ > 400)
                break;

            TPF tpf;
            try
            {
                tpf = TPF.Read(file.Bytes);
            }
            catch
            {
                continue;
            }

            var texture = tpf.Textures.FirstOrDefault(t => IsBc1(t, out _));

            if (texture == null)
                continue;

            IsBc1(texture, out var dataOffset);

            var bytes = texture.Bytes.ToArray();
            Array.Clear(bytes, dataOffset, bytes.Length - dataOffset);

            texture.Name = name;
            texture.Bytes = bytes;
            tpf.Textures = [texture];

            pattern = file;
            return tpf.Write();
        }

        foreach (var file in files.Take(20))
        {
            TPF like;
            try
            {
                like = TPF.Read(file.Bytes);
            }
            catch
            {
                continue;
            }

            if (like.Platform != TPF.TPFPlatform.PC)
                return null;

            like.Textures = [new TPF.Texture(name, 0, 0, BlackDxt1(), TPF.TPFPlatform.PC)];
            pattern = file;
            return like.Write();
        }

        return null;
    }

    /// <summary>
    /// Whether a texture is BC1 (DXT1), and where its pixel data starts: after the DDS header on PC, at once on the
    /// consoles (their header is kept apart).
    /// </summary>
    public static bool IsBc1(TPF.Texture texture, out int dataOffset)
    {
        dataOffset = 0;
        var bytes = texture.Bytes;

        if (texture.Platform != TPF.TPFPlatform.PC)
            return texture.Header != null && texture.Header.DXGIFormat is 70 or 71 or 72;

        if (bytes == null || bytes.Length < 128 || Encoding.ASCII.GetString(bytes, 0, 4) != "DDS ")
            return false;

        var fourCC = Encoding.ASCII.GetString(bytes, 84, 4);

        if (fourCC == "DXT1")
        {
            dataOffset = 128;
            return true;
        }

        if (fourCC == "DX10" && bytes.Length >= 148)
        {
            dataOffset = 148;
            return BitConverter.ToInt32(bytes, 128) is 70 or 71 or 72;
        }

        return false;
    }

    /// <summary>A 4x4 DXT1 DDS, one block of zeros: opaque black.</summary>
    private static byte[] BlackDxt1()
    {
        var dds = new byte[128 + 8];
        void Int(int offset, int value) => BitConverter.GetBytes(value).CopyTo(dds, offset);

        Encoding.ASCII.GetBytes("DDS ").CopyTo(dds, 0);
        Int(4, 124);
        Int(8, 0x81007);
        Int(12, 4);
        Int(16, 4);
        Int(20, 8);
        Int(28, 1);
        Int(76, 32);
        Int(80, 0x4);
        Encoding.ASCII.GetBytes("DXT1").CopyTo(dds, 84);
        Int(108, 0x1000);

        return dds;
    }
}
