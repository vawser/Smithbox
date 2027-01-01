using Andre.Formats;
using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.Viewport;
using StudioCore.Utilities;
using System.Collections;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace StudioCore.Editors.MapEditor;

public class MapMsbPropertyView
{
    private MapEditorView View;
    private ProjectEntry Project;

    private object _changingObject;
    private object _changingProperty;
    private ViewportAction _lastUncommittedAction;
    private readonly string[] _lightTypes = { "Spot", "Directional", "Point" };

    private readonly string[] _regionShapes =
    {
        "Point", "Sphere", "Cylinder", "Box", "Composite", "Rectangle", "Circle"
    };

    public MapMsbPropertyView(MapEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;
    }

    public void Display()
    {
        HashSet<Entity> entSelection = View.ViewportSelection.GetFilteredSelection<Entity>();

        // Properties
        ImGui.BeginChild("propedit", ImGuiChildFlags.Borders);

        if (View.Universe.HasProcessedMapLoad && entSelection.Count > 1)
        {
            Entity firstEnt = entSelection.First();
            if (firstEnt.WrappedObject is Param.Row prow || firstEnt.WrappedObject is MergedParamRow)
            {
                // Only the child was opened here; the window and its colours belong to the caller
                ImGui.Text("Cannot edit multiples of this object at once.");
                ImGui.EndChild();
                return;
            }

            ImGui.TextColored(new Vector4(0.5f, 1.0f, 0.0f, 1.0f),
                " Editing Multiple Objects.\n Changes will be applied to all selected objects.");
            ImGui.Separator();
            ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_MultipleInput_Background);

            ImGui.BeginChild("MSB_EditingMultipleObjsChild");

            PropEditorSelectedEntities(View.ViewportSelection);

            ImGui.PopStyleColor();

            ImGui.EndChild();
        }
        else if (View.Universe.HasProcessedMapLoad && entSelection.Any())
        {
            Entity firstEnt = entSelection.First();
            //ImGui.Text($" Map: {firstEnt.Container.Name}");
            if (firstEnt.WrappedObject == null)
            {
                ImGui.Text("Select a map object to edit its properties.");
                ImGui.EndChild();
                return;
            }

            if (firstEnt.WrappedObject is Param.Row prow || firstEnt.WrappedObject is MergedParamRow)
            {
                PropEditorParamRow(firstEnt);
            }
            else
            {
                PropEditorSelectedEntities(View.ViewportSelection);
            }
        }
        else if (!View.Universe.HasProcessedMapLoad)
        {
            ImGui.Text("");
        }
        else
        {
            ImGui.Text("Select a map object to edit its properties.");
        }

        ImGui.EndChild();
    }

    private void PropEditorParamRow(Entity selection)
    {
        ImGui.Columns(2, "##paramRowColumns", true);
        ImGui.Separator();
        var id = 0;

        PropertyInfo nameProp = selection.WrappedObject.GetType().GetProperty("Name");
        PropertyInfo idProp = selection.WrappedObject.GetType().GetProperty("ID");

        PropEditorPropInfoRow(selection.WrappedObject, nameProp, "Name", ref id, selection);
        PropEditorPropInfoRow(selection.WrappedObject, idProp, "ID", ref id, selection);

        var meta = View.Project.Handler.MapData.Meta.GetMeta(selection.WrappedObject.GetType(), false);

        if (selection.WrappedObject is MergedParamRow mergedRow)
        {
            var annotations = View.Project.Handler.ParamData.GetParamAnnotations(mergedRow.MetaName);
            var metaPrefix = $"Param_{mergedRow.MetaName}";

            foreach (Param.Cell cell in mergedRow.CellHandles)
            {
                var fieldMeta = View.Project.Handler.MapData.Meta.GetParamFieldMeta(cell.Def.InternalName, metaPrefix);

                if (!CFG.Current.MapEditor.MapEditor_Field_List_Display_Padding && fieldMeta.IsPadding)
                    continue;

                var fieldAnnotation = View.Project.Handler.ParamData.GetFieldAnnotation(annotations, cell.Def.InternalName);
                PropEditorPropCellRow(meta, fieldMeta, fieldAnnotation, cell, ref id, selection, mergedRow.ID);
            }
        }
        else if (selection.WrappedObject is Param.Row row)
        {
            var annotations = View.Project.Handler.ParamData.GetParamAnnotations(row.Def.ParamType);
            var metaPrefix = $"Param_{row.Def.ParamType}";

            foreach (Param.Column column in row.Columns)
            {
                var fieldMeta = View.Project.Handler.MapData.Meta.GetParamFieldMeta(column.Def.InternalName, metaPrefix);

                if (!CFG.Current.MapEditor.MapEditor_Field_List_Display_Padding && fieldMeta.IsPadding)
                    continue;

                var fieldAnnotation = View.Project.Handler.ParamData.GetFieldAnnotation(annotations, column.Def.InternalName);
                PropEditorPropCellRow(meta, fieldMeta, fieldAnnotation, row[column], ref id, selection, row.ID);
            }
        }

        ImGui.Columns(1);
    }

    // Many parameter options, which may be simplified.
    private void PropEditorPropInfoRow(object rowOrWrappedObject, PropertyInfo prop, string visualName, ref int id,
        Entity nullableSelection)
    {
        PropEditorPropRow(null, null, null, prop.GetValue(rowOrWrappedObject), ref id, visualName, prop.PropertyType, null, null,
            prop, rowOrWrappedObject, nullableSelection, -1);
    }

    private void PropEditorPropCellRow(MapEntityPropertyMeta meta, MapEntityPropertyFieldMeta fieldMeta, ParamAnnotationFieldEntry fieldAnnotation, Param.Cell cell, ref int id, Entity nullableSelection, int rowID)
    {
        var fieldName = cell.Def.InternalName;

        if (fieldAnnotation != null)
        {
            var isMatch = EditorFilters.IsMatch(View.MapPropertyView.MapPropFilter, fieldName, View.MapPropertyView.ExactMapPropFilter, fieldAnnotation.Name);

            if (!isMatch)
                return;
        }

        PropEditorPropRow(meta, fieldMeta, fieldAnnotation, cell.Value, ref id, cell.Def.InternalName, cell.Value.GetType(), null,
            cell.Def.InternalName, cell.GetType().GetProperty("Value"), cell, nullableSelection, rowID);
    }

    /// <summary>
    /// Overlays ImGui selectable over prop name text for use as a selectable.
    /// </summary>
    private static void PropContextRowOpener()
    {
        ImGui.Selectable("", false, ImGuiSelectableFlags.AllowOverlap);
        ImGui.SameLine();
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            ImGui.OpenPopup("MsbPropContextMenu");
        }
    }

    /// <summary>
    /// Displays property context menu (for DS2 map params)
    /// </summary>
    private void DisplayParamContextMenu(MapEntityPropertyFieldMeta meta, PropertyInfo propinfo, object val, ref object newObj, string fieldName)
    {
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            ImGui.OpenPopup("MsbPropContextMenu");
        }

        if (ImGui.BeginPopup("MsbPropContextMenu"))
        {
            if (ImGui.Selectable(@"Copy Property Name##CopyPropName"))
            {
                PlatformUtils.Instance.SetClipboardText(fieldName);
            }

            ImGui.EndPopup();
        }
    }

    /// <summary>
    /// Displays property context menu.
    /// </summary>
    private void DisplayPropContextMenu(MapEntityPropertyFieldMeta meta, ViewportSelection selection, PropertyInfo prop, object obj, int arrayIndex)
    {
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            ImGui.OpenPopup("MsbPropContextMenu");
        }

        if (ImGui.BeginPopup("MsbPropContextMenu"))
        {
            // Info
            if (CFG.Current.MapEditor.MapEditor_Properties_Display_Property_Attributes)
            {
                ParamFieldUtils.ImGui_DisplayPropertyInfo(prop);
                ImGui.Separator();
            }

            // Position - Copy/Paste
            if (meta != null && meta.PositionProperty)
            {
                if (ImGui.Selectable(@"Copy##CopyPosition"))
                {
                    PropPositionAction.CopyCurrentPosition(prop, obj);
                }
                if (ImGui.Selectable(@"Paste##PastePosition"))
                {
                    PropPositionAction.PasteSavedPosition(View, selection);
                }
            }

            // Rotation - Copy/Paste
            if (meta != null && meta.RotationProperty)
            {
                if (ImGui.Selectable(@"Copy##CopyRotation"))
                {
                    PropRotationAction.CopyCurrentRotation(prop, obj);
                }
                if (ImGui.Selectable(@"Paste##PasteRotation"))
                {
                    PropRotationAction.PasteSavedRotation(View, selection);
                }
            }

            // Scale - Copy/Paste
            if (meta != null && meta.ScaleProperty)
            {
                if (ImGui.Selectable(@"Copy##CopyScale"))
                {
                    PropScaleAction.CopyCurrentScale(prop, obj);
                }
                if (ImGui.Selectable(@"Paste##PasteScale"))
                {
                    PropScaleAction.PasteSavedScale(View, selection);
                }
            }


            // Actions
            // Finds the objects of the loaded maps with this field at the same value
            if (ImGui.Selectable(@"Search##PropSearch"))
            {
                var field = arrayIndex >= 0 ? $"{prop.Name}[{arrayIndex}]" : prop.Name;

                View.LocalSearchTool.TargetFieldValue(field, MsbQueryMatcher.FormatValue(
                    obj is Enum enumValue ? Convert.ChangeType(enumValue, Enum.GetUnderlyingType(enumValue.GetType())) : obj));
            }
            if (ImGui.Selectable(@"Copy Property Name##CopyPropName"))
            {
                PlatformUtils.Instance.SetClipboardText(prop.Name);
            }
            if (ImGui.Selectable(@"Copy Property Type##CopyPropType"))
            {
                var propType = prop.PropertyType;

                if (propType != null)
                {
                    var primitiveType = propType.ToString().Replace("System.", "");
                    PlatformUtils.Instance.SetClipboardText(primitiveType);
                }
            }

            if (ImGui.Selectable("Add to Property Filter"))
            {
                View.GlobalSearchTool.TargetField(arrayIndex >= 0 ? $"{prop.Name}[{arrayIndex}]" : prop.Name);
            }

            // What the value refers to, by the field's meta: an entity ID (event scripts, usages), a param row, a text
            // entry, a talk script, an effect, a sound or an event flag
            var mapName = selection?.GetFilteredSelection<Entity>().FirstOrDefault()?.Container?.Name;
            var refs = MapEntityRefs.ForField(Project, meta, prop.Name, obj, mapName);
            if (refs.Count > 0)
            {
                ImGui.Separator();
                RefUi.GoToMenu(Project, refs, $"mapPropGoTo_{prop.Name}");
            }

            ImGui.EndPopup();
        }
    }

    /// <summary>
    /// Param MSB Object Field
    /// </summary>
    private void PropEditorPropRow(MapEntityPropertyMeta meta, MapEntityPropertyFieldMeta fieldMeta, ParamAnnotationFieldEntry fieldAnnotation,
        object oldval, ref int id, string visualName, Type propType,
        Entity nullableEntity, string nullableName, PropertyInfo proprow, object paramRowOrCell,
        Entity nullableSelection, int rowID)
    {
        ImGui.PushID(id);
        ImGui.AlignTextToFramePadding();

        PropContextRowOpener();

        var displayedName = visualName;

        // Name
        if (CFG.Current.MapEditor.MapEditor_Properties_Enable_Commmunity_Names)
        {
            if (fieldAnnotation != null && fieldAnnotation.Name != "")
            {
                displayedName = fieldAnnotation.Name;
            }
        }

        ImGui.Text(displayedName);

        // Description
        if (fieldAnnotation != null && fieldAnnotation.Description != "")
        {
            GUI.Tooltip(fieldAnnotation.Description);
        }

        ImGui.NextColumn();
        ImGui.SetNextItemWidth(-1);

        object newval;

        (bool, bool) propEditResults = PropertyRow(fieldMeta, propType, oldval, out newval, proprow, null);

        var changed = propEditResults.Item1;
        var committed = propEditResults.Item2;

        DisplayParamContextMenu(fieldMeta, proprow, oldval, ref newval, visualName);

        if (ImGui.IsItemActive() && !ImGui.IsWindowFocused())
        {
            ImGui.SetItemDefaultFocus();
        }

        // Param References
        if (MapEditorDecorations.ParamRefRow(View, fieldMeta, proprow, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // Text References
        if (MapEditorDecorations.FmgRefRow(View, fieldMeta, proprow, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // Enum List
        if (MapEditorDecorations.GenericEnumRow(View, fieldMeta, proprow, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // MSB Enum List
        if (MapEditorDecorations.MsbEnumRow(View, meta, fieldMeta, proprow, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // Alias List
        if (MapEditorDecorations.AliasEnumRow(View, fieldMeta, proprow, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // DS2: Spawn State List
        if (MapEditorDecorations.SpawnStateListRow(View, fieldMeta, proprow, oldval, ref newval, rowID))
        {
            changed = true;
            committed = true;
        }

        UpdateProperty(visualName, proprow, nullableSelection, fieldMeta, paramRowOrCell, oldval, newval, changed, committed);
        ImGui.NextColumn();
        ImGui.PopID();
        id++;
    }

    /// <summary>
    /// Standard MSB Object Field
    /// </summary>
    private void PropGenericFieldRow(
        ViewportSelection selection,
        IEnumerable<Entity> entSelection,
        PropertyInfo prop,
        Type type,
        object obj,
        string name,
        int arrayIndex = -1,
        int classIndex = -1,
        Action onRemove = null
    )
    {
        PropContextRowOpener();

        var fieldMeta = View.Project.Handler.MapData.Meta.GetFieldMeta(prop.Name, prop.ReflectedType);
        var meta = fieldMeta._parent;

        // Field Name
        var fieldName = prop.Name;

        if (CFG.Current.MapEditor.MapEditor_Properties_Enable_Commmunity_Names && !fieldMeta.IsEmpty)
        {
            fieldName = fieldMeta.AltName;

            if (fieldMeta.ArrayProperty)
            {
                fieldName = $"{fieldMeta.AltName}: {arrayIndex}";
            }
        }

        // Field Description
        var fieldDescription = "";
        if (!fieldMeta.IsEmpty)
        {
            fieldDescription = fieldMeta.Wiki;
        }

        ImGui.Text(fieldName);

        // Remove-from-list button (only passed in by list entries)
        if (onRemove != null)
        {
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            if (ImGui.Button($"{LOC.Get("EDITOR_PropEdit_Remove_List_Entry")}##removeListEntry"))
            {
                onRemove();
            }
            GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));
        }

        ShowFieldHint(obj, prop, fieldDescription);

        ImGui.NextColumn();
        ImGui.SetNextItemWidth(-1);
        var oldval = obj;
        object newval;

        // Property Editor UI
        (bool, bool) propEditResults = PropertyRow(fieldMeta, type, oldval, out newval, prop, entSelection);
        var changed = propEditResults.Item1;
        var committed = propEditResults.Item2;

        DisplayPropContextMenu(fieldMeta, selection, prop, obj, arrayIndex);

        if (ImGui.IsItemActive() && !ImGui.IsWindowFocused())
        {
            ImGui.SetItemDefaultFocus();
        }

        // Model Link
        MapEditorDecorations.ModelNameRow(View, fieldMeta, entSelection, prop, oldval);

        // Param References
        if (MapEditorDecorations.ParamRefRow(View, fieldMeta, prop, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // ESD References: the talk script the value names
        MapEditorDecorations.EsdRefRow(View, fieldMeta, entSelection, prop, oldval);

        // Text References
        if (MapEditorDecorations.FmgRefRow(View, fieldMeta, prop, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // Map References - TODO: this still uses the C# attribute method, change to MSBMETA
        if (MapEditorDecorations.MsbReferenceRow(View, fieldMeta, prop, oldval, ref newval, entSelection))
        {
            changed = true;
            committed = true;
        }

        // Map References by RegionID (e.g. a route's portals)
        MapEditorDecorations.MsbRegionIdReferenceRow(View, prop, oldval, entSelection);

        // Enum List
        if (MapEditorDecorations.GenericEnumRow(View, fieldMeta, prop, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // MSB Enum List
        if (MapEditorDecorations.MsbEnumRow(View, meta, fieldMeta, prop, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // Alias List
        if (MapEditorDecorations.AliasEnumRow(View, fieldMeta, prop, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // FX Links: effect ids, and the effects an asset's SFX relative id selects
        MapEditorDecorations.FxRefRow(View, fieldMeta, entSelection, prop, oldval);

        // ER: Mask List - TODO: this still uses the C# attribute method, change to MSBMETA
        if (prop.GetCustomAttribute<EldenRingAssetMask>() != null)
        {
            if (MapEditorDecorations.EldenRingAssetMaskAndAnimRow(View, fieldMeta, prop, oldval, ref newval, selection))
            {
                changed = true;
                committed = true;
            }
        }

        UpdateProperty("", prop, entSelection, fieldMeta, oldval, newval, changed, committed, arrayIndex, classIndex);
        ImGui.NextColumn();
    }

    (string name, Entity entity) editName = ("", null);
    private void PropEditorNameDirect(IEnumerable<MsbEntity> entities)
    {
        ImGui.AlignTextToFramePadding();
        ImGui.Text("Name");
        ImGui.NextColumn();
        var first = entities.First();

        if (first != editName.entity)
            editName = (first.Name, first);

        ImGui.PushItemWidth(-1);

        var input = new DelayedInputTextHandler(editName.name);

        if (input.Draw("##value", out string newValue))
        {
            editName = (newValue, first);
            if (entities.Count() == 1)
            {
                ExecuteRename(entities.ToList(), new List<string> { newValue }, false);
            }
            else
            {
                ExecuteRename(entities.ToList(), entities.Select((ent, i) => $"{newValue}_{i}").ToList(), false);
            }
        }
        ImGui.PopItemWidth();

        // This path leaves references at the old name, so say how many there are while one object is selected
        if (entities.Count() == 1)
        {
            var refCount = GetReferenceCount(first);

            if (refCount > 0)
            {
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MAP_Rename_References_Will_Break", refCount));

                if (ImGui.Button($"{LOC.Get("MAP_Rename_Enable_Referenced")}##enableReferencedRename"))
                {
                    CFG.Current.MapEditor.MapEditor_Properties_Enable_Referenced_Rename = true;
                }
                GUI.Tooltip(LOC.Get("MAP_Rename_Enable_Referenced_TT"));
            }
        }

        ImGui.NextColumn();
    }

    /// <summary>
    /// For parts: renames them after their models, the game's convention ({model}_{nnnn}, with the number as the
    /// InstanceID in ER and NR, and a free TypeIndex in AC6), as Create at Point and Mass Create name new parts.
    /// </summary>
    private void PropEditorNameFromModel(IEnumerable<MsbEntity> entities)
    {
        var parts = entities.Where(e => e.SupportsName && e.WrappedObject is IMsbPart p && !string.IsNullOrEmpty(p.ModelName)).ToList();

        if (parts.Count == 0 || parts.Count != entities.Count())
            return;

        ImGui.AlignTextToFramePadding();
        ImGui.Text("");
        ImGui.NextColumn();

        if (ImGui.Button($"{LOC.Get("MAP_Name_From_Model")}##nameFromModel", DPI.WholeWidthButton(ImGui.GetColumnWidth() * 0.95f, 24)))
        {
            ApplyNameFromModel(parts);
        }
        GUI.Tooltip(LOC.Get("MAP_Name_From_Model_TT"));

        ImGui.NextColumn();
    }

    private void ApplyNameFromModel(List<MsbEntity> parts)
    {
        var renamed = new List<MsbEntity>();
        var newNames = new List<string>();
        var idChanges = new List<ViewportAction>();

        foreach (var group in parts.GroupBy(p => p.Container as MapContainer))
        {
            var map = group.Key;

            if (map == null)
                continue;

            // The selected parts give up their names and IDs, so a part can keep its own number
            var tracker = new MassCreateTool.InstanceIdTracker(Project.Descriptor.ProjectType, map, group);
            var names = MsbNaming.GetNames(map, group.First().WrappedObject, group);

            // Parts already named for their model keep their names (and numbers), so the rest don't take them
            var toRename = new List<MsbEntity>();

            foreach (var ent in group)
            {
                if (IsNamedFromModel(ent) && names.Add(ent.Name))
                    continue;

                toRename.Add(ent);
            }

            foreach (var ent in toRename)
            {
                var part = (IMsbPart)ent.WrappedObject;
                var (name, instanceID, typeIndex) = tracker.Reserve(part.ModelName, names);

                renamed.Add(ent);
                newNames.Add(name);

                var idAction = new PropChangeAction(ent, ent.WrappedObject);
                var hasChange = false;

                foreach (var (field, value) in new[] { ("InstanceID", instanceID), ("TypeIndex", typeIndex) })
                {
                    var prop = value != null ? ent.WrappedObject.GetType().GetProperty(field) : null;

                    if (prop != null && prop.CanWrite)
                    {
                        idAction.AddPropertyChange(prop, Convert.ChangeType(value.Value, prop.PropertyType));
                        hasChange = true;
                    }
                }

                if (hasChange)
                {
                    idChanges.Add(idAction);
                }
            }
        }

        if (renamed.Count == 0)
        {
            Smithbox.Log(this, LOC.Get("MAP_Name_From_Model_Nothing"));
            return;
        }

        // References follow the new names when Referenced Rename is on, as for any rename
        var actions = new List<ViewportAction>
        {
            new EntRenameAction(View, renamed, newNames, CFG.Current.MapEditor.MapEditor_Properties_Enable_Referenced_Rename)
        };

        actions.AddRange(idChanges);

        View.ViewportActionManager.ExecuteAction(new ViewportCompoundAction(actions));
    }

    /// <summary>
    /// Whether the part is already named {model}_{nnnn}, with the number as its InstanceID where the game has one
    /// </summary>
    private bool IsNamedFromModel(MsbEntity ent)
    {
        if (ent.WrappedObject is not IMsbPart part || string.IsNullOrEmpty(part.ModelName) || ent.Name == null)
            return false;

        var prefix = $"{part.ModelName}_";

        if (!ent.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
            !int.TryParse(ent.Name.AsSpan(prefix.Length), out var number) ||
            ent.Name.Length != prefix.Length + 4)
        {
            return false;
        }

        var instanceProp = Project.Descriptor.ProjectType is ProjectType.ER or ProjectType.NR
            ? ent.WrappedObject.GetType().GetProperty("InstanceID")
            : null;

        return instanceProp == null || Convert.ToInt32(instanceProp.GetValue(ent.WrappedObject)) == number;
    }

    // The references shown under the rename input, kept until the selection or the map data changes. Only the
    // object's own map is searched: a survey of ER, NR, Sekiro, DS3 and AC6 found no MSB name that points into
    // another map (Claude/Tools/CrossMapRefSurvey).
    private (Entity First, int Count, int Version, List<(ReferenceSlot Slot, Entity Target)> References) _references = (null, 0, -1, new());

    private List<(ReferenceSlot Slot, Entity Target)> GetReferences(IEnumerable<MsbEntity> entities)
    {
        var list = entities.ToList();
        var version = View.ViewportActionManager.Version;

        if (_references.First != list[0] || _references.Count != list.Count || _references.Version != version)
        {
            var references = list
                .Where(e => e.Container != null)
                .GroupBy(e => e.Container)
                .SelectMany(g => MsbReferences.FindReferencesTo(g.Key, g))
                .ToList();

            _references = (list[0], list.Count, version, references);
        }

        return _references.References;
    }

    private int GetReferenceCount(Entity ent)
    {
        return ent is MsbEntity msb ? GetReferences(new[] { msb }).Count : 0;
    }

    /// <summary>
    /// "N references in M objects will be updated", under the referenced rename, with the objects on hover
    /// </summary>
    private void DisplayReferencePreview(IEnumerable<MsbEntity> entities)
    {
        var references = GetReferences(entities);

        if (references.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("MAP_Rename_Preview_None"));
            return;
        }

        var referrers = references.Select(r => r.Slot.Referrer).Distinct().ToList();

        ImGui.TextDisabled(LOC.Get("MAP_Rename_Preview", references.Count, referrers.Count));

        if (ImGui.IsItemHovered())
        {
            const int max = 12;

            var lines = references
                .Take(max)
                .Select(r => $"{MapHistory.NameObject(r.Slot.Referrer)} › {r.Slot.FieldName} → {MapHistory.NameObject(r.Target)}");

            var text = string.Join("\n", lines);

            if (references.Count > max)
                text += "\n" + LOC.Get("MAP_Rename_Preview_More", references.Count - max);

            GUI.Tooltip(text);
        }
    }

    /// <summary>
    /// Renames the objects, as long as no name is taken in its map's list (parts, regions or events) by an object
    /// that isn't being renamed. A single rename onto a taken name is refused; the numbered names of a multiple
    /// rename are made unique instead.
    /// </summary>
    private void ExecuteRename(List<MsbEntity> entities, List<string> names, bool updateReferences)
    {
        if (entities.Count == 1)
        {
            var ent = entities[0];
            var clash = MsbNaming.FindClashes(ent.Container as MapContainer, ent, names[0]).FirstOrDefault();

            if (clash != null)
            {
                Smithbox.LogError(this, LOC.Get("MAP_Rename_Name_Clash", names[0], clash.PrettyName, ent.MapID));
                editName = (ent.Name, ent);
                return;
            }
        }
        else
        {
            // The names in use in each map's list, without the objects being renamed, as they give theirs up
            var nameSets = new Dictionary<(MapContainer, Type), HashSet<string>>();

            for (var i = 0; i < entities.Count; i++)
            {
                var map = entities[i].Container as MapContainer;
                var key = (map, MsbNaming.GetNameScope(entities[i].WrappedObject));

                if (!nameSets.TryGetValue(key, out var set))
                {
                    set = MsbNaming.GetNames(map, entities[i].WrappedObject, entities);
                    nameSets[key] = set;
                }

                names[i] = MsbNaming.MakeUnique(names[i], set);
            }
        }

        View.ViewportActionManager.ExecuteAction(new EntRenameAction(View, entities, names, updateReferences));
    }

    private void PropEditorNameWithRef(IEnumerable<MsbEntity> entities)
    {
        var first = entities.First();
        if (first.WrappedObject is not IMsbEntry) return;

        ImGui.AlignTextToFramePadding();
        ImGui.Text("Name");
        ImGui.NextColumn();

        bool single = entities.Count() == 1;
        if (single)
        {
            if (first != editName.entity)
                editName = (first.Name, first);

            ImGui.Text($"{first.Name}");
        }
        else
        {
            if (first != editName.entity)
                editName = ("", first);

            ImGui.Text("...");
        }

        ImGui.NextColumn();

        ImGui.AlignTextToFramePadding();
        ImGui.Text("Rename");
        GUI.Tooltip("Renames the map object, whilst updating any name references that point to it with the new name.");
        ImGui.SameLine();
        if (ImGui.Button($"{Icons.Refresh}##resetNameInput", DPI.IconButtonSize))
        {
            editName.name = first.Name;
        }
        GUI.Tooltip("Reset the rename input to the current name.");

        ImGui.NextColumn();

        ImGui.PushItemWidth(-1);

        var input = new DelayedInputTextHandler(editName.name);

        if (input.Draw("##ReName", out string newValue))
        {
            editName = (newValue, first);

            if (single)
            {
                ExecuteRename(new List<MsbEntity> { first }, new List<string> { editName.name }, true);
            }
            else
            {
                // Built in the same order as the entity list, as the action pairs them up by position,
                // and numbered within each type so no two of the renamed objects share a name
                var entityList = entities.ToList();
                var typeCounters = new Dictionary<Type, int>();
                var nameList = new List<string>(entityList.Count);

                foreach (var ent in entityList)
                {
                    var type = ent.WrappedObject.GetType();
                    typeCounters.TryGetValue(type, out var index);
                    typeCounters[type] = index + 1;

                    nameList.Add($"{editName.name}-{type.Name}_{index}");
                }

                ExecuteRename(entityList, nameList, true);
            }
        }
        ImGui.PopItemWidth();

        // What the rename will rewrite
        DisplayReferencePreview(entities);

        ImGui.NextColumn();
    }

    private void PropEditorCommunityName(IEnumerable<Entity> entities)
    {
        var first = entities.First();

        ImGui.AlignTextToFramePadding();
        ImGui.Text("Community Name");
        GUI.Tooltip("The community alias for this map object name.");

        ImGui.NextColumn();

        // The object's own map: the active map can be another one while the object stays selected
        var mapId = (first as MsbEntity)?.MapID ?? View.Selection.SelectedMapID;
        var mapObjectKey = first.Name;

        var mapObjectName = Project.Handler.MapData.GetMapObjectName(mapId, mapObjectKey);
        var curName = mapObjectName;

        ImGui.AlignTextToFramePadding();
        ImGui.SetNextItemWidth(-1);
        ImGui.InputText("##communityNameInput", ref curName, 255);
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            Project.Handler.MapData.UpdateMapObjectName(mapId, mapObjectKey, curName);
        }

        ImGui.NextColumn();
    }


    private void PropEditorSelectedEntities(ViewportSelection selection, int classIndex = -1)
    {
        var entities = selection.GetFilteredSelection<MsbEntity>();

        // The selection's entities may not be map objects (edge points, the placement orb)
        if (entities.Count == 0 || entities.Any(e => e.WrappedObject == null))
        {
            ImGui.Text("Select a map object to edit its properties.");
            return;
        }

        var types = entities.Select(t => t.WrappedObject.GetType()).Distinct();
        var type = types.Count() == 1 ? types.First() : typeof(IMsbEntry);
        var meta = View.Project.Handler.MapData.Meta.GetMeta(type, false);

        if (CFG.Current.MapEditor.MapEditor_Properties_Display_Additional_Information_at_Top)
        {
            DisplayPropertyViewDecorations(selection, 0);
        }

        if (MapPropertySections.Header(MapPropertySections.SummaryKey,
            LOC.Get("MAP_Properties_Summary_Header"), LOC.Get("MAP_Properties_Summary_Header_TT")))
        {
            PropEditorSummary(entities, type, meta);
        }

        // A mixed selection has only the shared rows of the Header section, so the rest of the view is left out
        if (types.Count() > 1)
            return;

        if (MapPropertySections.Header(MapPropertySections.PropertiesKey,
            LOC.Get("MAP_Properties_Header"), LOC.Get("MAP_Properties_Header_TT")))
        {
            ImGui.Columns(2, "##propertiesColumns", true);

            PropEditorGeneric(selection, entities, entities.First().WrappedObject, classIndex: classIndex);

            ImGui.Columns(1);
        }

        // Bottom Decoration
        if (!CFG.Current.MapEditor.MapEditor_Properties_Display_Additional_Information_at_Top)
        {
            DisplayPropertyViewDecorations(selection, 0);
        }

        if (entities.Count == 1)
        {
            PropEditorVanillaCompare(entities.First());
        }
    }

    /// <summary>
    /// The Header section: the object type, map and the name rows (name, rename from model, community name).
    /// </summary>
    private void PropEditorSummary(HashSet<MsbEntity> entities, Type type, MapEntityPropertyMeta meta)
    {
        var first = entities.First();

        ImGui.Columns(2, "##summaryColumns", true);

        ImGui.AlignTextToFramePadding();
        ImGui.Text("Object Type");

        if (meta != null)
        {
            GUI.Tooltip(meta.Wiki);
        }

        ImGui.AlignTextToFramePadding();
        ImGui.Text("Map ID");
        GUI.Tooltip("The map ID of the map that the first entry of the current selection is found in.");

        ImGui.NextColumn();

        ImGui.AlignTextToFramePadding();
        ImGui.Text(type.Name);

        ImGui.AlignTextToFramePadding();

        var mapID = "";

        if (first.MapID != null)
        {
            mapID = first.MapID;
            ImGui.Text(mapID);

            if (mapID != "")
            {
                var mapAlias = AliasHelper.GetMapNameAlias(View.Project, first.MapID);
                GUI.DisplayAlias(mapAlias);
            }
        }

        ImGui.NextColumn();

        if (first.SupportsName)
        {
            // Name
            if (CFG.Current.MapEditor.MapEditor_Properties_Enable_Referenced_Rename)
            {
                PropEditorNameWithRef(entities);
            }
            else
            {
                PropEditorNameDirect(entities);
            }
        }

        PropEditorNameFromModel(entities);

        PropEditorCommunityName(entities);

        ImGui.Columns(1);
    }

    /// <summary>
    /// Compare with Vanilla: the object's fields that differ from its vanilla counterpart, each with Revert, and
    /// Revert Object. Plan: Claude/Documentation/Map Editor.md (Vanilla Compare).
    /// </summary>
    private void PropEditorVanillaCompare(MsbEntity ent)
    {
        var compare = View.Editor.VanillaCompare;

        // Only for parts, regions and events, in a map vanilla has
        if (MsbDiff.ListOf(ent.WrappedObject) == null || ent.Container is not MapContainer map)
            return;

        if (!MapPropertySections.Header(MapPropertySections.VanillaCompareKey,
            LOC.Get("MAP_Vanilla_Compare_Header"), LOC.Get("MAP_Vanilla_Compare_Header_TT")))
            return;

        var status = compare.GetStatus(ent);

        switch (status)
        {
            case VanillaStatus.NoVanilla:
                GUI.WrappedText(LOC.Get("MAP_Vanilla_Compare_No_Vanilla", map.Name));
                return;

            case VanillaStatus.Added:
                GUI.WrappedTextColored(UI.Current.ImGui_Vanilla_Added_Text, LOC.Get("MAP_Vanilla_Compare_Added"));
                return;

            case VanillaStatus.Unchanged:
                GUI.WrappedText(LOC.Get("MAP_Vanilla_Compare_Unchanged"));
                return;

            case VanillaStatus.None:
                return;
        }

        var diffs = compare.GetDiffs(ent);

        GUI.WrappedTextColored(UI.Current.ImGui_Vanilla_Modified_Text, LOC.Get("MAP_Vanilla_Compare_Modified", diffs.Count));

        ViewportAction revert = null;

        if (ImGui.Button($"{LOC.Get("MAP_Vanilla_Compare_Revert_Object")}##vanillaRevertObject", DPI.WholeWidthButton(ImGui.GetContentRegionAvail().X, 24)))
        {
            revert = MapVanillaCompare.BuildRevertAction(ent, diffs);
        }
        GUI.Tooltip(LOC.Get("MAP_Vanilla_Compare_Revert_Object_TT"));

        var flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.SizingStretchProp;

        if (ImGui.BeginTable("vanillaCompareTable", 4, flags))
        {
            ImGui.TableSetupColumn(LOC.Get("MAP_Vanilla_Compare_Column_Field"), ImGuiTableColumnFlags.WidthStretch, 1.2f);
            ImGui.TableSetupColumn(LOC.Get("MAP_Vanilla_Compare_Column_Vanilla"), ImGuiTableColumnFlags.WidthStretch, 1.0f);
            ImGui.TableSetupColumn(LOC.Get("MAP_Vanilla_Compare_Column_Current"), ImGuiTableColumnFlags.WidthStretch, 1.0f);
            ImGui.TableSetupColumn("##revert", ImGuiTableColumnFlags.WidthFixed);
            ImGui.TableHeadersRow();

            for (var i = 0; i < diffs.Count; i++)
            {
                var diff = diffs[i];

                ImGui.TableNextRow();

                // Field
                ImGui.TableNextColumn();
                ImGui.TextUnformatted(diff.Path);

                // Vanilla
                ImGui.TableNextColumn();
                var vanillaText = MapVanillaCompare.Format(diff.Vanilla);
                ImGui.TextUnformatted(vanillaText);
                GUI.Tooltip(vanillaText);

                // Current
                ImGui.TableNextColumn();
                var currentText = MapVanillaCompare.Format(diff.Current);
                ImGui.TextUnformatted(currentText);
                GUI.Tooltip(currentText);

                // Revert
                ImGui.TableNextColumn();
                if (MapVanillaCompare.CanRevert(diff))
                {
                    if (ImGui.Button($"{LOC.Get("MAP_Vanilla_Compare_Revert")}##vanillaRevert{i}"))
                    {
                        revert = MapVanillaCompare.BuildRevertAction(ent, new[] { diff });
                    }
                    GUI.Tooltip(LOC.Get("MAP_Vanilla_Compare_Revert_TT", diff.Path));
                }
            }

            ImGui.EndTable();
        }

        // After the table, so the list isn't changed while it is drawn
        if (revert != null)
        {
            View.ViewportActionManager.ExecuteAction(revert);

            // The vanilla values now belong to the map, so its vanilla copy is read again
            compare.Invalidate(map);
        }
    }

    public bool DisplayProperty(object propObj, PropertyInfo prop, Type type, MapEntityPropertyFieldMeta meta)
    {
        var propName = prop.Name;

        // Automatic conditions that hide the property

        if (!prop.CanWrite && !prop.PropertyType.IsArray)
        {
            return false;
        }

        // IMsbEntry.Name needs special handling to keep it unique
        if (typeof(IMsbEntry).IsAssignableFrom(type) && prop.Name == "Name")
            return false;

        // Index Properties are hidden by default
        if (meta != null && meta.IndexProperty)
            return false;

        // Fields with no effect for this entry type (the type's own meta marks them)
        if (meta != null && meta.IsHidden)
            return false;

        if (!CFG.Current.MapEditor.MapEditor_Properties_Display_Unknown_Properties)
        {
            // Rough heuristic since all unknown fields start with Unk
            if (propName.StartsWith("unk", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        // Normal filter
        var isMatch = EditorFilters.IsMatch(View.MapPropertyView.MapPropFilter, propName, View.MapPropertyView.ExactMapPropFilter, meta.AltName);
        var isValueMatch = false;

        if (View.MapPropertyView.MapPropFilter.StartsWith("val:"))
            isValueMatch = true;

        if (!isMatch && !isValueMatch)
        {
            return false;
        }
        else if (isValueMatch)
        {
            // TODO: currently doesn't match correctly with array list values
            var valStr = View.MapPropertyView.MapPropFilter.Replace("val:", "");

            var propVal = prop.GetValue(propObj);

            if (propVal != null)
            {
                var value = $"{propVal}";

                if (View.MapPropertyView.ExactMapPropFilter)
                {
                    if (valStr != value)
                        return false;
                }
                else
                {
                    if (!value.Contains(valStr))
                        return false;
                }
            }
        }

        return true;
    }

    private void PropEditorGeneric(
        ViewportSelection selection,
        IEnumerable<Entity> entSelection,
        object obj,
        int classIndex = -1
    )
    {
        var scale = DPI.UIScale();
        Entity firstEnt = entSelection.First();
        Type type = obj.GetType();

        PropertyInfo[] properties = View.MapPropertyCache.GetCachedProperties(type);

        // Properties
        var id = 0;
        foreach (PropertyInfo prop in properties)
        {
            var treeFlags = ImGuiTreeNodeFlags.DefaultOpen;

            // If the property is the probe list for a BTPB entry, don't auto-open them, to prevent lag.
            if (prop.GetCustomAttribute<MsbCollapsedList>() is MsbCollapsedList)
            {
                treeFlags = ImGuiTreeNodeFlags.None;
            }

            var meta = View.Project.Handler.MapData.Meta.GetFieldMeta(prop.Name, type);

            // Field Name
            var fieldName = prop.Name;

            if (CFG.Current.MapEditor.MapEditor_Properties_Enable_Commmunity_Names && !meta.IsEmpty)
            {
                fieldName = meta.AltName;
            }

            // Field Description
            var fieldDescription = "";
            if (!meta.IsEmpty)
            {
                fieldDescription = meta.Wiki;
            }

            // Handle property display (and search filtering)
            if (!DisplayProperty(obj, prop, type, meta))
                continue;

            ImGui.PushID(id);
            ImGui.AlignTextToFramePadding();
            Type typ = prop.PropertyType;

            if (typ.IsArray)
            {
                var a = (Array)prop.GetValue(obj);
                var open = ImGui.TreeNodeEx($@"{fieldName}s", treeFlags);
                ShowFieldHint(obj, prop, fieldDescription);
                ImGui.NextColumn();
                ImGui.NextColumn();
                if (open)
                {
                    for (var i = 0; i < a.Length; i++)
                    {
                        ImGui.PushID(i);
                        Type arrtyp = typ.GetElementType();
                        if (arrtyp.IsClass && arrtyp != typeof(string) && !arrtyp.IsArray)
                        {
                            var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);
                            ShowFieldHint(obj, prop, fieldDescription);
                            ImGui.NextColumn();
                            ImGui.SetNextItemWidth(-1);
                            var o = a.GetValue(i);
                            ImGui.Text(o.GetType().Name);
                            ImGui.NextColumn();
                            if (classOpen)
                            {
                                PropEditorGeneric(selection, entSelection, o, i);
                                ImGui.TreePop();
                            }
                        }
                        else
                        {
                            ImGui.AlignTextToFramePadding();
                            var array = obj as object[];
                            PropGenericFieldRow(selection, entSelection, prop, typ.GetElementType(), a.GetValue(i), $@"{fieldName}[{i}]", i, classIndex);
                        }
                        ImGui.PopID();
                    }
                    ImGui.TreePop();
                }
                ImGui.PopID();
            }
            else if (GetListElementType(typ) is Type arrtyp)
            {
                PropEditorGenericList(selection, entSelection, firstEnt, obj, prop, arrtyp, fieldName, fieldDescription, treeFlags, classIndex);
            }
            else if (typ.IsClass && typ == typeof(MSB.Shape))
            {
                var open = ImGui.TreeNodeEx($"{fieldName}", treeFlags);
                ShowFieldHint(obj, prop, fieldDescription);
                ImGui.NextColumn();
                ImGui.SetNextItemWidth(-1);
                var o = prop.GetValue(obj);
                var shapetype = Enum.Parse<RegionShape>(o.GetType().Name);
                var shap = (int)shapetype;

                if (entSelection.Count() == 1)
                {
                    if (ImGui.Combo("##shapecombo", ref shap, _regionShapes, _regionShapes.Length))
                    {
                        MSB.Shape newshape;
                        switch ((RegionShape)shap)
                        {
                            case RegionShape.Box:
                                newshape = new MSB.Shape.Box();
                                break;
                            case RegionShape.Point:
                                newshape = new MSB.Shape.Point();
                                break;
                            case RegionShape.Cylinder:
                                newshape = new MSB.Shape.Cylinder();
                                break;
                            case RegionShape.Sphere:
                                newshape = new MSB.Shape.Sphere();
                                break;
                            case RegionShape.Composite:
                                newshape = new MSB.Shape.Composite();
                                break;
                            case RegionShape.Rectangle:
                                newshape = new MSB.Shape.Rectangle();
                                break;
                            case RegionShape.Circle:
                                newshape = new MSB.Shape.Circle();
                                break;
                            default:
                                throw new Exception("Invalid shape");
                        }

                        PropChangeAction action = new(firstEnt, prop, obj, newshape);
                        action.SetPostExecutionAction(undo =>
                        {
                            var selected = false;

                            if (firstEnt is MsbEntity msbEnt)
                            {
                                msbEnt.AssignDrawable();
                            }
                            firstEnt.UpdateRenderModel();

                            if (firstEnt.RenderSceneMesh != null)
                            {
                                firstEnt.RenderSceneMesh.RenderSelectionOutline = selected;
                            }
                        });

                        View.ViewportActionManager.ExecuteAction(action);
                    }
                }

                ImGui.NextColumn();
                if (open)
                {
                    PropEditorGeneric(selection, entSelection, o);
                    ImGui.TreePop();
                }

                ImGui.PopID();
            }
            else if (typ == typeof(BTL.LightType))
            {
                if (fieldName == "Name")
                {
                    PropEditorCommunityName(entSelection);
                }

                var open = ImGui.TreeNodeEx($"{fieldName}", treeFlags);
                ShowFieldHint(obj, prop, fieldDescription);
                ImGui.NextColumn();
                ImGui.SetNextItemWidth(-1);
                var o = prop.GetValue(obj);
                var enumTypes = Enum.Parse<LightType>(o.ToString());
                var thisType = (int)enumTypes;
                if (ImGui.Combo("##lightTypecombo", ref thisType, _lightTypes, _lightTypes.Length))
                {
                    BTL.LightType newLight;
                    switch ((LightType)thisType)
                    {
                        case LightType.Directional:
                            newLight = BTL.LightType.Directional;
                            break;
                        case LightType.Point:
                            newLight = BTL.LightType.Point;
                            break;
                        case LightType.Spot:
                            newLight = BTL.LightType.Spot;
                            break;
                        default:
                            throw new Exception("Invalid BTL LightType");
                    }

                    PropChangeAction action = new(firstEnt, prop, obj, newLight);
                    action.SetPostExecutionAction(undo =>
                    {
                        var selected = false;

                        if (firstEnt is MsbEntity msbEnt)
                        {
                            msbEnt.AssignDrawable();
                        }
                        firstEnt.UpdateRenderModel();

                        if (firstEnt.RenderSceneMesh != null)
                        {
                            firstEnt.RenderSceneMesh.RenderSelectionOutline = selected;
                        }
                    });

                    View.ViewportActionManager.ExecuteAction(action);
                }

                ImGui.NextColumn();
                if (open)
                {
                    PropEditorGeneric(selection, entSelection, o);
                    ImGui.TreePop();
                }

                ImGui.PopID();
            }
            else if (typ.IsClass && typ != typeof(string) && !typ.IsArray)
            {
                var o = prop.GetValue(obj);
                if (o != null)
                {
                    var open = ImGui.TreeNodeEx($"{fieldName}", treeFlags);
                    ShowFieldHint(obj, prop, fieldDescription);
                    ImGui.NextColumn();
                    ImGui.SetNextItemWidth(-1);
                    ImGui.Text(o.GetType().Name);
                    ImGui.NextColumn();
                    if (open)
                    {
                        PropEditorGeneric(selection, entSelection, o);
                        ImGui.TreePop();
                    }
                }

                ImGui.PopID();
            }
            else
            {
                PropGenericFieldRow(selection, entSelection, prop, typ, prop.GetValue(obj), $"{fieldName}", -1, classIndex);
                ImGui.PopID();
            }

            id++;
        }
    }

    private void DisplayPropertyViewDecorations(ViewportSelection selection, int refID)
    {
        var entSelection = selection.GetFilteredSelection<Entity>();
        if (entSelection.Count != 1) return;

        var firstEnt = entSelection.FirstOrDefault();
        if (firstEnt.References is null) return;

        if (CFG.Current.MapEditor.MapEditor_Properties_Display_Behavior_Information)
        {
            PropInfo_Region_Connection.Display(View, firstEnt);
            PropInfo_Part_ConnectCollision.Display(View, firstEnt);
            PropInfo_Region_SmallBaseAttach.Display(View, firstEnt);
        }
        if (CFG.Current.MapEditor.MapEditor_Properties_Display_Reference_Information)
        {
            PropInfo_ReferencesTo.Display(View, firstEnt, View.ViewportHandler.ActiveViewport.Viewport, ref selection, ref refID);
            PropInfo_ReferencedBy.Display(View, firstEnt, View.ViewportHandler.ActiveViewport.Viewport, ref selection, ref refID);
            PropInfo_ParamJumps.Display(View, firstEnt, View.ViewportHandler.ActiveViewport.Viewport, ref selection, ref refID);
        }
    }

    public void ShowFieldHint(object obj, PropertyInfo prop, string description)
    {
        var text = description;

        // Property Details
        var propType = prop.ReflectedType;

        if (propType.IsArray)
        {
            var a = (Array)prop.GetValue(obj);

            var str = $"Array Type: {prop.ReflectedType.Name}";
            if (a.Length > 0)
            {
                str += $" (Length: {a.Length})";
            }

            text = $"{text}\n{str}";
        }

        if (propType.IsValueType)
        {
            var str = $"Value Type: {propType.Name}";
            var min = propType.GetField("MinValue")?.GetValue(propType);
            var max = propType.GetField("MaxValue")?.GetValue(propType);
            if (min != null && max != null)
            {
                str += $" (Min {min}, Max {max})";
            }

            text = $"{text}\n{str}";
        }
        else if (propType == typeof(string))
        {
            var a = (Array)prop.GetValue(obj);

            var str = $"String Type: {propType.Name}";
            if (a.Length > 0)
            {
                str += $" (Length: {a.Length})";
            }

            text = $"{text}\n{str}";
        }

        // Final description
        GUI.Tooltip(text);
    }

    private (bool, bool) PropertyRow(MapEntityPropertyFieldMeta meta, Type typ, object oldval, out object newval, PropertyInfo prop, IEnumerable<Entity> entSelection)
    {
        ImGui.SetNextItemWidth(-1);

        newval = null;
        var isChanged = false;
        if (typ == typeof(long))
        {
            var val = (long)oldval;
            var strval = $@"{val}";

            var input = new InputTextHandler(strval);

            if (input.Draw("##value", out string newValue))
            {
                var res = long.TryParse(newValue, out val);
                if (res)
                {
                    newval = val;
                    isChanged = true;
                }
            }
        }
        else if (typ == typeof(int))
        {
            var val = (int)oldval;

            if (meta != null && meta.IsBool)
            {
                bool bVar = false;

                if (val > 0)
                    bVar = true;

                if (ImGui.Checkbox("##value", ref bVar))
                {
                    if (bVar == true)
                        val = 1;
                    else
                        val = 0;

                    newval = val;
                    isChanged = true;
                }
            }
            else
            {
                if (ImGui.InputInt("##value", ref val))
                {
                    newval = val;
                    isChanged = true;
                }
            }
        }
        else if (typ == typeof(uint))
        {
            var val = (uint)oldval;
            var strval = $@"{val}";

            if (meta != null && meta.IsBool)
            {
                bool bVar = false;

                if (val > 0)
                    bVar = true;

                if (ImGui.Checkbox("##value", ref bVar))
                {
                    if (bVar == true)
                        val = 1;
                    else
                        val = 0;

                    newval = val;
                    isChanged = true;
                }
            }
            else
            {
                var input = new InputTextHandler(strval);

                if (input.Draw("##value", out string newValue))
                {
                    var res = uint.TryParse(newValue, out val);
                    if (res)
                    {
                        newval = val;
                        isChanged = true;
                    }
                }
            }
        }
        else if (typ == typeof(short))
        {
            int val = (short)oldval;

            if (meta != null && meta.IsBool)
            {
                bool bVar = false;

                if (val > 0)
                    bVar = true;

                if (ImGui.Checkbox("##value", ref bVar))
                {
                    if (bVar == true)
                        val = 1;
                    else
                        val = 0;

                    newval = (short)val;
                    isChanged = true;
                }
            }
            else
            {
                if (ImGui.InputInt("##value", ref val))
                {
                    newval = (short)val;
                    isChanged = true;
                }
            }
        }
        else if (typ == typeof(ushort))
        {
            var val = (ushort)oldval;
            var strval = $@"{val}";

            if (meta != null && meta.IsBool)
            {
                bool bVar = false;

                if (val > 0)
                    bVar = true;

                if (ImGui.Checkbox("##value", ref bVar))
                {
                    if (bVar == true)
                        val = 1;
                    else
                        val = 0;

                    newval = val;
                    isChanged = true;
                }
            }
            else
            {
                var input = new InputTextHandler(strval);

                if (input.Draw("##value", out string newValue))
                {
                    var res = ushort.TryParse(newValue, out val);
                    if (res)
                    {
                        newval = val;
                        isChanged = true;
                    }
                }
            }
        }
        else if (typ == typeof(sbyte))
        {
            int val = (sbyte)oldval;

            if (meta != null && meta.IsBool)
            {
                bool bVar = false;

                if (val > 0)
                    bVar = true;

                if (ImGui.Checkbox("##value", ref bVar))
                {
                    if (bVar == true)
                        val = 1;
                    else
                        val = 0;

                    newval = (sbyte)val;
                    isChanged = true;
                }
            }
            else
            {
                if (ImGui.InputInt("##value", ref val))
                {
                    newval = (sbyte)val;
                    isChanged = true;
                }
            }
        }
        else if (typ == typeof(byte))
        {
            var val = (byte)oldval;
            var strval = $@"{val}";

            if (meta != null && meta.IsBool)
            {
                bool bVar = false;

                if (val > 0)
                    bVar = true;

                if (ImGui.Checkbox("##value", ref bVar))
                {
                    if (bVar == true)
                        val = 1;
                    else
                        val = 0;

                    newval = val;
                    isChanged = true;
                }
            }
            else
            {
                var input = new InputTextHandler(strval);

                if (input.Draw("##value", out string newValue))
                {
                    var res = byte.TryParse(newValue, out val);
                    if (res)
                    {
                        newval = val;
                        isChanged = true;
                    }
                }
            }
        }
        else if (typ == typeof(bool))
        {
            var val = (bool)oldval;
            if (ImGui.Checkbox("##value", ref val))
            {
                newval = val;
                isChanged = true;
            }
        }
        else if (typ == typeof(float))
        {
            var val = (float)oldval;
            if (ImGui.DragFloat("##value", ref val, 0.1f, float.MinValue, float.MaxValue,
                    Utils.ImGui_InputFloatFormat(val)))
            {
                newval = val;
                isChanged = true;
            }
        }
        else if (typ == typeof(string))
        {
            var val = (string)oldval;
            if (val == null)
            {
                val = "";
            }

            var input = new InputTextHandler(val);

            if (input.Draw("##value", out string newValue))
            {
                newval = newValue;
                isChanged = true;
            }
        }
        else if (typ == typeof(Vector2))
        {
            var val = (Vector2)oldval;
            if (ImGui.DragFloat2("##value", ref val, 0.1f))
            {
                newval = val;
                isChanged = true;
            }
        }
        else if (typ == typeof(Vector3))
        {
            var val = (Vector3)oldval;

            bool showNormalInput = true;

            if (entSelection != null && meta != null && meta.ScaleProperty)
            {
                var ent = entSelection.FirstOrDefault();
                if (ent != null)
                {
                    if (EntityHelper.IsPartEnemy(ent) || EntityHelper.IsPartDummyEnemy(ent))
                    {
                        showNormalInput = false;
                    }
                }
            }

            if (showNormalInput)
            {
                if (ImGui.DragFloat3("##value", ref val, 0.1f))
                {
                    newval = val;
                    isChanged = true;
                }
            }
            else
            {
                ImGui.BeginDisabled();
                if (ImGui.DragFloat3("##value", ref val, 0.1f))
                {
                    newval = val;
                    isChanged = true;
                }
                ImGui.EndDisabled();
            }
        }
        else if (typ.BaseType == typeof(Enum))
        {
            Array enumVals = typ.GetEnumValues();
            var enumNames = typ.GetEnumNames();
            var intVals = new int[enumVals.Length];

            if (typ.GetEnumUnderlyingType() == typeof(byte))
            {
                for (var i = 0; i < enumVals.Length; i++)
                {
                    intVals[i] = (byte)enumVals.GetValue(i);
                }

                if (Utils.EnumEditor(enumVals, enumNames, oldval, out var val, intVals))
                {
                    newval = val;
                    isChanged = true;
                }
            }
            else if (typ.GetEnumUnderlyingType() == typeof(sbyte))
            {
                for (var i = 0; i < enumVals.Length; i++)
                {
                    intVals[i] = (sbyte)enumVals.GetValue(i);
                }

                if (Utils.EnumEditor(enumVals, enumNames, oldval, out var val, intVals))
                {
                    newval = val;
                    isChanged = true;
                }
            }
            else if (typ.GetEnumUnderlyingType() == typeof(int))
            {
                for (var i = 0; i < enumVals.Length; i++)
                {
                    intVals[i] = (int)enumVals.GetValue(i);
                }

                if (Utils.EnumEditor(enumVals, enumNames, oldval, out var val, intVals))
                {
                    newval = val;
                    isChanged = true;
                }
            }
            else if (typ.GetEnumUnderlyingType() == typeof(uint))
            {
                for (var i = 0; i < enumVals.Length; i++)
                {
                    intVals[i] = (int)(uint)enumVals.GetValue(i);
                }

                if (Utils.EnumEditor(enumVals, enumNames, oldval, out var val, intVals))
                {
                    newval = val;
                    isChanged = true;
                }
            }
            else
            {
                ImGui.Text("ImplementMe");
            }
        }
        else if (typ == typeof(Color))
        {
            var att = prop?.GetCustomAttribute<SupportsAlphaAttribute>();
            if (att != null)
            {
                if (att.Supports == false)
                {
                    var color = (Color)oldval;
                    Vector3 val = new(color.R / 255.0f, color.G / 255.0f, color.B / 255.0f);
                    if (ImGui.ColorEdit3("##value", ref val))
                    {
                        Color newColor = Color.FromArgb((int)(val.X * 255.0f), (int)(val.Y * 255.0f),
                            (int)(val.Z * 255.0f));
                        newval = newColor;
                        isChanged = true;
                    }
                }
                else
                {
                    var color = (Color)oldval;
                    Vector4 val = new(color.R / 255.0f, color.G / 255.0f, color.B / 255.0f, color.A / 255.0f);

                    var flags = ImGuiColorEditFlags.AlphaOpaque;

                    if (ImGui.ColorEdit4("##value", ref val, flags))
                    {
                        Color newColor = Color.FromArgb((int)(val.W * 255.0f), (int)(val.X * 255.0f),
                            (int)(val.Y * 255.0f), (int)(val.Z * 255.0f));
                        newval = newColor;
                        isChanged = true;
                    }
                }
            }
            else
            {
                // SoulsFormats does not define if alpha should be exposed. Expose alpha by default.
                //Smithbox.Log(this,
                //    $"Color property in \"{prop.DeclaringType}\" does not declare if it supports Alpha. Alpha will be exposed by default",
                //    LogLevel.Warning, LogPriority.Low);

                var color = (Color)oldval;
                Vector4 val = new(color.R / 255.0f, color.G / 255.0f, color.B / 255.0f, color.A / 255.0f);

                var flags = ImGuiColorEditFlags.AlphaOpaque;

                if (ImGui.ColorEdit4("##value", ref val, flags))
                {
                    Color newColor = Color.FromArgb((int)(val.W * 255.0f), (int)(val.X * 255.0f),
                        (int)(val.Y * 255.0f), (int)(val.Z * 255.0f));
                    newval = newColor;
                    isChanged = true;
                }
            }
        }
        else
        {
            ImGui.Text("ImplementMe");
        }

        var isDeactivatedAfterEdit = ImGui.IsItemDeactivatedAfterEdit() || !ImGui.IsAnyItemActive();

        return (isChanged, isDeactivatedAfterEdit);
    }

    private void UpdateProperty(string visualName, object prop, Entity selection, MapEntityPropertyFieldMeta meta, object obj, object oldval, object newval,
        bool changed, bool committed, int arrayindex = -1)
    {
        if (changed)
        {
            ChangeProperty(prop, selection, meta, obj, oldval, newval, ref committed, arrayindex);
        }

        if (committed)
        {
            CommitProperty(meta, selection, oldval, newval, false);
        }
    }

    private void ChangeProperty(object prop, Entity selection, MapEntityPropertyFieldMeta meta, object obj, object oldval, object newval,
        ref bool committed, int arrayindex = -1)
    {
        if (prop == _changingProperty && _lastUncommittedAction != null &&
            View.ViewportActionManager.PeekUndoAction() == _lastUncommittedAction)
        {
            View.ViewportActionManager.UndoAction();
        }
        else
        {
            _lastUncommittedAction = null;
        }

        if (_changingObject != null && selection != null && selection.WrappedObject != _changingObject)
        {
            committed = true;
        }
        else
        {
            PropChangeAction action;
            if (arrayindex != -1)
            {
                action = new PropChangeAction(selection, (PropertyInfo)prop, arrayindex, obj, newval);
            }
            else
            {
                action = new PropChangeAction(selection, (PropertyInfo)prop, obj, newval);
            }

            View.ViewportActionManager.ExecuteAction(action);

            _lastUncommittedAction = action;
            _changingProperty = prop;
            _changingObject = selection != null ? selection.WrappedObject : obj;
        }
    }

    private void CommitProperty(MapEntityPropertyFieldMeta meta, Entity selection, object oldval, object newval, bool destroyRenderModel)
    {
        if (selection != null)
        {
            // Invalidate name cache
            selection.Name = null;

            if (meta != null && meta.EntityIdentifierProperty)
            {
                View.EntityIdentifierTool.UpdateEntityCache(selection, oldval, newval);
            }

            selection.BuildReferenceMap();
        }
        // Undo and redo the last action with a rendering update
        //if (_lastUncommittedAction != null && View.ViewportActionManager.PeekUndoAction() == _lastUncommittedAction)
        //{
        //    if (_lastUncommittedAction is PropertiesChangedAction a)
        //    {
        //        // Kinda a hack to prevent a jumping glitch
        //        a.SetPostExecutionAction(null);
        //        View.ViewportActionManager.UndoAction();
        //        if (selection != null)
        //        {
        //            a.SetPostExecutionAction(undo =>
        //            {
        //                if (destroyRenderModel)
        //                {
        //                    if (selection.RenderSceneMesh != null)
        //                    {
        //                        selection.RenderSceneMesh = null;
        //                    }
        //                }

        //                selection.UpdateRenderModel();
        //            });
        //        }

        //        View.ViewportActionManager.ExecuteAction(a);
        //    }
        //}

        _lastUncommittedAction = null;
        _changingProperty = null;
        _changingObject = null;
    }


    /// <summary>
    ///     Handles changing a property's value for any number of entities.
    /// </summary>
    /// <param name="arrayindex">Index of the targeted value in an array of values.</param>
    /// <param name="classIndex">Index of the targeted class in an array of classes.</param>
    private void UpdateProperty(string visualName, object prop,
     IEnumerable<Entity> selection,
     MapEntityPropertyFieldMeta meta,
     object oldval,
     object newval,

        bool changed,
         bool committed,
         int arrayindex,
         int classIndex)
    {
        foreach (var ent in selection)
        {
            if (changed)
            {
                ent.BuildReferenceMap();

                if (meta.EntityIdentifierProperty)
                {
                    View.EntityIdentifierTool.UpdateEntityCache(ent, oldval, newval);
                }
            }
        }

        if (changed)
        {
           ChangePropertyMultiple(prop, selection, meta, oldval, newval, ref committed, arrayindex, classIndex);
            foreach (var ent in selection)
            {
                ent.BuildReferenceMap();
            }
        }

        if (committed)
        {
            if (_lastUncommittedAction != null && View.ViewportActionManager.PeekUndoAction() == _lastUncommittedAction)
            {
                if (_lastUncommittedAction is PropMultChangeAction a)
                {
                    View.ViewportActionManager.UndoAction();
                    View.ViewportActionManager.ExecuteAction(a);
                }

                _lastUncommittedAction = null;
                _changingProperty = null;
                _changingObject = null;
            }
        }
    }

    /// <summary>
    ///     Change a property's value for any number of entities.
    /// </summary>
    /// <param name="arrayindex">Index of the targeted value in an array of values.</param>
    /// <param name="classIndex">Index of the targeted class in an array of classes.</param>
    private void ChangePropertyMultiple(object prop, IEnumerable<Entity> ents, MapEntityPropertyFieldMeta meta, object oldval, object newval, ref bool committed,
        int arrayindex = -1, int classIndex = -1)
    {
        if (prop == _changingProperty && _lastUncommittedAction != null &&
            View.ViewportActionManager.PeekUndoAction() == _lastUncommittedAction)
        {
            View.ViewportActionManager.UndoAction();
        }
        else
        {
            _lastUncommittedAction = null;
        }

        var set = ents.ToHashSet();
        PropMultChangeAction action;
        foreach (Entity selection in ents)
        {
            if (selection != null && _changingObject != null && !set.SetEquals((HashSet<Entity>)_changingObject))
            {
                committed = true;
                return;
            }
        }

        action = new PropMultChangeAction(View, (PropertyInfo)prop, set, newval, arrayindex, classIndex);
        View.ViewportActionManager.ExecuteAction(action);

        _lastUncommittedAction = action;
        _changingProperty = prop;
        _changingObject = set;
    }

    /// <summary>
    /// The element type of a list, or null if the type isn't one. Lists such as the NVA sections derive from
    /// List through a base of their own, so the whole hierarchy is checked
    /// </summary>
    private static Type GetListElementType(Type type)
    {
        for (Type t = type; t != null; t = t.BaseType)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == typeof(List<>))
                return t.GetGenericArguments()[0];
        }

        return null;
    }

    // Lists longer than this, e.g. the face data of an NVA, start closed and are drawn a page at a time,
    // as drawing every entry each frame would stall the editor
    private const int ListPageSize = 100;

    private readonly ConditionalWeakTable<IList, StrongBox<int>> _listPages = new();

    private void PropEditorGenericList(
        ViewportSelection selection,
        IEnumerable<Entity> entSelection,
        Entity firstEnt,
        object obj,
        PropertyInfo prop,
        Type elementType,
        string fieldName,
        string fieldDescription,
        ImGuiTreeNodeFlags treeFlags,
        int classIndex
    )
    {
        var list = (IList)prop.GetValue(obj);

        var isPaged = list != null && list.Count > ListPageSize;

        if (isPaged)
        {
            treeFlags &= ~ImGuiTreeNodeFlags.DefaultOpen;
        }

        var open = ImGui.TreeNodeEx($@"{fieldName}", treeFlags);
        ShowFieldHint(obj, prop, fieldDescription);
        ImGui.NextColumn();

        if (list != null)
        {
            ImGui.AlignTextToFramePadding();
            if (ImGui.Button($"{LOC.Get("EDITOR_PropEdit_Add_List_Entry")}##addListEntry"))
            {
                var newEntry = PropFinderUtil.CreateDefaultListElement(elementType);
                var action = new AddListEntryAction(firstEnt, prop, obj, newEntry, list.Count);
                View.ViewportActionManager.ExecuteAction(action);
            }
            GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Add_List_Entry_TT"));

            if (isPaged)
            {
                ImGui.SameLine();
                ImGui.Text($"{list.Count} entries");
            }
        }
        ImGui.NextColumn();

        if (open)
        {
            if (list != null)
            {
                var removeIndex = -1;

                var start = 0;
                var end = list.Count;

                if (isPaged)
                {
                    var page = _listPages.GetOrCreateValue(list);
                    var pageCount = (list.Count + ListPageSize - 1) / ListPageSize;

                    // Entries can be removed while a later page is shown
                    page.Value = Math.Clamp(page.Value, 0, pageCount - 1);

                    start = page.Value * ListPageSize;
                    end = Math.Min(start + ListPageSize, list.Count);

                    ImGui.AlignTextToFramePadding();
                    ImGui.Text($"Entries {start}-{end - 1}");
                    ImGui.NextColumn();

                    var shownPage = page.Value + 1;
                    ImGui.SetNextItemWidth(-1);
                    if (ImGui.InputInt($"##listPage", ref shownPage))
                    {
                        page.Value = Math.Clamp(shownPage - 1, 0, pageCount - 1);
                    }
                    GUI.Tooltip($"Page of {pageCount}");
                    ImGui.NextColumn();

                    // The entries of a long list would all open with the list
                    treeFlags &= ~ImGuiTreeNodeFlags.DefaultOpen;
                }

                for (var i = start; i < end; i++)
                {
                    ImGui.PushID(i);
                    var idx = i;
                    var elem = list[i];
                    void OnRemove() => removeIndex = idx;

                    if (elementType.IsClass && elementType != typeof(string) && !elementType.IsArray)
                    {
                        var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);
                        ShowFieldHint(obj, prop, fieldDescription);
                        ImGui.NextColumn();
                        ImGui.SetNextItemWidth(-1);
                        ImGui.Text(elem?.GetType().Name ?? "null");

                        ImGui.SameLine();
                        ImGui.AlignTextToFramePadding();
                        if (ImGui.Button($"{LOC.Get("EDITOR_PropEdit_Remove_List_Entry")}##removeListEntry"))
                        {
                            OnRemove();
                        }
                        GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));

                        ImGui.NextColumn();
                        if (classOpen)
                        {
                            if (elem != null)
                                PropEditorGeneric(selection, entSelection, elem, idx);

                            ImGui.TreePop();
                        }
                    }
                    else
                    {
                        PropGenericFieldRow(selection, entSelection, prop, elementType, elem, $@"{fieldName}[{i}]", i, classIndex, OnRemove);
                    }

                    ImGui.PopID();
                }

                if (removeIndex != -1)
                {
                    var action = new RemoveListEntryAction(firstEnt, prop, obj, removeIndex);
                    View.ViewportActionManager.ExecuteAction(action);
                }
            }

            ImGui.TreePop();
        }

        ImGui.PopID();
    }

    internal enum RegionShape
    {
        Point,
        Sphere,
        Cylinder,
        Box,
        Composite,
        Rectangle,
        Circle
    }

    internal enum LightType
    {
        Spot,
        Directional,
        Point
    }
}
