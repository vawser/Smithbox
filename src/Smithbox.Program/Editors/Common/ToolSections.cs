using Hexa.NET.ImGui;
using StudioCore.Application;
using StudioCore.Editors.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Editors;

/// <summary>
/// Lays out the tools of a Tools window as a navigation list, grouped by category, beside a pane that shows the
/// selected tool. When the window is narrow (or the dropdown option is set) the list becomes a combo at the top.
/// A filter bar above the navigation (a cog menu of the navigation options, then a search) narrows the list to the
/// tools whose name or category matches.
/// <para>
/// Tools draw their headers with <see cref="Header"/>, which returns true only for the selected tool. The window
/// sets the category of the tools that follow with <see cref="Category"/>. The tools register themselves as they
/// are drawn, so the list shows the tools drawn on the previous frame. Outside of a Begin/End pair
/// <see cref="Header"/> acts as a normal collapsing header.
/// </para>
/// </summary>
public class ToolSections
{
    private static ToolSections Current;

    private record struct Entry(string Label, string Name, string Category);

    // The tools drawn this frame, and those drawn last frame, which the navigation shows
    private List<Entry> Entries = new();
    private List<Entry> LastEntries = new();

    private string CurrentCategory;

    // The label of the selected tool. Null until a tool claims it.
    private string Selected;
    private bool SelectedDrawn;

    // Set by Focus, so the next Header becomes the selected tool
    private bool FocusNext;

    private bool ContentOpen;

    // The categories whose entries are hidden in the navigation, toggled by double-clicking the category title
    private HashSet<string> CollapsedCategories = new();

    // The search over the navigation's entries, matched against each tool's name and category
    private string Filter = "";
    private bool ExactFilter = false;

    private bool IsFiltering => !string.IsNullOrWhiteSpace(Filter);

    // Below this width the navigation is drawn as a combo, so the tool keeps the width it needs
    private const float SideListMinWindowWidth = 420f;

    public void Begin()
    {
        Current = this;

        (LastEntries, Entries) = (Entries, LastEntries);
        Entries.Clear();

        CurrentCategory = null;
        SelectedDrawn = false;
        FocusNext = false;

        // A single tool needs no navigation
        if (LastEntries.Count < 2)
        {
            ContentOpen = false;
            return;
        }

        DisplayHeader();

        var scale = DPI.UIScale();
        var useDropdown = CFG.Current.Interface.Interface_Tool_Window_Dropdown_Navigation
            || ImGui.GetContentRegionAvail().X < SideListMinWindowWidth * scale;

        if (useDropdown)
        {
            DisplayDropdown();
        }
        else
        {
            DisplaySideList(scale);
            ImGui.SameLine();
        }

        ImGui.BeginChild($"##toolSectionContent_{Selected}", Vector2.Zero);
        ContentOpen = true;
    }

    public void End()
    {
        if (ContentOpen)
        {
            ImGui.EndChild();
            ContentOpen = false;
        }

        Current = null;

        // The selected tool is no longer drawn, so let the first tool claim the selection next frame
        if (!SelectedDrawn)
        {
            Selected = null;
        }
    }

    /// <summary>
    /// The filter bar above the navigation: a cog menu of the navigation options (the only place they are set), then
    /// the search over the entries
    /// </summary>
    private void DisplayHeader()
    {
        EditorQuickBar.BeginHeader("toolSections");

        if (EditorQuickBar.CogMenu("toolSectionsCogMenu"))
        {
            ImGui.Checkbox($"{LOC.Get("PREF_Interface_Tool_Window_Dropdown_Navigation")}##toolDropdownNavigation", ref CFG.Current.Interface.Interface_Tool_Window_Dropdown_Navigation);
            GUI.Tooltip(LOC.Get("PREF_Interface_Tool_Window_Dropdown_Navigation_TT"));

            ImGui.EndPopup();
        }

        ImGui.SameLine();

        EditorFilters.DisplaySearchbar("toolSections", ref Filter, ref ExactFilter);

        EditorQuickBar.EndHeader();
    }

    /// <summary>
    /// Sets the category that the tools drawn after this call are listed under. The category is a display
    /// name, so pass it through LOC.
    /// </summary>
    public static void Category(string name)
    {
        if (Current != null)
        {
            Current.CurrentCategory = name;
        }
    }

    /// <summary>
    /// Selects the tool whose header is drawn next, as a request to open it does.
    /// </summary>
    public static void Focus()
    {
        if (Current == null)
        {
            ImGui.SetNextItemOpen(true);
            return;
        }

        Current.FocusNext = true;
    }

    public static bool Header(string label)
    {
        if (Current == null)
        {
            return ImGui.CollapsingHeader(label);
        }

        return Current.Register(label);
    }

    /// <summary>
    /// Registers one tool made of several pages, and while it is the selected tool, draws it in a bordered child with
    /// a tab per page. Pages that aren't <see cref="ToolTab.Visible"/> are left out; with one page left there is no tab
    /// bar, and with none the tool isn't listed. A page with <see cref="ToolTab.Select"/> set brings the tool forward
    /// and opens that page.
    /// </summary>
    /// <param name="label">The tool's displayed name, already through LOC</param>
    /// <param name="id">Unique within the Tools window</param>
    public static void TabbedTool(string label, string id, params ToolTab[] tabs)
    {
        var visible = tabs.Where(t => t.Visible).ToArray();

        if (visible.Length == 0)
            return;

        if (visible.Any(t => t.Select))
            Focus();

        if (!Header($"{label}##{id}"))
            return;

        ImGui.BeginChild($"{id}_section", ImGuiChildFlags.Borders);

        if (visible.Length == 1)
        {
            visible[0].Draw();
        }
        // Many pages scroll, with a list button, rather than shrinking every label
        else if (ImGui.BeginTabBar($"{id}_tabs", visible.Length > 3
            ? ImGuiTabBarFlags.FittingPolicyScroll | ImGuiTabBarFlags.ListPopupButton
            : ImGuiTabBarFlags.None))
        {
            for (int i = 0; i < visible.Length; i++)
            {
                var tab = visible[i];
                var flags = tab.Select ? ImGuiTabItemFlags.SetSelected : ImGuiTabItemFlags.None;

                if (ImGui.BeginTabItem($"{tab.Label}##{id}_tab{i}", flags))
                {
                    tab.Draw();
                    ImGui.EndTabItem();
                }
            }

            ImGui.EndTabBar();
        }

        ImGui.EndChild();
    }

    private bool Register(string label)
    {
        Entries.Add(new Entry(label, GetName(label), CurrentCategory));

        if (FocusNext)
        {
            FocusNext = false;
            Selected = label;
        }

        // The first tool takes the selection when none is selected
        Selected ??= label;

        if (Selected != label)
        {
            return false;
        }

        SelectedDrawn = true;

        // Without navigation, the first frame has no content child, so the tool still gets drawn
        return true;
    }

    /// <summary>
    /// The visible part of an ImGui label
    /// </summary>
    private static string GetName(string label)
    {
        var index = label.IndexOf("##");
        return index < 0 ? label : label.Substring(0, index);
    }

    /// <summary>
    /// The tools that match the filter, grouped by category, each category in the order its first tool was drawn
    /// </summary>
    private List<IGrouping<string, Entry>> GetGroups()
    {
        return LastEntries
            .Where(e => EditorFilters.IsMatch(Filter, e.Name, ExactFilter, rawSecondaryText: e.Category ?? ""))
            .GroupBy(e => e.Category)
            .ToList();
    }

    /// <summary>
    /// Shown in place of the entries when the filter matches none
    /// </summary>
    private static void DisplayNoMatch()
    {
        ImGui.TextDisabled(LOC.Get("EDITOR_ToolSections_Filter_No_Match"));
    }

    private void DisplaySideList(float scale)
    {
        // Fit the longest name, within limits, so the tool keeps most of the width
        var style = ImGui.GetStyle();
        var longest = LastEntries
            .Select(e => e.Name)
            .Concat(LastEntries.Select(e => e.Category ?? ""))
            .Max(n => ImGui.CalcTextSize(n).X);

        var width = longest + (style.WindowPadding.X + style.ItemSpacing.X) * 2 + style.ScrollbarSize;
        width = System.Math.Clamp(width, 120f * scale, 220f * scale);

        ImGui.BeginChild("##toolSectionNavigation", new Vector2(width, 0), ImGuiChildFlags.Borders);

        var first = true;
        var groups = GetGroups();

        if (groups.Count == 0)
        {
            DisplayNoMatch();
        }

        foreach (var group in groups)
        {
            if (group.Key != null)
            {
                if (!first)
                {
                    ImGui.Spacing();
                }

                if (!DisplayCategory(group))
                {
                    first = false;
                    continue;
                }
            }

            first = false;

            foreach (var entry in group)
            {
                DisplayEntry(entry, indent: group.Key != null);
            }
        }

        ImGui.EndChild();
    }

    private void DisplayDropdown()
    {
        var selected = LastEntries.FirstOrDefault(e => e.Label == Selected);

        var preview = selected.Label == null ? ""
            : selected.Category == null ? selected.Name
            : $"{selected.Category}: {selected.Name}";

        ImGui.SetNextItemWidth(-1);

        if (ImGui.BeginCombo("##toolSectionDropdown", preview, ImGuiComboFlags.HeightLargest))
        {
            var groups = GetGroups();

            if (groups.Count == 0)
            {
                DisplayNoMatch();
            }

            foreach (var group in groups)
            {
                if (group.Key != null && !DisplayCategory(group))
                {
                    continue;
                }

                foreach (var entry in group)
                {
                    DisplayEntry(entry, indent: group.Key != null);
                }
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("EDITOR_ToolSections_Dropdown_TT"));
    }

    /// <summary>
    /// Draws a category title. Double-clicking it hides or shows the category's entries; a hidden category shows
    /// its entry count in the title. Returns true when the entries should be drawn.
    /// </summary>
    private bool DisplayCategory(IGrouping<string, Entry> group)
    {
        // While filtering, every category with a match is shown open, so a hidden category can't hide the matches
        if (IsFiltering)
        {
            ImGui.SeparatorText(group.Key);
            return true;
        }

        return CategoryHeader(group.Key, group.Key, group.Count(), CollapsedCategories,
            LOC.Get("EDITOR_ToolSections_Category_TT"));
    }

    /// <summary>
    /// Draws a category title in the Tools window's style: a separator with the title in it. Double-clicking it
    /// hides or shows the entries below; a hidden category shows its entry count in the title.
    /// </summary>
    /// <param name="key">Identifies the category in <paramref name="collapsed"/></param>
    /// <param name="title">The displayed title</param>
    /// <param name="count">How many entries the category has, shown while it is hidden. Null shows no count.</param>
    /// <param name="collapsed">The keys of the hidden categories, updated by a double-click</param>
    /// <param name="tooltip">Shown while the title is hovered</param>
    /// <returns>True when the entries should be drawn</returns>
    public static bool CategoryHeader(string key, string title, int? count, ICollection<string> collapsed, string tooltip)
    {
        var isCollapsed = collapsed.Contains(key);

        ImGui.SeparatorText(isCollapsed && count.HasValue ? $"{title} ({count})" : title);

        if (ImGui.IsItemHovered())
        {
            if (ImGui.IsMouseDoubleClicked(ImGuiMouseButton.Left))
            {
                if (isCollapsed)
                {
                    collapsed.Remove(key);
                }
                else
                {
                    collapsed.Add(key);
                }

                isCollapsed = !isCollapsed;
            }

            ImGui.SetTooltip(tooltip);
        }

        return !isCollapsed;
    }

    private void DisplayEntry(Entry entry, bool indent)
    {
        if (indent)
        {
            ImGui.Indent();
        }

        if (ImGui.Selectable($"{entry.Name}##toolSectionEntry_{entry.Label}", entry.Label == Selected))
        {
            Selected = entry.Label;
        }

        if (indent)
        {
            ImGui.Unindent();
        }
    }
}

/// <summary>
/// One page of a <see cref="ToolSections.TabbedTool"/>: its tab's label (through LOC), what it draws, whether it is
/// shown, and whether to bring the tool forward on this page this frame.
/// </summary>
public readonly record struct ToolTab(string Label, Action Draw, bool Visible = true, bool Select = false);
