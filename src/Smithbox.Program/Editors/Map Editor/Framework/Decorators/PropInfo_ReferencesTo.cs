using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Editors.Viewport;
using StudioCore.Interface;
using System.Collections.Generic;
using System.Numerics;
using Veldrid.Utilities;

namespace StudioCore.Editors.MapEditor;

public static class PropInfo_ReferencesTo
{
    public static void Display(MapEditorView view, Entity firstEnt, IViewport _viewport, ref ViewportSelection selection, ref int refID)
    {
        if (firstEnt.References.Count == 0)
            return;

        var scale = DPI.UIScale();

        if (!MapPropertySections.Header(MapPropertySections.ReferencesKey,
            LOC.Get("MAP_Properties_References_Header"), LOC.Get("MAP_Properties_References_Header_TT"),
            firstEnt.References.Sum(m => m.Value.Count(n => n is Entity))))
            return;

        var windowWidth = ImGui.GetWindowWidth();

        foreach (KeyValuePair<string, object[]> m in firstEnt.References)
        {
            foreach (var n in m.Value)
            {
                if (n is Entity e)
                {
                    // View Reference in Viewport
                    if (ImGui.Button(Icons.Binoculars + "##MSBRefBy" + refID, 
                        DPI.IconButtonSize))
                    {
                        BoundingBox box = new();

                        if (e.RenderSceneMesh != null)
                        {
                            box = e.RenderSceneMesh.GetBounds();
                        }
                        else if (e.Container.RootObject == e)
                        {
                            // Selection is transform node
                            Vector3 nodeOffset = new(10.0f, 10.0f, 10.0f);
                            Vector3 pos = e.GetLocalTransform().Position;
                            BoundingBox nodeBox = new(pos - nodeOffset, pos + nodeOffset);
                            box = nodeBox;
                        }

                        _viewport.FrameBox(box, new Vector3());
                    }

                    // Change Selection to Reference
                    var displayName = $"{e.WrappedObject.GetType().Name}: {e.Name}";
                    var modelName = e.GetPropertyValue<string>("ModelName");
                    var aliasName = "";

                    if (modelName != null)
                    {
                        modelName = modelName.ToLower();

                        if (EntityHelper.IsPartEnemy(e) || EntityHelper.IsPartDummyEnemy(e))
                        {
                            aliasName = AliasHelper.GetCharacterAlias(view.Project, modelName);
                        }
                        if (EntityHelper.IsPartAsset(e) || EntityHelper.IsPartDummyAsset(e))
                        {
                            aliasName = AliasHelper.GetAssetAlias(view.Project, modelName);
                        }
                        if (EntityHelper.IsPartMapPiece(e))
                        {
                            aliasName = AliasHelper.GetMapPieceAlias(view.Project, modelName);
                        }

                        if (aliasName != "")
                        {
                            displayName = displayName + " - " + aliasName;
                        }
                    }

                    ImGui.SameLine();
                    ImGui.SetNextItemWidth(-1);
                    if (ImGui.Button(displayName + "##MSBRefTo" + refID,
                        DPI.WholeWidthButton(windowWidth, 24)))
                    {
                        selection.ClearSelection();
                        selection.AddSelection(e);
                    }
                }
                else if (n is ObjectContainerReference r)
                {
                    // Try to select the map's RootObject if it is loaded, and the reference otherwise.
                    // It's not the end of the world if we choose the wrong one, as SceneTree can use either,
                    // but only the RootObject has the TransformNode and Viewport integration.
                    var mapid = r.Name;
                    var prettyName = $"{Icons.Cube} {mapid}";
                    prettyName = $"{prettyName} {AliasHelper.GetMapNameAlias(view.Project, mapid)}";

                    ImGui.SetNextItemWidth(-1);
                    if (ImGui.Button(prettyName + "##MSBRefTo" + refID,
                        DPI.WholeWidthButton(windowWidth, 24)))
                    {
                        ISelectable rootTarget = r.GetSelectionTarget(view.Universe);
                        selection.ClearSelection();
                        selection.AddSelection(rootTarget);
                        // For this type of connection, jump to the object in the list to actually load the map
                        // (is this desirable in other cases?). It could be possible to have a Load context menu
                        // here, but that should be shared with SceneTree.
                        selection.GotoTreeTarget = rootTarget;
                    }

                    if (ImGui.BeginPopupContextItem())
                    {
                        var universe = view.Universe;
                        MapContainer map = view.Selection.GetMapContainerFromMapID(mapid);
                        if (map == null)
                        {
                            if (ImGui.Selectable(LOC.Get("MAP_List_Load_Map")))
                            {
                                view.Universe.LoadMap(mapid, true);
                            }
                        }
                        else
                        {
                            if (ImGui.Selectable("Unload Map"))
                            {
                                view.Universe.RequestUnloadMap(mapid);
                            }
                        }

                        ImGui.EndPopup();
                    }
                }

                refID++;
            }
        }
    }
}

