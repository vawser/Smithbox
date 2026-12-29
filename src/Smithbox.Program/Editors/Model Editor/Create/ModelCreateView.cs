using Hexa.NET.ImGui;
using StudioCore.Application;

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
            Draft.TemplateName = TemplateInput.Trim();
        GUI.Tooltip(LOC.Get("MODEL_Create_Target_Template_TT"));

        // New name
        ImGui.TextUnformatted(LOC.Get("MODEL_Create_Target_New_Name"));
        ImGui.SetNextItemWidth(-1);
        ImGui.InputText("##modelCreateNewName", ref NewNameInput, 64);
        if (GUI.InputCommitted())
            Draft.NewName = NewNameInput.Trim();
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

        if (Draft.Sources.Count == 0)
        {
            GUI.WrappedText(LOC.Get("MODEL_Create_Sources_Empty"));
            return;
        }

        foreach (var source in Draft.Sources)
        {
            ImGui.TextUnformatted(Path.GetFileName(source.Path));
            GUI.Tooltip(source.Path);
        }
    }
    #endregion

    #region Model Contents: draft model
    public void DisplayDraft()
    {
        GUI.TitleHeader(LOC.Get("MODEL_Create_Draft_Header"), LOC.Get("MODEL_Create_Draft_Header_TT"));

        GUI.WrappedText(LOC.Get("MODEL_Create_Draft_Empty"));
    }
    #endregion

    #region Properties: selected source mesh
    public void DisplayProperties()
    {
        GUI.TitleHeader(LOC.Get("MODEL_Create_Properties_Header"), LOC.Get("MODEL_Create_Properties_Header_TT"));

        GUI.WrappedText(LOC.Get("MODEL_Create_Properties_Empty"));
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
        GUI.WrappedText(LOC.Get("MODEL_Create_Step_Not_Available"));
    }

    private static string StepName(ModelCreateStep step) => LOC.Get($"MODEL_Create_Step_{step}");

    private static string StepDescription(ModelCreateStep step) => LOC.Get($"MODEL_Create_Step_{step}_TT");
    #endregion
}
