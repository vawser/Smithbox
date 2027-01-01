using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using System.Numerics;
using Veldrid.Utilities;

namespace StudioCore.Editors.MapEditor;

public static class PropInfo_ParamJumps
{
    /// <summary>The Params section's title. Returns true when its jumps should be drawn.</summary>
    private static bool ParamsHeader()
    {
        return MapPropertySections.Header(MapPropertySections.ParamsKey,
            LOC.Get("MAP_Properties_Params_Header"), LOC.Get("MAP_Properties_Params_Header_TT"));
    }

    public static void Display(MapEditorView view, Entity firstEnt, IViewport _viewport, ref ViewportSelection selection, ref int refID)
    {
        var scale = DPI.UIScale();
        var windowWidth = ImGui.GetWindowWidth();

        if (firstEnt.References.Count == 0)
            return;

        // Only relevant to assets
        if (view.Project.Descriptor.ProjectType is ProjectType.ER or ProjectType.AC6 && EntityHelper.IsPartPureAsset(firstEnt)
            && ParamsHeader())
        {
            if (ImGui.Button(Icons.Binoculars + "##ParamJump_ViewRef_Asset" + refID, 
                DPI.IconButtonSize))
            {
                BoundingBox box = new();

                if (firstEnt.RenderSceneMesh != null)
                {
                    box = firstEnt.RenderSceneMesh.GetBounds();
                }
                else if (firstEnt.Container.RootObject == firstEnt)
                {
                    // Selection is transform node
                    Vector3 nodeOffset = new(10.0f, 10.0f, 10.0f);
                    Vector3 pos = firstEnt.GetLocalTransform().Position;
                    BoundingBox nodeBox = new(pos - nodeOffset, pos + nodeOffset);
                    box = nodeBox;
                }

                _viewport.FrameBox(box, new Vector3());
            }

            if (firstEnt is Entity e)
            {
                // Jump to AssetEnvironmentGeometryParam param row
                var displayName = $"AssetEnvironmentGeometryParam: {e.Name}";
                var modelName = e.GetPropertyValue<string>("ModelName");
                var aliasName = "";
                var assetRowId = GetAssetEnvironmentGeometryParamRow(modelName);

                if (modelName != null)
                {
                    modelName = modelName.ToLower();

                    if (EntityHelper.IsPartAsset(e) || EntityHelper.IsPartDummyAsset(e))
                    {
                        aliasName = AliasHelper.GetAssetAlias(view.Project, modelName);
                    }

                    if (aliasName != "")
                    {
                        displayName = displayName + " - " + aliasName;
                    }
                }

                ImGui.SameLine();
                ImGui.SetNextItemWidth(-1);

                if (ImGui.Button(displayName + "##AssetEnvironmentGeometryParam_ParamJump" + refID, 
                    DPI.WholeWidthButton(windowWidth, 24)))
                {
                    EditorCommandQueue.AddCommand($@"param/select/-1/AssetEnvironmentGeometryParam/{assetRowId}");
                }
            }
        }

        // Only relevant to characters
        if (view.Project.Descriptor.ProjectType is ProjectType.ER or ProjectType.AC6
            && (EntityHelper.IsPartEnemy(firstEnt) || EntityHelper.IsPartDummyEnemy(firstEnt))
            && ParamsHeader())
        {
            if (ImGui.Button(Icons.Binoculars + "##ParamJump_ViewRef_Enemy" + refID,
                DPI.IconButtonSize))
            {
                BoundingBox box = new();

                if (firstEnt.RenderSceneMesh != null)
                {
                    box = firstEnt.RenderSceneMesh.GetBounds();
                }
                else if (firstEnt.Container.RootObject == firstEnt)
                {
                    // Selection is transform node
                    Vector3 nodeOffset = new(10.0f, 10.0f, 10.0f);
                    Vector3 pos = firstEnt.GetLocalTransform().Position;
                    BoundingBox nodeBox = new(pos - nodeOffset, pos + nodeOffset);
                    box = nodeBox;
                }

                _viewport.FrameBox(box, new Vector3());
            }

            if (firstEnt is Entity e)
            {
                // Jump to AssetEnvironmentGeometryParam param row
                var displayName = $"ChrModelParam : {e.Name}";
                var modelName = e.GetPropertyValue<string>("ModelName");
                var aliasName = "";
                var modelRowId = GetChrModelParamRow(modelName);

                if (modelName != null)
                {
                    modelName = modelName.ToLower();

                    if (EntityHelper.IsPartEnemy(e) || EntityHelper.IsPartDummyEnemy(e))
                    {
                        aliasName = AliasHelper.GetCharacterAlias(view.Project, modelName);
                    }

                    if (aliasName != "")
                    {
                        displayName = displayName + " - " + aliasName;
                    }
                }

                ImGui.SameLine();
                ImGui.SetNextItemWidth(-1);

                if (ImGui.Button(displayName + "##ChrModelParam_ParamJump" + refID,
                    DPI.WholeWidthButton(windowWidth, 24)))
                {
                    EditorCommandQueue.AddCommand($@"param/select/-1/ChrModelParam/{modelRowId}");
                }
            }
        }
    }

    /// <summary>
    /// The param rows the Params section jumps to for a part, as references (ER and AC6): an asset's
    /// AssetEnvironmentGeometryParam row, a character's ChrModelParam row.
    /// </summary>
    public static List<RefTarget> GetModelParamRefs(ProjectEntry project, Entity ent)
    {
        var list = new List<RefTarget>();
        if (ent?.WrappedObject == null || project.Descriptor.ProjectType is not (ProjectType.ER or ProjectType.AC6))
            return list;

        var modelName = ent.GetPropertyValue<string>("ModelName");
        if (string.IsNullOrEmpty(modelName))
            return list;

        if (EntityHelper.IsPartPureAsset(ent) && long.TryParse(GetAssetEnvironmentGeometryParamRow(modelName), out var assetRow))
            list.Add(RefTarget.Row("AssetEnvironmentGeometryParam", assetRow));

        if ((EntityHelper.IsPartEnemy(ent) || EntityHelper.IsPartDummyEnemy(ent)) && long.TryParse(GetChrModelParamRow(modelName), out var chrRow))
            list.Add(RefTarget.Row("ChrModelParam", chrRow));

        return list;
    }

    private static string GetAssetEnvironmentGeometryParamRow(string modelName)
    {
        string assetId = modelName.Replace("AEG", "").Replace("_", "");
        return assetId;
    }

    private static string GetChrModelParamRow(string modelName)
    {
        string chrId = modelName.Replace("c", "");
        return chrId;
    }
}

