using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using System.Numerics;

namespace StudioCore.Editors.LuaEditor;

/// <summary>
/// The Act Outline tool of the Tools window: what the selected script defines, its functions (and, optionally,
/// top-level values), in order; and the SpEffects and animations it uses, with links to the Param, Animation and
/// Time Act editors. Click one to show it.
/// </summary>
public class LuaOutline
{
    private readonly LuaEditorScreen Editor;

    private string Filter = "";
    private bool ExactFilter = false;
    private bool ShowValues = false;

    private const string SpEffectParam = "SpEffectParam";

    // The references of the last parse read (the parse is cached per revision, so a new one means the text changed),
    // the SpEffect row names, and which use of each ID a click shows next
    private LuaParseResult ReferencesParse;
    private LuaReferences References;
    private readonly Dictionary<long, string> SpEffectNames = new();
    private readonly Dictionary<(bool, long), int> NextUse = new();

    public LuaOutline(LuaEditorScreen editor)
    {
        Editor = editor;
    }

    public void OnToolWindow()
    {
        if (ToolSections.Header($"{LOC.Get("LUA_Tool_Act_Outline")}##luaActOutlineTool"))
        {
            ImGui.BeginChild("LuaActOutlineToolSection", ImGuiChildFlags.Borders);
            Draw();
            ImGui.EndChild();
        }
    }

    private enum Page { Definitions, SpEffects, Animations }

    private void Draw()
    {
        GUI.SimpleHeader(LOC.Get("LUA_Outline_Header"), LOC.Get("LUA_Outline_Header_TT"));

        var page = Page.Definitions;
        if (ImGui.BeginTabBar("luaOutlineTabs"))
        {
            if (ImGui.BeginTabItem($"{LOC.Get("LUA_Outline_Tab_Definitions")}##luaOutlineDefinitions"))
            {
                page = Page.Definitions;
                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem($"{LOC.Get("LUA_Outline_Tab_SpEffects")}##luaOutlineSpEffects"))
            {
                page = Page.SpEffects;
                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("LUA_Outline_Tab_SpEffects_TT"));
            if (ImGui.BeginTabItem($"{LOC.Get("LUA_Outline_Tab_Animations")}##luaOutlineAnimations"))
            {
                page = Page.Animations;
                ImGui.EndTabItem();
            }
            GUI.Tooltip(LOC.Get("LUA_Outline_Tab_Animations_TT"));
            ImGui.EndTabBar();
        }

        ImGui.BeginChild("luaOutlineHeader", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);
        EditorFilters.DisplaySearchbar("luaEditor_Outline", ref Filter, ref ExactFilter);
        if (page == Page.Definitions)
        {
            ImGui.SameLine();
            ImGui.Checkbox($"{LOC.Get("LUA_Outline_Show_Values")}##luaOutlineValues", ref ShowValues);
            GUI.Tooltip(LOC.Get("LUA_Outline_Show_Values_TT"));
        }
        ImGui.EndChild();

        ImGui.BeginChild("luaOutline", Vector2.Zero, ImGuiChildFlags.Borders);

        var script = Editor.SelectedScript;
        var parse = script?.Text != null ? script.Parse : null;
        if (parse == null)
            ImGui.TextDisabled(LOC.Get("LUA_Script_None_Selected"));
        else if (!parse.IsValid)
            ImGui.TextDisabled(LOC.Get("LUA_Outline_Not_Valid"));
        else if (page == Page.Definitions)
            DrawDefinitions(script, parse);
        else
        {
            Refresh(parse);
            DrawReferences(script, page == Page.SpEffects);
        }

        ImGui.EndChild();
    }

    private void DrawDefinitions(LuaScript script, LuaParseResult parse)
    {
        var i = 0;
        foreach (var d in parse.Definitions)
        {
            i++;
            if (!d.IsFunction && !ShowValues)
                continue;
            if (!string.IsNullOrEmpty(Filter) && !EditorFilters.IsMatch(Filter, d.Name, ExactFilter))
                continue;

            var label = d.IsFunction ? d.Name : $"{d.Name} =";
            if (!d.IsTopLevel)
                label = "    " + label;
            if (ImGui.Selectable($"{label}##luaOutline_{i}"))
                Editor.ShowLine(script, d.Line);
            if (ImGui.IsItemHovered())
                GUI.Tooltip(LOC.Get("LUA_Outline_Line", d.Line));
        }
    }

    /// <summary>Reads the references again when the text has changed</summary>
    private void Refresh(LuaParseResult parse)
    {
        if (ReferencesParse == parse && References != null)
            return;

        ReferencesParse = parse;
        References = LuaReferences.Read(parse);
        NextUse.Clear();
        SpEffectNames.Clear();
        foreach (var r in References.SpEffects)
            SpEffectNames[r.Id] = CharacterComposition.GetRow(Editor.Project, SpEffectParam, (int)r.Id)?.Name ?? "";
    }

    private void DrawReferences(LuaScript script, bool spEffects)
    {
        var list = spEffects ? References.SpEffects : References.Animations;
        if (list.Count == 0)
        {
            ImGui.TextDisabled(LOC.Get(spEffects ? "LUA_Outline_No_SpEffects" : "LUA_Outline_No_Animations"));
            return;
        }

        var character = Editor.Viewer.Self?.AnimationName;
        foreach (var r in list)
        {
            var name = spEffects ? SpEffectNames.GetValueOrDefault(r.Id, "") : LuaTimeAct.FormatAnimation(r.Id);
            if (!string.IsNullOrEmpty(Filter) && !EditorFilters.IsMatch(Filter, $"{r.Id} {name}", ExactFilter))
                continue;

            var key = (spEffects, r.Id);
            var label = string.IsNullOrEmpty(name) ? $"{r.Id}" : $"{r.Id}  {name}";
            if (r.Uses.Count > 1)
                label += $"  ({r.Uses.Count})";

            // A click shows the next use, so clicking again walks through them
            if (ImGui.Selectable($"{label}##luaOutlineRef_{spEffects}_{r.Id}"))
            {
                var index = NextUse.GetValueOrDefault(key) % r.Uses.Count;
                Editor.ShowLine(script, r.Uses[index].Line);
                NextUse[key] = index + 1;
            }
            if (ImGui.IsItemHovered())
                GUI.Tooltip(UsesTooltip(r));

            if (ImGui.BeginPopupContextItem($"##luaOutlineRefMenu_{spEffects}_{r.Id}"))
            {
                foreach (var (use, i) in r.Uses.Select((u, i) => (u, i)))
                {
                    if (ImGui.MenuItem($"{LOC.Get("LUA_Outline_Use", use.Line, use.Call)}##luaOutlineUse_{i}"))
                        Editor.ShowLine(script, use.Line);
                }
                ImGui.Separator();

                if (spEffects)
                {
                    if (ImGui.MenuItem($"{LOC.Get("LUA_Outline_Go_Param")}##luaOutlineGoParam"))
                        EditorCommandQueue.AddCommand($"param/select/-1/{SpEffectParam}/{r.Id}");
                    if (ImGui.MenuItem($"{LOC.Get("LUA_Outline_Go_Param_New_View")}##luaOutlineGoParamNew"))
                        EditorCommandQueue.AddCommand($"param/select/new/{SpEffectParam}/{r.Id}");
                }
                else
                {
                    var has = character != null;
                    if (ImGui.MenuItem($"{LOC.Get("LUA_Outline_Go_Animation")}##luaOutlineGoAnim", "", false, has))
                        EditorCommandQueue.AddCommand($"animation/open/{character}/{r.Id}");
                    DisabledTooltip(has ? LOC.Get("LUA_Outline_Go_Character_TT", character) : LOC.Get("LUA_Outline_Go_No_Character_TT"));
                    if (ImGui.MenuItem($"{LOC.Get("LUA_Outline_Go_Time_Act")}##luaOutlineGoTae", "", false, has))
                        EditorCommandQueue.AddCommand($"tae/select/{character}/{r.Id}");
                    DisabledTooltip(has ? LOC.Get("LUA_Outline_Go_Character_TT", character) : LOC.Get("LUA_Outline_Go_No_Character_TT"));
                }
                ImGui.EndPopup();
            }
        }
    }

    /// <summary>A tooltip that also shows over a disabled item (why it is disabled)</summary>
    private static void DisabledTooltip(string text)
    {
        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
            ImGui.SetTooltip(text);
    }

    private static string UsesTooltip(LuaReference r)
    {
        var lines = r.Uses.Select(u => LOC.Get("LUA_Outline_Use", u.Line, u.Call));
        return string.Join("\n", lines) + "\n\n" + LOC.Get("LUA_Outline_Ref_TT");
    }
}
