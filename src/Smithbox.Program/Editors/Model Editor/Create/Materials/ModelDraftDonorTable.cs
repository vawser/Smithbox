using StudioCore.Application;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StudioCore.Editors.ModelEditor;

/// <summary>
/// The survey's donor table for a game (Assets/Model Creation/{GAME}.json, Model Creation Plan §8): per shader a
/// vanilla model, mesh and MATBIN that use it with its commonest layout and GX list, and its samplers' roles and
/// formats. Read once per game.
/// </summary>
public sealed class ModelDraftDonorTable
{
    public sealed class Sampler
    {
        public string Role { get; set; } = "";
        public string Type { get; set; } = "";
        public string Format { get; set; } = "";
        public string TpfFormat { get; set; } = "";
    }

    public sealed class DonorRef
    {
        public string Model { get; set; } = "";
        public int Mesh { get; set; }
        public int Material { get; set; }
        public string Matbin { get; set; } = "";
    }

    public sealed class Entry
    {
        public string Shader { get; set; } = "";

        /// <summary>How many vanilla meshes use the shader</summary>
        public int Meshes { get; set; }

        public string Layout { get; set; } = "";
        public DonorRef Donor { get; set; }
        public List<Sampler> Samplers { get; set; } = new();
    }

    public sealed class AssetInfo
    {
        public string DefaultTemplate { get; set; } = "";
        public List<string> Candidates { get; set; } = new();
    }

    public AssetInfo Asset { get; set; }
    public List<Entry> Donors { get; set; } = new();

    private static readonly Dictionary<ProjectType, ModelDraftDonorTable> Loaded = new();

    /// <summary>The table for the project's game, or null when the game has none</summary>
    public static ModelDraftDonorTable For(ProjectType game)
    {
        if (Loaded.TryGetValue(game, out var table))
            return table;

        try
        {
            var path = Path.Join(AppContext.BaseDirectory, "Assets", "Model Creation", $"{game}.json");
            table = File.Exists(path)
                ? JsonSerializer.Deserialize<ModelDraftDonorTable>(File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                : null;

            // Most used first, so the list reads from the common shaders down
            table?.Donors.Sort((a, b) => b.Meshes.CompareTo(a.Meshes));
        }
        catch (Exception e)
        {
            Smithbox.LogError(typeof(ModelDraftDonorTable), LOC.Get("MODEL_Create_Donor_Table_Failed", game, e.Message), e);
            table = null;
        }

        Loaded[game] = table;
        return table;
    }

    public Entry Find(string shader) => Donors.FirstOrDefault(d => string.Equals(d.Shader, shader, StringComparison.Ordinal));
}
