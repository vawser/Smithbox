using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using StudioCore.Utilities.Fbx;

namespace StudioCore.Editors.ModelEditor;

/// <summary>The donor of each included mesh, one per imported material, ready for <see cref="ModelDraftBuild" /></summary>
public sealed class ModelDraftDonorSet
{
    public List<ModelDraftDonor> Donors = new();

    /// <summary>Per included mesh, its donor's index</summary>
    public List<int> MeshDonor = new();

    /// <summary>Per donor, the imported material it is for</summary>
    public List<ModelDraftMaterial> Materials = new();

    /// <summary>What could not be used, one line each (a shader whose example model can't be read)</summary>
    public List<string> Problems = new();
}

/// <summary>
/// Turns the draft's material choices into donors (Model Creation Plan §3.4, decision D5): a template material
/// gives the first template mesh that uses it; a shader gives the donor table's example mesh. Example models are
/// read once and kept.
/// </summary>
public sealed class ModelDraftMaterials
{
    private readonly ProjectEntry Project;
    private readonly Dictionary<string, FLVER2> Models = new(StringComparer.OrdinalIgnoreCase);

    public ModelDraftMaterials(ProjectEntry project)
    {
        Project = project;
    }

    public ModelDraftDonorTable Table => ModelDraftDonorTable.For(Project.Descriptor.ProjectType);

    /// <summary>A vanilla (or project) asset's FLVER by name, or null</summary>
    public FLVER2 ReadModel(string name)
    {
        if (Models.TryGetValue(name, out var flver))
            return flver;

        try
        {
            var asset = AssetVariant.NormalizeName(name);
            var data = asset == null ? null : Project.VFS.FS.ReadFile(AssetVariantFork.PathOf(AssetVariant.LayoutOf(Project), asset, ".geombnd.dcx"));
            var file = data == null ? null : BND4.Read(data.Value).Files.FirstOrDefault(f => f.Name.EndsWith(".flver", StringComparison.OrdinalIgnoreCase));
            flver = file == null ? null : FLVER2.Read(file.Bytes);
        }
        catch (Exception e)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Create_Donor_Read_Failed", name, e.Message), e);
            flver = null;
        }

        Models[name] = flver;
        return flver;
    }

    /// <summary>The template mesh a template material gives: the first usable one using it, else the first usable</summary>
    public static int TemplateMesh(FLVER2 template, int material)
    {
        var index = template.Meshes.FindIndex(m => m.MaterialIndex == material && Usable(m));
        return index >= 0 ? index : template.Meshes.FindIndex(Usable);
    }

    private static bool Usable(FLVER2.Mesh m) => m.VertexBuffers.Count > 0 && m.Vertices.Count > 0 && m.FaceSets.Count > 0;

    /// <summary>The donor of every included mesh</summary>
    public ModelDraftDonorSet Resolve(ModelDraft draft, FLVER2 template)
    {
        var set = new ModelDraftDonorSet();
        var byMaterial = new Dictionary<ModelDraftMaterial, int>();

        foreach (var (_, imported) in draft.Included())
        {
            var material = draft.MaterialFor(imported?.Name ?? "Default");

            if (!byMaterial.TryGetValue(material, out var index))
            {
                index = set.Donors.Count;
                byMaterial[material] = index;
                set.Donors.Add(DonorFor(material, template, set.Problems));
                set.Materials.Add(material);
            }

            set.MeshDonor.Add(index);
        }

        return set;
    }

    private ModelDraftDonor DonorFor(ModelDraftMaterial material, FLVER2 template, List<string> problems)
    {
        if (material.Kind == ModelDraftDonorKind.Shader)
        {
            var entry = Table?.Find(material.Shader);
            var flver = entry?.Donor == null ? null : ReadModel(entry.Donor.Model);

            if (flver != null && entry.Donor.Mesh >= 0 && entry.Donor.Mesh < flver.Meshes.Count && Usable(flver.Meshes[entry.Donor.Mesh]))
                return new ModelDraftDonor { Flver = flver, Mesh = entry.Donor.Mesh };

            problems.Add(LOC.Get("MODEL_Create_Donor_Shader_Missing", material.Name, material.Shader));
        }

        return new ModelDraftDonor { Flver = template, Mesh = TemplateMesh(template, material.TemplateMaterial) };
    }

    /// <summary>The donor mesh's material (its MATBIN short name and the FLVER material)</summary>
    public static FLVER2.Material DonorMaterial(ModelDraftDonor donor) =>
        donor.Flver.Materials[Math.Clamp(donor.Flver.Meshes[donor.Mesh].MaterialIndex, 0, donor.Flver.Materials.Count - 1)];

    /// <summary>Where the FBX names each role's texture, by the property names Blender, Maya and 3ds Max export</summary>
    private static readonly Dictionary<ModelTextureRole, string[]> FbxProperties = new()
    {
        [ModelTextureRole.Albedo] = ["DiffuseColor", "Maya|baseColor", "Maya|TEX_color_map", "BaseColor", "base_color", "Diffuse"],
        [ModelTextureRole.Normal] = ["NormalMap", "Maya|normalCamera", "Maya|TEX_normal_map", "Bump", "Normal"],
        [ModelTextureRole.Roughness] = ["ShininessExponent", "Maya|specularRoughness", "Maya|TEX_roughness_map", "Roughness", "Shininess"],
        [ModelTextureRole.Metallic] = ["ReflectionFactor", "Maya|metalness", "Maya|TEX_metallic_map", "Metallic", "Metalness"],
    };

    /// <summary>
    /// The image for a role: one picked by hand (an empty pick is none), else the one the FBX names and that was
    /// found on disk. Null: a neutral texture.
    /// </summary>
    public static string ImageFor(ModelDraftMaterial material, ImportedMaterial imported, ModelTextureRole role, out bool fromFbx)
    {
        fromFbx = false;
        if (material.Files.TryGetValue(role, out var picked))
            return string.IsNullOrEmpty(picked) ? null : picked;

        if (imported == null)
            return null;

        foreach (var property in FbxProperties[role])
        {
            if (imported.Textures.TryGetValue(property, out var texture) && texture.Found)
            {
                fromFbx = true;
                return texture.Path;
            }
        }

        return null;
    }
}
