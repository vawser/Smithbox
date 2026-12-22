#nullable enable
using Andre.Formats.GameRead;
using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Utilities;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace StudioCore.Application;

/// <summary>
/// The Game File Check window: what <see cref="GameReadGuard"/> found in the files the project saved, and the files it
/// held back. Not modal, so the problems can be fixed in the editor while it is open.
/// </summary>
public class GameReadWindow
{
    private bool IsOpen;
    private bool FocusOnOpen;

    private bool ShowNotes;

    // Rebuilt when the results or the toggle change
    private (GameReadGuard? Guard, int Version, bool ShowNotes) ShownFor;
    private List<GameReadSave> Saves = new();
    private List<GameReadFinding> Shown = new();

    public void Open()
    {
        IsOpen = true;
        FocusOnOpen = true;
    }

    public void Display(GameReadGuard? guard)
    {
        if (guard == null)
            return;

        guard.FlushLog();

        if (guard.TakeAttention())
            Open();

        if (!IsOpen)
            return;

        ImGui.SetNextWindowSize(new Vector2(900, 500) * DPI.UIScale(), ImGuiCond.FirstUseEver);

        if (FocusOnOpen)
        {
            ImGui.SetNextWindowFocus();
            FocusOnOpen = false;
        }

        if (ImGui.Begin($"{LOC.Get("PROJECT_GameRead_Window_Title")}###gameReadWindow", ref IsOpen, ImGuiWindowFlags.NoDocking))
        {
            Refresh(guard);

            GUI.WrappedText(LOC.Get("PROJECT_GameRead_Hint"));

            DisplaySummary();
            DisplayActions(guard);
            DisplayList();
        }

        ImGui.End();
    }

    private void Refresh(GameReadGuard guard)
    {
        var state = (guard, guard.Version, ShowNotes);

        if (ShownFor == state)
            return;

        ShownFor = state;
        Saves = guard.GetSaves();
        Shown = Saves.SelectMany(s => s.Findings)
            .Where(f => ShowNotes || f.Issue.Severity != GameReadSeverity.Notice)
            .ToList();
    }

    private void DisplaySummary()
    {
        // Summary
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("PROJECT_GameRead_Summary_Header"), LOC.Get("PROJECT_GameRead_Summary_Header_TT"));

        if (Saves.Count == 0)
        {
            GUI.WrappedText(LOC.Get("PROJECT_GameRead_Summary_None"));
            return;
        }

        var held = Saves.Where(s => s.IsHeld).ToList();

        if (held.Count > 0)
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color,
                LOC.Get("PROJECT_GameRead_Summary_Held", string.Join(", ", held.Select(s => s.Path))));
        }
        else
        {
            GUI.WrappedText(LOC.Get("PROJECT_GameRead_Summary_Saved", Saves.Count));
        }
    }

    private void DisplayActions(GameReadGuard guard)
    {
        // Actions
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("PROJECT_GameRead_Actions_Header"), LOC.Get("PROJECT_GameRead_Actions_Header_TT"));

        if (!Saves.Any(s => s.IsHeld))
        {
            if (ImGui.Button($"{LOC.Get("PROJECT_GameRead_Close")}##gameReadClose", DPI.StandardButtonSize))
                IsOpen = false;
            GUI.Tooltip(LOC.Get("PROJECT_GameRead_Close_TT"));

            return;
        }

        GUI.MultiButtonInput("gameReadActions",
            "gameReadDrop", LOC.Get("PROJECT_GameRead_Dont_Save"), LOC.Get("PROJECT_GameRead_Dont_Save_TT"),
            () =>
            {
                guard.DropHeld();
                IsOpen = false;
            },

            "gameReadSave", LOC.Get("PROJECT_GameRead_Save_Anyway"), LOC.Get("PROJECT_GameRead_Save_Anyway_TT"),
            () =>
            {
                if (guard.SaveHeld())
                    IsOpen = false;
            });
    }

    private void DisplayList()
    {
        if (Saves.Count == 0)
            return;

        // Problems
        GUI.Spacer();
        GUI.SimpleHeader(LOC.Get("PROJECT_GameRead_List_Header"), LOC.Get("PROJECT_GameRead_List_Header_TT"));

        ImGui.Checkbox($"{LOC.Get("PROJECT_GameRead_Show_Notes")}##gameReadShowNotes", ref ShowNotes);
        GUI.Tooltip(LOC.Get("PROJECT_GameRead_Show_Notes_TT"));

        ImGui.BeginChild("gameReadList", ImGuiChildFlags.Borders);

        var flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.BordersInnerV | ImGuiTableFlags.SizingStretchProp | ImGuiTableFlags.ScrollY;

        if (ImGui.BeginTable("gameReadTable", 3, flags))
        {
            ImGui.TableSetupScrollFreeze(0, 1);
            ImGui.TableSetupColumn(LOC.Get("PROJECT_GameRead_Column_Effect"), ImGuiTableColumnFlags.WidthFixed);
            ImGui.TableSetupColumn(LOC.Get("PROJECT_GameRead_Column_File"), ImGuiTableColumnFlags.WidthStretch, 1.0f);
            ImGui.TableSetupColumn(LOC.Get("PROJECT_GameRead_Column_Problem"), ImGuiTableColumnFlags.WidthStretch, 2.5f);
            ImGui.TableHeadersRow();

            var clipper = new ImGuiListClipper();
            clipper.Begin(Shown.Count);

            while (clipper.Step())
            {
                for (var i = clipper.DisplayStart; i < clipper.DisplayEnd; i++)
                {
                    DisplayRow(Shown[i]);
                }
            }

            clipper.End();

            ImGui.EndTable();
        }

        ImGui.EndChild();
    }

    private static void DisplayRow(GameReadFinding finding)
    {
        ImGui.TableNextRow();

        // Effect
        ImGui.TableNextColumn();
        switch (finding.Issue.Severity)
        {
            case GameReadSeverity.Fatal:
                ImGui.TextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("PROJECT_GameRead_Severity_Fatal"));
                GUI.Tooltip(LOC.Get("PROJECT_GameRead_Severity_Fatal_TT"));
                break;
            case GameReadSeverity.Wrong:
                ImGui.Text(LOC.Get("PROJECT_GameRead_Severity_Wrong"));
                GUI.Tooltip(LOC.Get("PROJECT_GameRead_Severity_Wrong_TT"));
                break;
            default:
                ImGui.TextDisabled(LOC.Get("PROJECT_GameRead_Severity_Notice"));
                GUI.Tooltip(LOC.Get("PROJECT_GameRead_Severity_Notice_TT"));
                break;
        }

        // File
        ImGui.TableNextColumn();
        var file = finding.File.Length > 0 ? $"{finding.Path} > {finding.File}" : finding.Path;
        ImGui.TextUnformatted(finding.File.Length > 0 ? finding.File : finding.Path);
        GUI.Tooltip(file);

        // Problem: one line, as the clipper needs rows of one height; the tooltip has it in full
        ImGui.TableNextColumn();
        ImGui.TextUnformatted(finding.Issue.Message);
        GUI.Tooltip(finding.Count > GameReadReport.MaxPerRule
            ? LOC.Get("PROJECT_GameRead_Problem_More_TT", finding.Issue.Message, finding.Issue.Rule, finding.Count, GameReadReport.MaxPerRule)
            : LOC.Get("PROJECT_GameRead_Problem_TT", finding.Issue.Message, finding.Issue.Rule));
    }
}
