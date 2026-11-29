using Havok.Shared;
using SoulsFormats;
using StudioCore.Editors.MapEditor;
using System.Numerics;

namespace StudioCore.Port;

/// <summary>
/// Map collision of one of ER and NR into a map of the other (ER to NR Map Port Plan.md P5, NR -> ER §5). Both games
/// use hk2018 tagfiles of one fsnpCustomParamCompressedMeshShape body per file, named alike (CollisionEditorNaming),
/// but each map's binder has its own type compendium (m10_00's differs between the games), so the source's files can't
/// be copied as bytes. Each source file is read with the source's compendium, and its shape object (the generated
/// hk2018 classes are shared) goes into the body of a template file of the target binder, read with the target's
/// compendium: the mesh, its welding and BVH stay the source's exactly, and the file is written in the target's types.
/// The body keeps the template's settings (filter, quality, motion) with the source's position, orientation and the
/// new model's name. If the shape can't be written so, the mesh is rebuilt from its triangles on the template, as the
/// DS3 port does (CollisionEditorShapes.MakeNewCollision). Surfaces (material id % 100, HitMtrlParam rows) the target
/// lacks are remapped by the pair's HitMaterials.json (ER's 60-62 into NR; NR's 50-56 into ER); rows 0-49 are in both,
/// 46 of 48 shared rows byte-equal.
/// </summary>
public sealed class ErNrCollision
{
    private readonly IReadOnlyDictionary<int, int> SurfaceRemap;
    private readonly ErNrGame Source;
    private readonly ErNrGame Target;
    private static readonly CollisionEditorNaming Naming = CollisionEditorNaming.For("ER");

    public Dictionary<string, int> Notes { get; } = new();

    /// <summary>The h mesh box of each ported model (its own space), for the EnvMap bounds.</summary>
    public Dictionary<string, (Vector3 Min, Vector3 Max)> Boxes { get; } = new(StringComparer.OrdinalIgnoreCase);

    public ErNrCollision(ErNrGame source, ErNrGame target, IReadOnlyDictionary<int, int> surfaceRemap)
    {
        Source = source;
        Target = target;
        SurfaceRemap = surfaceRemap;
    }

    private void Note(string text) => Notes[text] = Notes.GetValueOrDefault(text) + 1;

    public sealed record LayerResult(int Copied, int Rebuilt, int Failed, List<string> Built, List<string> Problems);

    /// <summary>
    /// Ports the source models' files of one layer (h or l) from the source binder into the target binder (in place).
    /// The erX / nrX names are the source's and the target's (they date from the ER -> NR port).
    /// <paramref name="numberOf"/> gives a model's number in the target. Returns what was built; the caller writes the
    /// binder. Models without a file in this layer are skipped (an l file is optional).
    /// </summary>
    public LayerResult PortLayer(string type, BXF4 erBinder, string erMap, BXF4 nrBinder, string target,
        IEnumerable<string> erModels, Func<string, string> numberOf, CancellationToken cancel)
    {
        var problems = new List<string>();
        var built = new List<string>();
        var erCompendium = ReadCompendium(erBinder, Source.Havok);
        var nrCompendium = ReadCompendium(nrBinder, Target.Havok);

        var nrFiles = nrBinder.Files.Where(f => f.Name.Contains(".hkx.dcx") && f.Name.Split('\\').Length == 2).ToList();
        var sample = nrFiles.FirstOrDefault() ?? throw new InvalidOperationException($"The target's {type} binder has no collision file to copy the layout from");
        var folder = sample.Name.Split('\\')[0];
        DCX.Decompress(sample.Bytes, out DCX.Type compression);

        // The template: the first single-body compressed mesh, as the Collision Editor's Create tab picks it
        byte[] templateBytes = null;
        foreach (var f in nrFiles)
        {
            var b = Bytes(f);
            if (CollisionEditorShapes.IsTemplate(Havok.Files.HavokFile.Read(b, Target.Havok, nrCompendium))) { templateBytes = b; break; }
        }
        if (templateBytes == null) { problems.Add($"{type}: no {Target.Name} template collision in the target binder"); return new LayerResult(0, 0, 0, built, problems); }

        int copied = 0, rebuilt = 0, failed = 0;
        foreach (var model in erModels)
        {
            cancel.ThrowIfCancellationRequested();
            var erName = Naming.FileName(type, erMap, model[1..]);
            var erFile = erBinder.Files.FirstOrDefault(f => Path.GetFileName(f.Name.Replace('\\', '/')).Equals(erName, StringComparison.OrdinalIgnoreCase));
            if (erFile == null) { if (type == "h") problems.Add($"{model}: no {type} file in the {Source.Name} binder"); continue; }

            var number = numberOf(model);
            try
            {
                var erDoc = Havok.Files.HavokFile.Read(Bytes(erFile), Source.Havok, erCompendium);
                var (vertices, materials) = Triangles(erDoc);
                if (materials.Count == 0) { problems.Add($"{model} {type}: no triangles"); continue; }

                byte[] data = null;
                var bodies = CollisionGeometry.Bodies(erDoc.Objects).ToList();
                if (bodies.Count == 1 && bodies[0] is Havok.hk2018.hknpBodyCinfo erBody && erBody.m_shape is Havok.hk2018.fsnpCustomParamCompressedMeshShape erShape)
                {
                    try
                    {
                        RemapSurfaces(erShape);
                        var template = Havok.Files.HavokFile.Read(templateBytes, Target.Havok, nrCompendium);
                        var body = (Havok.hk2018.hknpBodyCinfo)CollisionEditorShapes.GetTemplateBody(template);
                        body.m_shape = erShape;
                        body.m_position = erBody.m_position;
                        body.m_orientation = erBody.m_orientation;
                        body.m_name = Rename(body.m_name, number);
                        data = Havok.Files.HavokFile.Write(template);
                        copied++;
                    }
                    catch (Exception e)
                    {
                        Note($"shape not writable in the target's types ({e.GetType().Name}): rebuilt from its triangles");
                        data = null;
                    }
                }
                else Note(bodies.Count != 1 ? $"{Source.Name} file with several bodies: rebuilt from its triangles" : $"{Source.Name} shape not an hk2018 FromSoftware compressed mesh: rebuilt from its triangles");

                if (data == null)
                {
                    var template = Havok.Files.HavokFile.Read(templateBytes, Target.Havok, nrCompendium);
                    var remapped = materials.Select(Remap).ToList();
                    if (!CollisionEditorShapes.MakeNewCollision(template, number, vertices, Enumerable.Range(0, vertices.Count).ToList(), remapped))
                    {
                        problems.Add($"{model} {type}: the Collision Editor's builder refused the mesh");
                        failed++;
                        continue;
                    }
                    data = Havok.Files.HavokFile.Write(template);
                    rebuilt++;
                }

                var name = $"{folder}\\{Naming.FileName(type, target, number)}";
                var compressed = DCX.Compress(data, compression);
                var existing = nrBinder.Files.FirstOrDefault(f => f.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
                if (existing != null) existing.Bytes = compressed;
                else nrBinder.Files.Add(new BinderFile(sample.Flags, nrBinder.Files.Max(f => f.ID) + 1, name, compressed) { CompressionType = sample.CompressionType });

                // Read back: one body, the same triangle count, the remapped materials
                var back = Havok.Files.HavokFile.Read(DCX.Decompress(compressed).ToArray(), Target.Havok, nrCompendium);
                var (backVertices, backMaterials) = Triangles(back);
                var expected = materials.Select(Remap).OrderBy(m => m).ToList();
                if (CollisionGeometry.Bodies(back.Objects).Count() != 1 || backMaterials.Count != materials.Count || !backMaterials.OrderBy(m => m).SequenceEqual(expected))
                    problems.Add($"{model} {type}: read back with {backMaterials.Count} of {materials.Count} triangles or other materials");

                built.Add(model);
                // The first layer built sizes the GI bounds (l for ports into ER, which build it first)
                if (!Boxes.ContainsKey(model))
                    Boxes[model] =(vertices.Aggregate(new Vector3(float.MaxValue), Vector3.Min), vertices.Aggregate(new Vector3(float.MinValue), Vector3.Max));
            }
            catch (Exception e)
            {
                problems.Add($"{model} {type}: {e.GetType().Name}: {e.Message}");
                failed++;
            }
        }
        return new LayerResult(copied, rebuilt, failed, built, problems);
    }

    /// <summary>A collision material with its surface remapped: id = property * 100 + surface.</summary>
    public uint Remap(uint id)
    {
        var surface = (int)(id % 100);
        return SurfaceRemap.TryGetValue(surface, out var to) ? id - (uint)surface + (uint)to : id;
    }

    /// <summary>The shape's materials (one per primitive group) with their surfaces remapped, in place.</summary>
    private void RemapSurfaces(Havok.hk2018.fsnpCustomParamCompressedMeshShape shape)
    {
        foreach (var p in shape.m_pParam?.m_primitiveDataArray ?? [])
        {
            var to = Remap(p.m_materialNameData);
            if (to == p.m_materialNameData) continue;
            Note($"surface {p.m_materialNameData % 100} -> {to % 100}");
            p.m_materialNameData = to;
        }
    }

    /// <summary>Every body's triangles in world space and their materials, as the DS3 port decodes them.</summary>
    private static (List<Vector3> Vertices, List<uint> Materials) Triangles(Havok.HavokDocument doc)
    {
        var vertices = new List<Vector3>();
        var materials = new List<uint>();
        foreach (var body in CollisionGeometry.Bodies(doc.Objects))
        {
            if (body.Shape is not IHavokCompressedMesh mesh) continue;
            var transform = CollisionGeometry.BodyTransform(body);
            var byKey = CollisionEditorShapes.GetMaterialsByKey(body.Shape);
            var shift = 32 - mesh.BitsPerKey;
            foreach (var (key, a, b, c) in CollisionGeometry.CompressedTriangles(mesh))
            {
                vertices.Add(Vector3.Transform(a, transform));
                vertices.Add(Vector3.Transform(b, transform));
                vertices.Add(Vector3.Transform(c, transform));
                materials.Add(byKey.TryGetValue(key >> shift, out var m) ? m : 0);
            }
        }
        return (vertices, materials);
    }

    private static Havok.HavokCompendium ReadCompendium(BXF4 binder, Havok.HavokProfile profile)
    {
        var f = binder.Files.FirstOrDefault(x => x.Name.Contains(".compendium"));
        return f == null ? null : Havok.Files.HavokFile.ReadCompendium(Bytes(f), profile);
    }

    // h000100 becomes h001234: the model number is the name's last six characters
    private static string Rename(string name, string number) =>
        string.IsNullOrEmpty(name) || name.Length < number.Length || !name[^number.Length..].All(char.IsDigit) ? name : name[..^number.Length] + number;

    private static byte[] Bytes(BinderFile f)
    {
        var b = f.Bytes.ToArray();
        return DCX.Is(b) ? DCX.Decompress(b).ToArray() : b;
    }
}
