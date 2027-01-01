using System.Collections.Generic;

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
}

/// <summary>A file imported into a draft, kept by path so it can be imported again after an edit</summary>
public class ModelDraftSource
{
    public string Path { get; set; } = "";

    public List<string> MeshNames { get; set; } = new();
}
