using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.FxEditor;

/// <summary>
/// Resources (FX.md §22, phase E5): the textures and models the selected effect uses, with the actions using
/// each, the file the game loads for it and the binders holding it, flagged when no binder holds it or none of the
/// effect's own binders does. Each row selects its action, or lists every effect using the resource.
/// </summary>
public class FxResourcesTool
{
    private readonly FxEditorView Editor;

    // Rebuilt when the effect or an edit changes it
    private (FxEntry, object, int, int) BuiltFor;
    private List<Row> Rows = new();
    private int Edits => Editor.Data?.EditVersion ?? 0;

    private sealed class Row
    {
        public string Kind;
        public int Id;
        public string Type;
        public string File;
        public List<FxBinderRef> Binders;
        public bool InOwnBinder;
        public List<object> Actions = new(); // FxrAction (FXR3) or the model action's Source (older games)
        public List<string> ActionNames = new();
    }

    public FxResourcesTool(FxEditorView editor)
    {
        Editor = editor;
    }

    public void OnToolWindow()
    {
        if (!ToolSections.Header($"{LOC.Get("FX_ResourcesTool_Header")}##fxResourcesToolHeader"))
            return;

        ImGui.BeginChild("FxResourcesToolSection", ImGuiChildFlags.Borders);
        Display();
        ImGui.EndChild();
    }

    private void Display()
    {
        GUI.WrappedText(LOC.Get("FX_ResourcesTool_Hint"));

        var entry = Editor.Selection.Entry;
        if (entry?.File == null)
        {
            GUI.WrappedText(LOC.Get("FX_ReferencesTool_No_Effect"));
            return;
        }

        Rebuild(entry);

        DisplayPendingImports();

        // Textures and models
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_ResourcesTool_List_Header"), LOC.Get("FX_ResourcesTool_List_Header_TT"));

        if (Rows.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get("FX_EffectList_None"));
            return;
        }

        int missing = Rows.Count(r => r.File == null);
        int elsewhere = Rows.Count(r => r.File != null && !r.InOwnBinder);
        GUI.WrappedText(LOC.Get("FX_ResourcesTool_Summary", Rows.Count, missing, elsewhere));

        for (int i = 0; i < Rows.Count; i++)
        {
            var r = Rows[i];
            ImGui.PushID($"fxResource{i}");

            // The older games name resources with 4 to 6 digits (DS2 s000002): shown as the binders hold it when one does
            var name = Editor.Data.IsFfx && r.File != null ? r.File : $"s{r.Id:D5}{(r.Type != null ? $"_{r.Type}" : "")}";
            var label = $"{LOC.Get($"FX_ResourcesTool_Kind_{r.Kind}")}  {name}";
            if (r.File == null)
                GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, $"{label}  {LOC.Get("FX_ResourcesTool_Missing")}");
            else if (!r.InOwnBinder)
                GUI.WrappedTextColored(UI.Current.ImGui_Benefit_Text_Color, $"{label}  {LOC.Get("FX_ResourcesTool_Elsewhere")}");
            else
                GUI.WrappedText(label);
            if (ImGui.IsItemHovered() && r.Binders is { Count: > 0 })
                ImGui.SetTooltip(string.Join("\n", r.Binders.Select(b => b.Binder.Path)));

            ImGui.Indent();
            ImGui.TextDisabled(string.Join(", ", r.ActionNames.Distinct()));
            if (r.File != null)
                ImGui.TextDisabled(LOC.Get("FX_ResourcesTool_File", r.File, r.Binders.Count));

            if (ImGui.Button($"{LOC.Get("FX_ResourcesTool_Select_Action")}##select"))
                Editor.Selection.SelectItem(r.Actions[0]);
            GUI.Tooltip(LOC.Get("FX_ResourcesTool_Select_Action_TT"));
            ImGui.SameLine();
            if (ImGui.Button($"{LOC.Get("FX_ResourcesTool_Users")}##users"))
                Editor.EffectList.ShowUsesResource(r.Id.ToString());
            GUI.Tooltip(LOC.Get("FX_ResourcesTool_Users_TT"));
            ImGui.Unindent();

            ImGui.PopID();
            ImGui.Spacing();
        }
    }

    /// <summary>
    /// Textures and models imported in the Action Inspector (FX.md §2.2) that the next save writes, each with the
    /// binders it goes to; Remove drops one (the binders keep what they hold, and fields set to its id stay set).
    /// </summary>
    private void DisplayPendingImports()
    {
        var pending = Editor.Data.Bank.PendingResources;
        if (pending.Count == 0)
            return;

        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("FX_ResourcesTool_Pending_Header"), LOC.Get("FX_ResourcesTool_Pending_Header_TT"));

        FxPendingResource remove = null;
        for (int i = 0; i < pending.Count; i++)
        {
            var p = pending[i];
            ImGui.PushID($"fxPendingResource{i}");
            GUI.WrappedText($"{LOC.Get($"FX_ResourcesTool_Kind_{p.Kind}")}  {p.FileName}  {LOC.Get(p.Replaces ? "FX_ResourcesTool_Pending_Replaces" : "FX_ResourcesTool_Pending_New")}");
            ImGui.Indent();
            ImGui.TextDisabled(string.Join(", ", p.Binders.Select(b => b.Filename)));
            if (ImGui.Button($"{LOC.Get("FX_ResourcesTool_Pending_Remove")}##remove"))
                remove = p;
            GUI.Tooltip(LOC.Get("FX_ResourcesTool_Pending_Remove_TT"));
            ImGui.Unindent();
            ImGui.PopID();
        }
        if (remove != null)
            Editor.Data.Bank.RemovePendingResource(remove);
    }

    private void Rebuild(FxEntry entry)
    {
        var key = (entry, entry.File, Edits, Editor.Data.Bank.ResourceVersion);
        if (key.Equals(BuiltFor))
            return;
        BuiltFor = key;

        var bank = Editor.Data.Bank;
        bool older = Editor.Data.IsFfx;
        var rows = new Dictionary<(string, int, string), Row>();

        void Add(string kind, int id, string textureType, object action, string actionName)
        {
            var type = kind == "texture" ? textureType : null;
            if (!rows.TryGetValue((kind, id, type), out var row))
            {
                row = new Row { Kind = kind, Id = id, Type = type };
                var table = kind == "texture" ? bank.Textures : bank.Models;
                if (older)
                {
                    // DES, DS1 and DS2 name resources with 4 to 6 digits (s0003, s000002): found by id in the bank's names
                    var name = bank.ResourceName(table, id);
                    if (name != null && table.TryGetValue(name, out var n))
                        (row.File, row.Binders) = (name, n);
                    else
                        row.Binders = new();
                }
                else
                {
                    // The file the game loads: s<id>_<type> when a binder has it, else s<id> (DS3 and SDT have both)
                    var plain = $"s{id:D5}";
                    var typed = type != null ? $"{plain}_{type}" : null;
                    if (typed != null && table.TryGetValue(typed, out var t))
                        (row.File, row.Binders) = (typed, t);
                    else if (table.TryGetValue(plain, out var p))
                        (row.File, row.Binders) = (plain, p);
                    else
                        row.Binders = new();
                }
                row.InOwnBinder = row.Binders.Any(b => entry.InBinder(b.Binder.Path));
                rows[(kind, id, type)] = row;
            }
            row.Actions.Add(action);
            row.ActionNames.Add(actionName);
        }

        if (entry.Fxr != null)
        {
            List<FxrResource> resources;
            try
            {
                resources = FxrResources.Collect(entry.Fxr, Editor.Data.Schema, Editor.Data.Game);
            }
            catch
            {
                resources = new();
            }

            foreach (var r in resources)
            {
                if (r.Id <= 0 || r.Kind is not ("texture" or "model"))
                    continue;
                Add(r.Kind, r.Id, r.TextureType, r.Action,
                    Editor.Data.Schema.Actions.TryGetValue(r.Action.Type, out var d) ? d.Name : r.Action.Type.ToString());
            }
        }
        else if (Editor.Data.Effect(entry) is { } effect)
        {
            // DES, DS2, DS2S (DLSE) and DS1, DS1R (FXR1): every value the model marks as a texture or model, as the
            // Effect List's Uses Resource reads them (FxModelUsage.Resources); a row selects the action as the tree does
            try
            {
                foreach (var a in Model.FxModelUsage.Actions(effect))
                    foreach (var v in a.Values)
                        if (v.Resource is "texture" or "model" && v.Get() is { Length: > 0 } d && d[0] > 0 && d[0] < 99990)
                            Add(v.Resource, (int)d[0], v.TextureType, a.Source, a.Name ?? a.TypeId.ToString());
            }
            catch
            {
                // A malformed action can't break the list of the rest
            }
        }

        Rows = rows.Values.OrderBy(r => r.File == null ? 0 : r.InOwnBinder ? 2 : 1).ThenBy(r => r.Kind).ThenBy(r => r.Id).ToList();
    }
}
