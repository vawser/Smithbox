using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Editors.HavokEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.Viewport;
using StudioCore.Utilities;
using System.Collections;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace StudioCore.Editors.ModelEditor;

public class ModelPropertyView
{
    public ModelEditorView View;
    public ProjectEntry Project;

    // Material and node indices are picked by name
    private readonly ModelReferencePicker _referencePicker;

    public ModelPropertyView(ModelEditorView view, ProjectEntry project)
    {
        View = view;
        Project = project;

        _referencePicker = new ModelReferencePicker(view);
    }

    private object _changingObject;
    private object _changingPropery;

    private ViewportAction _lastUncommittedAction;
    public PropertyInfo RequestedSearchProperty = null;

    public bool Focus = false;

    private string PropertyListFilter = "";
    private bool ExactPropertyListFilter = false;

    // Set while drawing objects the editor doesn't save (collision), so their values are shown but can't be changed
    private bool _readOnly = false;

    // Lists longer than this are shown a page at a time: meshes hold thousands of vertices and indices
    private const int PageSize = 100;
    // Weak, so the page of a list doesn't keep an unloaded model alive
    private readonly ConditionalWeakTable<object, StrongBox<int>> _listPages = new();

    public void Display()
    {
        DisplayHeader();
        DisplayPropertyEditor();
    }

    public void DisplayHeader()
    {
        GUI.DisplayHeader("headerSection_ModelEditor");

        ModelPropertyGearMenu();
        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("propSearch_ModelEditor", ref PropertyListFilter, ref ExactPropertyListFilter);

        // Explains the value search, which can't be found otherwise
        ImGui.SameLine();
        SearchHintMenu();

        ImGui.SameLine();

        ModelPropertyQuickActions();

        GUI.EndHeader();
    }

    private void SearchHintMenu()
    {
        if (ImGui.Button($"{Icons.QuestionCircle}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("searchHintMenu");
        }

        if (ImGui.BeginPopupContextItem($@"searchHintMenu"))
        {
            ImGui.Text(LOC.Get("MODEL_Properties_Search_Hint_TT"));

            ImGui.EndPopup();
        }
    }

    private void ModelPropertyGearMenu()
    {
        if (ImGui.Button($"{Icons.Cogs}", DPI.IconButtonSize))
        {
            ImGui.OpenPopup("modelPropertyGearMenu");
        }

        if (ImGui.BeginPopupContextItem($@"modelPropertyGearMenu"))
        {
            // Name Display
            if (ImGui.BeginMenu($"{LOC.Get("MODEL_Properties_List_Name_Display_Menu")}##propertiesListMenu"))
            {
                var internalNaming = CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Commmunity_Names == false;
                var communityNaming = CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Commmunity_Names == true;

                // Internal
                ImGui.Checkbox($"{LOC.Get("MODEL_Properties_Name_Display_Internal")}##internalToggle", ref internalNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Commmunity_Names = false;
                }
                GUI.Tooltip(LOC.Get("MODEL_Properties_Name_Display_Internal_TT"));

                // Community
                ImGui.Checkbox($"{LOC.Get("MODEL_Properties_Name_Display_Community")}##communityToggle", ref communityNaming);
                if (ImGui.IsItemDeactivatedAfterEdit())
                {
                    CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Commmunity_Names = true;
                }
                GUI.Tooltip(LOC.Get("MODEL_Properties_Name_Display_Community_TT"));

                ImGui.EndMenu();
            }

            // Properties List
            if (ImGui.BeginMenu($"{LOC.Get("MODEL_Properties_List_Menu")}##propertiesListMenu"))
            {
                // Type Column
                ImGui.Checkbox($"{LOC.Get("MODEL_Properties_Toggle_Type_Col")}##typeColToggle", ref CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column);
                GUI.Tooltip(LOC.Get("MODEL_Properties_Toggle_Type_Col_TT"));

                // Mesh Data
                ImGui.Checkbox($"{LOC.Get("MODEL_PropertyView_Mesh_Data_Toggle")}##meshDataToggle", ref CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Mesh_Fields);
                GUI.Tooltip(LOC.Get("MODEL_PropertyView_Mesh_Data_Toggle_TT"));

                // Auto Open Tree
                ImGui.Checkbox($"{LOC.Get("MODEL_PropertyView_TreeState_Open")}##treeNodeOpenToggle", ref CFG.Current.ModelEditor.ModelEditor_Properties_Auto_Open_Tree);
                GUI.Tooltip(LOC.Get("MODEL_PropertyView_TreeState_Open_TT"));

                ImGui.EndMenu();
            }

            ImGui.EndPopup();
        }
    }

    private void ModelPropertyQuickActions()
    {

    }

    public void DisplayPropertyEditor()
    {
        if (View.Selection.SelectedModelWrapper == null)
        {
            ImGui.BeginChild("propertyEditorSection", ImGuiChildFlags.Borders);

            GUI.WrappedText(LOC.Get("MODEL_Properties_No_Selection"));

            ImGui.EndChild();

            return;
        }

        if (View.Selection.SelectedModelWrapper.Container == null)
        {
            ImGui.BeginChild("propertyEditorSection", ImGuiChildFlags.Borders);

            GUI.WrappedText(LOC.Get("MODEL_Properties_No_Selection"));

            ImGui.EndChild();

            return;
        }

        HashSet<Entity> entSelection = View.ViewportSelection.GetFilteredSelection<Entity>();

        ImGui.BeginChild("propertyEditorSection", ImGuiChildFlags.Borders);

        if (entSelection.Count > 1)
        {
            Entity firstEnt = entSelection.First();

            ImGui.TextColored(new Vector4(0.5f, 1.0f, 0.0f, 1.0f), LOC.Get("MODEL_Properties_Multi_Edit"));

            ImGui.Separator();
            ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_MultipleInput_Background);
            ImGui.BeginChild("Model_EditingMultipleObjsChild");

            PropertyTreeHeader(View.ViewportSelection);

            ImGui.PopStyleColor();
            ImGui.EndChild();
        }
        else if (entSelection.Any())
        {
            Entity firstEnt = entSelection.First();

            // Only the child begun above is ended here: the window and its colours belong to the caller
            if (firstEnt.WrappedObject == null)
            {
                ImGui.Text(LOC.Get("MODEL_Properties_Select_to_Edit"));
                ImGui.EndChild();
                return;
            }

            PropertyTreeHeader(View.ViewportSelection);
        }
        else
        {
            ImGui.Text(LOC.Get("MODEL_Properties_No_Selection"));
        }

        ImGui.EndChild();
    }

    /// <summary>
    /// Says which space the EDGE file's points are in. Map EDGEs are in the space of the collision with the same ID,
    /// which the MSB places relative to the map piece; the user picks the map piece part when there are several.
    /// </summary>
    private void DisplayEdgeSpace()
    {
        var wrapper = View.Selection.SelectedModelWrapper;
        var container = wrapper?.Container;

        if (wrapper == null || container == null)
            return;

        if (!wrapper.EdgeInCollisionSpace)
        {
            GUI.WrappedText(LOC.Get("MODEL_Properties_Edge_Model_Space"));
            ImGui.Separator();
            return;
        }

        GUI.WrappedText(LOC.Get("MODEL_Properties_Edge_Collision_Space", wrapper.EdgeCollisionModelName));
        GUI.WrappedText(LOC.Get("MODEL_Properties_Edge_Read_Only"));

        var placements = wrapper.EdgePlacements;

        if (placements == null || placements.Count == 0)
        {
            GUI.WrappedText(LOC.Get("MODEL_Properties_Edge_No_Placement", wrapper.EdgeCollisionModelName));
        }
        else
        {
            var current = Math.Clamp(wrapper.EdgePlacementIndex, 0, placements.Count - 1);
            string Label(EdgePlacement p) => $"{p.MapPiecePartName} / {p.CollisionPartName}";

            ImGui.AlignTextToFramePadding();
            ImGui.Text(LOC.Get("MODEL_Properties_Edge_Placed_By"));
            ImGui.SameLine();
            ImGui.SetNextItemWidth(-1);

            if (ImGui.BeginCombo("##edgePlacement", Label(placements[current])))
            {
                for (var i = 0; i < placements.Count; i++)
                {
                    if (ImGui.Selectable(Label(placements[i]), i == current))
                    {
                        container.SetEdgePlacement(wrapper, i);
                    }
                }

                ImGui.EndCombo();
            }
            GUI.Tooltip(LOC.Get("MODEL_Properties_Edge_Placed_By_TT"));
        }

        ImGui.Separator();
    }

    private void PropertyTreeHeader(ViewportSelection selection, int classIndex = -1)
    {
        var entities = selection.GetFilteredSelection<ModelEntity>();
        var types = entities.Select(t => t.WrappedObject.GetType()).Distinct();
        var first = entities.First();
        var type = types.First();

        // Only objects of one type can be edited together
        if (types.Count() > 1)
        {
            GUI.WrappedText(LOC.Get("MODEL_Properties_Mixed_Types",
                string.Join(", ", types.Select(t => t.Name))));
            return;
        }

        var objType = first.WrappedObject.GetType();

        var metaType = "FLVER";
        if(first.WrappedObject is CLM2)
        {
            metaType = "CLM2";
        }
        else if (first.WrappedObject is HKXPWV)
        {
            metaType = "HKXPWV";
        }
        else if (first.WrappedObject is EDGE)
        {
            metaType = "EDGE";
        }
        else if (first.WrappedObject is GRASS)
        {
            metaType = "GRASS";
        }
        else if (first.WrappedObject is ACB)
        {
            metaType = "ACB";
        }

        var meta = ModelMetaHelper.GetMeta(Project, type, metaType);

        // Collision has no write path in the Model Editor, so an edit to it would be lost on save
        _readOnly = first.Type is ModelEntityType.HKX;

        // Map EDGE files belong to a collision and are edited in the Map Editor's EDGE tool; they aren't saved here
        if (first.WrappedObject is EDGE && View.Selection.SelectedModelWrapper is { EdgeInCollisionSpace: true })
        {
            _readOnly = true;
        }

        if (_readOnly && first.Type is ModelEntityType.HKX)
        {
            GUI.WrappedText(LOC.Get("MODEL_Properties_Collision_Read_Only"));
            ImGui.Separator();
        }

        if (first.WrappedObject is EDGE)
        {
            DisplayEdgeSpace();
        }

        var columnCount = 2;
        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
        {
            columnCount = 3;
        }

        ImGui.Columns(columnCount);

        ImGui.AlignTextToFramePadding();
        ImGui.Text(LOC.Get("MODEL_Properties_Col_Object_Type"));

        ImGui.NextColumn();

        ImGui.AlignTextToFramePadding();
        ImGui.Text(type.Name);

        ImGui.NextColumn();

        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
        {
            ImGui.NextColumn();
        }

        PropEditorGeneric(meta, metaType, selection, entities, entities.First().WrappedObject, classIndex);

        ImGui.Columns(1);

        if (entities.Count() == 1 && first.WrappedObject is IFlverMaterial material)
        {
            ModelPropertyDecorators.MaterialPreview(View, material.MTD);
        }
    }

    private void PropEditorGeneric(
        ModelClass classMeta,
        string metaType,
        ViewportSelection selection,
        IEnumerable<Entity> entSelection,
        object obj,
        int classIndex = -1
    )
    {
        if (obj == null)
            return;

        var scale = DPI.UIScale();
        Entity firstEnt = entSelection.First();
        Type type = obj.GetType();

        PropertyInfo[] properties = View.ModelPropertyCache.GetCachedProperties(type)
            .Where(p => p.GetIndexParameters().Length == 0)
            .ToArray();

        // Properties
        var id = 0;
        foreach (PropertyInfo prop in properties)
        {
            classMeta = ModelMetaHelper.GetMeta(Project, type, metaType);

            var treeFlags = ImGuiTreeNodeFlags.None;

            if (CFG.Current.ModelEditor.ModelEditor_Properties_Auto_Open_Tree)
            {
                treeFlags = ImGuiTreeNodeFlags.DefaultOpen;
            }

            // Field Name
            var fieldName = prop.Name;
            var fieldDescription = "";
            var isMeshData = false;

            if (classMeta != null)
            {
                if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Commmunity_Names)
                {
                    fieldName = ModelMetaHelper.GetFieldName(classMeta, prop.Name);
                }

                fieldDescription = $"{ModelMetaHelper.GetFieldDescription(classMeta, prop.Name)}";

                isMeshData = ModelMetaHelper.GetMeshDataBool(classMeta, prop.Name);
            }

            // Hidden mesh data is skipped whole, lists included: the vertex and face lists are lists of objects,
            // which the per-value check below never reaches
            if (isMeshData && !CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Mesh_Fields)
            {
                id++;
                continue;
            }

            ImGui.PushID(id);
            ImGui.AlignTextToFramePadding();

            Type typ = prop.PropertyType;

            if (typ.IsArray)
            {
                var a = (Array)prop.GetValue(obj);
                var open = ImGui.TreeNodeEx($@"{fieldName}s", GetListTreeFlags(treeFlags, a?.Length ?? 0));
                GUI.Tooltip(fieldDescription);
                ImGui.NextColumn();
                ImGui.NextColumn();
                if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
                {
                    PropContextRowOpener("arrayTypeCol");

                    ImGui.Text(typ.FullName);

                    DisplayContextMenu(fieldName, fieldDescription, prop);

                    ImGui.NextColumn();
                }

                if (open)
                {
                    var (start, end) = a != null ? DisplayPager(a, a.Length) : (0, 0);

                    for (var i = start; i < end; i++)
                    {
                        ImGui.PushID(i);
                        Type arrtyp = typ.GetElementType();
                        if (arrtyp.IsClass && arrtyp != typeof(string) && !arrtyp.IsArray)
                        {
                            var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);
                            GUI.Tooltip(fieldDescription);
                            ImGui.NextColumn();
                            ImGui.SetNextItemWidth(-1);
                            var o = a.GetValue(i);
                            ImGui.Text("");
                            ImGui.NextColumn();

                            if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
                            {
                                PropContextRowOpener("arrayTypeEntryCol");

                                ImGui.Text(arrtyp.FullName);

                                DisplayContextMenu(fieldName, fieldDescription, prop);

                                ImGui.NextColumn();
                            }

                            if (classOpen)
                            {
                                PropEditorGeneric(classMeta, metaType, selection, entSelection, o, i);
                                ImGui.TreePop();
                            }
                        }
                        else
                        {
                            ImGui.AlignTextToFramePadding();
                            var array = obj as object[];

                            // Handle property display (and search filtering)
                            if (DisplayProperty(classMeta, obj, prop, type, isMeshData))
                            {
                                PropGenericFieldRow(classMeta, selection, entSelection, prop, typ.GetElementType(), a.GetValue(i), $@"{fieldName}[{i}]", fieldDescription, i, classIndex, owner: obj);
                            }
                        }

                        ImGui.PopID();
                    }

                    ImGui.TreePop();
                }

                ImGui.PopID();
            }
            else if (typ.IsGenericType && typ.GetGenericTypeDefinition() == typeof(List<>))
            {
                Type arrtyp = typ.GetGenericArguments()[0];
                PropEditorGenericList(classMeta, metaType, selection, entSelection, firstEnt, obj, prop, arrtyp, fieldName, fieldDescription, isMeshData, treeFlags, classIndex);
            }
            else if (typ.BaseType != null && typ.BaseType.IsGenericType
                && typ.BaseType.GetGenericTypeDefinition() == typeof(List<>))
            {
                Type arrtyp = typ.BaseType.GetGenericArguments()[0];
                PropEditorGenericList(classMeta, metaType, selection, entSelection, firstEnt, obj, prop, arrtyp, fieldName, fieldDescription, isMeshData, treeFlags, classIndex);
            }
            else if (typ.IsClass && typ != typeof(string) && !typ.IsArray)
            {
                var o = prop.GetValue(obj);
                if (o != null)
                {
                    var open = ImGui.TreeNodeEx($"{fieldName}", treeFlags);
                    GUI.Tooltip(fieldDescription);
                    ImGui.NextColumn();
                    ImGui.SetNextItemWidth(-1);
                    ImGui.Text("");
                    ImGui.NextColumn();
                    if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
                    {
                        PropContextRowOpener("classTypeCol");

                        ImGui.Text(typ.FullName);

                        DisplayContextMenu(fieldName, fieldDescription, prop);

                        ImGui.NextColumn();
                    }

                    if (open)
                    {
                        PropEditorGeneric(classMeta, metaType, selection, entSelection, o);
                        ImGui.TreePop();
                    }
                }

                ImGui.PopID();
            }
            else
            {
                // Handle property display (and search filtering)
                if (DisplayProperty(classMeta, obj, prop, type, isMeshData))
                {
                    PropGenericFieldRow(classMeta, selection, entSelection, prop, typ, prop.GetValue(obj), $"{fieldName}", fieldDescription, -1, classIndex, owner: obj);
                }

                ImGui.PopID();
            }

            id++;
        }
    }

    private void PropGenericFieldRow(
        ModelClass classMeta,
        ViewportSelection selection,
        IEnumerable<Entity> entSelection,
        PropertyInfo prop,
        Type type,
        object obj,
        string name,
        string description,
        int arrayIndex = -1,
        int classIndex = -1,
        Action onRemove = null,
        object owner = null
    )
    {
        PropContextRowOpener("nameCol");

        ImGui.Text(name);

        // A property without a public setter (an ACB asset's Type) is shown, not edited: setting it would throw
        var rowReadOnly = _readOnly || (arrayIndex < 0 && prop != null && prop.SetMethod is not { IsPublic: true });

        // Remove-from-list button (only passed in by list entries)
        if (onRemove != null && !_readOnly)
        {
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            if (RemoveListEntryButton())
            {
                onRemove();
            }
            GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));
        }

        GUI.Tooltip(description);

        ImGui.NextColumn();
        ImGui.SetNextItemWidth(-1);

        var oldval = obj;
        object newval;

        // Property Editor UI
        bool changed;
        bool committed;

        var isPicker = ModelReferencePicker.IsPickerField(prop, type, out _);

        if (isPicker)
        {
            // A pick is a whole edit: it is changed and committed at once
            changed = _referencePicker.Draw(prop, type, oldval, owner, rowReadOnly, out newval);
            committed = changed;
        }
        else
        {
            ImGui.BeginDisabled(rowReadOnly);

            (bool, bool) propEditResults = PropertyRow(type, oldval, out newval, prop, entSelection);

            ImGui.EndDisabled();

            changed = propEditResults.Item1;
            committed = propEditResults.Item2;
        }

        DisplayContextMenu(name, description, prop);

        if (ImGui.IsItemActive() && !ImGui.IsWindowFocused())
        {
            ImGui.SetItemDefaultFocus();
        }

        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
        {
            ImGui.NextColumn();

            // The type of the value itself: for list and array entries, that of the element
            if (type != null)
            {
                PropContextRowOpener("typecol");

                ImGui.Text(type.FullName);
            }
        }

        // The reference rows each add a row of their own beneath the value, so they come after the type column
        if (ModelPropertyDecorators.ParamRefRow(View, classMeta, prop, oldval, ref newval))
        {
            changed = true;
            committed = true;
        }

        // A picker shows the name and has its own Go To, so the reference rows would only repeat it
        if (!isPicker)
        {
            ModelPropertyDecorators.DummyRefRow(View, classMeta, prop, oldval, ref newval);
            ModelPropertyDecorators.NodeRefRow(View, classMeta, prop, oldval, ref newval);
            ModelPropertyDecorators.MaterialRefRow(View, classMeta, prop, oldval, ref newval);
        }

        if (!rowReadOnly)
        {
            UpdateProperty(prop, entSelection, oldval, newval, changed, committed, arrayIndex, classIndex, owner);
        }

        ImGui.NextColumn();
    }
    private void PropGenericFieldRowDirect(
        IList list,
        Type type,
        int index,
        string name,
        string description,
        Entity firstEnt,
        Action onRemove
    )
    {
        ImGui.Text(name);

        if (onRemove != null && !_readOnly)
        {
            ImGui.SameLine();
            ImGui.AlignTextToFramePadding();
            if (RemoveListEntryButton())
            {
                onRemove();
            }
            GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));
        }

        GUI.Tooltip(description);

        ImGui.NextColumn();
        ImGui.SetNextItemWidth(-1);

        var oldval = list[index];
        object newval;

        ImGui.BeginDisabled(_readOnly);

        (bool, bool) propEditResults = PropertyRow(type, oldval, out newval, null, new[] { firstEnt });

        ImGui.EndDisabled();

        var changed = propEditResults.Item1;
        var committed = propEditResults.Item2;

        if (ImGui.IsItemActive() && !ImGui.IsWindowFocused())
        {
            ImGui.SetItemDefaultFocus();
        }

        if (!_readOnly)
        {
            UpdatePropertyDirect(firstEnt, list, index, oldval, newval, changed, committed);
        }

        // Keeps the row the same width as the others
        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
        {
            ImGui.NextColumn();

            if (type != null)
            {
                ImGui.Text(type.FullName);
            }
        }

        ImGui.NextColumn();
    }

    private bool RemoveListEntryButton()
    {
        ImGui.BeginDisabled(_readOnly);

        var clicked = ImGui.Button($"{LOC.Get("EDITOR_PropEdit_Remove_List_Entry")}##removeListEntry");

        ImGui.EndDisabled();

        return clicked && !_readOnly;
    }

    /// <summary>
    /// Long lists don't open by themselves, as every entry would be drawn
    /// </summary>
    private static ImGuiTreeNodeFlags GetListTreeFlags(ImGuiTreeNodeFlags treeFlags, int count)
    {
        return count > PageSize ? treeFlags & ~ImGuiTreeNodeFlags.DefaultOpen : treeFlags;
    }

    /// <summary>
    /// For a list longer than a page, draws a row to step between pages, and returns the entries of the current page.
    /// Shorter lists are shown whole.
    /// </summary>
    private (int Start, int End) DisplayPager(object list, int count)
    {
        if (count <= PageSize)
            return (0, count);

        var pageCount = (count + PageSize - 1) / PageSize;

        var pageBox = _listPages.GetValue(list, _ => new StrongBox<int>(0));
        var page = Math.Clamp(pageBox.Value, 0, pageCount - 1);

        ImGui.AlignTextToFramePadding();

        if (ImGui.ArrowButton("##listPagePrevious", ImGuiDir.Left) && page > 0)
        {
            page--;
        }

        ImGui.SameLine();

        if (ImGui.ArrowButton("##listPageNext", ImGuiDir.Right) && page < pageCount - 1)
        {
            page++;
        }

        pageBox.Value = page;

        var start = page * PageSize;
        var end = Math.Min(start + PageSize, count);

        ImGui.SameLine();
        ImGui.AlignTextToFramePadding();
        ImGui.Text(LOC.Get("MODEL_Properties_Page", start + 1, end, count));
        GUI.Tooltip(LOC.Get("MODEL_Properties_Page_TT"));

        // The rest of the row
        ImGui.NextColumn();
        ImGui.NextColumn();

        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
        {
            ImGui.NextColumn();
        }

        return (start, end);
    }

    public bool DisplayProperty(ModelClass classMeta, object propObj, PropertyInfo prop, Type type, bool isMeshData)
    {
        var propName = prop.Name;

        if(!CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Mesh_Fields)
        {
            if (isMeshData)
                return false;
        }

        // Normal filter
        var isMatch = EditorFilters.IsMatch(PropertyListFilter, propName, ExactPropertyListFilter);
        var isValueMatch = false;

        if (PropertyListFilter.StartsWith("val:"))
            isValueMatch = true;

        if (!isMatch && !isValueMatch)
        {
            return false;
        }
        else if (isValueMatch)
        {
            // TODO: currently doesn't match correctly with array list values
            var valStr = PropertyListFilter.Replace("val:", "");

            var propVal = prop.GetValue(propObj);

            if (propVal != null)
            {
                var value = $"{propVal}";

                if (ExactPropertyListFilter)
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

    private static readonly Dictionary<Type, List<Type>> ConcreteListElementTypes = new();

    /// <summary>
    /// The types an entry of a list of an abstract class can be made as: those deriving from it in its own assembly
    /// with a public parameterless constructor (ACB.Asset: PWV, General, Model, Texture, GITexture, Motion). Null when
    /// the element type isn't abstract, or nothing derives from it.
    /// </summary>
    private static List<Type> GetConcreteListElementTypes(Type elementType)
    {
        if (!elementType.IsClass || !elementType.IsAbstract)
            return null;

        if (!ConcreteListElementTypes.TryGetValue(elementType, out var types))
        {
            types = elementType.Assembly.GetTypes()
                .Where(t => !t.IsAbstract && elementType.IsAssignableFrom(t) && t.GetConstructor(Type.EmptyTypes) != null)
                .OrderBy(t => t.MetadataToken)
                .ToList();

            ConcreteListElementTypes[elementType] = types;
        }

        return types.Count > 0 ? types : null;
    }

    private void PropEditorGenericList(
        ModelClass classMeta,
        string metaType,
        ViewportSelection selection,
        IEnumerable<Entity> entSelection,
        Entity firstEnt,
        object obj,
        PropertyInfo prop,
        Type elementType,
        string fieldName,
        string fieldDescription,
        bool isMeshData,
        ImGuiTreeNodeFlags treeFlags,
        int classIndex
    )
    {
        var list = (IList)prop.GetValue(obj);

        var open = ImGui.TreeNodeEx($@"{fieldName}", GetListTreeFlags(treeFlags, list?.Count ?? 0));
        GUI.Tooltip(fieldDescription);
        ImGui.NextColumn();

        if (list != null && !_readOnly)
        {
            ImGui.AlignTextToFramePadding();

            // An abstract element (an ACB asset) has no default: the entry is made as one of its concrete types
            var concreteTypes = GetConcreteListElementTypes(elementType);

            if (ImGui.Button($"{LOC.Get("EDITOR_PropEdit_Add_List_Entry")}##addListEntry"))
            {
                if (concreteTypes != null)
                {
                    ImGui.OpenPopup("##addListEntryType");
                }
                else
                {
                    var newEntry = PropFinderUtil.CreateDefaultListElement(elementType);

                    // Nothing to add for a type that can't be made, rather than a null entry the save can't write
                    if (newEntry != null || !elementType.IsClass)
                    {
                        var action = new ModelAddListEntryAction(firstEnt, prop, obj, newEntry, list.Count);
                        View.ViewportActionManager.ExecuteAction(action);
                    }
                }
            }
            GUI.Tooltip(LOC.Get(concreteTypes != null ? "EDITOR_PropEdit_Add_List_Entry_Typed_TT" : "EDITOR_PropEdit_Add_List_Entry_TT"));

            if (concreteTypes != null && ImGui.BeginPopup("##addListEntryType"))
            {
                foreach (var concreteType in concreteTypes)
                {
                    if (ImGui.Selectable(concreteType.Name))
                    {
                        var newEntry = Activator.CreateInstance(concreteType);
                        var action = new ModelAddListEntryAction(firstEnt, prop, obj, newEntry, list.Count);
                        View.ViewportActionManager.ExecuteAction(action);
                    }
                }

                ImGui.EndPopup();
            }
        }

        ImGui.NextColumn();

        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
        {
            ImGui.NextColumn();
        }

        if (open)
        {
            if (list != null)
            {
                var removeIndex = -1;

                var (start, end) = DisplayPager(list, list.Count);

                for (var i = start; i < end; i++)
                {
                    ImGui.PushID(i);
                    var idx = i;
                    var elem = list[i];
                    void OnRemove() => removeIndex = idx;

                    if (elementType.IsGenericType && elementType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);
                        GUI.Tooltip(fieldDescription);
                        ImGui.NextColumn();
                        ImGui.SetNextItemWidth(-1);

                        ImGui.AlignTextToFramePadding();
                        ImGui.Text(elem?.GetType().Name ?? "null");

                        ImGui.SameLine();
                        ImGui.AlignTextToFramePadding();
                        if (RemoveListEntryButton())
                        {
                            OnRemove();
                        }
                        GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));

                        ImGui.NextColumn();

                        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
                        {
                            PropContextRowOpener("listTypeCol");

                            ImGui.Text(elem?.GetType().FullName);

                            DisplayContextMenu(fieldName, fieldDescription, prop);

                            ImGui.NextColumn();
                        }

                        if (classOpen)
                        {
                            if (elem != null)
                            {
                                Type innerElementType = elementType.GetGenericArguments()[0];
                                PropEditorGenericNestedList(classMeta, metaType, selection, entSelection, firstEnt, prop, (IList)elem, innerElementType, $@"{fieldName}: {i}", fieldDescription, treeFlags, classIndex);
                            }

                            ImGui.TreePop();
                        }
                    }
                    // A list of lists is drawn above, and must not be drawn again as a class
                    else if (elementType.IsClass && elementType != typeof(string) && !elementType.IsArray)
                    {
                        var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);
                        GUI.Tooltip(fieldDescription);
                        ImGui.NextColumn();
                        ImGui.SetNextItemWidth(-1);

                        ImGui.AlignTextToFramePadding();
                        ImGui.Text(elem?.GetType().Name ?? "null");

                        ImGui.SameLine();
                        ImGui.AlignTextToFramePadding();
                        if (RemoveListEntryButton())
                        {
                            OnRemove();
                        }
                        GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));

                        if (elementType == typeof(EDGE.Edge))
                        {
                            // The whole file is drawn live; this picks the entry in the EDGE Editor and frames it
                            ImGui.SameLine();
                            ImGui.AlignTextToFramePadding();
                            if (ImGui.Button($"{Icons.Eye}##edgeEntrySelect{i}"))
                            {
                                View.EdgeEditorTool.SelectAndFrame(i);
                            }
                            GUI.Tooltip(LOC.Get("MODEL_Properties_Edge_Select_Entry_TT"));
                        }

                        ImGui.NextColumn();

                        if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
                        {
                            PropContextRowOpener("listTypeCol");

                            ImGui.Text(elem?.GetType().FullName);

                            DisplayContextMenu(fieldName, fieldDescription, prop);

                            ImGui.NextColumn();
                        }

                        if (classOpen)
                        {
                            if (elem != null)
                                PropEditorGeneric(classMeta, metaType, selection, entSelection, elem, idx);

                            ImGui.TreePop();
                        }
                    }
                    else
                    {
                        // Handle property display (and search filtering)
                        if (DisplayProperty(classMeta, obj, prop, elementType, isMeshData))
                        {
                            PropGenericFieldRow(classMeta, selection, entSelection, prop, elementType, elem, $@"{fieldName}[{i}]", fieldDescription, i, classIndex, OnRemove, obj);
                        }
                    }

                    ImGui.PopID();
                }

                if (removeIndex != -1)
                {
                    var action = new ModelRemoveListEntryAction(firstEnt, prop, obj, removeIndex);
                    View.ViewportActionManager.ExecuteAction(action);
                }
            }

            ImGui.TreePop();
        }

        ImGui.PopID();
    }

    private void PropEditorGenericNestedList(
        ModelClass classMeta,
        string metaType,
        ViewportSelection selection,
        IEnumerable<Entity> entSelection,
        Entity firstEnt,
        PropertyInfo prop,
        IList list,
        Type elementType,
        string fieldName,
        string fieldDescription,
        ImGuiTreeNodeFlags treeFlags,
        int classIndex
    )
    {
        if (list == null)
        {
            return;
        }

        if (!_readOnly)
        {
            ImGui.AlignTextToFramePadding();
            if (ImGui.Button($"{LOC.Get("EDITOR_PropEdit_Add_List_Entry")}##addNestedListEntry"))
            {
                var newEntry = PropFinderUtil.CreateDefaultListElement(elementType);
                var action = new ModelAddListEntryAction(firstEnt, list, newEntry, list.Count);
                View.ViewportActionManager.ExecuteAction(action);
            }
            GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Add_List_Entry_TT"));
        }

        var removeIndex = -1;

        var (start, end) = DisplayPager(list, list.Count);

        for (var i = start; i < end; i++)
        {
            ImGui.PushID(i);
            var idx = i;
            var elem = list[i];
            void OnRemove() => removeIndex = idx;

            if (elementType.IsGenericType && elementType.GetGenericTypeDefinition() == typeof(List<>))
            {
                // Support arbitrarily deep List of Lists of Lists...
                var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);
                GUI.Tooltip(fieldDescription);
                ImGui.NextColumn();
                ImGui.SetNextItemWidth(-1);

                ImGui.AlignTextToFramePadding();
                ImGui.Text(elem?.GetType().Name ?? "null");

                ImGui.SameLine();
                ImGui.AlignTextToFramePadding();
                if (RemoveListEntryButton())
                {
                    OnRemove();
                }
                GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));

                ImGui.NextColumn();

                if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
                {
                    PropContextRowOpener("nestedListTypeCol");

                    ImGui.Text(elem?.GetType().FullName);

                    DisplayContextMenu(fieldName, fieldDescription, prop);

                    ImGui.NextColumn();
                }

                if (classOpen)
                {
                    if (elem != null)
                    {
                        Type innerElementType = elementType.GetGenericArguments()[0];
                        PropEditorGenericNestedList(classMeta, metaType, selection, entSelection, firstEnt, prop, (IList)elem, innerElementType, $@"{fieldName}: {i}", fieldDescription, treeFlags, classIndex);
                    }

                    ImGui.TreePop();
                }
            }
            else if (elementType.IsClass && elementType != typeof(string) && !elementType.IsArray)
            {
                var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);
                GUI.Tooltip(fieldDescription);
                ImGui.NextColumn();
                ImGui.SetNextItemWidth(-1);

                ImGui.AlignTextToFramePadding();
                ImGui.Text(elem?.GetType().Name ?? "null");

                ImGui.SameLine();
                ImGui.AlignTextToFramePadding();
                if (RemoveListEntryButton())
                {
                    OnRemove();
                }
                GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Remove_List_Entry_TT"));

                ImGui.NextColumn();

                if (CFG.Current.ModelEditor.ModelEditor_Properties_Enable_Type_Column)
                {
                    PropContextRowOpener("nestedListClassTypeCol");

                    ImGui.Text(elem?.GetType().FullName);

                    DisplayContextMenu(fieldName, fieldDescription, prop);

                    ImGui.NextColumn();
                }

                if (classOpen)
                {
                    if (elem != null)
                        PropEditorGeneric(classMeta, metaType, selection, entSelection, elem, idx);

                    ImGui.TreePop();
                }
            }
            else
            {
                // Primitive/string elements nested two-plus levels deep have no PropertyInfo of
                // their own, so route them through the lean direct-list row instead of
                // PropGenericFieldRow.
                PropGenericFieldRowDirect(list, elementType, i, $@"{fieldName}[{i}]", fieldDescription, firstEnt, OnRemove);
            }

            ImGui.PopID();
        }

        if (removeIndex != -1)
        {
            var action = new ModelRemoveListEntryAction(firstEnt, list, removeIndex);
            View.ViewportActionManager.ExecuteAction(action);
        }
    }

    private void PropContextRowOpener(string id)
    {
        ImGui.Selectable($"###{id}", false, ImGuiSelectableFlags.AllowOverlap);
        ImGui.SameLine();
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            ImGui.OpenPopup("ModelPropertiesContextMenu");
        }
    }

    private void DisplayContextMenu(string name, string description, PropertyInfo prop)
    {
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            ImGui.OpenPopup("ModelPropertiesContextMenu");
        }

        if (ImGui.BeginPopup("ModelPropertiesContextMenu"))
        {
            // Copy Field Name
            if (ImGui.Selectable($"{LOC.Get("MODEL_PropertyView_Context_Action_Copy_Name")}##CopyPropName"))
            {
                PlatformUtils.Instance.SetClipboardText(name);
            }
            GUI.Tooltip(LOC.Get("MODEL_PropertyView_Context_Action_Copy_Name_TT"));

            // Copy Field Description
            if (ImGui.Selectable($"{LOC.Get("MODEL_PropertyView_Context_Action_Copy_Description")}##CopyPropDesc"))
            {
                PlatformUtils.Instance.SetClipboardText(description);
            }
            GUI.Tooltip(LOC.Get("MODEL_PropertyView_Context_Action_Copy_Description_TT"));

            // Copy Field Type
            if (ImGui.Selectable($"{LOC.Get("MODEL_PropertyView_Context_Action_Copy_Type")}##CopyPropType"))
            {
                var propertyType = prop?.PropertyType;
                if (propertyType != null)
                {
                    PlatformUtils.Instance.SetClipboardText(propertyType.FullName);
                }
            }
            GUI.Tooltip(LOC.Get("MODEL_PropertyView_Context_Action_Copy_Type_TT"));

            ImGui.EndPopup();
        }
    }

    private (bool, bool) PropertyRow(Type typ, object oldval, out object newval, PropertyInfo prop, 
        IEnumerable<Entity> entSelection)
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

            if (ImGui.InputInt("##value", ref val))
            {
                newval = val;
                isChanged = true;
            }
        }
        else if (typ == typeof(uint))
        {
            var val = (uint)oldval;
            var strval = $@"{val}";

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
        else if (typ == typeof(short))
        {
            int val = (short)oldval;

            if (ImGui.InputInt("##value", ref val))
            {
                newval = (short)val;
                isChanged = true;
            }
        }
        else if (typ == typeof(ushort))
        {
            var val = (ushort)oldval;
            var strval = $@"{val}";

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
        else if (typ == typeof(sbyte))
        {
            int val = (sbyte)oldval;

            if (ImGui.InputInt("##value", ref val))
            {
                newval = (sbyte)val;
                isChanged = true;
            }
        }
        else if (typ == typeof(byte))
        {
            var val = (byte)oldval;
            var strval = $@"{val}";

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
        else if (typ == typeof(Vector4))
        {
            var val = (Vector4)oldval;
            if (ImGui.DragFloat4("##value", ref val, 0.1f))
            {
                newval = val;
                isChanged = true;
            }
        }
        else if (typ == typeof(double))
        {
            var val = (double)oldval;
            if (ImGui.InputDouble("##value", ref val))
            {
                newval = val;
                isChanged = true;
            }
        }
        else if (typ == typeof(ulong))
        {
            var val = (ulong)oldval;
            var strval = $@"{val}";

            var input = new InputTextHandler(strval);

            if (input.Draw("##value", out string newValue))
            {
                if (ulong.TryParse(newValue, out val))
                {
                    newval = val;
                    isChanged = true;
                }
            }
        }
        else if (typ.BaseType == typeof(Enum))
        {
            Array enumVals = typ.GetEnumValues();
            var enumNames = typ.GetEnumNames();
            var intVals = new int[enumVals.Length];

            // The numbers are only shown beside the names, so any underlying type will do
            for (var i = 0; i < enumVals.Length; i++)
            {
                intVals[i] = GetEnumDisplayNumber(enumVals.GetValue(i));
            }

            if (Utils.EnumEditor(enumVals, enumNames, oldval, out var val, intVals))
            {
                newval = val;
                isChanged = true;
            }
        }
        else if (typ == typeof(Color))
        {
            var att = prop?.GetCustomAttribute<SupportsAlphaAttribute>();

            bool supportsAlpha;

            if (att != null)
            {
                supportsAlpha = att.Supports;
            }
            else
            {
                supportsAlpha = true;
            }

            var color = (Color)oldval;

            if (EditColor(color, supportsAlpha, out var edited))
            {
                newval = edited;
                isChanged = true;
            }
        }
        else
        {
            ImGui.Text("ImplementMe");
        }

        var isDeactivatedAfterEdit = ImGui.IsItemDeactivatedAfterEdit() || !ImGui.IsAnyItemActive();

        return (isChanged, isDeactivatedAfterEdit);
    }

    public bool EditColor(Color input, bool supportsAlpha, out Color output)
    {
        if (supportsAlpha)
        {
            Vector4 val = new(
                input.R / 255f,
                input.G / 255f,
                input.B / 255f,
                input.A / 255f
            );

            if (ImGui.ColorEdit4("##value", ref val, ImGuiColorEditFlags.AlphaOpaque))
            {
                val = Clamp01(val);

                output = Color.FromArgb(
                    FloatToByte(val.W),
                    FloatToByte(val.X),
                    FloatToByte(val.Y),
                    FloatToByte(val.Z)
                );
                return true;
            }
        }
        else
        {
            Vector3 val = new(
                input.R / 255f,
                input.G / 255f,
                input.B / 255f
            );

            if (ImGui.ColorEdit3("##value", ref val))
            {
                val.X = Clamp01(val.X);
                val.Y = Clamp01(val.Y);
                val.Z = Clamp01(val.Z);

                output = Color.FromArgb(
                    FloatToByte(val.X),
                    FloatToByte(val.Y),
                    FloatToByte(val.Z)
                );
                return true;
            }
        }

        output = input;
        return false;
    }

    private static int GetEnumDisplayNumber(object enumValue)
    {
        var underlying = Convert.ChangeType(enumValue, Enum.GetUnderlyingType(enumValue.GetType()));

        return underlying switch
        {
            ulong u => unchecked((int)u),
            IConvertible c => unchecked((int)c.ToInt64(null)),
            _ => 0
        };
    }

    public float Clamp01(float v) => MathF.Max(0f, MathF.Min(1f, v));
    public Vector4 Clamp01(Vector4 v)
    {
        v.X = Clamp01(v.X);
        v.Y = Clamp01(v.Y);
        v.Z = Clamp01(v.Z);
        v.W = Clamp01(v.W);
        return v;
    }

    public int FloatToByte(float v)
    {
        v = Clamp01(v);
        return (int)MathF.Round(v * 255f);
    }

    private void UpdateProperty(object prop, Entity selection, object obj, object oldval, object newval,
        bool changed, bool committed, int arrayindex = -1)
    {
        if (changed)
        {
            ChangeProperty(prop, selection, obj, oldval, newval, ref committed, arrayindex);
        }

        if (committed)
        {
            CommitProperty(selection, oldval, newval, false);
        }
    }

    private void UpdateProperty(object prop, IEnumerable<Entity> selection,  object oldval, object newval, 
        bool changed, bool committed, int arrayindex, int classIndex, object owner = null)
    {
        foreach (var ent in selection)
        {
            if (changed)
            {
                ent.CachedAliasName = null;
                ent.BuildReferenceMap();
            }
        }

        if (changed)
        {
            ChangePropertyMultiple(prop, selection, oldval, newval, ref committed, arrayindex, classIndex, owner);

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
                _changingPropery = null;
                _changingObject = null;
            }
        }
    }
    /// <param name="owner">The object the property belongs to, as drawn. Used for a single selection, where it is
    /// exact; a multiple selection has to find the matching object within each entity.</param>
    private void ChangePropertyMultiple(object prop, IEnumerable<Entity> ents, object oldval, object newval, ref bool committed,
        int arrayindex = -1, int classIndex = -1, object owner = null)
    {
        if (prop == _changingPropery && _lastUncommittedAction != null &&
            View.ViewportActionManager.PeekUndoAction() == _lastUncommittedAction)
        {
            View.ViewportActionManager.UndoAction();
        }
        else
        {
            _lastUncommittedAction = null;
        }

        var set = ents.ToHashSet();
        ModelPropertyChangeAction action;
        foreach (Entity selection in ents)
        {
            if (selection != null && _changingObject != null && !set.SetEquals((HashSet<Entity>)_changingObject))
            {
                committed = true;
                return;
            }
        }

        action = new ModelPropertyChangeAction(View, (PropertyInfo)prop, set, newval, arrayindex, classIndex, ownerObject: owner);

        View.ViewportActionManager.ExecuteAction(action);

        _lastUncommittedAction = action;
        _changingPropery = prop;
        _changingObject = set;
    }

    private void ChangePropertyDirect(Entity ent, IList list, int index, object oldval, object newval, ref bool committed)
    {
        var propToken = (list, index);

        if (Equals(_changingPropery, propToken) && _lastUncommittedAction != null &&
            View.ViewportActionManager.PeekUndoAction() == _lastUncommittedAction)
        {
            View.ViewportActionManager.UndoAction();
        }
        else
        {
            _lastUncommittedAction = null;
        }

        var action = new ModelPropertyChangeAction(ent, list, index, oldval, newval);
        View.ViewportActionManager.ExecuteAction(action);

        _lastUncommittedAction = action;
        _changingPropery = propToken;
        _changingObject = list;
    }

    private void UpdatePropertyDirect(Entity ent, IList list, int index, object oldval, object newval,
        bool changed, bool committed)
    {
        if (changed)
        {
            if (ent != null)
            {
                ent.CachedAliasName = null;
            }

            ChangePropertyDirect(ent, list, index, oldval, newval, ref committed);

            ent?.BuildReferenceMap();
        }

        if (committed)
        {
            if (_lastUncommittedAction != null && View.ViewportActionManager.PeekUndoAction() == _lastUncommittedAction)
            {
                _lastUncommittedAction = null;
                _changingPropery = null;
                _changingObject = null;
            }

            ent?.BuildReferenceMap();
        }
    }

    private void ChangeProperty(object prop, Entity selection, object obj, object oldval, object newval,
        ref bool committed, int arrayindex = -1)
    {
        if (prop == _changingPropery && _lastUncommittedAction != null &&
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
            _changingPropery = prop;
            _changingObject = selection != null ? selection.WrappedObject : obj;
        }
    }

    private void CommitProperty(Entity selection, object oldval, object newval, bool destroyRenderModel)
    {
        // Invalidate name cache
        if (selection != null)
        {
            selection.Name = null;
        }

        selection.BuildReferenceMap();

        _lastUncommittedAction = null;
        _changingPropery = null;
        _changingObject = null;
    }


}
