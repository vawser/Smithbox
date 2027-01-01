using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using System.Numerics;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The selected instruction's layout and args, or the selected event's header and parameters. Arg values, their
/// parameter slots, the rest behaviour and undecoded instructions' bytes can be edited (P2).
/// <para>
/// Laid out as the Param Editor's Fields window: a filter bar on top, then sections under
/// <see cref="EmevdPropertySections"/> headers. Each arg is one row of name and value, with what the value means or
/// refers to on a second line under the input.
/// </para>
/// </summary>
public class EmevdProperties
{
    private readonly EmevdEditorView View;

    /// <summary>Filters the detail rows, args and parameters shown (kept while the selection changes)</summary>
    private string Search = "";

    /// <summary>The right-click list on linked args' descriptions</summary>
    private readonly EmevdRolePicker RolePicker;

    public EmevdProperties(EmevdEditorView view)
    {
        View = view;
        RolePicker = new EmevdRolePicker(view);
    }

    private EmevdCatalog Catalog => View.Project.Handler.EmevdData?.Catalog;

    public void Draw()
    {
        GUI.TitleHeader(LOC.Get("EMEVD_Properties_Header"), LOC.Get("EMEVD_Properties_Header_TT"));

        DrawFilterBar();

        ImGui.BeginChild("emevdProperties", Vector2.Zero, ImGuiChildFlags.Borders);

        var selection = View.Selection;
        var script = View.BlockView.CurrentScript;

        if (selection.SelectedEvent == null || script == null || script.Event != selection.SelectedEvent)
        {
            ImGui.TextDisabled(LOC.Get("EMEVD_Properties_Nothing"));
        }
        else if (selection.InstructionIndex < 0)
        {
            DrawEvent(script);
        }
        else
        {
            // Several lines: block edits act on all of them; the fields below are the primary line's
            if (selection.Count > 1)
            {
                ImGui.TextColored(UI.Current.ImGui_AliasName_Text, LOC.Get("EMEVD_Properties_Many", selection.Count));
                GUI.Tooltip(LOC.Get("EMEVD_Properties_Many_TT"));
                ImGui.Separator();
            }

            DrawInstruction(script, script.Lines[selection.InstructionIndex]);
        }

        ImGui.EndChild();
    }

    /// <summary>The cog menu with the column toggles, then the search bar. The window has no quick actions.</summary>
    private void DrawFilterBar()
    {
        EditorQuickBar.BeginHeader("emevdPropertiesFilter");

        if (EditorQuickBar.CogMenu("emevdPropertiesCogMenu"))
        {
            EditorQuickBar.Checkbox("EMEVD_Properties_Show_Type_Column", "emevdShowTypeColumn",
                ref CFG.Current.EmevdEditor.EmevdEditor_Properties_Display_Type_Column, "EMEVD_Properties_Show_Type_Column_TT");

            ImGui.EndPopup();
        }

        ImGui.SameLine();
        ImGui.AlignTextToFramePadding();
        EditorFilters.DisplaySearchbarSizeToggle();

        ImGui.AlignTextToFramePadding();
        EditorFilters.ApplySearchbarWidth();
        ImGui.InputTextWithHint("##emevdPropertiesSearch", LOC.Get("EMEVD_Properties_Search_Hint"), ref Search, 255);
        GUI.Tooltip(LOC.Get("EMEVD_Properties_Search_TT"));

        ImGui.SameLine();
        EditorQuickBar.ClearSearch("emevdPropertiesSearchClear", ref Search);

        EditorQuickBar.EndHeader();
    }

    private bool Matches(string text, string alias = "", string secondary = "")
    {
        return EditorFilters.IsMatch(Search, text ?? "", false, alias ?? "", rawSecondaryText: secondary ?? "");
    }

    //------------------------------
    // Event header
    //------------------------------
    private void DrawEvent(EmevdScript script)
    {
        var ev = script.Event;

        if (EmevdPropertySections.Header(EmevdPropertySections.DetailsKey, LOC.Get("EMEVD_Properties_Section_Details"),
                LOC.Get("EMEVD_Properties_Section_Event_TT")))
        {
            if (BeginDetailsTable("emevdEventProps"))
            {
                Row(LOC.Get("EMEVD_Properties_Event_ID"), ev.ID.ToString());
                Row(LOC.Get("EMEVD_Properties_Event_Name"), string.IsNullOrEmpty(ev.Name) ? "-" : ev.Name);

                var restLabel = LOC.Get("EMEVD_Properties_Event_Rest");
                if (Matches(restLabel, secondary: EmevdFormat.RestBehavior(ev.RestBehavior)))
                {
                    ImGui.TableNextRow();
                    ImGui.TableNextColumn();
                    ImGui.AlignTextToFramePadding();
                    ImGui.TextDisabled(restLabel);
                    ImGui.TableNextColumn();
                    DrawRest(ev);
                }

                Row(LOC.Get("EMEVD_Properties_Event_Instructions"), ev.Instructions.Count.ToString());
                Row(LOC.Get("EMEVD_Properties_Event_Parameters"), ev.Parameters.Count.ToString());

                ImGui.EndTable();
            }
        }

        if (ev.Parameters.Count == 0)
            return;

        if (!EmevdPropertySections.Header(EmevdPropertySections.ParametersKey, LOC.Get("EMEVD_Properties_Parameter_Table"),
                LOC.Get("EMEVD_Properties_Parameter_Table_TT"), ev.Parameters.Count))
            return;

        if (ImGui.BeginTable("emevdEventParams", 4, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg))
        {
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Properties_Col_Slot"));
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Properties_Col_Line"));
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Properties_Col_Target"));
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Properties_Col_Arg"));
            ImGui.TableHeadersRow();

            for (var i = 0; i < ev.Parameters.Count; i++)
            {
                var p = ev.Parameters[i];
                var line = p.InstructionIndex >= 0 && p.InstructionIndex < script.Lines.Count ? script.Lines[(int)p.InstructionIndex] : null;
                var arg = line?.Decoded.Args.FirstOrDefault(a => a.Offset == p.TargetStartByte);
                var slotName = EmevdScript.SlotName(p.SourceStartByte, p.ByteCount);
                var argName = arg?.Def != null ? EmevdFormat.ArgName(arg.Value) : null;

                // A parameter matches by its arg, its instruction or its slot
                if (!Matches(argName ?? "", line?.Name ?? "", slotName))
                    continue;

                ImGui.TableNextRow();
                ImGui.TableNextColumn();
                ImGui.TextColored(EmevdFormat.ParamChipColor, slotName);

                ImGui.TableNextColumn();
                if (line != null)
                {
                    if (ImGui.Selectable($"{p.InstructionIndex} {line.Name}##emevdParamLine{i}"))
                    {
                        View.Selection.SelectInstruction(line.Index);
                        View.Selection.ScrollToInstruction = true;
                    }
                }
                else
                {
                    ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, p.InstructionIndex.ToString());
                }

                ImGui.TableNextColumn();
                ImGui.Text($"+{p.TargetStartByte:X2}");

                ImGui.TableNextColumn();
                if (argName != null)
                    ImGui.Text(argName);
                else
                    ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Properties_Param_No_Arg"));
            }

            ImGui.EndTable();
        }
    }

    private void DrawRest(EMEVD.Event ev)
    {
        ImGui.SetNextItemWidth(-1);
        if (!ImGui.BeginCombo("##emevdRest", EmevdFormat.RestBehavior(ev.RestBehavior)))
        {
            GUI.Tooltip(LOC.Get("EMEVD_Edit_Rest_TT"));
            return;
        }

        foreach (var rest in Enum.GetValues<EMEVD.Event.RestBehaviorType>())
        {
            if (ImGui.Selectable(EmevdFormat.RestBehavior(rest), rest == ev.RestBehavior) && rest != ev.RestBehavior)
                View.Edit(new EmevdValueChange<EMEVD.Event.RestBehaviorType>(View.Selection.SelectedFile, () => ev.RestBehavior, v => ev.RestBehavior = v, rest));
        }

        ImGui.EndCombo();
    }

    //------------------------------
    // Instruction
    //------------------------------
    private void DrawInstruction(EmevdScript script, EmevdLine line)
    {
        var def = line.Decoded.Def;

        // Above the sections, so collapsing one never hides them: why the args can't be shown, and the jump to a
        // called event
        if (!line.Decoded.Fits && def != null)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, line.Decoded.Problem);

        if (line.Kind == EmevdBlockKind.Call && !line.CallTargetIsParam && line.CallTarget >= 0)
            DrawCall(line);

        if (EmevdPropertySections.Header(EmevdPropertySections.DetailsKey, LOC.Get("EMEVD_Properties_Section_Details"),
                LOC.Get("EMEVD_Properties_Section_Details_TT")))
        {
            DrawInstructionDetails(line, def);
        }

        if (line.Decoded.Fits && line.Decoded.Args.Count > 0)
        {
            if (EmevdPropertySections.Header(EmevdPropertySections.ArgumentsKey, LOC.Get("EMEVD_Properties_Section_Args"),
                    LOC.Get("EMEVD_Properties_Section_Args_TT"), line.Decoded.Args.Count))
            {
                DrawArgs(script, line);
            }
        }

        if (EmevdPropertySections.Header(EmevdPropertySections.RawKey, LOC.Get("EMEVD_Properties_Raw"),
                LOC.Get("EMEVD_Properties_Section_Raw_TT")))
        {
            DrawRaw(line);
        }
    }

    private void DrawInstructionDetails(EmevdLine line, EmevdInstrDef def)
    {
        if (BeginDetailsTable("emevdInstrProps"))
        {
            Row(LOC.Get("EMEVD_Properties_Line"), line.Index.ToString());
            Row(LOC.Get("EMEVD_Properties_Key"), line.Key);

            if (def != null)
            {
                Row(LOC.Get("EMEVD_Properties_Name"), def.HasName ? def.Name : LOC.Get("EMEVD_Properties_Unnamed"));
                if (!string.IsNullOrEmpty(def.JapaneseName))
                    Row(LOC.Get("EMEVD_Properties_Japanese_Name"), def.JapaneseName);
                Row(LOC.Get("EMEVD_Properties_Class"), def.Class.DisplayName);
                Row(LOC.Get("EMEVD_Properties_Confidence"), def.Confidence, LOC.Get($"EMEVD_Confidence_{def.Confidence}_TT"));
                if (!string.IsNullOrEmpty(def.Source))
                    Row(LOC.Get("EMEVD_Properties_Source"), def.Source);
                if (!string.IsNullOrEmpty(def.Exe))
                    Row(LOC.Get("EMEVD_Properties_Exe"), def.Exe);
                if (!string.IsNullOrEmpty(def.NameSource))
                    Row(LOC.Get("EMEVD_Properties_Name_Source"), def.NameSource);
                Row(LOC.Get("EMEVD_Properties_Uses"), def.Uses.ToString());
            }
            else
            {
                Row(LOC.Get("EMEVD_Properties_Name"), LOC.Get("EMEVD_Properties_No_Layout"));
            }

            if (line.Instr.Layer != null)
                Row(LOC.Get("EMEVD_Properties_Layer"), $"0x{line.Instr.Layer.Value:X8}");

            ImGui.EndTable();
        }

        // The definition's notes (e.g. types narrowed to the exe's reads) belong to the details
        if (!string.IsNullOrEmpty(def?.Warnings))
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, def.Warnings);
    }

    private void DrawArgs(EmevdScript script, EmevdLine line)
    {
        if (line.Kind is EmevdBlockKind.Skip or EmevdBlockKind.Goto)
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Edit_Flow_Arg_Warning"));

        var showType = CFG.Current.EmevdEditor.EmevdEditor_Properties_Display_Type_Column;
        var columns = showType ? 3 : 2;

        // The column count is in the ID, so each layout keeps its own column widths
        if (!ImGui.BeginTable($"emevdArgs{columns}", columns,
                ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.BordersOuter | ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable))
            return;

        ImGui.TableSetupColumn(LOC.Get("EMEVD_Properties_Col_Arg"), ImGuiTableColumnFlags.WidthStretch, 0.4f);
        if (showType)
            ImGui.TableSetupColumn(LOC.Get("EMEVD_Properties_Col_Type"), ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableSetupColumn(LOC.Get("EMEVD_Properties_Col_Value"), ImGuiTableColumnFlags.WidthStretch, 0.6f);

        for (var a = 0; a < line.Decoded.Args.Count; a++)
            DrawArg(script, line, line.Decoded.Args[a], a, showType);

        ImGui.EndTable();
    }

    /// <summary>
    /// One arg: its name (and type), then the value box with the parameter slot beside it, and under them what the
    /// value means (enum combo or name) or refers to (role link), as the Param Editor puts hints under a field.
    /// </summary>
    private void DrawArg(EmevdScript script, EmevdLine line, EmevdArg arg, int index, bool showType)
    {
        var name = EmevdFormat.ArgName(arg);
        var typeName = EmevdDecoded.TypeName(arg.Type);

        if (!Matches(name, arg.Def.JapaneseName, typeName))
            return;

        ImGui.TableNextRow();

        //------------------------------
        // Name
        //------------------------------
        ImGui.TableNextColumn();
        ImGui.AlignTextToFramePadding();
        ImGui.Text(name);
        var tt = $"+{arg.Offset:X2}";
        if (!string.IsNullOrEmpty(arg.Def.JapaneseName))
            tt += $"\n{arg.Def.JapaneseName}";
        if (arg.Def.Optional)
            tt += "\n" + LOC.Get("EMEVD_Properties_Arg_Optional_TT");
        if (arg.Def.Inferred)
            tt += "\n" + LOC.Get("EMEVD_Properties_Arg_Inferred_TT");
        GUI.Tooltip(tt);

        //------------------------------
        // Type
        //------------------------------
        if (showType)
        {
            ImGui.TableNextColumn();
            ImGui.AlignTextToFramePadding();
            ImGui.TextDisabled(typeName);
        }

        //------------------------------
        // Value
        //------------------------------
        ImGui.TableNextColumn();

        var e = Catalog?.FindEnum(arg.Def.EnumKey);
        var hasEnum = e != null && e.Values.Count > 0;
        var linked = line.Params.ContainsKey(arg.Offset);

        // Line 1: the value box, then the parameter slot combo at the cell's right edge
        var spacing = ImGui.GetStyle().ItemSpacing.X;
        var avail = ImGui.GetContentRegionAvail().X;
        var slotWidth = MathF.Max(avail * 0.35f, ImGui.GetFrameHeight() * 4);
        var valueWidth = MathF.Max(avail - slotWidth - spacing, ImGui.GetFrameHeight());
        var startX = ImGui.GetCursorPosX();

        // Linked: the slot pill; enum: the raw number (the combo goes under it); otherwise the typed box
        if (hasEnum && !linked)
            View.ArgEditor.RawInt($"##argRaw{index}", line, arg, valueWidth);
        else
            View.ArgEditor.Value($"##argValue{index}", line, arg, valueWidth);

        ImGui.SameLine();
        ImGui.SetCursorPosX(startX + valueWidth + spacing);
        View.ArgEditor.Slot($"##argSlot{index}", script, line, arg, slotWidth);

        // Line 2: what the value means or refers to
        if (hasEnum && !linked)
        {
            View.ArgEditor.Value($"##argEnum{index}", line, arg, -1);
            GUI.Tooltip(e.DisplayName);
        }
        else if (e != null)
        {
            var valueName = e.ValueName(arg.Int);
            if (valueName != null)
                ImGui.TextDisabled(valueName);
            else
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Properties_Enum_Unknown"));

            GUI.Tooltip(e.DisplayName);
        }
        else if (arg.Def.Role != EmevdArgRole.None)
        {
            // What the value refers to, with a link to the editor that owns it. The link and marker are skipped for a
            // linked arg, so only join their line when one was drawn: otherwise SameLine would join the slot combo at
            // the cell's right edge, leaving the wrapped text almost no width (a character per line)
            var lineStart = ImGui.GetCursorPosY();
            View.RoleLinks.Button($"argRoleLink{index}", line, arg);
            View.RoleLinks.FlagMarker(line, arg);
            if (ImGui.GetCursorPosY() != lineStart)
                ImGui.SameLine();
            ImGui.TextWrapped(View.RoleLinks.Describe(line, arg) ?? EmevdRoleLinks.RoleName(arg.Def.Role));

            var canPick = EmevdRolePicker.CanPick(line, arg);
            var targets = View.RoleLinks.ArgTargets(View.Selection.SelectedFile, line, arg);

            var roleTooltip = LOC.Get("EMEVD_Role_Source_TT", EmevdRoleLinks.RoleName(arg.Def.Role), arg.Def.RoleSource ?? "-");
            if (canPick)
                roleTooltip += "\n\n" + LOC.Get("EMEVD_Picker_Hint_TT");
            if (targets.Count > 0 && RefUi.Hint(View.Project, targets[0]) is { } hint)
                roleTooltip += "\n" + hint;
            GUI.Tooltip(roleTooltip);

            if (canPick)
            {
                // Right-click: go to the entry, or pick another from the list (which also lists the reference's
                // actions); Ctrl+click: the reference's default action
                RolePicker.ContextMenu($"arg{index}", line, arg, targets);
                if (targets.Count > 0 && ImGui.IsItemClicked(ImGuiMouseButton.Left) && InputManager.HasCtrlDown())
                    RefActions.RunDefault(View.Project, targets[0]);
            }
            else
            {
                // Ctrl+click: the default action; right-click: every action
                RefUi.Item(View.Project, targets, $"emevdPropArg{index}", tooltip: false);
            }
        }
    }

    private void DrawRaw(EmevdLine line)
    {
        if (line.Decoded.Fits)
        {
            ImGui.TextWrapped(EmevdFormat.Hex(line.Instr.ArgData));
        }
        else if (line.Instr.ArgData?.Length > 0)
        {
            // Undecoded instructions can still be edited byte by byte, at their length
            GUI.Tooltip(LOC.Get("EMEVD_Edit_Raw_TT"));
            if (View.Input.HexBytes("##emevdRawBytes", EmevdFormat.Hex(line.Instr.ArgData), out var bytes, -1))
            {
                if (bytes.Length != line.Instr.ArgData.Length)
                    Smithbox.Log(this, LOC.Get("EMEVD_Edit_Raw_Length", line.Instr.ArgData.Length), Microsoft.Extensions.Logging.LogLevel.Warning);
                else
                    View.Edit(new EmevdArgChange(View.Selection.SelectedFile, line.Instr, 0, bytes));
            }
        }
    }

    private void DrawCall(EmevdLine line)
    {
        var (file, ev) = View.BlockView.ResolveCall(line);

        if (ev == null)
        {
            ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("EMEVD_Properties_Call_Missing", line.CallTarget));
            return;
        }

        if (ImGui.Button($"{Icons.LongArrowRight} {LOC.Get("EMEVD_Properties_Call_Go", file.Name, EmevdFormat.EventLabel(ev))}##emevdCallGo"))
            View.Selection.JumpTo(file, ev);
    }

    //------------------------------
    // Detail rows
    //------------------------------
    private static bool BeginDetailsTable(string id)
    {
        if (!ImGui.BeginTable(id, 2, ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.RowBg))
            return false;

        ImGui.TableSetupColumn("name", ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableSetupColumn("value", ImGuiTableColumnFlags.WidthStretch);
        return true;
    }

    private void Row(string name, string value, string tooltip = null)
    {
        if (!Matches(name, secondary: value))
            return;

        ImGui.TableNextRow();
        ImGui.TableNextColumn();
        ImGui.TextDisabled(name);
        ImGui.TableNextColumn();
        ImGui.TextWrapped(value ?? "");

        if (tooltip != null)
            GUI.Tooltip(tooltip);
    }
}
