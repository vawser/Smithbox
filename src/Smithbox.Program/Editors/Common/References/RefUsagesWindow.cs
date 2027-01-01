using Hexa.NET.ImGui;
using System.Numerics;

namespace StudioCore.Editors.Common;

/// <summary>
/// The results of "Find usages" (<see cref="RefUsages"/>): a floating window over whichever editor is shown, with
/// each source's progress and a list of usages. Clicking a usage goes there. Drawn once a frame by the orchestrator.
/// </summary>
public static class RefUsagesWindow
{
    private static bool Open;
    private static bool FocusNext;
    private static string Filter = "";

    public static void Show()
    {
        Open = true;
        FocusNext = true;
    }

    public static void Display(ProjectEntry project)
    {
        var search = RefUsages.Current;
        if (!Open || search == null)
            return;

        // A search belongs to the project it ran in
        if (!ReferenceEquals(search.Project, project))
        {
            RefUsages.Clear();
            Open = false;
            return;
        }

        search.Drain();

        ImGui.SetNextWindowSize(new Vector2(720, 420) * DPI.UIScale(), ImGuiCond.FirstUseEver);
        if (FocusNext)
        {
            ImGui.SetNextWindowFocus();
            FocusNext = false;
        }

        if (!ImGui.Begin($"{LOC.Get("REF_Usages_Title")}###refUsagesWindow", ref Open, ImGuiWindowFlags.NoDocking))
        {
            ImGui.End();
            if (!Open)
                RefUsages.Clear();
            return;
        }

        ImGui.TextUnformatted(LOC.Get("REF_Usages_Of", RefNames.LabelWithName(project, search.Target)));

        // Each source: scanning, how many found, or why it failed
        foreach (var s in search.Statuses)
        {
            var state = s.State switch
            {
                RefUsageSearch.SourceState.Scanning => LOC.Get("REF_Usages_State_Scanning", s.Count),
                RefUsageSearch.SourceState.Done => LOC.Get("REF_Usages_State_Done", s.Count),
                RefUsageSearch.SourceState.Cancelled => LOC.Get("REF_Usages_State_Cancelled", s.Count),
                _ => LOC.Get("REF_Usages_State_Failed", s.Error ?? ""),
            };
            ImGui.BulletText($"{s.Name}: {state}");
        }

        if (search.Statuses.Count == 0)
            ImGui.TextDisabled(LOC.Get("REF_Usages_No_Sources"));

        if (search.IsRunning)
        {
            if (ImGui.Button(LOC.Get("REF_Usages_Stop")))
                search.Cancel();
        }
        else if (ImGui.Button(LOC.Get("REF_Usages_Refresh")))
        {
            RefUsages.Find(project, search.Target);
            ImGui.End();
            return;
        }
        GUI.Tooltip(LOC.Get("REF_Usages_Refresh_TT"));

        ImGui.SameLine();
        ImGui.SetNextItemWidth(260 * DPI.UIScale());
        ImGui.InputTextWithHint("##refUsagesFilter", LOC.Get("REF_Usages_Filter_Hint"), ref Filter, 128);

        ImGui.Separator();

        var shown = search.Results.Where(Matches).ToList();
        if (shown.Count == 0)
        {
            ImGui.TextDisabled(search.IsRunning ? LOC.Get("REF_Usages_None_Yet") : LOC.Get("REF_Usages_None"));
        }
        else if (ImGui.BeginTable("##refUsagesTable", 3,
                     ImGuiTableFlags.RowBg | ImGuiTableFlags.Resizable | ImGuiTableFlags.ScrollY | ImGuiTableFlags.BordersInnerV))
        {
            ImGui.TableSetupScrollFreeze(0, 1);
            ImGui.TableSetupColumn(LOC.Get("REF_Usages_Column_Source"), ImGuiTableColumnFlags.WidthFixed, 90 * DPI.UIScale());
            ImGui.TableSetupColumn(LOC.Get("REF_Usages_Column_Location"), ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableSetupColumn(LOC.Get("REF_Usages_Column_Detail"), ImGuiTableColumnFlags.WidthStretch);
            ImGui.TableHeadersRow();

            var clipper = new ImGuiListClipper();
            clipper.Begin(shown.Count);
            while (clipper.Step())
            {
                for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                {
                    var u = shown[i];
                    ImGui.TableNextRow();
                    ImGui.TableSetColumnIndex(0);
                    if (ImGui.Selectable($"{u.Source}##refUsage{i}", false, ImGuiSelectableFlags.SpanAllColumns))
                    {
                        try
                        {
                            u.Go?.Invoke();
                        }
                        catch (Exception e)
                        {
                            Smithbox.LogError(typeof(RefUsagesWindow), LOC.Get("REF_Usages_Go_Failed", u.Location), e);
                        }
                    }
                    if (u.Go != null)
                        GUI.Tooltip(LOC.Get("REF_Usages_Go_TT"));
                    ImGui.TableSetColumnIndex(1);
                    ImGui.TextUnformatted(u.Location ?? "");
                    ImGui.TableSetColumnIndex(2);
                    ImGui.TextUnformatted(u.Detail ?? "");
                }
            }
            clipper.End();

            ImGui.EndTable();
        }

        ImGui.End();

        if (!Open)
            RefUsages.Clear();
    }

    private static bool Matches(RefUsage u)
    {
        if (string.IsNullOrWhiteSpace(Filter))
            return true;

        var f = Filter.Trim();
        return (u.Source?.Contains(f, StringComparison.OrdinalIgnoreCase) ?? false)
            || (u.Location?.Contains(f, StringComparison.OrdinalIgnoreCase) ?? false)
            || (u.Detail?.Contains(f, StringComparison.OrdinalIgnoreCase) ?? false);
    }
}
