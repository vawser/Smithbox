using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.MapEditor;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudioCore.Editors.ModelEditor;

/// <summary>The choices Output makes, beside the draft's name</summary>
public sealed class ModelDraftOutputOptions
{
    /// <summary>Copy the template's param rows under the new ID (one undoable Param Editor action)</summary>
    public bool CopyParamRows = true;

    /// <summary>
    /// Copy the template's collision files. Off by default: the template's collision has the template's shape, so it
    /// would block where the new model has nothing and let through where it has walls. Without collision files the
    /// asset is drawn but not solid, as about a quarter of vanilla assets are.
    /// </summary>
    public bool CopyCollision = false;
}

/// <summary>
/// Writes a built draft into the project as a new asset (Model Creation Plan §3.9, P4): the Asset Variant route
/// (<see cref="AssetVariant" />) copies the template's binder under the new name with its internal paths renamed,
/// then the built FLVER takes the place of the template's. Materials and textures stay the template's (no forks);
/// files are registered with the editors and the param rows copied as the variant tool does.
/// </summary>
public static class ModelDraftOutput
{
    /// <summary>A plan for the template, with every material and texture shared, or null and an error</summary>
    public static AssetVariantPlan CreatePlan(ProjectEntry project, string templateName, out string error)
    {
        var plan = AssetVariant.CreatePlan(project, templateName, out error);
        if (plan == null)
            return null;

        plan.Materials.ForEach(m => m.Fork = false);
        plan.Textures.ForEach(t => t.Fork = false);
        return plan;
    }

    /// <summary>
    /// The files to write, for the plan's current name (main thread). Collision files are left out unless asked for.
    /// </summary>
    public static void Prepare(ProjectEntry project, AssetVariantPlan plan, ModelDraftOutputOptions options)
    {
        AssetVariant.Prepare(project, plan);

        plan.Materials.ForEach(m => m.Fork = false);
        plan.Textures.ForEach(t => t.Fork = false);
        plan.TextureForks = new();
        plan.TextureWrites = new();
        plan.CopyParamRows = options.CopyParamRows;

        if (!options.CopyCollision)
            plan.Files = plan.Files.Where(f => !IsCollision(f.Target)).ToList();
    }

    private static bool IsCollision(string path) => path.Contains(".geomhkx", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Writes the files, then puts the FLVER in the new binder in place of the template's (can run in the background).
    /// Other FLVERs and the grass file are taken out of the binder: they hold the template's shape.
    /// </summary>
    public static AssetVariantResult Write(ProjectEntry project, AssetVariantPlan plan, FLVER2 flver, List<string> notes)
    {
        var result = AssetVariant.WriteFiles(project, plan);
        if (result.Error != null)
            return result;

        var binderPath = result.Written.FirstOrDefault(p => p.EndsWith(".geombnd.dcx", StringComparison.OrdinalIgnoreCase));
        if (binderPath == null)
        {
            result.Error = LOC.Get("MODEL_Create_Output_No_Binder");
            return result;
        }

        try
        {
            var data = project.VFS.ProjectFS.ReadFile(binderPath);
            if (data == null)
            {
                result.Error = LOC.Get("MAP_AssetVariant_Error_Read", binderPath);
                return result;
            }

            var dropped = new List<string>();
            var bytes = ModelDraftBinder.ReplaceModel(data.Value, plan.SourceName, plan.TargetName, flver, dropped);
            if (bytes == null)
            {
                result.Error = LOC.Get("MODEL_Create_Output_No_Flver", binderPath);
                return result;
            }

            foreach (var name in dropped)
                notes.Add(LOC.Get("MODEL_Create_Output_Dropped", name));

            project.VFS.ProjectFS.WriteFile(binderPath, bytes);
        }
        catch (Exception e)
        {
            result.Error = LOC.Get("MAP_AssetVariant_Error_Write", binderPath, e.Message);
            Smithbox.LogError(typeof(ModelDraftOutput), result.Error, e);
        }

        return result;
    }

    #region Draft file (decision D3)
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>Where a draft is kept: .smithbox/ModelDrafts/&lt;name&gt;.json beside the project</summary>
    public static string DraftPath(ProjectEntry project, string name) =>
        Path.Join(project.Descriptor.ProjectPath, ".smithbox", "ModelDrafts", $"{name.ToLowerInvariant()}.json");

    /// <summary>Saves the draft, so the model can be built again after its source files change. Returns the path, or null.</summary>
    public static string SaveDraft(ProjectEntry project, ModelDraft draft)
    {
        try
        {
            var path = DraftPath(project, draft.NewName);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, JsonSerializer.Serialize(draft, JsonOptions));
            return path;
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(ModelDraftOutput), LOC.Get("MODEL_Create_Output_Draft_Save_Failed", e.Message), e);
            return null;
        }
    }
    #endregion
}
