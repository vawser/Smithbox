using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Utilities;
using StudioCore.Utilities.Fbx;
using StudioCore.Utilities.Interchange;
using System.Numerics;

namespace StudioCore.Editors.ModelEditor;

/// <summary>
/// What the Model Editor's windows show in Create mode (Model Creation Plan §2): the Source List shows the target,
/// the File List the imported sources, Model Contents the draft model, Properties the selected source mesh and
/// Tools the creation steps. Each window keeps its title and place in the layout; only its body changes.
/// </summary>
public class ModelCreateView
{
    public ModelEditorView View;
    public ProjectEntry Project;

    /// <summary>The model being made. Kept while the view is in Edit mode.</summary>
    public ModelDraft Draft = new();

    /// <summary>The step shown in the Tools window</summary>
    public ModelCreateStep SelectedStep = ModelCreateStep.Import;

    private string TemplateInput = "";
    private string NewNameInput = "";

    // Selection in the Sources list: a source, and optionally one of its meshes
    private ModelDraftSource SelectedSource;
    private ImportedMesh SelectedMesh;

    private string LastFolder;

    public ModelCreateView(ModelEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    /// <summary>The model types Create mode can build in this project (the first pass: assets)</summary>
    public static bool IsTypeSupported(ModelCreateType type)
    {
        return type is ModelCreateType.Asset;
    }

    #region Mode
    /// <summary>Called when the view enters Create mode: the draft is drawn again</summary>
    public void OnEnter()
    {
        RequestPreview();
    }

    /// <summary>Called when the view leaves Create mode, closes or loads a model from elsewhere: the draft's drawing goes</summary>
    public void OnLeave()
    {
        UnloadPreview();
        _previewRequested = false;
    }

    /// <summary>Every frame while in Create mode</summary>
    public void Update()
    {
        if (_previewRequested && !ImGui.IsAnyItemActive())
        {
            _previewRequested = false;
            RebuildPreview();
        }

        if (_previewWrapper?.Container is { } container && container.View == View)
            container.UpdatePreview(_previewWrapper);
    }
    #endregion

    #region Preview
    // The draft as the viewport draws it: a model wrapper outside the bank, named as the template (so the template's
    // textures are loaded for it) and holding the preview FLVER as an unsaved edit
    private ModelWrapper _previewWrapper;
    private bool _previewRequested;

    private string _templateFlverName;
    private FLVER2 _templateFlver;
    private ModelContainerWrapper _templateParent;

    /// <summary>Why there is no preview, or null when there is one (or nothing to show)</summary>
    private string _previewProblem;

    /// <summary>The draft is drawn again once the user stops editing</summary>
    public void RequestPreview() => _previewRequested = true;

    private void UnloadPreview()
    {
        if (_previewWrapper?.Container != null)
            View.Universe.UnloadModel(_previewWrapper);
        _previewWrapper = null;
    }

    private bool ResolveTemplate()
    {
        if (string.Equals(_templateFlverName, Draft.TemplateName, StringComparison.OrdinalIgnoreCase) && _templateFlver != null)
            return true;

        _templateFlver = null;
        _templateParent = null;
        _templateFlverName = Draft.TemplateName;

        var bank = Project.Handler.ModelData?.PrimaryBank;
        var parent = bank?.Assets.Values.FirstOrDefault(c => string.Equals(c.Name, Draft.TemplateName, StringComparison.OrdinalIgnoreCase));
        if (parent == null)
            return false;

        // The bank's own wrapper keeps unsaved edits; else a reader of the stored file
        var wrapper = parent.Models.FirstOrDefault(m => string.Equals(m.Name, Draft.TemplateName, StringComparison.OrdinalIgnoreCase))
                      ?? new ModelWrapper(parent, Draft.TemplateName);
        _templateFlver = wrapper.GetFlverForReading();
        _templateParent = parent;
        return _templateFlver != null;
    }

    /// <summary>The last build of the draft, or null when there is nothing to build yet</summary>
    public ModelDraftBuildResult Built;

    /// <summary>What the editor's save check finds in the last build</summary>
    public List<ModelCheckFinding> Findings = new();

    private void RebuildPreview()
    {
        UnloadPreview();
        _previewProblem = null;
        Built = null;
        Findings = new();

        var meshes = Draft.IncludedMeshes();
        if (meshes.Count == 0)
            return;

        if (string.IsNullOrWhiteSpace(Draft.TemplateName))
        {
            _previewProblem = LOC.Get("MODEL_Create_Preview_No_Template");
            return;
        }

        if (!ResolveTemplate())
        {
            _previewProblem = LOC.Get("MODEL_Create_Preview_Template_Missing", Draft.TemplateName);
            return;
        }

        try
        {
            Built = ModelDraftBuild.Build(_templateFlver, meshes);
            Findings = Built.Flver != null ? ModelCheckRules.Run(Built.Flver, false) : new List<ModelCheckFinding>();
        }
        catch (Exception e)
        {
            _previewProblem = LOC.Get("MODEL_Create_Preview_Failed");
            Smithbox.LogError(this, _previewProblem, e);
            return;
        }

        if (Built.Flver == null)
        {
            _previewProblem = Built.Refusal switch
            {
                "donor" => LOC.Get("MODEL_Create_Build_No_Donor", Draft.TemplateName),
                "empty" => LOC.Get("MODEL_Create_Build_Empty"),
                _ => LOC.Get("MODEL_Create_Preview_Failed")
            };
            return;
        }

        var flver = Built.Flver;

        _previewWrapper = new ModelWrapper(_templateParent, Draft.TemplateName.ToUpperInvariant())
        {
            FLVER = flver,
            IsDirty = true,
        };

        // Drawn from the preview the container makes for an unsaved model (none of its meshes is in a stored file)
        View.Universe.LoadModel(_previewWrapper);
    }
    #endregion

    #region Source List: target
    public void DisplayTarget()
    {
        GUI.TitleHeader(LOC.Get("MODEL_Create_Target_Header"), LOC.Get("MODEL_Create_Target_Header_TT"));

        // Type
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Target_Type"));
        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo("##modelCreateType", TypeName(Draft.Type)))
        {
            foreach (var type in Enum.GetValues<ModelCreateType>())
            {
                // Types not built yet are left out, not greyed out
                if (!IsTypeSupported(type))
                    continue;

                if (ImGui.Selectable($"{TypeName(type)}##modelCreateType{type}", type == Draft.Type))
                    Draft.Type = type;
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("MODEL_Create_Target_Type_TT"));

        // Template
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Target_Template"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputText("##modelCreateTemplate", ref TemplateInput, 64);
        if (GUI.InputCommitted())
        {
            Draft.TemplateName = TemplateInput.Trim();
            RequestPreview();
        }
        GUI.Tooltip(LOC.Get("MODEL_Create_Target_Template_TT"));

        // New name
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Target_New_Name"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputText("##modelCreateNewName", ref NewNameInput, 64);
        if (GUI.InputCommitted())
            SetNewName(NewNameInput.Trim());
        GUI.Tooltip(LOC.Get("MODEL_Create_Target_New_Name_TT"));
    }

    private static string TypeName(ModelCreateType type) => type switch
    {
        ModelCreateType.Asset => LOC.Get("MODEL_Create_Type_Asset"),
        ModelCreateType.MapPiece => LOC.Get("MODEL_Create_Type_Map_Piece"),
        ModelCreateType.Part => LOC.Get("MODEL_Create_Type_Part"),
        ModelCreateType.Character => LOC.Get("MODEL_Create_Type_Character"),
        _ => type.ToString()
    };
    #endregion

    #region File List: sources
    public void DisplaySources()
    {
        GUI.TitleHeader(LOC.Get("MODEL_Create_Sources_Header"), LOC.Get("MODEL_Create_Sources_Header_TT"));

        DisplayImportButton();

        if (Draft.Sources.Count == 0)
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Sources_Empty"));
            return;
        }

        ImGui.BeginChild("modelCreateSources", Vector2.Zero, ImGuiChildFlags.Borders);

        ModelDraftSource remove = null;
        for (var s = 0; s < Draft.Sources.Count; s++)
        {
            var source = Draft.Sources[s];
            ImGui.PushID(s);

            var flags = ImGuiTreeNodeFlags.DefaultOpen | ImGuiTreeNodeFlags.OpenOnArrow | ImGuiTreeNodeFlags.SpanAvailWidth;
            if (source == SelectedSource && SelectedMesh == null)
                flags |= ImGuiTreeNodeFlags.Selected;

            var open = ImGui.TreeNodeEx($"{Path.GetFileName(source.Path)}##source", flags);
            if (ImGui.IsItemClicked() && !ImGui.IsItemToggledOpen())
            {
                SelectedSource = source;
                SelectedMesh = null;
            }
            GUI.Tooltip(source.Error != null ? LOC.Get("MODEL_Create_Source_Error_TT", source.Path, source.Error) : source.Path);

            if (ImGui.BeginPopupContextItem("sourceMenu"))
            {
                if (ImGui.Selectable(LOC.Get("MODEL_Create_Source_Reimport")))
                    Reimport(source);
                if (ImGui.Selectable(LOC.Get("MODEL_Create_Source_Remove")))
                    remove = source;
                ImGui.EndPopup();
            }

            if (open)
            {
                if (source.Error != null)
                    GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MODEL_Create_Source_Error"));

                foreach (var mesh in source.Result?.Meshes ?? new List<ImportedMesh>())
                {
                    var name = mesh.Mesh.Name;
                    var included = !source.ExcludedMeshes.Contains(name);
                    if (ImGui.Checkbox($"##include{name}", ref included))
                    {
                        if (included)
                            source.ExcludedMeshes.Remove(name);
                        else
                            source.ExcludedMeshes.Add(name);
                        RequestPreview();
                    }
                    GUI.Tooltip(LOC.Get("MODEL_Create_Mesh_Include_TT"));

                    ImGui.SameLine();
                    if (ImGui.Selectable($"{name}##mesh", mesh == SelectedMesh))
                    {
                        SelectedSource = source;
                        SelectedMesh = mesh;
                    }
                }

                ImGui.TreePop();
            }

            ImGui.PopID();
        }

        ImGui.EndChild();

        if (remove != null)
        {
            Draft.Sources.Remove(remove);
            if (SelectedSource == remove)
            {
                SelectedSource = null;
                SelectedMesh = null;
            }
            RequestPreview();
        }
    }

    private void DisplayImportButton()
    {
        if (ImGui.Button($"{LOC.Get("MODEL_Create_Import_Button")}##modelCreateImport", new Vector2(-1, 0)) &&
            PlatformUtils.Instance.OpenFileDialog(LOC.Get("MODEL_Create_Import_Dialog"), new[] { "fbx" }, LastFolder, out var path) &&
            !string.IsNullOrEmpty(path))
        {
            ImportFile(path);
        }
        GUI.Tooltip(LOC.Get("MODEL_Create_Import_Button_TT"));
    }

    private void ImportFile(string path)
    {
        LastFolder = Path.GetDirectoryName(path);

        // The same file again: imported again in place, keeping its settings
        var existing = Draft.Sources.FirstOrDefault(s => string.Equals(Path.GetFullPath(s.Path), Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            Reimport(existing);
            return;
        }

        var source = new ModelDraftSource { Path = path };
        ModelDraftImport.Import(source, reread: true);

        // Kept even when the read failed, so the error shows and the file can be imported again once fixed
        Draft.Sources.Add(source);
        SelectedSource = source;
        SelectedMesh = null;
        RequestPreview();
    }

    private void Reimport(ModelDraftSource source)
    {
        var selectedName = SelectedSource == source ? SelectedMesh?.Mesh.Name : null;

        ModelDraftImport.Import(source, reread: true);

        if (SelectedSource == source)
            SelectedMesh = selectedName == null ? null : source.Result?.Meshes.FirstOrDefault(m => m.Mesh.Name == selectedName);
        RequestPreview();
    }

    /// <summary>A transform setting changed: the source is imported again from the file as last read</summary>
    private void ApplySettings(ModelDraftSource source)
    {
        var selectedName = SelectedSource == source ? SelectedMesh?.Mesh.Name : null;

        ModelDraftImport.Import(source, reread: false);

        if (SelectedSource == source)
            SelectedMesh = selectedName == null ? null : source.Result?.Meshes.FirstOrDefault(m => m.Mesh.Name == selectedName);
        RequestPreview();
    }
    #endregion

    #region Model Contents: draft model
    public void DisplayDraft()
    {
        GUI.TitleHeader(LOC.Get("MODEL_Create_Draft_Header"), LOC.Get("MODEL_Create_Draft_Header_TT"));

        var meshes = Draft.IncludedMeshes();
        if (meshes.Count == 0)
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Draft_Empty"));
            return;
        }

        if (_previewProblem != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, _previewProblem);

        var min = meshes.SelectMany(m => m.Mesh.Positions).Aggregate(Vector3.Min);
        var max = meshes.SelectMany(m => m.Mesh.Positions).Aggregate(Vector3.Max);
        var size = max - min;

        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Draft_Summary", meshes.Count, meshes.Sum(m => m.Mesh.VertexCount),
            meshes.Sum(m => m.Mesh.Triangles.Length / 3)));
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Draft_Size", size.X.ToString("0.###"), size.Y.ToString("0.###"), size.Z.ToString("0.###")));
        GUI.Tooltip(LOC.Get("MODEL_Create_Draft_Size_TT"));

        ImGui.Separator();
        foreach (var mesh in meshes)
            ImGui.BulletText(LOC.Get("MODEL_Create_Draft_Mesh", mesh.Mesh.Name, mesh.Mesh.VertexCount, mesh.Mesh.Triangles.Length / 3));
    }
    #endregion

    #region Properties: selected source mesh
    public void DisplayProperties()
    {
        GUI.TitleHeader(LOC.Get("MODEL_Create_Properties_Header"), LOC.Get("MODEL_Create_Properties_Header_TT"));

        var source = SelectedSource;
        if (source == null || !Draft.Sources.Contains(source))
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Properties_Empty"));
            return;
        }

        if (SelectedMesh == null)
        {
            DisplaySourceProperties(source);
            return;
        }

        var mesh = SelectedMesh;
        var r = source.Result;
        ImGui.TextUnformatted(mesh.Mesh.Name);
        ImGui.Separator();
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Mesh_Node", mesh.NodeName));
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Mesh_Counts", mesh.Mesh.VertexCount, mesh.Mesh.Triangles.Length / 3));
        ImGui.TextUnformatted(LOC.Get(mesh.Mesh.UVs != null ? "MODEL_Create_Mesh_Has_UVs" : "MODEL_Create_Mesh_No_UVs"));
        if (mesh.Colors != null)
            ImGui.TextUnformatted(LOC.Get("MODEL_Create_Mesh_Has_Colors"));
        if (mesh.Skinned)
            ImGui.TextUnformatted(LOC.Get("MODEL_Create_Mesh_Skinned", mesh.Mesh.Joints.Where((j, i) => mesh.Mesh.Weights[i] > 0).Distinct().Count()));

        var included = !source.ExcludedMeshes.Contains(mesh.Mesh.Name);
        if (ImGui.Checkbox(LOC.Get("MODEL_Create_Mesh_Include"), ref included))
        {
            if (included)
                source.ExcludedMeshes.Remove(mesh.Mesh.Name);
            else
                source.ExcludedMeshes.Add(mesh.Mesh.Name);
            RequestPreview();
        }
        GUI.Tooltip(LOC.Get("MODEL_Create_Mesh_Include_TT"));

        // The material as the file names it, and its textures
        if (r != null && mesh.MaterialIndex >= 0 && mesh.MaterialIndex < r.Materials.Count)
        {
            var material = r.Materials[mesh.MaterialIndex];
            ImGui.Separator();
            ImGui.TextUnformatted(LOC.Get("MODEL_Create_Mesh_Material", material.Name));
            GUI.Tooltip(LOC.Get("MODEL_Create_Mesh_Material_TT"));

            if (material.Textures.Count == 0)
                ImGui.TextDisabled(LOC.Get("MODEL_Create_Mesh_No_Textures"));

            foreach (var (slot, texture) in material.Textures)
            {
                var text = $"{slot}: {Path.GetFileName(texture.Path)}";
                if (texture.Found)
                    ImGui.TextUnformatted(text);
                else
                    GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MODEL_Create_Texture_Missing", text));
                GUI.Tooltip(texture.Path);
            }
        }
    }

    private void DisplaySourceProperties(ModelDraftSource source)
    {
        ImGui.TextUnformatted(Path.GetFileName(source.Path));
        GUI.Tooltip(source.Path);
        ImGui.Separator();

        if (source.Error != null)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MODEL_Create_Source_Error"));
            GUI.WrappedText(source.Error);
        }

        if (source.Result is { } r)
        {
            ImGui.TextUnformatted(LOC.Get("MODEL_Create_Source_File", r.Version / 1000, r.Version / 100 % 10, r.Creator));
            ImGui.TextUnformatted(LOC.Get("MODEL_Create_Source_Axes", r.AxisSummary));
            ImGui.TextUnformatted(LOC.Get("MODEL_Create_Source_Counts", r.Meshes.Count, r.Polygons, r.Triangles, r.Materials.Count));
            if (r.Skeleton.Joints.Count > 0)
                ImGui.TextUnformatted(LOC.Get("MODEL_Create_Source_Bones", r.Skeleton.Joints.Count));

            foreach (var note in ModelDraftImport.Notes(r))
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, note);
        }

        ImGui.Spacing();
        if (ImGui.Button($"{LOC.Get("MODEL_Create_Source_Reimport")}##modelCreateReimport"))
            Reimport(source);
        GUI.Tooltip(LOC.Get("MODEL_Create_Source_Reimport_TT"));
    }
    #endregion

    #region Tools: steps
    public void DisplaySteps()
    {
        GUI.TitleHeader(LOC.Get("MODEL_Create_Steps_Header"), LOC.Get("MODEL_Create_Steps_Header_TT"));

        foreach (var step in Enum.GetValues<ModelCreateStep>())
        {
            if (ImGui.Selectable($"{(int)step + 1}. {StepName(step)}##modelCreateStep{step}", step == SelectedStep))
                SelectedStep = step;
        }

        ImGui.Separator();

        ImGui.TextUnformatted(StepName(SelectedStep));
        GUI.WrappedText(StepDescription(SelectedStep));
        ImGui.Spacing();

        switch (SelectedStep)
        {
            case ModelCreateStep.Import:
                DisplayImportStep();
                break;
            case ModelCreateStep.Transform:
                DisplayTransformStep();
                break;
            case ModelCreateStep.Check:
                DisplayCheckStep();
                break;
            case ModelCreateStep.Output:
                DisplayOutputStep();
                break;
            default:
                GUI.WrappedText(LOC.Get("MODEL_Create_Step_Not_Available"));
                break;
        }
    }

    private void DisplayImportStep()
    {
        DisplayImportButton();

        foreach (var source in Draft.Sources)
        {
            ImGui.BulletText(Path.GetFileName(source.Path));
            GUI.Tooltip(source.Path);
            if (source.Error != null)
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MODEL_Create_Source_Error"));
            else if (source.Result is { } r)
            {
                ImGui.Indent();
                ImGui.TextDisabled(LOC.Get("MODEL_Create_Source_Counts", r.Meshes.Count, r.Polygons, r.Triangles, r.Materials.Count));
                foreach (var note in ModelDraftImport.Notes(r))
                    GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, note);
                ImGui.Unindent();
            }
        }
    }

    private void DisplayTransformStep()
    {
        var source = SelectedSource != null && Draft.Sources.Contains(SelectedSource) ? SelectedSource : Draft.Sources.FirstOrDefault();
        if (source == null)
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Transform_No_Source"));
            return;
        }

        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Transform_For", Path.GetFileName(source.Path)));
        if (source.Result != null)
            ImGui.TextDisabled(LOC.Get("MODEL_Create_Source_Axes", source.Result.AxisSummary));

        var changed = false;

        changed |= EnumCombo("modelCreateUp", LOC.Get("MODEL_Create_Transform_Up"), LOC.Get("MODEL_Create_Transform_Up_TT"),
            source.UpAxis, v => source.UpAxis = v, v => LOC.Get($"MODEL_Create_Up_{v}"));

        changed |= EnumCombo("modelCreateMirror", LOC.Get("MODEL_Create_Transform_Mirror"), LOC.Get("MODEL_Create_Transform_Mirror_TT"),
            source.Handedness, v => source.Handedness = v, v => LOC.Get($"MODEL_Create_Mirror_{v}"));

        var useUnits = source.UseFileUnits;
        if (ImGui.Checkbox(LOC.Get("MODEL_Create_Transform_Units"), ref useUnits))
        {
            source.UseFileUnits = useUnits;
            changed = true;
        }
        GUI.Tooltip(LOC.Get("MODEL_Create_Transform_Units_TT"));

        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Transform_Scale"));
        var scale = source.Scale;
        ImGui.SetNextItemWidth(-1);
        ImGui.InputFloat("##modelCreateScale", ref scale, 0, 0, "%.4f");
        if (GUI.InputCommitted() && scale > 0 && scale != source.Scale)
        {
            source.Scale = scale;
            changed = true;
        }
        GUI.Tooltip(LOC.Get("MODEL_Create_Transform_Scale_TT"));

        changed |= EnumCombo("modelCreateOrigin", LOC.Get("MODEL_Create_Transform_Origin"), LOC.Get("MODEL_Create_Transform_Origin_TT"),
            source.Origin, v => source.Origin = v, v => LOC.Get($"MODEL_Create_Origin_{v}"));

        if (changed)
            ApplySettings(source);
    }

    /// <summary>
    /// The built model: what the build had to change, and what the editor's save check finds in it. Errors stop
    /// Output (P4); warnings and notes don't.
    /// </summary>
    private void DisplayCheckStep()
    {
        if (_previewRequested)
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Check_Pending"));
            return;
        }

        if (Built?.Flver == null)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, _previewProblem ?? LOC.Get("MODEL_Create_Check_Nothing"));
            return;
        }

        var stats = Built.Stats;
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Check_Built", stats.Meshes, stats.Vertices, stats.Triangles));
        ImGui.TextDisabled(LOC.Get("MODEL_Create_Check_Donor", Draft.TemplateName, stats.DonorMesh, stats.FaceSetFlags.Count));
        GUI.Tooltip(LOC.Get("MODEL_Create_Check_Donor_TT"));

        var errors = Findings.Count(f => f.Severity == ModelCheckSeverity.Error);
        ImGui.Separator();
        if (errors == 0)
            ImGui.TextUnformatted(LOC.Get("MODEL_Create_Check_No_Errors"));

        foreach (var finding in Findings.OrderBy(f => f.Severity))
        {
            var issue = new ModelCheckIssue(null, finding);
            var text = $"{issue.DescribeObject()}: {issue.Describe()}";
            if (finding.Severity == ModelCheckSeverity.Info)
                GUI.WrappedText(text);
            else
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, text);
        }

        // What the build changed or made up
        var notes = new List<string>();
        if (stats.EmptyMeshes > 0) notes.Add(LOC.Get("MODEL_Create_Check_Empty_Meshes", stats.EmptyMeshes));
        if (stats.MeshesWithoutUVs > 0) notes.Add(LOC.Get("MODEL_Create_Check_No_UVs", stats.MeshesWithoutUVs));
        if (stats.UVsClamped > 0) notes.Add(LOC.Get("MODEL_Create_Check_UVs_Clamped", stats.UVsClamped));
        if (stats.UnresolvedTangents > 0) notes.Add(LOC.Get("MODEL_Create_Check_Unresolved_Tangents", stats.UnresolvedTangents));
        if (stats.MixedHandedness > 0) notes.Add(LOC.Get("MODEL_Create_Check_Mixed_Handedness", stats.MixedHandedness));
        if (stats.SkinnedBuiltRigid > 0) notes.Add(LOC.Get("MODEL_Create_Check_Skinned_Rigid", stats.SkinnedBuiltRigid));

        foreach (var note in notes)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, note);
    }

    #region Output
    private readonly ModelDraftOutputOptions OutputOptions = new();
    private readonly System.Collections.Concurrent.ConcurrentQueue<Action> OutputQueue = new();
    private bool OutputRunning;

    // The template's variant plan and the name check, worked out again only when the template or name changes
    private MapEditor.AssetVariantPlan _outputPlan;
    private string _outputPlanTemplate;
    private string _outputPlanError;
    private string _nameChecked;
    private string _nameProblem;

    private List<string> OutputLines = new();
    private bool OutputSucceeded;
    private string OutputName;

    /// <summary>Finishes an output on the main thread, in whichever mode the view is in</summary>
    public void DrainOutput()
    {
        while (OutputQueue.TryDequeue(out var action))
            action();
    }

    private MapEditor.AssetVariantPlan OutputPlan()
    {
        if (!string.Equals(_outputPlanTemplate, Draft.TemplateName, StringComparison.OrdinalIgnoreCase))
        {
            _outputPlanTemplate = Draft.TemplateName;
            _outputPlan = string.IsNullOrWhiteSpace(Draft.TemplateName) ? null : ModelDraftOutput.CreatePlan(Project, Draft.TemplateName, out _outputPlanError);
            _nameChecked = null;
        }

        return _outputPlan;
    }

    private string NameProblem(MapEditor.AssetVariantPlan plan)
    {
        if (_nameChecked != Draft.NewName)
        {
            _nameChecked = Draft.NewName;
            _nameProblem = string.IsNullOrWhiteSpace(Draft.NewName)
                ? LOC.Get("MODEL_Create_Output_No_Name")
                : MapEditor.AssetVariant.ValidateName(Project, plan, Draft.NewName);
        }

        return _nameProblem;
    }

    private void SetNewName(string name)
    {
        Draft.NewName = name;
        NewNameInput = name;
        _nameChecked = null;
    }

    /// <summary>
    /// Writes the draft into the project as a new asset: the name, what goes with it (param rows, collision), what
    /// stays shared with the template, and the button. Stopped by check errors and by a name that can't be used.
    /// </summary>
    private void DisplayOutputStep()
    {
        if (OutputRunning)
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Output_Running"));
            return;
        }

        if (string.IsNullOrWhiteSpace(Draft.TemplateName))
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Preview_No_Template"));
            return;
        }

        var plan = OutputPlan();
        if (plan == null)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, _outputPlanError ?? LOC.Get("MODEL_Create_Output_No_Plan"));
            return;
        }

        // Name
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Target_New_Name"));
        ImGui.SetNextItemWidth(-ImGui.CalcTextSize(LOC.Get("MODEL_Create_Output_Suggest")).X - ImGui.GetStyle().ItemSpacing.X - ImGui.GetStyle().FramePadding.X * 2);
        ImGui.InputText("##modelCreateOutputName", ref NewNameInput, 64);
        if (GUI.InputCommitted())
            SetNewName(NewNameInput.Trim());
        GUI.Tooltip(LOC.Get("MODEL_Create_Target_New_Name_TT"));

        ImGui.SameLine();
        if (ImGui.Button($"{LOC.Get("MODEL_Create_Output_Suggest")}##modelCreateSuggest"))
        {
            var suggestion = MapEditor.AssetVariant.SuggestName(Project, plan);
            if (suggestion != null)
                SetNewName(MapEditor.AssetVariant.ModelName(suggestion));
        }
        GUI.Tooltip(LOC.Get("MODEL_Create_Output_Suggest_TT"));

        var nameProblem = NameProblem(plan);
        if (nameProblem != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, nameProblem);

        ImGui.Spacing();

        ImGui.Checkbox(LOC.Get("MODEL_Create_Output_Params"), ref OutputOptions.CopyParamRows);
        GUI.Tooltip(LOC.Get("MODEL_Create_Output_Params_TT"));

        var hasCollision = plan.Files.Count == 0
            ? MapEditor.AssetVariantFork.Files(plan.Layout, plan.SourceName, plan.SourceName, Project.VFS.FS.FileExists).Any(f => f.Target.Contains(".geomhkx"))
            : plan.Files.Any(f => f.Target.Contains(".geomhkx"));
        if (hasCollision)
        {
            ImGui.Checkbox(LOC.Get("MODEL_Create_Output_Collision"), ref OutputOptions.CopyCollision);
            GUI.Tooltip(LOC.Get("MODEL_Create_Output_Collision_TT"));
        }

        GUI.WrappedText(LOC.Get("MODEL_Create_Output_Shared", Draft.TemplateName.ToUpperInvariant()));

        // What stops it
        var errors = Findings.Count(f => f.Severity == ModelCheckSeverity.Error);
        string blocked = null;
        if (_previewRequested)
            blocked = LOC.Get("MODEL_Create_Check_Pending");
        else if (Built?.Flver == null)
            blocked = _previewProblem ?? LOC.Get("MODEL_Create_Check_Nothing");
        else if (errors > 0)
            blocked = LOC.Get("MODEL_Create_Output_Has_Errors", errors);
        else if (nameProblem != null)
            blocked = "";
        else if (Project.VFS.ProjectFS == null)
            blocked = LOC.Get("MAP_AssetVariant_Error_No_Project_FS");

        if (!string.IsNullOrEmpty(blocked))
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, blocked);

        ImGui.Spacing();
        ImGui.BeginDisabled(blocked != null);
        if (ImGui.Button($"{LOC.Get("MODEL_Create_Output_Button", MapEditor.AssetVariant.ModelName(MapEditor.AssetVariant.NormalizeName(Draft.NewName) ?? Draft.NewName))}##modelCreateOutput", new Vector2(-1, 0)))
            StartOutput(plan);
        ImGui.EndDisabled();
        GUI.Tooltip(LOC.Get("MODEL_Create_Output_Button_TT"));

        // The last result
        if (OutputLines.Count > 0)
        {
            ImGui.Separator();
            foreach (var line in OutputLines)
            {
                if (OutputSucceeded)
                    GUI.WrappedText(line);
                else
                    GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, line);
            }

            if (OutputSucceeded && OutputName != null &&
                ImGui.Button($"{LOC.Get("MODEL_Create_Output_Open", MapEditor.AssetVariant.ModelName(OutputName))}##modelCreateOpen", new Vector2(-1, 0)))
                OpenInEdit(OutputName);
        }
    }

    private void StartOutput(MapEditor.AssetVariantPlan plan)
    {
        // Built again, so the FLVER written is not the one the viewport draws
        var build = ModelDraftBuild.Build(_templateFlver, Draft.IncludedMeshes());
        if (build.Flver == null)
        {
            OutputSucceeded = false;
            OutputLines = new() { LOC.Get("MODEL_Create_Preview_Failed") };
            return;
        }

        plan.TargetName = Draft.NewName;
        ModelDraftOutput.Prepare(Project, plan, OutputOptions);
        OutputRunning = true;
        OutputLines = new();

        var flver = build.Flver;
        Task.Run(() =>
        {
            var notes = new List<string>();
            MapEditor.AssetVariantResult result;

            try
            {
                result = ModelDraftOutput.Write(Project, plan, flver, notes);
            }
            catch (Exception e)
            {
                result = new MapEditor.AssetVariantResult { Error = LOC.Get("MAP_AssetVariant_Failed", e.Message) };
                Smithbox.LogError(this, result.Error, e);
            }

            OutputQueue.Enqueue(() => FinishOutput(plan, result, notes));
        });
    }

    /// <summary>After the write, on the main thread: file lists, param rows, the draft file, the result</summary>
    private void FinishOutput(MapEditor.AssetVariantPlan plan, MapEditor.AssetVariantResult result, List<string> notes)
    {
        OutputRunning = false;

        // Whatever was written is registered, so the files aren't hidden from the editors even after an error
        MapEditor.AssetVariant.Register(Project, result);

        // The name is taken now (or partly written): checked again
        _nameChecked = null;
        _outputPlanTemplate = null;

        var lines = new List<string>();

        if (result.Error != null)
        {
            lines.Add(result.Error);
            if (result.Written.Count > 0)
                lines.Add(LOC.Get("MAP_AssetVariant_Partial", string.Join("\n", result.Written)));

            OutputLines = lines;
            OutputSucceeded = false;
            return;
        }

        var model = MapEditor.AssetVariant.ModelName(plan.TargetName);
        lines.Add(LOC.Get("MODEL_Create_Output_Done", model, result.Written.Count));
        lines.AddRange(notes);

        if (plan.CopyParamRows)
            lines.Add(MapEditor.AssetVariant.CopyParamRows(Project, plan, out _));

        if (!OutputOptions.CopyCollision)
            lines.Add(LOC.Get("MODEL_Create_Output_No_Collision"));

        Draft.NewName = model;
        if (ModelDraftOutput.SaveDraft(Project, Draft) is { } draftPath)
            lines.Add(LOC.Get("MODEL_Create_Output_Draft_Saved", draftPath));

        Smithbox.Log(this, string.Join(" ", lines));

        OutputLines = lines;
        OutputSucceeded = true;
        OutputName = plan.TargetName;
    }

    /// <summary>Loads the new model in this view, which leaves Create mode (the draft is kept)</summary>
    private void OpenInEdit(string name)
    {
        var assets = Project.Handler.ModelData?.PrimaryBank?.Assets;
        var entry = assets?.FirstOrDefault(e => e.Key.Filename.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? default;
        if (entry.Value == null)
        {
            Smithbox.LogError(this, LOC.Get("MODEL_Create_Output_Open_Missing", MapEditor.AssetVariant.ModelName(name)));
            return;
        }

        View.Selection.SelectedModelContainerWrapper = entry.Value;
        entry.Value.PopulateModelList();

        var model = entry.Value.Models.FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) ?? entry.Value.Models.FirstOrDefault();
        if (model != null)
            View.LoadModel(model);
    }
    #endregion

    private static bool EnumCombo<T>(string id, string label, string tooltip, T value, Action<T> set, Func<T, string> name) where T : struct, Enum
    {
        ImGui.TextUnformatted(label);
        ImGui.SetNextItemWidth(-1);
        var changed = false;
        if (ImGui.BeginCombo($"##{id}", name(value)))
        {
            foreach (var option in Enum.GetValues<T>())
            {
                if (ImGui.Selectable($"{name(option)}##{id}{option}", option.Equals(value)) && !option.Equals(value))
                {
                    set(option);
                    changed = true;
                }
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(tooltip);
        return changed;
    }

    private static string StepName(ModelCreateStep step) => LOC.Get($"MODEL_Create_Step_{step}");

    private static string StepDescription(ModelCreateStep step) => LOC.Get($"MODEL_Create_Step_{step}_TT");
    #endregion
}
