using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using System.Globalization;
using System.Numerics;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// The selected tree item. For an action: its named fields, properties and section10 lists through the
/// schema, in fxr-main's display units (seconds, degrees, ...), with a raw view of the stored words.
/// Fields and constant properties can be edited here; a property's name (or a keyframed property's summary) opens
/// it in the Curve Editor, where its keys, function and modifiers are edited.
/// </summary>
public partial class FxInspector
{
    private readonly FxEditorView Editor;

    // Text inputs keep their value here while being typed in, and commit once when they lose focus,
    // so one edit is one undo step
    private readonly Dictionary<string, object> Pending = new();

    public FxInspector(FxEditorView editor)
    {
        Editor = editor;
    }

    private FxData Data => Editor.Data;

    public void Display()
    {
        GUI.TitleHeader(LOC.Get("FX_Inspector_Header"), LOC.Get("FX_Inspector_Header_TT"));

        // Cog: the inspector's display options (it has no actions, so no quick action bar)
        EditorQuickBar.BeginHeader("fxEditor_Inspector");
        CogMenu();
        EditorQuickBar.EndHeader();

        ImGui.BeginChild("FxInspectorSection", ImGuiChildFlags.Borders);

        var entry = Editor.Selection.Entry;
        var item = Editor.Selection.Item;

        // FXR3 state conditions are edited as FXR3 data; everything else goes through the format-neutral model
        if (item is FxrState state && entry?.Fxr != null)
            DisplayState(entry, state);
        else switch (Editor.Selection.ModelItem)
        {
            case Model.IFxAction action when entry != null:
                DisplayAction(entry, action);
                break;
            case Model.IFxNode node:
                DisplayNode(node);
                break;
            case Model.IFxConfig config:
                GUI.WrappedText(LOC.Get("FX_Inspector_Config", FxNames.Config(config), config.Actions.Count));
                break;
            case Model.IFxState modelState when entry != null:
                DisplayModelState(entry, modelState);
                break;
            default:
                GUI.WrappedText(LOC.Get("FX_Inspector_No_Selection"));
                break;
        }

        DisplayResourceImportModal();

        ImGui.EndChild();
    }

    // ---------------------------------------------------------------- states

    private static readonly (short Type, string Key)[] OperandTypes =
    {
        (-1, "FX_Operand_Type_StateTime"),
        (-4, "FX_Operand_Type_Literal"),
        (-3, "FX_Operand_Type_External"),
        (-2, "FX_Operand_Type_UnkMinus2"),
    };

    private static readonly string[] Operators = { "==", "!=", "<", "<=" };

    /// <summary>
    /// The state's conditions, checked in order each update: the first that holds moves the effect to its target
    /// state (or ends it). Each condition is "left operator right → target", every part editable.
    /// </summary>
    private void DisplayState(FxEntry entry, FxrState state)
    {
        var fxr = entry.Fxr;
        int stateIndex = fxr.States.IndexOf(state);
        if (stateIndex < 0)
        {
            GUI.WrappedText(LOC.Get("FX_Inspector_No_Selection"));
            return;
        }

        GUI.SimpleHeader(LOC.Get("FX_Inspector_State_Header", stateIndex), LOC.Get("FX_Inspector_State_Header_TT"));
        if (stateIndex == 0)
            GUI.WrappedText(LOC.Get("FX_Inspector_State_Start"));

        var users = FXR.Walk(fxr.Root).Count(n => FxNames.StateConfigMap(n) is { Count: > 0 } m
            && FxEffectDef.ConfigIndexFor(m, n.Configs.Count, stateIndex) != FxEffectDef.ConfigIndexFor(m, n.Configs.Count, 0));
        if (stateIndex > 0)
            GUI.WrappedText(LOC.Get("FX_Inspector_State_Config_Changes", users));

        // Conditions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Inspector_Conditions_Header"), LOC.Get("FX_Inspector_Conditions_Header_TT"));
        if (state.Conditions.Count == 0)
            GUI.WrappedText(LOC.Get("FX_Inspector_No_Conditions"));

        // Edits run against the condition at an index, looked up again when applied (and on redo)
        void Edit(Action<FxrStateCondition> change, int ci) =>
            Editor.ActionManager.ExecuteAction(new FxStatesAction(Data.Bank, entry, f =>
            {
                var s = f.States[stateIndex];
                if (ci < s.Conditions.Count)
                    change(s.Conditions[ci]);
            }));

        void EditList(Action<List<FxrStateCondition>> change) =>
            Editor.ActionManager.ExecuteAction(new FxStatesAction(Data.Bank, entry, f => change(f.States[stateIndex].Conditions)));

        for (int ci = 0; ci < state.Conditions.Count; ci++)
        {
            var c = state.Conditions[ci];
            int index = ci;
            ImGui.PushID($"fxCondition_{ci}");

            ImGui.Separator();
            ImGui.TextUnformatted(LOC.Get("FX_Inspector_Condition", ci + 1, FxNames.Condition(c)));

            // Order and removal
            ImGui.SameLine();
            ImGui.BeginDisabled(ci == 0);
            if (ImGui.ArrowButton("##up", ImGuiDir.Up))
                EditList(l => (l[index - 1], l[index]) = (l[index], l[index - 1]));
            ImGui.EndDisabled();
            ImGui.SameLine();
            ImGui.BeginDisabled(ci == state.Conditions.Count - 1);
            if (ImGui.ArrowButton("##down", ImGuiDir.Down))
                EditList(l => (l[index + 1], l[index]) = (l[index], l[index + 1]));
            ImGui.EndDisabled();
            ImGui.SameLine();
            if (ImGui.Button($"{Icons.Minus}##remove"))
                EditList(l => l.RemoveAt(index));
            GUI.Tooltip(LOC.Get("FX_Inspector_Condition_Remove_TT"));

            if (ImGui.BeginTable("##conditionTable", 2, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV))
            {
                ImGui.TableSetupColumn("##name", ImGuiTableColumnFlags.WidthStretch, 0.4f);
                ImGui.TableSetupColumn("##value", ImGuiTableColumnFlags.WidthStretch, 0.6f);

                DisplayOperand(LOC.Get("FX_Inspector_Condition_Left"), "left", c.Left, (o, apply) => Edit(x => apply(x.Left), index));

                // Operator
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.TextUnformatted(LOC.Get("FX_Inspector_Condition_Operator"));
                ImGui.TableSetColumnIndex(1);
                ImGui.SetNextItemWidth(-1);
                if (ImGui.BeginCombo("##operator", c.Operator < Operators.Length ? Operators[c.Operator] : c.Operator.ToString()))
                {
                    for (byte op = 0; op < Operators.Length; op++)
                    {
                        byte value = op;
                        if (ImGui.Selectable($"{Operators[op]}##op{op}", c.Operator == op) && c.Operator != op)
                            Edit(x => x.Operator = value, index);
                    }
                    ImGui.EndCombo();
                }

                DisplayOperand(LOC.Get("FX_Inspector_Condition_Right"), "right", c.Right, (o, apply) => Edit(x => apply(x.Right), index));

                // Target
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);
                ImGui.TextUnformatted(LOC.Get("FX_Inspector_Condition_Target"));
                GUI.Tooltip(LOC.Get("FX_Inspector_Condition_Target_TT"));
                ImGui.TableSetColumnIndex(1);
                ImGui.SetNextItemWidth(-1);
                string TargetName(int t) => t < 0 ? LOC.Get("FX_Condition_End") : LOC.Get("FX_Condition_State", t);
                if (ImGui.BeginCombo("##target", TargetName(c.TargetState)))
                {
                    for (int t = -1; t < fxr.States.Count; t++)
                    {
                        int value = t;
                        if (ImGui.Selectable($"{TargetName(t)}##target{t}", c.TargetState == t) && c.TargetState != t)
                            Edit(x => x.TargetState = value, index);
                    }
                    ImGui.EndCombo();
                }
                if (c.TargetState >= fxr.States.Count)
                    ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("FX_Inspector_Condition_Target_Missing"));

                ImGui.EndTable();
            }

            ImGui.PopID();
        }

        GUI.Spacer();
        if (ImGui.Button($"{Icons.Plus} {LOC.Get("FX_Inspector_Condition_Add")}##fxConditionAdd"))
            EditList(l => l.Add(FxStateOps.NewCondition()));
        GUI.Tooltip(LOC.Get("FX_Inspector_Condition_Add_TT"));
    }

    /// <summary>One side of a condition: its kind, and the number or external value id it reads.</summary>
    private void DisplayOperand(string label, string id, FxrOperand o, Action<FxrOperand, Action<FxrOperand>> edit)
    {
        ImGui.TableNextRow();
        ImGui.TableSetColumnIndex(0);
        ImGui.TextUnformatted(label);
        ImGui.TableSetColumnIndex(1);

        var current = OperandTypes.FirstOrDefault(t => t.Type == o.Type);
        ImGui.SetNextItemWidth(-1);
        if (ImGui.BeginCombo($"##{id}Type", current.Key != null ? LOC.Get(current.Key) : LOC.Get("FX_Operand_Unknown", o.Type)))
        {
            foreach (var (type, key) in OperandTypes)
            {
                short value = type;
                if (ImGui.Selectable($"{LOC.Get(key)}##{id}Type{type}", o.Type == type) && o.Type != type)
                    edit(o, x => FxStateOps.SetOperandType(x, value));
                if (ImGui.IsItemHovered())
                    ImGui.SetTooltip(LOC.Get($"{key}_TT"));
            }
            ImGui.EndCombo();
        }

        string key2 = $"##fxCondition_{id}_{o.GetHashCode()}";
        if (o.Type == -4)
        {
            float v = Pending.TryGetValue(key2, out var p) ? (float)p : o.FloatValue;
            ImGui.SetNextItemWidth(-1);
            if (ImGui.InputFloat(key2, ref v, 0, 0, "%.4g"))
                Pending[key2] = v;
            float final = v;
            CommitOnDeactivate(key2, () => edit(o, x => { x.HasValue = true; x.FloatValue = final; }));
        }
        else if (o.Type == -3)
        {
            int v = Pending.TryGetValue(key2, out var p) ? (int)p : o.IntValue;
            ImGui.SetNextItemWidth(-1);
            if (ImGui.InputInt(key2, ref v))
                Pending[key2] = v;
            int final = v;
            CommitOnDeactivate(key2, () => edit(o, x => { x.HasValue = true; x.IntValue = final; }));
            GUI.Tooltip(LOC.Get("FX_Inspector_Condition_External_TT"));
        }
    }

    /// <summary>
    /// A state through the model (DLSE; FXR3 states have their own editor above): its exits, edited in place (target,
    /// operators, numbers, argument evaluators; decision §8.7 of the FFX plan), and its actions.
    /// </summary>
    private void DisplayModelState(FxEntry entry, Model.IFxState state)
    {
        GUI.SimpleHeader(LOC.Get("FX_Inspector_State_Header", state.Index), LOC.Get("FX_Inspector_Ffx_State_TT"));
        if (state.Transitions.Count == 0)
            GUI.WrappedText(LOC.Get("FX_Inspector_State_No_Exits"));

        var transitions = state.Transitions;
        for (int x = 0; x < transitions.Count; x++)
        {
            var t = transitions[x];
            GUI.Spacer();
            GUI.WrappedText(LOC.Get("FX_Inspector_Exit", x + 1, FxNames.Condition(t)));
            if (t is Model.IFxEditableTransition editable)
                DisplayExitEditor(entry, editable, t, $"x{state.Index}_{x}");
        }

        GUI.Spacer();
        GUI.WrappedText(LOC.Get("FX_Inspector_State_Actions", state.Actions.Count));
        foreach (var action in state.Actions)
            if (ImGui.Selectable($"{FxNames.Action(action)}##fxStateAction_{action.GetHashCode()}"))
                Editor.Selection.SelectItem(action.Source);
    }

    // ---------------------------------------------------------------- DLSE exits

    private void DisplayExitEditor(FxEntry entry, Model.IFxEditableTransition exit, Model.IFxTransition t, string id)
    {
        void Commit(Action change) => Editor.ActionManager.ExecuteAction(new FxEditSnapshotAction(Data.Bank, entry, exit, change));

        ImGui.Indent();

        // Target state
        ImGui.SetNextItemWidth(160 * DPI.UIScale());
        if (ImGui.BeginCombo($"{LOC.Get("FX_Inspector_Exit_Target")}##fxExitTarget_{id}", LOC.Get("FX_Condition_State", t.TargetState)))
        {
            for (int s = 0; s < exit.StateCount; s++)
                if (ImGui.Selectable($"{LOC.Get("FX_Condition_State", s)}##fxExitTarget_{id}_{s}", s == t.TargetState) && s != t.TargetState)
                {
                    int target = s;
                    Commit(() => exit.SetTarget(target));
                }
            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("FX_Inspector_Exit_Target_TT"));

        DisplayExpression(t.Condition, $"{id}_c", Commit);
        ImGui.Unindent();
    }

    /// <summary>One condition node and its operands, indented: operators as combos, numbers and arguments as inputs.</summary>
    private void DisplayExpression(Model.IFxExpression e, string id, Action<Action> commit)
    {
        var editable = e as Model.IFxEditableExpression;
        switch (e.Kind)
        {
            case Model.FxExpressionKind.Compare or Model.FxExpressionKind.And or Model.FxExpressionKind.Or when editable is not { Operators.Count: > 0 }:
            {
                // A fixed part of a packed FXR1 condition (nodes 136–140): its operator is the node type's, but the
                // arguments under it can still be edited
                ImGui.TextUnformatted(e.Operator);
                GUI.Tooltip(LOC.Get("FX_Inspector_Expr_Fixed_TT"));
                ImGui.Indent();
                for (int i = 0; i < e.Operands.Count; i++)
                    DisplayExpression(e.Operands[i], $"{id}_{i}", commit);
                ImGui.Unindent();
                break;
            }
            case Model.FxExpressionKind.Compare or Model.FxExpressionKind.And or Model.FxExpressionKind.Or:
            {
                ImGui.SetNextItemWidth(80 * DPI.UIScale());
                if (ImGui.BeginCombo($"##fxExprOp_{id}", e.Operator))
                {
                    foreach (var op in editable.Operators)
                        if (ImGui.Selectable($"{op}##fxExprOp_{id}_{op}", op == e.Operator) && op != e.Operator)
                        {
                            var chosen = op;
                            commit(() => editable.SetOperator(chosen));
                        }
                    ImGui.EndCombo();
                }
                GUI.Tooltip(LOC.Get(e.Kind == Model.FxExpressionKind.Compare ? "FX_Inspector_Expr_Compare_TT" : "FX_Inspector_Expr_Logic_TT"));
                ImGui.Indent();
                for (int i = 0; i < e.Operands.Count; i++)
                    DisplayExpression(e.Operands[i], $"{id}_{i}", commit);
                ImGui.Unindent();
                break;
            }
            case Model.FxExpressionKind.Not:
                ImGui.TextUnformatted(LOC.Get("FX_Inspector_Expr_Not"));
                ImGui.Indent();
                if (e.Operands.Count == 1)
                    DisplayExpression(e.Operands[0], $"{id}_0", commit);
                ImGui.Unindent();
                break;
            case Model.FxExpressionKind.Constant when editable != null:
            {
                string key = $"##fxExprConst_{id}";
                int v = Pending.TryGetValue(key, out var p) ? (int)p : (int)(e.Value ?? 0);
                ImGui.SetNextItemWidth(120 * DPI.UIScale());
                if (ImGui.InputInt($"{LOC.Get("FX_Inspector_Expr_Number")}{key}", ref v))
                    Pending[key] = v;
                int typed = v;
                CommitOnDeactivate(key, () => { if (typed != (int)(e.Value ?? 0)) commit(() => editable.SetValue(typed)); });
                break;
            }
            case Model.FxExpressionKind.ArgumentA or Model.FxExpressionKind.ArgumentB when editable != null:
            {
                ImGui.TextUnformatted(FxNames.Expression(e));
                GUI.Tooltip(LOC.Get("FX_Inspector_Expr_Argument_TT"));
                string key = $"##fxExprArg_{id}";
                var cur = Pending.TryGetValue(key, out var p) ? (int[])p : new[] { e.Index, (int)(e.Value ?? 0) };
                ImGui.SetNextItemWidth(160 * DPI.UIScale());
                if (ImGui.InputInt2($"{LOC.Get("FX_Inspector_Expr_Argument")}{key}", ref cur[0]))
                    Pending[key] = cur;
                var typed = (int[])cur.Clone();
                CommitOnDeactivate(key, () =>
                {
                    if (typed[0] != e.Index || typed[1] != (int)(e.Value ?? 0))
                        commit(() => editable.SetArgument(typed[0], typed[1]));
                });
                break;
            }
            default:
                ImGui.TextUnformatted(FxNames.Expression(e));
                break;
        }
    }

    private void DisplayNode(Model.IFxNode node)
    {
        int configs = node is Model.IFxConfigured c ? c.Configs.Count : 0;
        GUI.WrappedText(LOC.Get("FX_Inspector_Node", FxNames.Node(node), configs, node.Actions.Count, node.Children.Count));

        // DLSE: the effect's resource lists, kept by saves (which only append ids an edit introduces)
        if (node is Model.IFxResourceLists lists)
        {
            GUI.Spacer();
            GUI.SimpleHeader(LOC.Get("FX_Inspector_Resources_Header"), LOC.Get("FX_Inspector_Resources_Header_TT"));
            if (ImGui.BeginTable("fxResourceLists", 2, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV))
            {
                ImGui.TableSetupColumn("##kind", ImGuiTableColumnFlags.WidthStretch, 0.3f);
                ImGui.TableSetupColumn("##ids", ImGuiTableColumnFlags.WidthStretch, 0.7f);
                foreach (var (kind, ids) in lists.ResourceLists)
                {
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    ImGui.TextUnformatted(LOC.Get($"FX_Resource_List_{kind}"));
                    ImGui.TableSetColumnIndex(1);
                    ImGui.TextWrapped(ids.Count == 0 ? "—" : string.Join(", ", ids));
                }
                ImGui.EndTable();
            }
        }
    }

    // ---------------------------------------------------------------- cog menu

    private void CogMenu()
    {
        if (!EditorQuickBar.CogMenu("fxInspectorCogMenu"))
            return;

        EditorQuickBar.Checkbox("FX_Cog_Show_Descriptions", "fxCogDescriptions",
            ref CFG.Current.FxEditor.FxEditor_Inspector_Show_Descriptions, "FX_Cog_Show_Descriptions_TT");

        EditorQuickBar.Checkbox("FX_Cog_Show_Raw", "fxCogShowRaw",
            ref CFG.Current.FxEditor.FxEditor_Inspector_Show_Raw, "FX_Inspector_Show_Raw_TT");

        EditorQuickBar.Checkbox("FX_Cog_Show_Unknown", "fxCogShowUnknown",
            ref CFG.Current.FxEditor.FxEditor_Inspector_Show_Unknown, "FX_Inspector_Show_Unknown_TT");

        ImGui.EndPopup();
    }

    // ---------------------------------------------------------------- actions

    private void DisplayAction(FxEntry entry, Model.IFxAction action)
    {
        // Action
        GUI.SimpleHeader(LOC.Get("FX_Inspector_Action_Header"), LOC.Get("FX_Inspector_Action_Header_TT"));
        GUI.WrappedText(action.Name != null ? $"{action.Name} ({action.TypeId})" : LOC.Get("FX_Action_Unknown", action.TypeId));
        if (action.Slot != null)
            GUI.WrappedText(LOC.Get("FX_Inspector_Slot", action.Slot));
        if (action.Description != null && CFG.Current.FxEditor.FxEditor_Inspector_Show_Descriptions)
            GUI.WrappedTextColored(UI.Current.ImGui_Default_Text_Color with { W = 0.75f }, action.Description);

        if (!action.IsTyped)
        {
            GUI.Spacer();
            GUI.WrappedText(!action.HasLayout
                ? LOC.Get("FX_Inspector_No_Layout", Data.Game)
                : LOC.Get("FX_Inspector_Does_Not_Fit"));
            DisplayRaw(action);
            return;
        }

        if (CFG.Current.FxEditor.FxEditor_Inspector_Show_Raw)
        {
            DisplayRaw(action);
            return;
        }

        var values = action.Values;
        var known = values.Where(v => !v.IsUnknown).ToList();
        var unknown = values.Where(v => v.IsUnknown).ToList();

        // Values
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Inspector_Values_Header"), LOC.Get("FX_Inspector_Values_Header_TT"));
        DisplayValueTable("fxKnownValues", entry, action, known);

        // Unknown values
        if (unknown.Count > 0)
        {
            GUI.Spacer();
            GUI.ConditionalHeader(LOC.Get("FX_Inspector_Unknown_Header"), LOC.Get("FX_Inspector_Unknown_Header_TT"),
                ref CFG.Current.FxEditor.FxEditor_Inspector_Show_Unknown);
            if (CFG.Current.FxEditor.FxEditor_Inspector_Show_Unknown)
                DisplayValueTable("fxUnknownValues", entry, action, unknown);
        }
    }

    private void DisplayValueTable(string id, FxEntry entry, Model.IFxAction action, List<Model.IFxValue> values)
    {
        if (!ImGui.BeginTable(id, 2, ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV))
            return;

        ImGui.TableSetupColumn("##name", ImGuiTableColumnFlags.WidthStretch, 0.4f);
        ImGui.TableSetupColumn("##value", ImGuiTableColumnFlags.WidthStretch, 0.6f);

        foreach (var value in values)
        {
            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            string name = value.Name;
            bool stored = value.IsStored;
            var label = FxNames.Pretty(name);
            if (value.Kind == Model.FxValueKind.Curve)
            {
                // Properties open in the Curve Editor
                if (!stored) ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Default_Text_Color with { W = 0.5f });
                if (ImGui.Selectable($"{label}##fxPropSelect_{name}", Editor.Selection.Property == name))
                    {
                        Editor.Selection.SelectProperty(name);
                        Editor.FocusCurveEditor();
                    }
                if (!stored) ImGui.PopStyleColor();
            }
            else if (stored)
                ImGui.TextUnformatted(label);
            else
                ImGui.TextDisabled(label);
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(Tooltip(value));
            // a DLSE slot's value type (constant ↔ sequence …), among the types vanilla uses for it (§21.7)
            if (Data.CanEditDlseStructure && entry?.Ffx != null && action is Model.FfxActionAdapter dlse && value is Model.IFxTypedValue)
                DisplayDlseTypeMenu(entry, dlse, value);

            ImGui.TableSetColumnIndex(1);
            ImGui.SetNextItemWidth(-1);
            switch (value.Kind)
            {
                case Model.FxValueKind.Int or Model.FxValueKind.Float or Model.FxValueKind.Bool or Model.FxValueKind.Vector:
                    DisplayField(entry, action, value);
                    break;
                case Model.FxValueKind.Curve when value is Model.IFxCurveValue curve:
                    DisplayProperty(entry, action, value, curve);
                    break;
                case Model.FxValueKind.IntList when value is Model.IFxListValue lv:
                    var list = lv.GetList();
                    ImGui.TextUnformatted(list == null || list.Count == 0 ? "—" : string.Join(", ", list));
                    break;
                case Model.FxValueKind.Other when action.Source is not FxrAction:
                    DisplayOther(value);
                    break;
            }
        }

        ImGui.EndTable();
    }

    /// <summary>
    /// The right-click menu of a DLSE slot's name: its value type, switched among the types vanilla uses for that slot
    /// (the schema's types) within one family (int, float, colour). The value is kept: a constant becomes one key at 0,
    /// a sequence a constant of its first key (FfxStructure.ChangeType). One undoable structure edit.
    /// </summary>
    private void DisplayDlseTypeMenu(FxEntry entry, Model.FfxActionAdapter action, Model.IFxValue value)
    {
        if (!ImGui.BeginPopupContextItem($"##fxDlseType_{value.Name}"))
            return;
        var view = action.View;
        int index = view.IndexOf(value.Name);
        var list = action.Source switch
        {
            SoulsFormats.FFXDLSE.Action a => a.ParamList,
            SoulsFormats.FFXDLSE.Param38 c => c.ParamList,
            SoulsFormats.FFXDLSE.Param37 e => e.ParamList,
            _ => null,
        };
        var param = list != null && index >= 0 && index < list.Params.Count ? list.Params[index] : null;
        var format = entry.Ffx.Format;

        ImGui.TextDisabled(LOC.Get("FX_Dlse_Value_Type"));
        bool any = false;
        foreach (int t in view.ParamDef(index)?.Types ?? [])
        {
            if (param == null)
                break;
            bool current = t == param.FileType;
            bool can = Model.FfxStructure.CanChangeType(param, t, format);
            if (!current && !can)
                continue;
            any = true;
            var name = Data.FfxSchema?.ValueType(t, Data.FfxGame)?.Name ?? $"{t}";
            if (ImGui.MenuItem($"{name} ({t})##fxDlseType{t}", "", current, can))
            {
                int to = t;
                var p = param;
                Editor.ActionManager.ExecuteAction(new FxDlseStructureAction(Editor, entry,
                    f => Model.FfxStructure.ChangeType(list, list.Params.IndexOf(p), to, f.Format)));
            }
        }
        if (!any)
            ImGui.TextDisabled(LOC.Get("FX_Dlse_Value_Type_None"));
        GUI.Tooltip(LOC.Get("FX_Dlse_Value_Type_TT"));
        ImGui.EndPopup();
    }

    /// <summary>
    /// A value that is neither a number nor a curve (DLSE): a call (selecting it in the tree), an argument the effect
    /// is given, or a value wrapped with a factor.
    /// </summary>
    private void DisplayOther(Model.IFxValue value)
    {
        switch (value)
        {
            case Model.IFxCallValue { Call: { } call }:
                if (ImGui.Selectable($"→ {FxNames.Action(call)}##fxCall_{value.Name}"))
                    Editor.Selection.SelectItem(call.Source);
                GUI.Tooltip(LOC.Get("FX_Inspector_Call_TT"));
                break;
            case Model.IFxWrappedValue { Inner: { } inner } wrapped:
                ImGui.TextUnformatted(LOC.Get("FX_Inspector_Wrapped", Summary(inner), string.Join(", ", wrapped.Factor.Select(F))));
                GUI.Tooltip(LOC.Get("FX_Inspector_Wrapped_TT"));
                break;
            default:
                ImGui.TextUnformatted(Summary(value));
                break;
        }
    }

    /// <summary>One line for any value: its numbers, keys, list, argument or call.</summary>
    private static string Summary(Model.IFxValue value)
    {
        switch (value)
        {
            case Model.IFxArgumentValue arg when arg.ArgumentIndex >= 0 || arg.Extra.Count > 0:
                return LOC.Get("FX_Inspector_Argument_Value", arg.ArgumentIndex, string.Join(", ", arg.Extra));
            case Model.IFxCallValue { Call: { } call }:
                return $"→ {FxNames.Action(call)}";
            case Model.IFxWrappedValue { Inner: { } inner } wrapped:
                return LOC.Get("FX_Inspector_Wrapped", Summary(inner), string.Join(", ", wrapped.Factor.Select(F)));
        }
        switch (value.Kind)
        {
            case Model.FxValueKind.Curve when value is Model.IFxCurveValue cv && cv.GetCurve() is { } curve:
                return LOC.Get("FX_Inspector_Curve_Summary", curve.Function, curve.Keyframes.Count, curve.Loop ? LOC.Get("FX_Inspector_Curve_Loop") : "");
            case Model.FxValueKind.IntList when value is Model.IFxListValue lv:
                return string.Join(", ", lv.GetList() ?? new List<int>());
        }
        return value.Get() is double[] d ? string.Join(", ", d.Select(F)) : "—";
    }

    private static string F(double v) => v.ToString("G6", CultureInfo.InvariantCulture);

    private static string Tooltip(Model.IFxValue value)
    {
        var lines = new List<string> { value.Name };
        if (value.Description != null) lines.Add(value.Description);
        if (value is Model.IFxTypedValue typed)
            lines.Add(LOC.Get("FX_Inspector_Value_Type", typed.TypeName ?? "?", typed.FileType));
        if (value.Argument != null) lines.Add(LOC.Get("FX_Inspector_Argument", value.Argument));
        if (value.IsConverted) lines.Add(LOC.Get("FX_Inspector_Converted"));
        if (!value.IsStored) lines.Add(LOC.Get("FX_Inspector_Not_Stored"));
        return string.Join("\n\n", lines);
    }

    // ---------------------------------------------------------------- fields

    private void DisplayField(FxEntry entry, Model.IFxAction action, Model.IFxValue value)
    {
        string name = value.Name;
        var values = value.Get();
        string id = $"##fxField_{name}";

        // The edit setting the field to some values: committed, or shown live while the value is being edited
        EditorAction Make(double[] newValues)
        {
            var copy = (double[])newValues.Clone();
            return new FxEditValueAction(Data.Bank, entry, action, a => FxEditValueAction.Value(a, name).Set(copy));
        }

        void Commit(double[] newValues) => Editor.ActionManager.ExecuteAction(Make(newValues));

        switch (value.Kind)
        {
            case Model.FxValueKind.Bool:
            {
                bool b = values[0] != 0;
                if (ImGui.Checkbox(id, ref b))
                    Commit(new[] { b ? 1.0 : 0.0 });
                break;
            }
            case Model.FxValueKind.Int when value.Enum != null && value.EnumMembers.Count > 0:
            {
                int cur = (int)values[0];
                var member = value.EnumMembers.FirstOrDefault(m => m.Value == cur);
                var preview = member != null ? $"{member.Name} ({cur})" : cur.ToString();
                if (ImGui.BeginCombo(id, preview))
                {
                    foreach (var m in value.EnumMembers)
                    {
                        if (ImGui.Selectable($"{m.Name} ({m.Value})##{m.Name}", m.Value == cur))
                            Commit(new[] { (double)m.Value });
                        if (m.Description != null && ImGui.IsItemHovered())
                            ImGui.SetTooltip(m.Description);
                    }
                    ImGui.EndCombo();
                }
                break;
            }
            case Model.FxValueKind.Int when value.Resource != null:
                DisplayResource(id, value.Resource, value.TextureType, (int)values[0], v => Commit(new[] { (double)v }));
                break;
            case Model.FxValueKind.Int:
            {
                int v = Pending.TryGetValue(id, out var p) ? (int)p : (int)values[0];
                if (ImGui.InputInt(id, ref v))
                {
                    Pending[id] = v;
                    int live = v;
                    Editor.Live.Show(id, entry, () => Make(new[] { (double)live }));
                }
                CommitOnDeactivate(id, () => Commit(new[] { (double)v }));
                break;
            }
            default:
                DisplayFloats(id, values, value.IsColor, entry, Make);
                break;
        }
    }

    /// <summary>
    /// Float and vector inputs (colour picker for colour values) that commit on deactivation. While being edited, the
    /// value shows in the preview (live editing).
    /// </summary>
    private void DisplayFloats(string id, double[] values, bool isColor, FxEntry entry, Func<double[], EditorAction> make)
    {
        var cur = Pending.TryGetValue(id, out var p) ? (float[])p : values.Select(v => (float)v).ToArray();
        bool changed = false;

        if (cur.Length == 4 && isColor)
        {
            var v = new Vector4(cur[0], cur[1], cur[2], cur[3]);
            changed = ImGui.ColorEdit4(id, ref v, ImGuiColorEditFlags.Float | ImGuiColorEditFlags.Hdr | ImGuiColorEditFlags.AlphaPreviewHalf);
            cur = new[] { v.X, v.Y, v.Z, v.W };
        }
        else
        {
            switch (cur.Length)
            {
                case 1: { float v = cur[0]; changed = ImGui.InputFloat(id, ref v, 0, 0, "%.4g"); cur = new[] { v }; break; }
                case 2: { var v = new Vector2(cur[0], cur[1]); changed = ImGui.InputFloat2(id, ref v, "%.4g"); cur = new[] { v.X, v.Y }; break; }
                case 3: { var v = new Vector3(cur[0], cur[1], cur[2]); changed = ImGui.InputFloat3(id, ref v, "%.4g"); cur = new[] { v.X, v.Y, v.Z }; break; }
                case 4: { var v = new Vector4(cur[0], cur[1], cur[2], cur[3]); changed = ImGui.InputFloat4(id, ref v, "%.4g"); cur = new[] { v.X, v.Y, v.Z, v.W }; break; }
                case > 4:
                {
                    // More than 4 (Bloodborne's two-colour value, 8): rows of 4, edited and committed as one value
                    DisplayFloatRows(id, cur, entry, make);
                    return;
                }
            }
        }

        if (changed)
        {
            Pending[id] = cur;
            var live = cur.Select(f => (double)f).ToArray();
            Editor.Live.Show(id, entry, () => make(live));
        }

        var final = cur;
        CommitOnDeactivate(id, () => Editor.ActionManager.ExecuteAction(make(final.Select(f => (double)f).ToArray())));
    }

    /// <summary>
    /// A value of more than 4 floats as rows of 4 inputs. The rows are one value: it commits when focus leaves all of
    /// them after an edit, and is dropped when it leaves without one (as CommitOnDeactivate does for a single input).
    /// </summary>
    private void DisplayFloatRows(string id, float[] cur, FxEntry entry, Func<double[], EditorAction> make)
    {
        var next = (float[])cur.Clone();
        bool changed = false, active = false, deactivatedAfterEdit = false;
        for (int row = 0; row * 4 < cur.Length; row++)
        {
            int n = Math.Min(4, cur.Length - row * 4);
            var v = new Vector4(cur[row * 4], n > 1 ? cur[row * 4 + 1] : 0, n > 2 ? cur[row * 4 + 2] : 0, n > 3 ? cur[row * 4 + 3] : 0);
            ImGui.SetNextItemWidth(-1);
            if (ImGui.InputFloat4($"{id}_{row}", ref v, "%.4g"))
            {
                changed = true;
                var vs = new[] { v.X, v.Y, v.Z, v.W };
                for (int k = 0; k < n; k++) next[row * 4 + k] = vs[k];
            }
            active |= ImGui.IsItemActive();
            deactivatedAfterEdit |= ImGui.IsItemDeactivatedAfterEdit();
        }

        if (changed)
        {
            Pending[id] = next;
            var live = next.Select(f => (double)f).ToArray();
            Editor.Live.Show(id, entry, () => make(live));
        }
        if (!Pending.ContainsKey(id))
            return;

        var final = next;
        void Commit()
        {
            Editor.Live.Revert(id);
            Editor.ActionManager.ExecuteAction(make(final.Select(f => (double)f).ToArray()));
        }
        if (deactivatedAfterEdit && !active)
        {
            Commit();
            Pending.Remove(id);
            PendingCommits.Remove(id);
        }
        else if (!active && !deactivatedAfterEdit)
        {
            // Focus moved between the rows (no edit), or left without one
            if (!ImGui.IsAnyItemActive())
            {
                Editor.Live.Revert(id);
                Pending.Remove(id);
                PendingCommits.Remove(id);
            }
        }
        else
            PendingCommits[id] = Commit;
    }

    private void CommitOnDeactivate(string id, Action commit)
    {
        if (!Pending.ContainsKey(id))
            return;

        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            // The live change comes off first, so the committed step records the value from before the edit
            Editor.Live.Revert(id);
            commit();
            Pending.Remove(id);
            PendingCommits.Remove(id);
        }
        else if (!ImGui.IsItemActive() && !ImGui.IsItemDeactivated())
        {
            // Focus went elsewhere without an edit
            Editor.Live.Revert(id);
            Pending.Remove(id);
            PendingCommits.Remove(id);
        }
        else
        {
            // Still being typed in: Save commits it first (Ctrl+S doesn't take focus off the field)
            PendingCommits[id] = () =>
            {
                Editor.Live.Revert(id);
                commit();
            };
        }
    }

    private readonly Dictionary<string, Action> PendingCommits = new();

    /// <summary>Commits any value still being typed, so a save right after typing includes it.</summary>
    public void FlushPending()
    {
        foreach (var commit in PendingCommits.Values.ToList())
            commit();
        PendingCommits.Clear();
        Pending.Clear();
        // A live change with no commit waiting (its field was left without an edit this frame) is taken back
        if (Editor.Live.IsShowing && Editor.Live.Owner is string)
            Editor.Live.Revert();
    }

    /// <summary>
    /// A texture, model or anibnd reference as text. The file stores an id, so what is typed is read as one: a
    /// number (88300) or a file name (s88300, s88300_a, s88300_a.tpf, s88300.flver.dcx, with any folder). Below
    /// it, the file the game loads for that id, and a warning when no sfx binder holds it.
    /// </summary>
    private void DisplayResource(string id, string resource, string textureType, int current, Action<int> commit)
    {
        string text = Pending.TryGetValue(id, out var p) && p is string s ? s : current.ToString();
        if (ImGui.InputText(id, ref text, 255))
            Pending[id] = text;
        GUI.Tooltip(LOC.Get("FX_Inspector_Resource_TT"));

        int? parsed = ParseResourceId(text);
        if (parsed is int typed)
            CommitOnDeactivate(id, () => commit(typed));
        else
            CommitOnDeactivate(id, () => { }); // Not an id: dropped when the field is left

        // Browse the sfx textures or models, or import a file as one (FX.md §2.2)
        DisplayResourceButtons(id, resource, textureType, current, commit);

        if (parsed == null)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("FX_Inspector_Resource_Invalid"));
            return;
        }

        int shown = parsed.Value;
        if (shown <= 0)
            return;

        // The typed TPF first, then the plain one, as FxTextureLibrary looks them up
        var file = ResourceName(resource, textureType, shown);
        bool known = true;
        if (Data.IsFfx && resource is "texture" or "model")
        {
            // DES, DS1 and DS2 name resources with 4 to 6 digits (s0003, s000002): found by id in the bank's names
            var names = resource == "texture" ? Data.Bank.Textures : Data.Bank.Models;
            var name = Data.Bank.ResourceName(names, shown);
            known = name != null;
            if (known)
                file = resource == "texture" ? $"{name}.tpf" : name;
        }
        else if (resource == "texture")
        {
            var plain = $"s{shown:D5}";
            known = Data.Bank.Textures.ContainsKey(Path.GetFileNameWithoutExtension(file));
            if (!known && Data.Bank.Textures.ContainsKey(plain))
            {
                file = $"{plain}.tpf";
                known = true;
            }
        }
        else if (resource == "model")
            known = Data.Bank.Models.ContainsKey($"s{shown:D5}");
        else if (resource == "anibnd")
            known = Data.Bank.Animations.ContainsKey($"s{shown:D5}");

        if (Data.Bank.PendingResource(resource, Path.GetFileNameWithoutExtension(file)) != null)
            ImGui.TextDisabled(LOC.Get("FX_Inspector_Resource_Pending", file));
        else if (known || !Data.Bank.IsIndexed)
            ImGui.TextDisabled(file);
        else
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("FX_Inspector_Resource_Missing", file));
    }

    /// <summary>88300, s88300, s88300_a, s88300_a.tpf, s88300.flver.dcx or a path to one: the id 88300. Null if not one.</summary>
    private static int? ParseResourceId(string text)
    {
        var t = text?.Trim();
        if (string.IsNullOrEmpty(t))
            return null;

        t = t.Replace('\\', '/');
        t = t[(t.LastIndexOf('/') + 1)..];

        // Extensions, any number of them (.flver.dcx)
        int dot;
        while ((dot = t.LastIndexOf('.')) > 0 && !char.IsDigit(t[dot + 1]))
            t = t[..dot];

        if (t.Length > 1 && (t[0] == 's' || t[0] == 'S') && char.IsDigit(t[1]))
            t = t[1..];

        // The texture type suffix (_a, _n, _3m): the slot decides the type the game loads
        int underscore = t.IndexOf('_');
        if (underscore > 0)
            t = t[..underscore];

        return int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id) && id >= 0 ? id : null;
    }

    private string ResourceName(string resource, string textureType, int id) => resource switch
    {
        "texture" => Data.Game is FxrGame.DS3 or FxrGame.SDT ? $"s{id:D5}.tpf" : $"s{id:D5}_{textureType ?? "a"}.tpf",
        "model" => $"s{id:D5}.flver",
        "anibnd" => $"s{id:D5}.anibnd",
        _ => resource,
    };

    // ---------------------------------------------------------------- properties

    private void DisplayProperty(FxEntry entry, Model.IFxAction action, Model.IFxValue value, Model.IFxCurveValue curveValue)
    {
        string name = value.Name;
        var curve = curveValue.GetCurve();
        string id = $"##fxProp_{name}";

        // Sets the curve to a constant (the inspector's only curve edit; keys are edited in the Curve Editor)
        FxEditValueAction SetConstant(float[] constant) => new(Data.Bank, entry, action, a =>
        {
            var cv = (Model.IFxCurveValue)FxEditValueAction.Value(a, name);
            var c = cv.GetCurve();
            c.Function = FxrPropertyFunction.Constant;
            c.Constant = constant;
            cv.SetCurve(c);
        });

        if (curve.Constant is { Length: 1 } && value.Resource != null)
        {
            DisplayResource(id, value.Resource, value.TextureType, (int)Math.Round(curve.Constant[0]), v =>
                Editor.ActionManager.ExecuteAction(SetConstant(new[] { (float)v })));
        }
        else if (curve.Constant != null)
        {
            DisplayFloats(id, curve.Constant.Select(v => (double)v).ToArray(), value.IsColor, entry, values =>
                SetConstant(values.Select(v => (float)v).ToArray()));
            if (value.Resource != null && curve.Constant.Length == 1 && curve.Constant[0] > 0)
                ImGui.TextDisabled(ResourceName(value.Resource, value.TextureType, (int)Math.Round(curve.Constant[0])));
        }
        else
        {
            // Keyframed: a summary, which opens the curve in the Curve Editor
            int keys = curve.Function == FxrPropertyFunction.ComponentHermite
                ? curve.ComponentKeyframes.Sum(k => k.Count)
                : curve.Keyframes.Count;
            var summary = LOC.Get("FX_Inspector_Curve_Summary", curve.Function, keys, curve.Loop ? LOC.Get("FX_Inspector_Curve_Loop") : "");
            if (ImGui.Selectable($"{summary}{id}", Editor.Selection.Property == name))
                {
                    Editor.Selection.SelectProperty(name);
                    Editor.FocusCurveEditor();
                }
            if (ImGui.IsItemHovered())
            {
                ImGui.BeginTooltip();
                ImGui.TextUnformatted(LOC.Get("FX_Inspector_Curve_Open_TT"));
                DisplayKeys(curve);
                ImGui.EndTooltip();
            }
        }

        var modifiers = curveValue.ModifierTypes;
        if (modifiers.Count > 0)
            ImGui.TextDisabled(LOC.Get("FX_Inspector_Modifiers", string.Join(", ", modifiers.Select(ModifierName))));
    }

    private static string ModifierName(int type) => type switch
    {
        21 => "RandomDelta",
        24 => "RandomRange",
        38 => "ExternalValue1",
        39 => "ExternalValue2",
        53 => "RandomFraction",
        _ => type.ToString(),
    };

    private static void DisplayKeys(FxrCurve curve)
    {
        static string F(float[] v) => v == null ? "" : string.Join(", ", v.Select(x => x.ToString("G5", CultureInfo.InvariantCulture)));

        if (curve.Function == FxrPropertyFunction.ComponentHermite)
        {
            for (int c = 0; c < curve.ComponentKeyframes.Length; c++)
            {
                ImGui.TextDisabled(LOC.Get("FX_Inspector_Component", c));
                foreach (var k in curve.ComponentKeyframes[c])
                    ImGui.TextUnformatted($"{k.Position:G5}: {F(k.Value)}");
            }
            return;
        }
        foreach (var k in curve.Keyframes)
            ImGui.TextUnformatted($"{k.Position:G5}: {F(k.Value)}");
    }

    // ---------------------------------------------------------------- raw

    /// <summary>The stored data as the file has it: FXR3 words and properties; other formats list their raw values.</summary>
    private static void DisplayRaw(Model.IFxAction model)
    {
        if (model.Source is not FxrAction action)
        {
            GUI.Spacer();
            GUI.SimpleHeader(LOC.Get("FX_Inspector_Raw_Header"), LOC.Get("FX_Inspector_Raw_Header_TT"));
            foreach (var v in model.Values)
                ImGui.TextUnformatted($"{v.Name}  {(v.Get() is double[] d ? string.Join(", ", d.Select(x => x.ToString("G6", CultureInfo.InvariantCulture))) : v.Kind.ToString())}");
            return;
        }

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_Inspector_Raw_Header"), LOC.Get("FX_Inspector_Raw_Header_TT"));
        ImGui.TextUnformatted($"Unk02 {action.Unk02}  Unk03 {action.Unk03}  Unk04 {action.Unk04}");

        RawWords("fxRawFields1", LOC.Get("FX_Inspector_Raw_Fields1"), action.Fields1);
        RawWords("fxRawFields2", LOC.Get("FX_Inspector_Raw_Fields2"), action.Fields2);

        var props = action.Properties1.Select((p, i) => (p, $"P1[{i}]")).Concat(action.Properties2.Select((p, i) => (p, $"P2[{i}]")));
        foreach (var (p, label) in props)
        {
            var curve = FxrCurve.Decode(p);
            var text = curve.Constant != null
                ? string.Join(", ", curve.Constant.Select(v => v.ToString("G6", CultureInfo.InvariantCulture)))
                : $"{p.Function}, {p.Fields.Count} words";
            ImGui.TextUnformatted($"{label}  {p.ValueType} {p.Function}{(p.Loop ? " loop" : "")}: {text}{(p.Modifiers.Count > 0 ? $"  (+{p.Modifiers.Count} mod)" : "")}");
        }
        for (int i = 0; i < action.Section10s.Count; i++)
            ImGui.TextUnformatted($"S10[{i}]  {string.Join(", ", action.Section10s[i])}");
    }

    private static void RawWords(string id, string title, List<uint> words)
    {
        if (words.Count == 0)
            return;
        ImGui.TextDisabled(title);
        if (!ImGui.BeginTable(id, 4, ImGuiTableFlags.RowBg | ImGuiTableFlags.SizingFixedFit))
            return;
        for (int i = 0; i < words.Count; i++)
        {
            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0); ImGui.TextDisabled(i.ToString());
            ImGui.TableSetColumnIndex(1); ImGui.TextUnformatted($"0x{words[i]:X8}");
            ImGui.TableSetColumnIndex(2); ImGui.TextUnformatted(((int)words[i]).ToString());
            ImGui.TableSetColumnIndex(3); ImGui.TextUnformatted(BitConverter.UInt32BitsToSingle(words[i]).ToString("G6", CultureInfo.InvariantCulture));
        }
        ImGui.EndTable();
    }
}
