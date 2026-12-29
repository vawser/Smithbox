using StudioCore.Utilities.Fbx;
using StudioCore.Utilities.Interchange;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace StudioCore.Editors.ModelEditor;

/// <summary>The kind of model Create mode builds (Model Creation Plan §3.1)</summary>
public enum ModelCreateType
{
    Asset,
    MapPiece,
    Part,
    Character
}

/// <summary>The steps a draft goes through, in order (Model Creation Plan §3)</summary>
public enum ModelCreateStep
{
    Import,
    Transform,
    Materials,
    Textures,
    Skeleton,
    Collision,
    Check,
    Output
}

/// <summary>
/// A model being made in Create mode: what it is built from and the choices made for it. Nothing is written to the
/// project until Output. Kept when the view leaves Create mode, and saved as JSON per draft
/// (.smithbox/ModelDrafts/&lt;id&gt;.json, decision D3) once Output is built, so a model can be rebuilt after its
/// source file changes.
/// </summary>
public class ModelDraft
{
    public ModelCreateType Type { get; set; } = ModelCreateType.Asset;

    /// <summary>The existing model the new one copies its file layout, materials and skeleton from</summary>
    public string TemplateName { get; set; } = "";

    /// <summary>The name the new model is written under</summary>
    public string NewName { get; set; } = "";

    /// <summary>The imported files, in the order they were added</summary>
    public List<ModelDraftSource> Sources { get; set; } = new();

    /// <summary>The game material chosen for each imported material, by the imported material's name</summary>
    public List<ModelDraftMaterial> Materials { get; set; } = new();

    /// <summary>The meshes of all sources that go into the model, in source order</summary>
    public List<ImportedMesh> IncludedMeshes() => Included().Select(x => x.Mesh).ToList();

    /// <summary>The included meshes with the imported material each uses</summary>
    public List<(ImportedMesh Mesh, ImportedMaterial Material)> Included() =>
        Sources.Where(s => s.Result != null)
            .SelectMany(s => s.Result.Meshes.Where(m => !s.ExcludedMeshes.Contains(m.Mesh.Name))
                .Select(m => (m, m.MaterialIndex >= 0 && m.MaterialIndex < s.Result.Materials.Count ? s.Result.Materials[m.MaterialIndex] : null)))
            .ToList();

    /// <summary>The imported materials the included meshes use, by name, with the first file's textures</summary>
    public List<ImportedMaterial> IncludedMaterials() =>
        Included().Select(x => x.Material).Where(m => m != null)
            .GroupBy(m => m.Name, StringComparer.Ordinal).Select(g => g.First()).ToList();

    /// <summary>The choices for an imported material, made with the defaults when there are none yet</summary>
    public ModelDraftMaterial MaterialFor(string name)
    {
        var material = Materials.FirstOrDefault(m => m.Name == name);
        if (material == null)
        {
            material = new ModelDraftMaterial { Name = name };
            Materials.Add(material);
        }

        return material;
    }
}

/// <summary>Where an imported material's game material comes from (decision D5)</summary>
public enum ModelDraftDonorKind
{
    /// <summary>One of the template's own materials</summary>
    Template,

    /// <summary>A shader from the survey's donor table (Assets/Model Creation/ER.json), through its vanilla example</summary>
    Shader
}

/// <summary>The texture an imported material gives for each kind of slot the game shaders have</summary>
public enum ModelTextureRole
{
    Albedo,
    Normal,
    Roughness,
    Metallic
}

/// <summary>
/// The game material and textures of one imported material (Model Creation Plan §3.4, §3.5). Kept by the imported
/// material's name, so a re-import keeps the choices.
/// </summary>
public class ModelDraftMaterial
{
    public string Name { get; set; } = "";

    public ModelDraftDonorKind Kind { get; set; } = ModelDraftDonorKind.Template;

    /// <summary>The template material, by its index in the template FLVER (Kind Template)</summary>
    public int TemplateMaterial { get; set; }

    /// <summary>The donor table's shader (Kind Shader)</summary>
    public string Shader { get; set; } = "";

    /// <summary>
    /// Use the game material as it is, with its own textures: no new MATBIN or textures are written for this
    /// material (as P4's output did)
    /// </summary>
    public bool KeepGameTextures { get; set; }

    /// <summary>The normal map is OpenGL style (green up, as Blender and Maya bake): its green is flipped for the game</summary>
    public bool NormalGreenUp { get; set; } = true;

    /// <summary>The roughness image is a gloss (smoothness) map: used as it is, not inverted</summary>
    public bool RoughnessIsGloss { get; set; }

    /// <summary>
    /// Image files picked by hand, by role; an empty path means none (a neutral texture). Roles not listed take the
    /// texture the FBX names.
    /// </summary>
    public Dictionary<ModelTextureRole, string> Files { get; set; } = new();
}

/// <summary>
/// A file imported into a draft, kept by path so it can be imported again after an edit in the other program. The
/// settings and the meshes left out are kept by mesh name, so they survive a re-import.
/// </summary>
public class ModelDraftSource
{
    public string Path { get; set; } = "";

    /// <summary>The meshes the last import gave, by name</summary>
    public List<string> MeshNames { get; set; } = new();

    /// <summary>Meshes left out of the model, by name</summary>
    public HashSet<string> ExcludedMeshes { get; set; } = new(StringComparer.Ordinal);

    // Transform (Model Creation Plan §3.3)
    public InterchangeHandedness Handedness { get; set; } = InterchangeHandedness.FlipZ;
    public FbxImportUpAxis UpAxis { get; set; } = FbxImportUpAxis.FromFile;
    public bool UseFileUnits { get; set; } = true;
    public float Scale { get; set; } = 1;
    public FbxImportOrigin Origin { get; set; } = FbxImportOrigin.Keep;

    /// <summary>The file as last read, so a settings change doesn't read it again</summary>
    [JsonIgnore]
    public FbxScene Scene { get; set; }

    /// <summary>The meshes in game space, from the last import</summary>
    [JsonIgnore]
    public FbxMeshImportResult Result { get; set; }

    /// <summary>Why the last import failed, or null</summary>
    [JsonIgnore]
    public string Error { get; set; }

    public FbxMeshImportSettings Settings() => new()
    {
        Handedness = Handedness,
        UpAxis = UpAxis,
        UseFileUnits = UseFileUnits,
        Scale = Scale,
        Origin = Origin,
    };
}
