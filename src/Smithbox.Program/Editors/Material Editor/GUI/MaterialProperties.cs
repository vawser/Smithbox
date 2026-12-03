using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System.Collections;
using System.Numerics;
using System.Reflection;

namespace StudioCore.Editors.MaterialEditor;

/// <summary>
/// Which part of a material a properties window shows: Parameters is everything but the texture list
/// (MATBIN Samplers, MTD Textures), which Textures shows on its own, with previews
/// </summary>
public enum MaterialPropertySection
{
    Parameters,
    Textures
}

public class MaterialProperties
{
    public MaterialEditorView View;
    public ProjectEntry Project;

    public readonly MaterialPropertySection Section;

    // The material being drawn, to tell its own fields from those of the entries inside it
    private object CurrentMaterial;

    private object _changingProperty;
    private EditorAction _lastUncommittedAction;

    private string PropertyListFilter = "";
    private bool ExactPropertyListFilter = false;

    // Deepest nesting searched for a match: material > list > param > value
    private const int MaxSearchDepth = 8;

    private readonly MaterialShaderPanel ShaderPanel;
    private readonly MaterialComparePanel ComparePanel;
    private readonly MaterialTextureLink TextureLink;

    // The shader info of the material being drawn, for the param and sampler labels
    private MaterialShaderInfo CurrentShaderInfo;

    // The vanilla entries of the material being drawn, by list and name, for the modified markers (null: no vanilla)
    private Dictionary<(string list, string name), object> CurrentVanillaEntries;

    public MaterialProperties(MaterialEditorView view, ProjectEntry project, MaterialPropertySection section)
    {
        View = view;
        Project = project;
        Section = section;

        ShaderPanel = new MaterialShaderPanel(view, project);
        ComparePanel = new MaterialComparePanel(view, project);
        TextureLink = new MaterialTextureLink(view);
    }

    private string SectionId => Section == MaterialPropertySection.Textures ? "Textures" : "Parameters";

    public void Draw()
    {
        DisplayTitle();
        DisplayHeader();

        ImGui.BeginChild($"MaterialProperties_{SectionId}", ImGuiChildFlags.Borders);

        if (View.Selection.SourceType is MaterialSourceType.MTD)
        {
            if (View.Selection.SelectedMTD != null)
            {
                DisplayPropertyList("MTD", View.Selection.SelectedMTD);
            }
        }

        if (View.Selection.SourceType is MaterialSourceType.MATBIN)
        {
            if (View.Selection.SelectedMATBIN != null)
            {
                DisplayPropertyList("MATBIN", View.Selection.SelectedMATBIN);
            }
        }

        // Opened from a texture path's context menu, drawn every frame so it stays open
        TextureLink.DrawPicker();

        ImGui.EndChild();
    }

    public void DisplayTitle()
    {
        GUI.TitleHeader(
            LOC.Get($"MAT_Properties_Header_{SectionId}"),
            LOC.Get($"MAT_Properties_Header_{SectionId}_TT"));
    }

    public void DisplayHeader()
    {
        EditorQuickBar.BeginHeader($"MaterialPropertySectionHeader_{SectionId}");

        CogMenu();

        ImGui.SameLine();
        EditorFilters.DisplaySearchbar($"materialEditor_PropertyList_{SectionId}",
            ref PropertyListFilter, ref ExactPropertyListFilter);

        ImGui.SameLine();
        EditorQuickBar.ClearSearch($"materialPropertySearchClear_{SectionId}", ref PropertyListFilter);

        QuickActionBar();

        EditorQuickBar.EndHeader();
    }

    /// <summary>
    /// The selected material's object (MTD or MATBIN), for Revert to Vanilla
    /// </summary>
    private object SelectedMaterialObject() => View.Selection.SourceType switch
    {
        MaterialSourceType.MTD => View.Selection.SelectedMTD,
        MaterialSourceType.MATBIN => View.Selection.SelectedMATBIN,
        _ => null
    };

    private bool CanRevertSelected() =>
        SelectedMaterialObject() != null &&
        ComparePanel.CanRevert(View.Selection.SelectedBinder, View.Selection.SelectedFileWrapper);

    private void RevertSelected() =>
        ComparePanel.Revert(View.Selection.SelectedBinder, View.Selection.SelectedFileWrapper, SelectedMaterialObject());

    private string RevertTooltip() => CanRevertSelected()
        ? LOC.Get("MAT_Vanilla_Revert_Material_TT")
        : $"{LOC.Get("MAT_Vanilla_Revert_Material_TT")}\n\n{LOC.Get("MAT_Cog_Revert_Not_Modified_TT")}";

    /// <summary>
    /// Scan Textures, labelled with the scan's state: Scan, Scan Again, or its progress while it runs
    /// </summary>
    private string ScanLabel()
    {
        var index = View.Editor.Textures;

        return index.IsScanning
            ? LOC.Get("MAT_Texture_Scanning", index.Done, index.Total)
            : index.HasScan ? LOC.Get("MAT_Texture_Rescan") : LOC.Get("MAT_Texture_Scan");
    }

    private void CogMenu()
    {
        if (!EditorQuickBar.CogMenu($"materialPropertyCogMenu_{SectionId}"))
            return;

        // Actions
        if (Section == MaterialPropertySection.Parameters)
        {
            if (EditorQuickBar.MenuItem("MAT_Vanilla_Revert_Material", "materialPropertyCogRevert",
                RevertTooltip(), CanRevertSelected()))
            {
                RevertSelected();
            }
        }
        else
        {
            var index = View.Editor.Textures;

            if (ImGui.MenuItem($"{ScanLabel()}###materialTextureCogScan", "", false, !index.IsScanning))
            {
                index.StartScan();
            }
            if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
                ImGui.SetTooltip(LOC.Get("MAT_Texture_Scan_TT"));
        }

        ImGui.Separator();

        // Toggles
        EditorQuickBar.Checkbox("MAT_Cog_Community_Names", $"materialPropertyCogCommunity_{SectionId}",
            ref CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Community_Names, "MAT_Cog_Community_Names_TT");

        EditorQuickBar.Checkbox("MAT_Cog_Type_Column", $"materialPropertyCogTypeColumn_{SectionId}",
            ref CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column, "MAT_Cog_Type_Column_TT");

        if (Section == MaterialPropertySection.Textures)
        {
            EditorQuickBar.Checkbox("MAT_Cog_Texture_Previews", "materialTextureCogPreviews",
                ref CFG.Current.MaterialEditor.MaterialEditor_Textures_Display_Preview, "MAT_Cog_Texture_Previews_TT");
        }

        ImGui.EndPopup();
    }

    private void QuickActionBar()
    {
        ImGui.SameLine();

        if (Section == MaterialPropertySection.Parameters)
        {
            // Revert to Vanilla
            if (EditorQuickBar.Button(Icons.Undo, "materialPropertyRevertQuick", RevertTooltip(), CanRevertSelected()))
            {
                RevertSelected();
            }
        }
        else
        {
            // Scan Textures
            var index = View.Editor.Textures;

            if (EditorQuickBar.Button(Icons.Refresh, "materialTextureScanQuick",
                $"{ScanLabel()}\n\n{LOC.Get("MAT_Texture_Scan_TT")}", !index.IsScanning))
            {
                index.StartScan();
            }
        }
    }

    /// <summary>
    /// Searches the properties for a field, as clicking a check finding does
    /// </summary>
    public void SetFilter(string text)
    {
        PropertyListFilter = text ?? "";
        ExactPropertyListFilter = false;
    }

    /// <summary>
    /// The selected material's check findings, above its properties
    /// </summary>
    private void DisplayFindings()
    {
        var findings = MaterialEditorChecks.CheckFile(Project.Handler.MaterialData.PrimaryBank,
            View.Selection.SelectedBinder, View.Selection.SelectedFileWrapper, View.Editor);

        for (var i = 0; i < findings.Count; i++)
        {
            // The target may be a sampler or texture, so both windows search for it
            if (MaterialEditorChecks.DisplayFinding(findings[i], $"propertyFinding{i}") && findings[i].Target != "")
            {
                View.SetPropertyFilter(findings[i].Target);
            }
        }

        if (findings.Count > 0)
            ImGui.Separator();
    }

    public void DisplayPropertyList(string implType, object sourceObj)
    {
        var binder = View.Selection.SelectedBinder;
        var file = View.Selection.SelectedFileWrapper;

        // Findings and the vanilla compare (F7) cover the whole material, so they sit above the parameters
        if (Section == MaterialPropertySection.Parameters)
        {
            DisplayFindings();
            ComparePanel.DrawVanilla(binder, file, sourceObj);
        }

        CurrentVanillaEntries = View.Editor.Vanilla.StateOf(binder, file) == VanillaState.Modified
            ? ComparePanel.VanillaEntries(binder, file)
            : null;

        CurrentShaderInfo = ShaderPanel.InfoFor(sourceObj);
        CurrentMaterial = sourceObj;

        var type = sourceObj.GetType();

        var columnCount = 2;
        if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
        {
            columnCount = 3;
        }

        ImGui.Columns(columnCount);

        if (Section == MaterialPropertySection.Parameters)
        {
            ImGui.AlignTextToFramePadding();
            ImGui.Text(LOC.Get("MAT_Properties_Object_Type"));

            ImGui.NextColumn();

            ImGui.AlignTextToFramePadding();
            ImGui.Text(type.Name);

            ImGui.NextColumn();

            if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
            {
                ImGui.NextColumn();
            }
        }

        PropEditGeneric(implType, sourceObj);

        ImGui.Columns(1);
    }

    /// <summary>
    /// Whether a field of the material itself belongs in another section: the texture list is shown only by
    /// Textures, everything else only by Parameters
    /// </summary>
    private bool InOtherSection(object owner, PropertyInfo prop)
    {
        if (owner != CurrentMaterial)
            return false;

        var isTextureList = IsTextureList(owner, prop.Name);

        return Section == MaterialPropertySection.Textures ? !isTextureList : isTextureList;
    }

    private static bool IsTextureList(object owner, string listName) => (owner, listName) switch
    {
        (MTD, nameof(MTD.Textures)) => true,
        (MATBIN, nameof(MATBIN.Samplers)) => true,
        _ => false
    };

    /// <summary>
    /// Draws the properties of an object. With a search, a property is drawn if it matches or something
    /// inside it does; <paramref name="forceShow"/> draws everything, for the inside of a match.
    /// </summary>
    private void PropEditGeneric(
        string implType,
        object obj,
        int classIndex = -1,
        bool forceShow = false
    )
    {
        if (obj == null)
            return;

        Type type = obj.GetType();

        var classMeta = MaterialMetaHelper.GetMeta(Project, type, implType);

        PropertyInfo[] properties = View.MaterialPropertyCache.GetCachedProperties(type);

        // Properties
        var id = 0;
        foreach (PropertyInfo prop in properties)
        {
            if (IsHidden(prop) || InOtherSection(obj, prop))
                continue;

            var treeFlags = ImGuiTreeNodeFlags.DefaultOpen;

            // Field Name
            var fieldName = prop.Name;
            var fieldDescription = "";

            if (classMeta != null)
            {
                if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Community_Names)
                {
                    fieldName = MaterialMetaHelper.GetFieldName(classMeta, prop.Name);
                }

                fieldDescription = $"{MaterialMetaHelper.GetFieldDescription(classMeta, prop.Name)}";
            }

            var value = prop.GetValue(obj);

            // Filter by Search
            var selfMatch = forceShow || RowMatches(prop.Name, fieldName, value);

            if (!selfMatch && !ChildrenMatch(value, 0))
                continue;

            Type typ = prop.PropertyType;

            ImGui.PushID(id);
            ImGui.AlignTextToFramePadding();

            if (prop.Name == "Value" && typ == typeof(object))
            {
                PropGenericFieldRow(prop, typ, classMeta, implType, value, obj, fieldName, fieldDescription,
                    classIndex: classIndex);
            }
            // Array Line
            else if (typ.IsArray)
            {
                var a = (Array)value;
                var open = ImGui.TreeNodeEx($@"{fieldName}", treeFlags);

                ShowFieldHint(value, typ, fieldDescription);

                ImGui.NextColumn();
                ImGui.NextColumn();

                if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
                {
                    var typeLabel = TypeLabel(typ);

                    PropContextRowOpener("arrayTypeCol");

                    ImGui.Text(typeLabel);

                    DisplayContextMenu(fieldName, fieldDescription, typeLabel);

                    ImGui.NextColumn();
                }

                // Array Element Lines
                if (open)
                {
                    Type arrtyp = typ.GetElementType();

                    for (var i = 0; a != null && i < a.Length; i++)
                    {
                        var o = a.GetValue(i);

                        if (!selfMatch && !ElementMatches(o, 0))
                            continue;

                        ImGui.PushID(i);

                        if (arrtyp.IsClass && arrtyp != typeof(string) && !arrtyp.IsArray)
                        {
                            var classOpen = ImGui.TreeNodeEx($@"{fieldName}: {i}", treeFlags);

                            ShowFieldHint(o, arrtyp, fieldDescription);

                            ImGui.NextColumn();
                            ImGui.SetNextItemWidth(-1);

                            ImGui.Text("");
                            ImGui.NextColumn();

                            if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
                            {
                                var typeLabel = TypeLabel(o?.GetType() ?? arrtyp);

                                PropContextRowOpener("arrayTypeEntryCol");

                                ImGui.Text(typeLabel);

                                DisplayContextMenu(fieldName, fieldDescription, typeLabel);

                                ImGui.NextColumn();
                            }

                            if (classOpen)
                            {
                                // A drawn element is shown whole: it matched, or what holds it did
                                PropEditGeneric(implType, o, i, true);

                                ImGui.TreePop();
                            }
                        }
                        else
                        {
                            ImGui.AlignTextToFramePadding();

                            PropGenericFieldRow(prop, arrtyp, classMeta, implType, o, obj, $@"{fieldName}[{i}]",
                                fieldDescription, arrayIndex: i, classIndex: classIndex);
                        }

                        ImGui.PopID();
                    }

                    ImGui.TreePop();
                }
            }
            else if (typ.IsGenericType && typ.GetGenericTypeDefinition() == typeof(List<>))
            {
                Type arrtyp = typ.GetGenericArguments()[0];
                PropEditorGenericList(classMeta, implType, obj, prop, arrtyp, fieldName, fieldDescription, treeFlags, classIndex, selfMatch);
            }
            else if (typ.BaseType != null && typ.BaseType.IsGenericType
                && typ.BaseType.GetGenericTypeDefinition() == typeof(List<>))
            {
                Type arrtyp = typ.BaseType.GetGenericArguments()[0];
                PropEditorGenericList(classMeta, implType, obj, prop, arrtyp, fieldName, fieldDescription, treeFlags, classIndex, selfMatch);
            }
            // Class Line
            else if (typ.IsClass && typ != typeof(string) && !typ.IsArray)
            {
                if (value != null)
                {
                    var open = ImGui.TreeNodeEx($"{fieldName}", treeFlags);

                    ShowFieldHint(value, typ, fieldDescription);

                    ImGui.NextColumn();
                    ImGui.SetNextItemWidth(-1);
                    ImGui.Text("");

                    ImGui.NextColumn();

                    if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
                    {
                        var typeLabel = TypeLabel(value.GetType());

                        PropContextRowOpener("classTypeCol");

                        ImGui.Text(typeLabel);

                        DisplayContextMenu(fieldName, fieldDescription, typeLabel);

                        ImGui.NextColumn();
                    }

                    // Class properties
                    if (open)
                    {
                        PropEditGeneric(implType, value, -1, selfMatch);
                        ImGui.TreePop();
                    }
                }
            }
            // Property Line
            else
            {
                PropGenericFieldRow(prop, typ, classMeta, implType, value, obj, fieldName, fieldDescription,
                    classIndex: classIndex);
            }

            ImGui.PopID();

            id++;
        }
    }

    #region Search
    /// <summary>
    /// Properties never shown in the editor
    /// </summary>
    private static bool IsHidden(PropertyInfo prop)
    {
        if (prop.GetCustomAttribute<IgnoreInMaterialEditor>() != null)
            return true;

        // SoulsFile.Compression is inherited by MTD and MATBIN: compressing a file inside its binder breaks it
        if (prop.Name == nameof(MATBIN.Compression) && prop.PropertyType == typeof(DCX.Type))
            return true;

        // Indexers, which can't be read without an index
        if (prop.GetIndexParameters().Length > 0)
            return true;

        return false;
    }

    private bool IsFiltering => !string.IsNullOrWhiteSpace(PropertyListFilter);

    /// <summary>
    /// "val:" searches values, anything else searches field names and text values
    /// </summary>
    private bool IsValueSearch => PropertyListFilter.StartsWith("val:");

    private string SearchTerm => IsValueSearch ? PropertyListFilter["val:".Length..] : PropertyListFilter;

    private bool TermMatches(string text)
    {
        return EditorFilters.IsMatch(SearchTerm, text, ExactPropertyListFilter);
    }

    /// <summary>
    /// Whether a property matches the search by itself. A name search also matches text values, so a
    /// param, sampler or texture is found by its name or path.
    /// </summary>
    private bool RowMatches(string propName, string displayName, object value)
    {
        if (!IsFiltering)
            return true;

        if (IsValueSearch)
            return IsLeafValue(value) && TermMatches(ValueText(value));

        return TermMatches(propName) || TermMatches(displayName) || (value is string s && TermMatches(s));
    }

    /// <summary>
    /// Whether anything inside a list, array or class value matches the search
    /// </summary>
    private bool ChildrenMatch(object value, int depth)
    {
        if (!IsFiltering || value == null || value is string || depth > MaxSearchDepth)
            return false;

        if (value is IEnumerable enumerable)
        {
            foreach (var element in enumerable)
            {
                if (ElementMatches(element, depth + 1))
                    return true;
            }

            return false;
        }

        if (!value.GetType().IsClass)
            return false;

        return ObjectMatches(value, depth + 1);
    }

    /// <summary>
    /// Whether a list or array element matches the search, itself or anything inside it
    /// </summary>
    private bool ElementMatches(object element, int depth)
    {
        if (!IsFiltering)
            return true;

        if (element == null || depth > MaxSearchDepth)
            return false;

        if (IsLeafValue(element))
        {
            return IsValueSearch
                ? TermMatches(ValueText(element))
                : element is string s && TermMatches(s);
        }

        return ObjectMatches(element, depth);
    }

    private bool ObjectMatches(object obj, int depth)
    {
        foreach (var prop in View.MaterialPropertyCache.GetCachedProperties(obj.GetType()))
        {
            if (IsHidden(prop))
                continue;

            var value = prop.GetValue(obj);

            if (RowMatches(prop.Name, prop.Name, value) || ChildrenMatch(value, depth))
                return true;
        }

        return false;
    }

    /// <summary>
    /// Values shown on one row: text, numbers, enums, vectors and arrays of those
    /// </summary>
    private static bool IsLeafValue(object value)
    {
        if (value == null)
            return false;

        if (value is string)
            return true;

        var type = value.GetType();

        if (type.IsArray)
            return type.GetElementType().IsValueType;

        return type.IsValueType;
    }

    private static string ValueText(object value)
    {
        if (value is Array array)
            return string.Join(", ", array.Cast<object>());

        return $"{value}";
    }
    #endregion

    private void PropGenericFieldRow(
        PropertyInfo prop,
        Type type,
        MaterialClass classMeta,
        string implType,
        object value,
        object containerObj,
        string name,
        string description,
        int arrayIndex = -1,
        int classIndex = -1,
        Action onRemove = null

    )
    {
        PropContextRowOpener("nameCol");

        ImGui.Text(name);

        ShowFieldHint(value, type, description);

        // A sampler's or texture's path: its texture, when a viewport has it loaded
        if (prop.Name == "Path" && containerObj is MATBIN.Sampler or MTD.Texture)
        {
            TextureLink.Display(containerObj, prop, value as string, $"{classIndex}_{arrayIndex}");
        }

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

        ImGui.NextColumn();
        ImGui.SetNextItemWidth(-1);

        var oldval = value;
        object newval;

        var typeLabel = TypeLabel(value?.GetType() ?? type);

        // Property Editor UI
        (bool, bool) propEditResults = (false, false);

        // Determine param type
        if (View.Selection.SourceType is MaterialSourceType.MATBIN &&
            implType == "MATBIN" &&
            prop.Name == "Value" &&
            type.IsClass && type != typeof(string) && !type.IsArray)
        {
            var o = prop.GetValue(containerObj);
            if (o != null)
            {
                var actualParam = (MATBIN.Param)containerObj;

                propEditResults = View.PropertyInput.HandleMatbinPropertyInput(type, oldval, out newval, prop, containerObj, actualParam.Type);

                var changed = propEditResults.Item1;
                var committed = propEditResults.Item2;

                DisplayContextMenu(name, description, typeLabel);

                if (ImGui.IsItemActive() && !ImGui.IsWindowFocused())
                {
                    ImGui.SetItemDefaultFocus();
                }

                if (MaterialPropertyDecorators.ParamRefRow(View, classMeta, prop, oldval, ref newval))
                {
                    changed = true;
                    committed = true;
                }

                UpdateProperty(prop, containerObj, oldval, newval, changed, committed, arrayIndex, classIndex);
            }
        }
        else if (View.Selection.SourceType is MaterialSourceType.MTD &&
            implType == "MTD" &&
            prop.Name == "Value" &&
            type.IsClass && type != typeof(string) && !type.IsArray)
        {
            var o = prop.GetValue(containerObj);
            if (o != null)
            {
                var actualParam = (MTD.Param)containerObj;

                propEditResults = View.PropertyInput.HandleMtdPropertyInput(type, oldval, out newval, prop, containerObj, actualParam.Type);

                var changed = propEditResults.Item1;
                var committed = propEditResults.Item2;

                DisplayContextMenu(name, description, typeLabel);

                if (ImGui.IsItemActive() && !ImGui.IsWindowFocused())
                {
                    ImGui.SetItemDefaultFocus();
                }

                if (MaterialPropertyDecorators.ParamRefRow(View, classMeta, prop, oldval, ref newval))
                {
                    changed = true;
                    committed = true;
                }

                UpdateProperty(prop, containerObj, oldval, newval, changed, committed, arrayIndex, classIndex);
            }
        }
        else if (MaterialUtils.IsDerivedKey(containerObj, prop.Name) && value is uint key)
        {
            DisplayDerivedKey(prop, containerObj, key, name, description, typeLabel);
        }
        else
        {
            propEditResults = View.PropertyInput.PropertyRow(type, oldval, out newval, prop);

            var changed = propEditResults.Item1;
            var committed = propEditResults.Item2;

            DisplayContextMenu(name, description, typeLabel);

            if (ImGui.IsItemActive() && !ImGui.IsWindowFocused())
            {
                ImGui.SetItemDefaultFocus();
            }

            if (MaterialPropertyDecorators.ParamRefRow(View, classMeta, prop, oldval, ref newval))
            {
                changed = true;
                committed = true;
            }

            UpdateProperty(prop, containerObj, oldval, newval, changed, committed, arrayIndex, classIndex);
        }

        if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
        {
            ImGui.NextColumn();

            PropContextRowOpener("typecol");

            ImGui.Text(typeLabel);
        }

        ImGui.NextColumn();

        // The texture itself, on a row of its own under its path
        if (prop.Name == "Path" && containerObj is MATBIN.Sampler or MTD.Texture &&
            CFG.Current.MaterialEditor.MaterialEditor_Textures_Display_Preview)
        {
            ImGui.AlignTextToFramePadding();
            ImGui.TextDisabled(LOC.Get("MAT_Texture_Preview"));

            ImGui.NextColumn();

            TextureLink.DisplayPreview(containerObj, prop, value as string, $"preview_{classIndex}_{arrayIndex}");

            ImGui.NextColumn();

            if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
                ImGui.NextColumn();
        }
    }

    /// <summary>
    /// A MATBIN key, which follows its text (SourcePath, Name or Type) and so isn't typed in. A key that doesn't
    /// match its text, from an older edit or another tool, is flagged with a button to correct it.
    /// </summary>
    private void DisplayDerivedKey(PropertyInfo prop, object containerObj, uint key, string name, string description, string typeLabel)
    {
        var source = MaterialUtils.KeySourceProperty(containerObj);
        var sourceText = containerObj.GetType().GetProperty(source)?.GetValue(containerObj) as string;
        var expected = MaterialUtils.MatbinKey(sourceText);

        ImGui.AlignTextToFramePadding();
        ImGui.TextDisabled($"{key:X8}");
        GUI.Tooltip(LOC.Get("MAT_Properties_Derived_Key_TT", source));
        DisplayContextMenu(name, description, typeLabel);

        if (key != expected)
        {
            ImGui.SameLine();
            ImGui.TextColored(UI.Current.ImGui_Invalid_Text_Color, $"{Icons.ExclamationTriangle}");
            GUI.Tooltip(LOC.Get("MAT_Properties_Stale_Key_TT", source, $"{expected:X8}"));

            ImGui.SameLine();
            if (ImGui.SmallButton($"{LOC.Get("MAT_Properties_Fix_Key")}##fixKey"))
            {
                var action = new MatPropertyChange(View, View.Selection.SelectedFileWrapper, prop, containerObj, expected);
                View.ActionManager.ExecuteAction(action);
            }
        }
    }

    private void UpdateProperty(object prop, object obj, object oldval, object newval,
        bool changed, bool committed, int arrayindex = -1, int classIndex = -1)
    {
        if (changed)
        {
            ChangeProperty(prop, obj, oldval, newval, ref committed, arrayindex, classIndex);
        }

        if (committed)
        {
            if (_lastUncommittedAction != null && View.ActionManager.PeekUndoAction() == _lastUncommittedAction)
            {
                _lastUncommittedAction = null;
                _changingProperty = null;
            }
        }
    }

    private void ChangeProperty(object prop, object obj, object oldval, object newval,
        ref bool committed,
        int arrayindex = -1, int classIndex = -1)
    {
        if (prop == _changingProperty && _lastUncommittedAction != null &&
            View.ActionManager.PeekUndoAction() == _lastUncommittedAction)
        {
            View.ActionManager.UndoAction();
        }
        else
        {
            _lastUncommittedAction = null;
        }

        var propInfo = (PropertyInfo)prop;

        EditorAction action;

        if (MatParamTypeChange.Handles(obj, propInfo.Name))
            action = new MatParamTypeChange(View.Selection.SelectedFileWrapper, obj, newval);
        else if (MatKeyedTextChange.Handles(obj, propInfo.Name) && newval is string text)
            action = new MatKeyedTextChange(View.Selection.SelectedFileWrapper, obj, propInfo, text);
        else
            action = new MatPropertyChange(View, View.Selection.SelectedFileWrapper, propInfo, obj, newval, arrayindex, classIndex);

        View.ActionManager.ExecuteAction(action);

        _lastUncommittedAction = action;
        _changingProperty = prop;
    }

    private void PropEditorGenericList(
        MaterialClass classMeta,
        string implType,
        object obj,
        PropertyInfo prop,
        Type elementType,
        string fieldName,
        string fieldDescription,
        ImGuiTreeNodeFlags treeFlags,
        int classIndex,
        bool showAll
    )
    {
        var list = (IList)prop.GetValue(obj);

        var open = ImGui.TreeNodeEx($@"{fieldName}", treeFlags);
        GUI.Tooltip(fieldDescription);

        // Paste an entry copied from a material at the end of this list
        if (list != null && IsEntryList(obj, prop.Name) && ImGui.BeginPopupContextItem($"entryListContext_{prop.Name}"))
        {
            if (ImGui.Selectable($"{LOC.Get("MAT_Entry_Paste_End")}##pasteEntryEnd"))
                PasteEntry(obj, prop, list, list.Count, false);
            GUI.Tooltip(LOC.Get("MAT_Entry_Paste_TT"));

            ImGui.EndPopup();
        }

        ImGui.NextColumn();

        if (list != null)
        {
            ImGui.AlignTextToFramePadding();
            if (ImGui.Button($"{LOC.Get("EDITOR_PropEdit_Add_List_Entry")}##addListEntry"))
            {
                var newEntry = PropFinderUtil.CreateDefaultListElement(elementType);

                if(newEntry == null && elementType == typeof(MTD.Param))
                {
                    // Not ParamType.None, which MTD.Param.Write can't write
                    newEntry = new MTD.Param("Untitled", MTD.ParamType.Float, 0f);
                }
                else if (newEntry == null && elementType == typeof(MATBIN.Param))
                {
                    newEntry = new MATBIN.Param();
                }

                // New MATBIN params and samplers otherwise have key 0, which matches no text
                MaterialUtils.ApplyMatbinKey(newEntry);

                var action = new MatAddListEntry(View.Selection.SelectedFileWrapper, prop, obj, newEntry, list.Count);
                View.ActionManager.ExecuteAction(action);
            }
            GUI.Tooltip(LOC.Get("EDITOR_PropEdit_Add_List_Entry_TT"));
        }

        ImGui.NextColumn();

        if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
        {
            var typeLabel = TypeLabel(prop.PropertyType);

            PropContextRowOpener("listTypeCol");

            ImGui.Text(typeLabel);

            DisplayContextMenu(fieldName, fieldDescription, typeLabel);

            ImGui.NextColumn();
        }

        if (open)
        {
            if (list != null)
            {
                var removeIndex = -1;
                var revertIndex = -1;
                object revertTo = null;
                var pasteIndex = -1;
                var pasteOver = false;

                for (var i = 0; i < list.Count; i++)
                {
                    var idx = i;
                    var elem = list[i];

                    if (!showAll && !ElementMatches(elem, 0))
                        continue;

                    ImGui.PushID(i);

                    void OnRemove() => removeIndex = idx;

                    if (elementType.IsClass && elementType != typeof(string) && !elementType.IsArray)
                    {
                        // Params, samplers and textures show their name, and what the shader uses them for
                        var (entryName, uses) = elem switch
                        {
                            MATBIN.Param p => (p.Name, CurrentShaderInfo?.UsesOfParam(p.Name)),
                            MTD.Param p => (p.Name, CurrentShaderInfo?.UsesOfParam(p.Name)),
                            MATBIN.Sampler s => (s.Type, CurrentShaderInfo?.UsesOfSlot(MaterialShaderInfo.SlotOf(s.Type))),
                            MTD.Texture t => (t.Type, CurrentShaderInfo?.UsesOfSlot(MaterialShaderInfo.SlotOf(t.Type))),
                            _ => (null, null)
                        };

                        // Against vanilla (F7): modified and added entries take the shared colour (no icons)
                        object vanillaEntry = null;
                        var vanillaChange = VanillaChange(prop.Name, elem, out vanillaEntry);
                        var entryColoured = VanillaMarkers.PushColour(vanillaChange switch
                        {
                            VanillaState.Added => VanillaStatus.Added,
                            VanillaState.Modified => VanillaStatus.Modified,
                            _ => VanillaStatus.None
                        });

                        var label = entryName != null ? $"{fieldName}: {i} · {entryName}" : $"{fieldName}: {i}";
                        var classOpen = ImGui.TreeNodeEx($@"{label}###{fieldName}{i}", treeFlags);
                        VanillaMarkers.PopColour(entryColoured);
                        GUI.Tooltip(vanillaChange switch
                        {
                            VanillaState.Modified => $"{fieldDescription}\n{LOC.Get("MAT_Vanilla_Entry_Modified_TT")}",
                            VanillaState.Added => $"{fieldDescription}\n{LOC.Get("MAT_Vanilla_Entry_Added_TT")}",
                            _ => fieldDescription
                        });

                        // Copy / paste of this entry, as JSON. Pastes wait until the list is drawn
                        if (entryName != null && ImGui.BeginPopupContextItem($"entryContext_{fieldName}{i}"))
                        {
                            if (ImGui.Selectable($"{LOC.Get("MAT_Entry_Copy")}##copyEntry"))
                            {
                                PlatformUtils.Instance.SetClipboardText(MaterialJson.FromEntry(elem).ToText());
                            }
                            GUI.Tooltip(LOC.Get("MAT_Entry_Copy_TT"));

                            if (ImGui.Selectable($"{LOC.Get("MAT_Entry_Paste_After")}##pasteEntryAfter"))
                            {
                                pasteIndex = idx + 1;
                                pasteOver = false;
                            }
                            GUI.Tooltip(LOC.Get("MAT_Entry_Paste_TT"));

                            if (ImGui.Selectable($"{LOC.Get("MAT_Entry_Paste_Over")}##pasteEntryOver"))
                            {
                                pasteIndex = idx;
                                pasteOver = true;
                            }
                            GUI.Tooltip(LOC.Get("MAT_Entry_Paste_Over_TT"));

                            ImGui.EndPopup();
                        }

                        if (uses != null)
                            MaterialShaderPanel.DisplayUses(CurrentShaderInfo, uses);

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

                        if (vanillaChange == VanillaState.Modified)
                        {
                            ImGui.SameLine();
                            if (ImGui.Button($"{LOC.Get("MAT_Vanilla_Revert_Entry")}##revertListEntry"))
                            {
                                revertIndex = idx;
                                revertTo = vanillaEntry;
                            }
                            GUI.Tooltip(LOC.Get("MAT_Vanilla_Revert_Entry_TT"));
                        }

                        ImGui.NextColumn();

                        if (CFG.Current.MaterialEditor.MaterialEditor_Properties_Display_Type_Column)
                        {
                            var typeLabel = TypeLabel(elem?.GetType() ?? elementType);

                            PropContextRowOpener("listTypeCol");

                            ImGui.Text(typeLabel);

                            DisplayContextMenu(fieldName, fieldDescription, typeLabel);

                            ImGui.NextColumn();
                        }

                        if (classOpen)
                        {
                            // A drawn element is shown whole: it matched, or what holds it did
                            if (elem != null)
                                PropEditGeneric(implType, elem, idx, true);

                            ImGui.TreePop();
                        }
                    }
                    else
                    {
                        PropGenericFieldRow(prop, elementType, classMeta, implType, elem, obj, $@"{fieldName}[{i}]",
                            fieldDescription, arrayIndex: i, classIndex: classIndex, onRemove: OnRemove);
                    }

                    ImGui.PopID();
                }

                if (removeIndex != -1)
                {
                    var action = new MatRemoveListEntry(View.Selection.SelectedFileWrapper, prop, obj, removeIndex);
                    View.ActionManager.ExecuteAction(action);
                }
                else if (revertIndex != -1 && revertTo != null)
                {
                    View.ActionManager.ExecuteAction(new MatReplaceListEntry(View.Selection.SelectedFileWrapper, list,
                        revertIndex, MaterialVanilla.CopyEntry(revertTo)));
                }
                else if (pasteIndex != -1)
                {
                    PasteEntry(obj, prop, list, pasteIndex, pasteOver);
                }
            }

            ImGui.TreePop();
        }
    }

    /// <summary>
    /// Whether a list holds params, samplers or textures, which can be copied and pasted
    /// </summary>
    private static bool IsEntryList(object owner, string listName) => (owner, listName) switch
    {
        (MTD, nameof(MTD.Params) or nameof(MTD.Textures)) => true,
        (MATBIN, nameof(MATBIN.Params) or nameof(MATBIN.Samplers)) => true,
        _ => false
    };

    /// <summary>
    /// Adds the entry on the clipboard to a list at an index, or puts it in place of the entry there, as one undo
    /// step. It must have been copied from the same kind of list (an MTD's or a MATBIN's params, samplers or
    /// textures); otherwise the log says why and nothing changes.
    /// </summary>
    private void PasteEntry(object owner, PropertyInfo prop, IList list, int index, bool over)
    {
        var json = MaterialJson.EntryJson.FromText(PlatformUtils.Instance.GetClipboardText());
        var kind = owner is MTD ? "MTD" : "MATBIN";

        if (json == null)
        {
            Smithbox.LogError(this, LOC.Get("MAT_Entry_Paste_Not_Entry"));
            return;
        }

        if (json.Kind != kind || json.List != prop.Name)
        {
            Smithbox.LogError(this, LOC.Get("MAT_Entry_Paste_Wrong_List", json.Kind, json.List, kind, prop.Name));
            return;
        }

        var entry = MaterialJson.ToEntry(json);
        if (entry == null)
        {
            Smithbox.LogError(this, LOC.Get("MAT_Entry_Paste_Bad"));
            return;
        }

        var file = View.Selection.SelectedFileWrapper;

        EditorAction action = over && index < list.Count
            ? new MatReplaceListEntry(file, list, index, entry)
            : new MatAddListEntry(file, prop, owner, entry, Math.Min(index, list.Count));

        View.ActionManager.ExecuteAction(action);
    }

    /// <summary>
    /// How a param, sampler or texture compares with the vanilla material's entry of the same name: Added (vanilla
    /// has none), Modified, or Same. Unknown when there is nothing to compare (no vanilla, or not an entry).
    /// </summary>
    private VanillaState VanillaChange(string listName, object entry, out object vanillaEntry)
    {
        vanillaEntry = null;

        var name = MaterialVanilla.EntryName(entry);
        if (CurrentVanillaEntries == null || name == null)
            return VanillaState.Unknown;

        if (!CurrentVanillaEntries.TryGetValue((listName, name), out vanillaEntry))
            return VanillaState.Added;

        return MaterialVanilla.EntrySignature(entry) == MaterialVanilla.EntrySignature(vanillaEntry)
            ? VanillaState.Same
            : VanillaState.Modified;
    }

    private void PropContextRowOpener(string id)
    {
        ImGui.Selectable($"###{id}", false, ImGuiSelectableFlags.AllowOverlap);
        ImGui.SameLine();
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            ImGui.OpenPopup("MaterialPropertiesContextMenu");
        }
    }

    private void DisplayContextMenu(string name, string description, string typeLabel)
    {
        if (ImGui.IsItemClicked(ImGuiMouseButton.Right))
        {
            ImGui.OpenPopup("MaterialPropertiesContextMenu");
        }

        if (ImGui.BeginPopup("MaterialPropertiesContextMenu"))
        {
            // Copy Field Name
            if (ImGui.Selectable($"{LOC.Get("MAT_PropertyView_Context_Action_Copy_Name")}##CopyPropName"))
            {
                PlatformUtils.Instance.SetClipboardText(name);
            }
            GUI.Tooltip(LOC.Get("MAT_PropertyView_Context_Action_Copy_Name_TT"));

            // Copy Field Description
            if (ImGui.Selectable($"{LOC.Get("MAT_PropertyView_Context_Action_Copy_Description")}##CopyPropDesc"))
            {
                PlatformUtils.Instance.SetClipboardText(description);
            }
            GUI.Tooltip(LOC.Get("MAT_PropertyView_Context_Action_Copy_Description_TT"));

            // Copy Field Type
            if (ImGui.Selectable($"{LOC.Get("MAT_PropertyView_Context_Action_Copy_Type")}##CopyPropType"))
            {
                PlatformUtils.Instance.SetClipboardText(typeLabel);
            }
            GUI.Tooltip(LOC.Get("MAT_PropertyView_Context_Action_Copy_Type_TT"));

            ImGui.EndPopup();
        }
    }

    /// <summary>
    /// A readable name for a field's type: MATBIN.Param, List&lt;MATBIN.Param&gt;, Single[]
    /// </summary>
    private static string TypeLabel(Type type)
    {
        if (type == null)
            return "";

        if (type.IsArray)
            return $"{TypeLabel(type.GetElementType())}[]";

        var name = type.Name;

        if (type.IsGenericType)
        {
            name = $"{name.Split('`')[0]}<{string.Join(", ", type.GetGenericArguments().Select(TypeLabel))}>";
        }

        if (type.IsNested && type.DeclaringType != null)
        {
            name = $"{type.DeclaringType.Name}.{name}";
        }

        return name;
    }

    /// <summary>
    /// The tooltip for a field: its description, then what its type allows
    /// </summary>
    public void ShowFieldHint(object value, Type type, string description)
    {
        var text = description;

        if (value is Array a)
        {
            var str = LOC.Get("MAT_Properties_FieldHint_Array_Type", TypeLabel(a.GetType().GetElementType()));
            if (a.Length > 0)
            {
                str += LOC.Get("MAT_Properties_FieldHint_Array_Length", a.Length);
            }

            text = $"{text}\n{str}";
        }
        else if (value is string s)
        {
            var str = LOC.Get("MAT_Properties_FieldHint_String_Type", TypeLabel(typeof(string)));
            if (s.Length > 0)
            {
                str += LOC.Get("MAT_Properties_FieldHint_String_Length", s.Length);
            }

            text = $"{text}\n{str}";
        }
        else
        {
            var valueType = value?.GetType() ?? type;

            if (valueType != null && valueType.IsValueType)
            {
                var str = LOC.Get("MAT_Properties_FieldHint_Value_Type", TypeLabel(valueType));
                var min = valueType.GetField("MinValue")?.GetValue(null);
                var max = valueType.GetField("MaxValue")?.GetValue(null);
                if (min != null && max != null)
                {
                    str += LOC.Get("MAT_Properties_FieldHint_Value_Min_Max", min, max);
                }

                text = $"{text}\n{str}";
            }
        }

        text = text.Trim();

        // Final description
        if (text != "")
        {
            GUI.Tooltip(text);
        }
    }
}
