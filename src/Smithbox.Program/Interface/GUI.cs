using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Interface.CodeEditor;
using StudioCore.Utilities;
using System.Numerics;
using System.Text;

namespace StudioCore.Application;
public static class GUI
{
    public static readonly uint EDITOR_DOCK_GROUP = 1000;
    public static readonly uint PROJECT_EDITOR_DOCK_GROUP = 1001;
    public static readonly uint FILE_BROWSER_DOCK_GROUP = 1003;
    public static readonly uint GPARAM_EDITOR_DOCK_GROUP = 1004;
    public static readonly uint MAP_EDITOR_DOCK_GROUP = 1006;
    public static readonly uint MATERIAL_EDITOR_DOCK_GROUP = 1007;
    public static readonly uint MODEL_EDITOR_DOCK_GROUP = 1008;
    public static readonly uint PARAM_EDITOR_DOCK_GROUP = 1009;
    public static readonly uint TEXT_EDITOR_DOCK_GROUP = 1010;
    public static readonly uint TEXTURE_VIEWER_DOCK_GROUP = 1011;
    public static readonly uint HAVOK_EDITOR_DOCK_GROUP = 1013;
    public static readonly uint TIME_ACT_EDITOR_DOCK_GROUP = 1014;
    public static readonly uint FX_EDITOR_DOCK_GROUP = 1015;
    public static readonly uint BEHAVIOR_EDITOR_DOCK_GROUP = 1016;
    public static readonly uint EMEVD_EDITOR_DOCK_GROUP = 1017;
    public static readonly uint ESD_EDITOR_DOCK_GROUP = 1018;
    public static readonly uint SOUND_EDITOR_DOCK_GROUP = 1019;
    public static readonly uint CUTSCENE_EDITOR_DOCK_GROUP = 1020;
    public static readonly uint SETTINGS_EDITOR_DOCK_GROUP = 1021;
    public static readonly uint PROJECTILE_EDITOR_DOCK_GROUP = 1022;
    public static readonly uint FACEGEN_EDITOR_DOCK_GROUP = 1023;
    public static readonly uint LUA_EDITOR_DOCK_GROUP = 1024;
    public static readonly uint ANIMATION_EDITOR_DOCK_GROUP = 1025;

    public static readonly uint MAP_EDITOR_VIEW_DOCK_GROUP = 1100;
    public static readonly uint MODEL_EDITOR_VIEW_DOCK_GROUP = 1101;
    public static readonly uint FILE_BROWSER_VIEW_DOCK_GROUP = 1103;
    public static readonly uint GPARAM_EDITOR_VIEW_DOCK_GROUP = 1104;
    public static readonly uint MATERIAL_EDITOR_VIEW_DOCK_GROUP = 1106;
    public static readonly uint PARAM_EDITOR_VIEW_DOCK_GROUP = 1107;
    public static readonly uint TEXT_EDITOR_VIEW_DOCK_GROUP = 1108;
    public static readonly uint TEXTURE_VIEWER_VIEW_DOCK_GROUP = 1109;
    public static readonly uint PROJECT_EDITOR_VIEW_DOCK_GROUP = 1110;
    public static readonly uint HAVOK_EDITOR_VIEW_DOCK_GROUP = 1112;
    public static readonly uint TIME_ACT_EDITOR_VIEW_DOCK_GROUP = 1113;
    public static readonly uint BEHAVIOR_EDITOR_VIEW_DOCK_GROUP = 1114;
    public static readonly uint EMEVD_EDITOR_VIEW_DOCK_GROUP = 1115;
    public static readonly uint ESD_EDITOR_VIEW_DOCK_GROUP = 1116;
    public static readonly uint SOUND_EDITOR_VIEW_DOCK_GROUP = 1117;
    public static readonly uint FX_EDITOR_VIEW_DOCK_GROUP = 1118;
    public static readonly uint CUTSCENE_EDITOR_VIEW_DOCK_GROUP = 1119;
    public static readonly uint PROJECTILE_EDITOR_VIEW_DOCK_GROUP = 1120;
    public static readonly uint FACEGEN_EDITOR_VIEW_DOCK_GROUP = 1121;
    public static readonly uint LUA_EDITOR_VIEW_DOCK_GROUP = 1122;
    public static readonly uint ANIMATION_EDITOR_VIEW_DOCK_GROUP = 1123;

    public static ImGuiWindowClass DockGroup_EditorView = new(
        classId: EDITOR_DOCK_GROUP, 
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_ProjectEditor = new(
        classId: PROJECT_EDITOR_DOCK_GROUP, 
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_FileBrowser = new(
        classId: FILE_BROWSER_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_GparamEditor = new(
        classId: GPARAM_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_MapEditor = new(
        classId: MAP_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_MaterialEditor = new(
        classId: MATERIAL_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_ModelEditor = new(
        classId: MODEL_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_TimeActEditor = new(
        classId: TIME_ACT_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_ParamEditor = new(
        classId: PARAM_EDITOR_DOCK_GROUP, 
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_TextEditor = new(
        classId: TEXT_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_TextureViewer = new(
        classId: TEXTURE_VIEWER_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_HavokEditor = new(
        classId: HAVOK_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_FxEditor = new(
        classId: FX_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_CutsceneEditor = new(
        classId: CUTSCENE_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_SettingsEditor = new(
        classId: SETTINGS_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_ProjectileEditor = new(
        classId: PROJECTILE_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_FaceGenEditor = new(
        classId: FACEGEN_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_AnimationEditor = new(
        classId: ANIMATION_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_MapEditorView = new(
        classId: MAP_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_ModelEditorView = new(
        classId: MODEL_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_TimeActEditorView = new(
        classId: TIME_ACT_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_FileBrowserView = new(
        classId: FILE_BROWSER_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_GparamEditorView = new(
        classId: GPARAM_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_MaterialEditorView = new(
        classId: MATERIAL_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_ParamEditorView = new(
        classId: PARAM_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_TextEditorView = new(
        classId: TEXT_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_TextureViewerView = new(
        classId: TEXTURE_VIEWER_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static readonly ImGuiWindowClass DockGroup_ProjectEditorView = new(
        classId: PROJECT_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_HavokEditorView = new(
        classId: HAVOK_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_BehaviorEditor = new(
        classId: BEHAVIOR_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_EmevdEditor = new(
        classId: EMEVD_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_EsdEditor = new(
        classId: ESD_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_LuaEditor = new(
        classId: LUA_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_LuaEditorView = new(
        classId: LUA_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);
    public static ImGuiWindowClass DockGroup_SoundEditor = new(
        classId: SOUND_EDITOR_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_BehaviorEditorView = new(
        classId: BEHAVIOR_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_EmevdEditorView = new(
        classId: EMEVD_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_EsdEditorView = new(
        classId: ESD_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_SoundEditorView = new(
        classId: SOUND_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_FxEditorView = new(
        classId: FX_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_CutsceneEditorView = new(
        classId: CUTSCENE_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_ProjectileEditorView = new(
        classId: PROJECTILE_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_FaceGenEditorView = new(
        classId: FACEGEN_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static ImGuiWindowClass DockGroup_AnimationEditorView = new(
        classId: ANIMATION_EDITOR_VIEW_DOCK_GROUP,
        dockingAllowUnclassed: false);

    public static void ApplyBaseStyle()
    {
        var scale = DPI.UIScale();
        ImGuiStylePtr style = ImGui.GetStyle();

        // Colors
        ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_Default_Text_Color);
        ImGui.PushStyleColor(ImGuiCol.WindowBg, UI.Current.ImGui_MainBg);
        ImGui.PushStyleColor(ImGuiCol.ChildBg, UI.Current.ImGui_ChildBg);
        ImGui.PushStyleColor(ImGuiCol.PopupBg, UI.Current.ImGui_PopupBg);
        ImGui.PushStyleColor(ImGuiCol.Border, UI.Current.ImGui_Border);
        ImGui.PushStyleColor(ImGuiCol.FrameBg, UI.Current.ImGui_Input_Background);
        ImGui.PushStyleColor(ImGuiCol.FrameBgHovered, UI.Current.ImGui_Input_Background_Hover);
        ImGui.PushStyleColor(ImGuiCol.FrameBgActive, UI.Current.ImGui_Input_Background_Active);
        ImGui.PushStyleColor(ImGuiCol.TitleBg, UI.Current.ImGui_TitleBarBg);
        ImGui.PushStyleColor(ImGuiCol.TitleBgActive, UI.Current.ImGui_TitleBarBg_Active);
        ImGui.PushStyleColor(ImGuiCol.MenuBarBg, UI.Current.ImGui_MenuBarBg);
        ImGui.PushStyleColor(ImGuiCol.ScrollbarBg, UI.Current.ImGui_ScrollbarBg);
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrab, UI.Current.ImGui_ScrollbarGrab);
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabHovered, UI.Current.ImGui_ScrollbarGrab_Hover);
        ImGui.PushStyleColor(ImGuiCol.ScrollbarGrabActive, UI.Current.ImGui_ScrollbarGrab_Active);
        ImGui.PushStyleColor(ImGuiCol.CheckMark, UI.Current.ImGui_Input_CheckMark);
        ImGui.PushStyleColor(ImGuiCol.SliderGrab, UI.Current.ImGui_SliderGrab);
        ImGui.PushStyleColor(ImGuiCol.SliderGrabActive, UI.Current.ImGui_SliderGrab_Active);
        ImGui.PushStyleColor(ImGuiCol.Button, UI.Current.ImGui_Button);
        ImGui.PushStyleColor(ImGuiCol.ButtonHovered, UI.Current.ImGui_Button_Hovered);
        ImGui.PushStyleColor(ImGuiCol.ButtonActive, UI.Current.ImGui_ButtonActive);
        ImGui.PushStyleColor(ImGuiCol.Header, UI.Current.ImGui_Selection);
        ImGui.PushStyleColor(ImGuiCol.HeaderHovered, UI.Current.ImGui_Selection_Hover);
        ImGui.PushStyleColor(ImGuiCol.HeaderActive, UI.Current.ImGui_Selection_Active);
        ImGui.PushStyleColor(ImGuiCol.Tab, UI.Current.ImGui_Tab);
        ImGui.PushStyleColor(ImGuiCol.TabHovered, UI.Current.ImGui_Tab_Hover);
        ImGui.PushStyleColor(ImGuiCol.TabSelected, UI.Current.ImGui_Tab_Active);
        ImGui.PushStyleColor(ImGuiCol.TabDimmed, UI.Current.ImGui_UnfocusedTab);
        ImGui.PushStyleColor(ImGuiCol.TabDimmedSelected, UI.Current.ImGui_UnfocusedTab_Active);

        // Sizes
        ImGui.PushStyleVar(ImGuiStyleVar.FrameBorderSize, 1.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.TabRounding, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarRounding, 0.0f);

        ImGui.PushStyleVar(ImGuiStyleVar.ScrollbarSize, 16.0f * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, new Vector2(100f, 100f) * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.FramePadding, style.FramePadding * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.CellPadding, style.CellPadding * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.IndentSpacing, style.IndentSpacing * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, style.ItemSpacing * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.ItemInnerSpacing, style.ItemInnerSpacing * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 1);
        ImGui.PushStyleVar(ImGuiStyleVar.ChildBorderSize, 1);
        ImGui.PushStyleVar(ImGuiStyleVar.PopupBorderSize, 1);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, style.WindowPadding * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.GrabMinSize, style.GrabMinSize * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.SeparatorTextPadding, style.SeparatorTextPadding * scale);
        ImGui.PushStyleVar(ImGuiStyleVar.DockingSeparatorSize, style.DockingSeparatorSize * scale);
    }

    public static void UnapplyBaseStyle()
    {
        ImGui.PopStyleColor(29);
        ImGui.PopStyleVar(17);
    }

    public static void ShowMenuIcon(string iconStr)
    {
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(0, ImGui.GetStyle().ItemSpacing.Y));
        ImGui.TextUnformatted(iconStr);
        ImGui.PopStyleVar(1);
        ImGui.SameLine();
    }

    public static void ShowActiveStatus(bool isActive)
    {
        if (isActive)
        {
            ImGui.SameLine();
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(0, ImGui.GetStyle().ItemSpacing.Y));
            ImGui.TextUnformatted($"{Icons.CheckSquare}");
            ImGui.PopStyleVar(1);
        }
        else
        {
            ImGui.SameLine();
            ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(0, ImGui.GetStyle().ItemSpacing.Y));
            ImGui.TextUnformatted($"{Icons.Square}");
            ImGui.PopStyleVar(1);
        }
    }

    /// <summary>
    /// Call right after an InputText: true on the frame the field is left after its text was edited, whether by
    /// Enter, Tab or a click elsewhere, but not by Escape (which reverts the text). Use this to apply a text field
    /// instead of ImGuiInputTextFlags.EnterReturnsTrue, which loses the edit when the user clicks away.
    /// When the field sits beside a Cancel button, also check <see cref="ImGui.IsItemActive"/> right after drawing
    /// that button: the click that left the field may have been on it.
    /// </summary>
    public static bool InputCommitted()
    {
        return ImGui.IsItemDeactivatedAfterEdit() && !ImGui.IsKeyPressed(ImGuiKey.Escape, false);
    }

    private static readonly Dictionary<uint, Vector2> DockSpaceSizes = new();

    /// <summary>
    /// Call right before ImGui.DockSpace (with a zero size). When the dockspace changes size, scales each docked
    /// panel by the same ratio, so the layout keeps its proportions. Without this, ImGui keeps the side panels at
    /// their pixel size and gives the whole change to the central node.
    /// </summary>
    public static unsafe void KeepDockRatios(uint dockspaceId)
    {
        var size = ImGui.GetContentRegionAvail();

        // Minimised or collapsed: keep the last real size, so the layout comes back as it was
        if (size.X < 64 || size.Y < 64)
            return;

        var node = ImGuiP.DockBuilderGetNode(dockspaceId);
        if (node.Handle == null)
        {
            DockSpaceSizes.Remove(dockspaceId);
            return;
        }

        // First sight of this dockspace: compare with the size it was saved at, so ratios also survive a restart
        if (!DockSpaceSizes.TryGetValue(dockspaceId, out var last))
            last = node.Handle->Size;

        if (last.X > 0 && last.Y > 0 && last != size)
            ScaleDockChildren(node.Handle, size / last);

        DockSpaceSizes[dockspaceId] = size;
    }

    private static unsafe void ScaleDockChildren(ImGuiDockNode* node, Vector2 scale)
    {
        var children = &node->ChildNodes_0;
        for (int i = 0; i < 2; i++)
        {
            var child = children[i];
            if (child == null)
                continue;

            var reference = child->SizeRef;
            if (reference.X <= 0) reference.X = child->Size.X;
            if (reference.Y <= 0) reference.Y = child->Size.Y;
            child->SizeRef = reference * scale;

            ScaleDockChildren(child, scale);
        }
    }

    /// <summary>
    /// True when the last item lies wholly inside the current window's visible area (vertically). Lets a list scroll
    /// to its selection only when needed, so stepping with the arrow keys doesn't recentre it every press.
    /// </summary>
    public static bool IsLastItemFullyInView()
    {
        var top = ImGui.GetWindowPos().Y;
        var bottom = top + ImGui.GetWindowHeight();
        return ImGui.GetItemRectMin().Y >= top && ImGui.GetItemRectMax().Y <= bottom;
    }

    /// <summary>
    /// For a list stepped with the arrow keys: +1 for Down, -1 for Up, else 0. Arrows with Ctrl, Alt or Shift are
    /// left alone, as those are other shortcuts (Alt+Up / Down reorders, for one).
    /// Call it only while the list's window has focus and no field is being edited.
    /// </summary>
    public static int ListStepKey()
    {
        var io = ImGui.GetIO();
        if (io.KeyCtrl || io.KeyAlt || io.KeyShift)
            return 0;

        return ImGui.IsKeyPressed(ImGuiKey.DownArrow) ? 1 : ImGui.IsKeyPressed(ImGuiKey.UpArrow) ? -1 : 0;
    }

    /// <summary>
    /// Scrolls a clipped list (rows of one text line each, starting at <paramref name="startY"/>, the cursor Y before
    /// the clipper) so row <paramref name="index"/> is visible: only when it's out of view, and then centred, so
    /// stepping with the arrow keys doesn't move the list until the selection reaches its edge.
    /// </summary>
    public static void ScrollClippedRowIntoView(float startY, int index)
    {
        var lineHeight = ImGui.GetTextLineHeightWithSpacing();
        var itemTop = startY + index * lineHeight;
        var viewTop = ImGui.GetScrollY();
        var viewHeight = ImGui.GetWindowHeight();

        if (itemTop < viewTop || itemTop + lineHeight > viewTop + viewHeight)
            ImGui.SetScrollY(Math.Max(0f, itemTop - (viewHeight - lineHeight) * 0.5f));
    }

    public static void Tooltip(string desc)
    {
        if (ImGui.IsItemHovered())
        {
            ImGui.BeginTooltip();
            ImGui.PushTextWrapPos(450.0f);
            ImGui.TextUnformatted(desc);
            ImGui.PopTextWrapPos();
            ImGui.EndTooltip();
        }
    }

    public static void Spacer()
    {
        var size = ImGui.GetWindowSize();

        ImGui.PushTextWrapPos(size.X);
        ImGui.TextUnformatted("");
        ImGui.PopTextWrapPos();
    }

    public static void WrappedText(string text)
    {
        var size = ImGui.GetWindowSize();

        ImGui.PushTextWrapPos(size.X);
        ImGui.TextUnformatted(text);
        ImGui.PopTextWrapPos();
    }

    /// <summary>
    /// A ? button at the end of a tab bar that opens the open tab's help (its description and steps) in a popup.
    /// Call it between BeginTabBar and EndTabBar, after the tab items, so the open tab is the one drawn this frame.
    /// </summary>
    public static void TabHelpButton(string id, string title, params string[] texts)
    {
        if (texts == null || texts.Length == 0)
            return;

        var popup = $"##{id}Popup";

        if (ImGui.TabItemButton($"{Icons.QuestionCircle}##{id}", ImGuiTabItemFlags.Trailing | ImGuiTabItemFlags.NoTooltip))
            ImGui.OpenPopup(popup);
        Tooltip(LOC.Get("EDITOR_Help_Button_TT"));

        HelpPopup(popup, title, texts);
    }

    /// <summary>
    /// A ? button on the same line as the item before it, opening the given help (e.g. how the entry chosen in a combo
    /// is used) in a popup. Draw that item with <see cref="HelpButtonItemWidth" /> so the button fits at the right.
    /// </summary>
    public static void HelpButton(string id, string title, params string[] texts)
    {
        ImGui.SameLine();

        var popup = $"##{id}Popup";

        if (ImGui.Button($"{Icons.QuestionCircle}##{id}", DPI.IconButtonSize))
            ImGui.OpenPopup(popup);
        Tooltip(LOC.Get("EDITOR_Help_Button_TT"));

        HelpPopup(popup, title, texts);
    }

    /// <summary>The width for an item followed by <see cref="HelpButton" />: the rest of the line less the button.</summary>
    public static float HelpButtonItemWidth()
        => -(DPI.IconButtonSize.X + ImGui.GetStyle().ItemSpacing.X);

    private static void HelpPopup(string popup, string title, string[] texts)
    {
        // A set width, as wrapped text in an auto-sized window never wraps; the height fits up to a limit, then scrolls
        ImGui.SetNextWindowSize(new Vector2(480, 0) * DPI.UIScale(), ImGuiCond.Always);
        ImGui.SetNextWindowSizeConstraints(Vector2.Zero, new Vector2(480, 520) * DPI.UIScale());

        if (!ImGui.BeginPopup(popup))
            return;

        WrappedTextColored(UI.Current.ImGui_Benefit_Text_Color, title);

        foreach (var text in texts)
        {
            Spacer();
            WrappedText(text);
        }

        ImGui.EndPopup();
    }

    /// <summary>
    /// A panel shown in place of content that can't be shown yet: a centered title and a short explanation of what
    /// to do. Follow it with the buttons that do it.
    /// </summary>
    public static void EmptyState(string title, string body)
    {
        var avail = ImGui.GetContentRegionAvail().X;

        ImGui.Dummy(new Vector2(0, 12f * DPI.UIScale()));

        var titleWidth = ImGui.CalcTextSize(title).X;
        ImGui.SetCursorPosX(ImGui.GetCursorPosX() + MathF.Max(0, (avail - titleWidth) * 0.5f));
        ImGui.TextColored(UI.Current.ImGui_AliasName_Text, title);

        ImGui.Dummy(new Vector2(0, 4f * DPI.UIScale()));

        if (!string.IsNullOrEmpty(body))
        {
            ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + avail);
            ImGui.TextUnformatted(body);
            ImGui.PopTextWrapPos();
        }

        ImGui.Dummy(new Vector2(0, 8f * DPI.UIScale()));
    }

    /// <summary>
    /// A full-width button that can be disabled, whose tooltip still shows while it is, so it can say why.
    /// </summary>
    public static bool ExplainedButton(string label, string tooltip, bool enabled)
    {
        ImGui.PushStyleVar(ImGuiStyleVar.ButtonTextAlign, new Vector2(0.01f, 0.5f));

        if (!enabled)
            ImGui.BeginDisabled();

        var pressed = ImGui.Button(label, new Vector2(-1, GetButtonSize().Y));

        if (!enabled)
            ImGui.EndDisabled();

        ImGui.PopStyleVar();

        if (!string.IsNullOrEmpty(tooltip) && ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.BeginTooltip();
            ImGui.PushTextWrapPos(450.0f);
            ImGui.TextUnformatted(tooltip);
            ImGui.PopTextWrapPos();
            ImGui.EndTooltip();
        }

        return pressed && enabled;
    }

    public static void WrappedTextColored(Vector4 color, string text)
    {
        var size = ImGui.GetWindowSize();

        ImGui.PushTextWrapPos(size.X);
        ImGui.PushStyleColor(ImGuiCol.Text, color);
        ImGui.TextUnformatted(text);
        ImGui.PopStyleColor();
        ImGui.PopTextWrapPos();
    }

    public static void WideTooltip(string desc)
    {
        if (ImGui.IsItemHovered())
        {
            ImGui.BeginTooltip();
            ImGui.PushTextWrapPos(800.0f);
            ImGui.TextUnformatted(desc);
            ImGui.PopTextWrapPos();
            ImGui.EndTooltip();
        }
    }

    public static string GetKeybindHint(string hint)
    {
        if (hint == "")
            return "None";
        else
            return hint;
    }

    public static void WrappedYellowText(string text)
    {
        var size = ImGui.GetWindowSize();

        ImGui.PushTextWrapPos(size.X);
        ImGui.PushStyleColor(ImGuiCol.Text, UI.Current.ImGui_AliasName_Text);
        ImGui.TextUnformatted(text);
        ImGui.PopStyleColor();
        ImGui.PopTextWrapPos();
    }

    public static void DisplayAlias(string aliasName)
    {
        if (aliasName != "")
        {
            ImGui.SameLine();
            if (CFG.Current.Interface.Interface_Alias_Wordwrap_General)
            {
                ImGui.PushTextWrapPos();
                ImGui.TextColored(UI.Current.ImGui_AliasName_Text, @$"{aliasName}");
                ImGui.PopTextWrapPos();
            }
            else
            {
                ImGui.TextColored(UI.Current.ImGui_AliasName_Text, @$"{aliasName}");
            }
        }
    }

    public static void DisplayAlias(string aliasName, bool customWrapBool)
    {
        if (aliasName != "")
        {
            ImGui.SameLine();
            if (customWrapBool)
            {
                ImGui.PushTextWrapPos();
                ImGui.TextColored(UI.Current.ImGui_AliasName_Text, @$"{aliasName}");
                ImGui.PopTextWrapPos();
            }
            else
            {
                ImGui.TextColored(UI.Current.ImGui_AliasName_Text, @$"{aliasName}");
            }
        }
    }

    /// <summary>
    /// Shows an alias as a list section's two alias toggles have it: nothing when display is off; cut short with an
    /// ellipsis at the window's edge when truncate is on (the whole alias shown on hover); else in full, wrapped onto
    /// more lines when wrap is on. Drawn on the same line as the last item unless sameLine is off. reserve keeps that
    /// much width free for what is drawn after the alias on the same line.
    /// </summary>
    public static void DisplaySectionAlias(string alias, bool display, bool truncate, bool wrap = false,
        Vector4? color = null, bool sameLine = true, float reserve = 0)
    {
        if (!display || string.IsNullOrEmpty(alias))
            return;

        var textColor = color ?? UI.Current.ImGui_AliasName_Text;

        if (sameLine)
            ImGui.SameLine();

        if (truncate)
        {
            var text = TruncateToWidth(alias, ImGui.GetContentRegionAvail().X - reserve);

            ImGui.TextColored(textColor, text);

            if (text.Length != alias.Length)
                Tooltip(alias);
        }
        else if (wrap)
        {
            ImGui.PushTextWrapPos();
            ImGui.TextColored(textColor, alias);
            ImGui.PopTextWrapPos();
        }
        else
        {
            ImGui.TextColored(textColor, alias);
        }
    }

    /// <summary>
    /// The width a text drawn after an alias on the same line takes, with the gap before it: the reserve to pass to
    /// <see cref="DisplaySectionAlias"/>
    /// </summary>
    public static float TrailingTextWidth(string text) =>
        string.IsNullOrEmpty(text) ? 0 : ImGui.CalcTextSize(text).X + ImGui.GetStyle().ItemSpacing.X;

    /// <summary>
    /// Cuts the text short with an ellipsis so it fits the width, finding the longest start that does
    /// </summary>
    public static string TruncateToWidth(string text, float width)
    {
        if (ImGui.CalcTextSize(text).X <= width)
            return text;

        const string ellipsis = "...";

        if (ImGui.CalcTextSize(ellipsis).X > width)
            return "";

        int low = 0, high = text.Length;

        while (low < high)
        {
            var mid = (low + high + 1) / 2;

            if (ImGui.CalcTextSize(text[..mid].TrimEnd() + ellipsis).X <= width)
                low = mid;
            else
                high = mid - 1;
        }

        return text[..low].TrimEnd() + ellipsis;
    }

    public static void DisplayColoredAlias(string aliasName, Vector4 color)
    {
        if (aliasName != "")
        {
            ImGui.SameLine();
            if (CFG.Current.Interface.Interface_Alias_Wordwrap_General)
            {
                ImGui.PushTextWrapPos();
                ImGui.TextColored(color, @$"{aliasName}");
                ImGui.PopTextWrapPos();
            }
            else
            {
                ImGui.TextColored(color, @$"{aliasName}");
            }
        }
    }

    public static void DisplayColoredAlias(string aliasName, Vector4 color, bool customWrapBool)
    {
        if (aliasName != "")
        {
            ImGui.SameLine();
            if (customWrapBool)
            {
                ImGui.PushTextWrapPos();
                ImGui.TextColored(color, @$"{aliasName}");
                ImGui.PopTextWrapPos();
            }
            else
            {
                ImGui.TextColored(color, @$"{aliasName}");
            }
        }
    }

    public static void CopyToClipboard(string text)
    {
        PlatformUtils.Instance.SetClipboardText(text);
    }

    public static void TitleHeader(string title, string tooltip)
    {
        if(CFG.Current.Interface.Interface_Display_Title_Headers)
        {
            SimpleHeader(title, tooltip);
        }
    }

    public static void SimpleHeader(string title, string tooltip)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders;

        if (ImGui.BeginTable($"{title.GetHashCode()}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            ImGui.AlignTextToFramePadding();
            ImGui.Text($"{title}");

            if (tooltip != "")
            {
                GUI.Tooltip(tooltip);
            }

            ImGui.EndTable();
        }
    }

    public static void SimpleHeader(string id, string title, string tooltip, Vector4 textColor)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            ImGui.AlignTextToFramePadding();
            ImGui.TextColored(textColor, $"{title}");

            if (tooltip != "")
            {
                GUI.Tooltip(tooltip);
            }

            ImGui.EndTable();
        }
    }

    public static void ConditionalHeader(string id, string title, string tooltip, Vector4 textColor, ref bool visibilityToggle)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            ImGui.AlignTextToFramePadding();
            ImGui.TextColored(textColor, $"{title}");
            ImGui.SameLine();

            var icon = visibilityToggle ? Icons.Eye : Icons.EyeSlash;

            ImGui.PushItemFlag(ImGuiItemFlags.NoNav, true);
            ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.Border, Vector4.Zero);
            if (ImGui.Button($"{icon}", DPI.InlineIconButtonSize))
            {
                visibilityToggle = !visibilityToggle;
            }
            ImGui.PopStyleColor(4);
            ImGui.PopItemFlag();

            GUI.Tooltip(tooltip);

            ImGui.EndTable();
        }
    }


    public static void ConditionalHeader(string title, string tooltip, ref bool visibilityToggle)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit | ImGuiTableFlags.Borders;

        if (ImGui.BeginTable($"{title.GetHashCode()}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            ImGui.AlignTextToFramePadding();
            ImGui.Text($"{title}");
            ImGui.SameLine();

            var icon = visibilityToggle ? Icons.Eye : Icons.EyeSlash;

            ImGui.PushItemFlag(ImGuiItemFlags.NoNav, true);
            ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.ButtonHovered, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.ButtonActive, Vector4.Zero);
            ImGui.PushStyleColor(ImGuiCol.Border, Vector4.Zero);
            if (ImGui.Button($"{icon}", DPI.InlineIconButtonSize))
            {
                visibilityToggle = !visibilityToggle;
            }
            ImGui.PopStyleColor(4);
            ImGui.PopItemFlag();

            GUI.Tooltip(tooltip);

            ImGui.EndTable();
        }
    }

    public static nuint GetTextInputBuffer(string contents)
    {
        int byteCount = Encoding.UTF8.GetByteCount(contents) + 1;
        return (nuint)byteCount;
    }


    public static ImGuiWindowFlags GetMainWindowFlags()
    {
        var flags = ImGuiWindowFlags.MenuBar | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse;

        if (!CFG.Current.Interface.Interface_Allow_Window_Movement)
        {
            flags |= ImGuiWindowFlags.NoMove;
        }

        return flags;
    }
    public static ImGuiWindowFlags GetInnerWindowFlags()
    {
        var flags = ImGuiWindowFlags.None | ImGuiWindowFlags.NoScrollbar | ImGuiWindowFlags.NoScrollWithMouse
            | EditorHost.AppearingFlags;

        if (!CFG.Current.Interface.Interface_Allow_Window_Movement)
        {
            flags |= ImGuiWindowFlags.NoMove;
        }

        return flags;
    }
    public static ImGuiWindowFlags GetTextureViewerFlags()
    {
        var flags = ImGuiWindowFlags.None | ImGuiWindowFlags.AlwaysHorizontalScrollbar | ImGuiWindowFlags.AlwaysVerticalScrollbar;

        if (!CFG.Current.Interface.Interface_Allow_Window_Movement)
        {
            flags |= ImGuiWindowFlags.NoMove;
        }

        return flags;
    }
    public static ImGuiWindowFlags GetDisplayViewWindowFlags()
    {
        var flags = ImGuiWindowFlags.NoBackground | ImGuiWindowFlags.NoNav | EditorHost.AppearingFlags;

        if (!CFG.Current.Interface.Interface_Allow_Window_Movement)
        {
            flags |= ImGuiWindowFlags.NoMove;
        }

        return flags;
    }

    public static ImGuiWindowFlags GetPopupWindowFlags()
    {
        var flags = ImGuiWindowFlags.NoCollapse;

        return flags;
    }
    public static ImGuiWindowFlags GetEditorPopupWindowFlags()
    {
        var flags = ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.MenuBar;

        return flags;
    }

    public static ImGuiWindowFlags GetFloatingWindowFlags()
    {
        var flags = ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.MenuBar | ImGuiWindowFlags.NoDocking;

        return flags;
    }
    public static ImGuiWindowFlags GetLoggerWindowFlags()
    {
        var flags = ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoDocking;

        return flags;
    }

    public static ImGuiWindowFlags GetToolPaletteWindowFlags()
    {
        var flags = ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.MenuBar | ImGuiWindowFlags.NoDocking;

        return flags;
    }

    public static float GetEnumListHeight(int count)
    {
        return 20 * DPI.UIScale() + (ImGui.GetTextLineHeightWithSpacing() * Math.Min(12, count) * 1f);
    }

    public static void SetupPopupWindow()
    {
        var viewport = PopupViewport();
        Vector2 center = viewport.Pos + viewport.Size / 2;

        ImGui.SetNextWindowPos(center, ImGuiCond.Appearing, new Vector2(0.5f, 0.5f));

        // Half the window it opens over (the main window's size is the display size)
        var size = new Vector2(viewport.Size.X * 0.5f, viewport.Size.Y * 0.5f);
        ImGui.SetNextWindowSize(size);
    }

    /// <summary>
    /// The viewport a popup opened from here should be centred on: that of the window being drawn, so a popup
    /// opened in a popped-out editor's window opens on that window rather than on the main one. The main viewport
    /// outside any window.
    /// </summary>
    public static unsafe ImGuiViewportPtr PopupViewport()
    {
        var viewport = ImGui.GetWindowViewport();

        return viewport.Handle != null ? viewport : ImGui.GetMainViewport();
    }

    public static void ApplyDiffHeaderBackground()
    {
        ApplyDiffHeaderBackground(UI.Current.ParamRowDiffBackgroundColor);
    }

    /// <summary>
    /// Fills the next line's width with a background colour, behind the item drawn next
    /// </summary>
    public static void ApplyDiffHeaderBackground(Vector4 color)
    {
        Vector2 pMin = ImGui.GetCursorScreenPos();
        Vector2 pMax = new Vector2(
            pMin.X + ImGui.GetContentRegionAvail().X,
            pMin.Y + ImGui.GetTextLineHeightWithSpacing()
        );

        // Draw background
        ImGui.GetWindowDrawList().AddRectFilled(
            pMin,
            pMax,
            ImGui.ColorConvertFloat4ToU32(color)
        );
    }

    // Sizing
    public static void SetInputWidth()
    {
        // The window width is in screen pixels, so it already follows the UI scale
        ImGui.SetNextItemWidth(ImGui.GetWindowWidth() * 0.75f);
    }

    public static Vector2 GetSmallPopupSize()
    {
        var width = ImGui.GetWindowWidth();
        var height = ImGui.GetWindowHeight();

        return new Vector2(width * 0.25f, height * 0.3f);
    }

    public static Vector2 GetMediumPopupSize()
    {
        var width = ImGui.GetWindowWidth();
        var height = ImGui.GetWindowHeight();

        return new Vector2(width * 0.25f, height * 0.5f);
    }

    // Int Input
    public static void IntInput(string id, ref int input, string name = "")
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            var width = ImGui.GetWindowWidth() * 0.5f;
            if (name == "")
                width = ImGui.GetWindowWidth();

            ImGui.PushItemWidth(width);
            ImGui.InputInt($"{name}##{id}_input", ref input);

            ImGui.EndTable();
        }
    }

    // Text Input
    public static void HintTextInput(string id, ref string input, string hint, string name = "")
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            var width = ImGui.GetWindowWidth() * 0.5f;
            if (name == "")
                width = ImGui.GetWindowWidth();

            ImGui.PushItemWidth(width);
            ImGui.InputTextWithHint($"{name}##{id}_input", hint, ref input, 255);

            ImGui.EndTable();
        }
    }

    public static void SinglelineTextInput(string id, ref string input, string name = "")
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            var width = ImGui.GetWindowWidth() * 0.5f;
            if (name == "")
                width = ImGui.GetWindowWidth();

            ImGui.PushItemWidth(width);
            ImGui.InputText($"{name}##{id}_input", ref input, 255);

            ImGui.EndTable();
        }
    }

    /// <summary>
    /// A multi-line text box (the code editor: undo, find and replace, line numbers, no size limit) bound to a string,
    /// which is updated as it is typed.
    /// </summary>
    public static void MultilineTextInput(string id, ref string input, bool readOnly = false)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            var inputSize = GetMultilineTextSize();

            CodeTextInput.Draw($"{id}_input", ref input, inputSize, new CodeTextOptions { ReadOnly = readOnly });

            ImGui.EndTable();
        }
    }

    public static void SinglelineTextInputWithHint(string id, ref string input, string hint, bool readOnly = false)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ImGui.TableNextRow();
            ImGui.TableSetColumnIndex(0);

            var width = ImGui.GetWindowWidth() * 0.5f;

            ImGui.PushItemWidth(width);
            ImGui.InputTextWithHint($"##{id}_input", hint, ref input, 255);

            ImGui.EndTable();
        }
    }

    public static Vector2 GetMultilineTextSize(float height = 150f)
    {
        var width = ImGui.GetWindowWidth();

        return new Vector2(width, height);
    }

    // Button Input
    public static void ButtonInputEntry(string buttonId, string buttonTitle, string buttonTooltip, Action buttonFunc, bool allowButtonFunc = true)
    {
        ImGui.TableNextRow();
        ImGui.TableSetColumnIndex(0);

        ImGui.PushStyleVar(ImGuiStyleVar.ButtonTextAlign, new Vector2(0.01f, 0.5f));
        if (allowButtonFunc)
        {
            if (ImGui.Button($"{buttonTitle}##{buttonId}", GetButtonSize()))
            {
                buttonFunc.Invoke();
            }
        }
        else
        {
            ImGui.BeginDisabled();
            if (ImGui.Button($"{buttonTitle}##{buttonId}", GetButtonSize()))
            {
            }
            ImGui.EndDisabled();
        }
        ImGui.PopStyleVar();
        if(buttonTooltip != "")
        {
            Tooltip(buttonTooltip);
        }
    }

    public static Vector2 GetButtonSize(float height = 24f)
    {
        var width = ImGui.GetWindowWidth();

        // The height is at 100% UI scale: it grows with the scale, and never below a frame's height, so the text
        // (which grows with the font) isn't cut off
        return new Vector2(width, MathF.Max(height * DPI.UIScale(), ImGui.GetFrameHeight()));
    }

    public static void MultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);

            ImGui.EndTable();
        }
    }

    public static void MultiButtonInput(string id, 
        string id1, string title1, string tooltip1, Action func1,
        string id2, string title2, string tooltip2, Action func2)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);
            ButtonInputEntry(id2, title2, tooltip2, func2);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1,
        string id2, string title2, string tooltip2, Action func2, bool allowFunc2)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);
            ButtonInputEntry(id2, title2, tooltip2, func2, allowFunc2);

            ImGui.EndTable();
        }
    }

    public static void MultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1,
        string id2, string title2, string tooltip2, Action func2,
        string id3, string title3, string tooltip3, Action func3)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);
            ButtonInputEntry(id2, title2, tooltip2, func2);
            ButtonInputEntry(id3, title3, tooltip3, func3);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1,
        string id2, string title2, string tooltip2, Action func2, bool allowFunc2,
        string id3, string title3, string tooltip3, Action func3, bool allowFunc3)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);
            ButtonInputEntry(id2, title2, tooltip2, func2, allowFunc2);
            ButtonInputEntry(id3, title3, tooltip3, func3, allowFunc3);

            ImGui.EndTable();
        }
    }

    public static void MultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1,
        string id2, string title2, string tooltip2, Action func2,
        string id3, string title3, string tooltip3, Action func3,
        string id4, string title4, string tooltip4, Action func4)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);
            ButtonInputEntry(id2, title2, tooltip2, func2);
            ButtonInputEntry(id3, title3, tooltip3, func3);
            ButtonInputEntry(id4, title4, tooltip4, func4);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1,
        string id2, string title2, string tooltip2, Action func2, bool allowFunc2,
        string id3, string title3, string tooltip3, Action func3, bool allowFunc3,
        string id4, string title4, string tooltip4, Action func4, bool allowFunc4)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);
            ButtonInputEntry(id2, title2, tooltip2, func2, allowFunc2);
            ButtonInputEntry(id3, title3, tooltip3, func3, allowFunc3);
            ButtonInputEntry(id4, title4, tooltip4, func4, allowFunc4);

            ImGui.EndTable();
        }
    }

    public static void MultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1,
        string id2, string title2, string tooltip2, Action func2,
        string id3, string title3, string tooltip3, Action func3,
        string id4, string title4, string tooltip4, Action func4,
        string id5, string title5, string tooltip5, Action func5)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);
            ButtonInputEntry(id2, title2, tooltip2, func2);
            ButtonInputEntry(id3, title3, tooltip3, func3);
            ButtonInputEntry(id4, title4, tooltip4, func4);
            ButtonInputEntry(id5, title5, tooltip5, func5);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1,
        string id2, string title2, string tooltip2, Action func2, bool allowFunc2,
        string id3, string title3, string tooltip3, Action func3, bool allowFunc3,
        string id4, string title4, string tooltip4, Action func4, bool allowFunc4,
        string id5, string title5, string tooltip5, Action func5, bool allowFunc5)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);
            ButtonInputEntry(id2, title2, tooltip2, func2, allowFunc2);
            ButtonInputEntry(id3, title3, tooltip3, func3, allowFunc3);
            ButtonInputEntry(id4, title4, tooltip4, func4, allowFunc4);
            ButtonInputEntry(id5, title5, tooltip5, func5, allowFunc5);

            ImGui.EndTable();
        }
    }

    public static void MultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1,
        string id2, string title2, string tooltip2, Action func2,
        string id3, string title3, string tooltip3, Action func3,
        string id4, string title4, string tooltip4, Action func4,
        string id5, string title5, string tooltip5, Action func5,
        string id6, string title6, string tooltip6, Action func6)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);
            ButtonInputEntry(id2, title2, tooltip2, func2);
            ButtonInputEntry(id3, title3, tooltip3, func3);
            ButtonInputEntry(id4, title4, tooltip4, func4);
            ButtonInputEntry(id5, title5, tooltip5, func5);
            ButtonInputEntry(id6, title6, tooltip6, func6);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1,
        string id2, string title2, string tooltip2, Action func2, bool allowFunc2,
        string id3, string title3, string tooltip3, Action func3, bool allowFunc3,
        string id4, string title4, string tooltip4, Action func4, bool allowFunc4,
        string id5, string title5, string tooltip5, Action func5, bool allowFunc5,
        string id6, string title6, string tooltip6, Action func6, bool allowFunc6)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);
            ButtonInputEntry(id2, title2, tooltip2, func2, allowFunc2);
            ButtonInputEntry(id3, title3, tooltip3, func3, allowFunc3);
            ButtonInputEntry(id4, title4, tooltip4, func4, allowFunc4);
            ButtonInputEntry(id5, title5, tooltip5, func5, allowFunc5);
            ButtonInputEntry(id6, title6, tooltip6, func6, allowFunc6);

            ImGui.EndTable();
        }
    }

    public static void MultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1,
        string id2, string title2, string tooltip2, Action func2,
        string id3, string title3, string tooltip3, Action func3,
        string id4, string title4, string tooltip4, Action func4,
        string id5, string title5, string tooltip5, Action func5,
        string id6, string title6, string tooltip6, Action func6,
        string id7, string title7, string tooltip7, Action func7)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);
            ButtonInputEntry(id2, title2, tooltip2, func2);
            ButtonInputEntry(id3, title3, tooltip3, func3);
            ButtonInputEntry(id4, title4, tooltip4, func4);
            ButtonInputEntry(id5, title5, tooltip5, func5);
            ButtonInputEntry(id6, title6, tooltip6, func6);
            ButtonInputEntry(id7, title7, tooltip7, func7);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1,
        string id2, string title2, string tooltip2, Action func2, bool allowFunc2,
        string id3, string title3, string tooltip3, Action func3, bool allowFunc3,
        string id4, string title4, string tooltip4, Action func4, bool allowFunc4,
        string id5, string title5, string tooltip5, Action func5, bool allowFunc5,
        string id6, string title6, string tooltip6, Action func6, bool allowFunc6,
        string id7, string title7, string tooltip7, Action func7, bool allowFunc7)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);
            ButtonInputEntry(id2, title2, tooltip2, func2, allowFunc2);
            ButtonInputEntry(id3, title3, tooltip3, func3, allowFunc3);
            ButtonInputEntry(id4, title4, tooltip4, func4, allowFunc4);
            ButtonInputEntry(id5, title5, tooltip5, func5, allowFunc5);
            ButtonInputEntry(id6, title6, tooltip6, func6, allowFunc6);
            ButtonInputEntry(id7, title7, tooltip7, func7, allowFunc7);

            ImGui.EndTable();
        }
    }

    public static void MultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1,
        string id2, string title2, string tooltip2, Action func2,
        string id3, string title3, string tooltip3, Action func3,
        string id4, string title4, string tooltip4, Action func4,
        string id5, string title5, string tooltip5, Action func5,
        string id6, string title6, string tooltip6, Action func6,
        string id7, string title7, string tooltip7, Action func7,
        string id8, string title8, string tooltip8, Action func8)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1);
            ButtonInputEntry(id2, title2, tooltip2, func2);
            ButtonInputEntry(id3, title3, tooltip3, func3);
            ButtonInputEntry(id4, title4, tooltip4, func4);
            ButtonInputEntry(id5, title5, tooltip5, func5);
            ButtonInputEntry(id6, title6, tooltip6, func6);
            ButtonInputEntry(id7, title7, tooltip7, func7);
            ButtonInputEntry(id8, title8, tooltip8, func8);

            ImGui.EndTable();
        }
    }

    public static void ConditionalMultiButtonInput(string id,
        string id1, string title1, string tooltip1, Action func1, bool allowFunc1,
        string id2, string title2, string tooltip2, Action func2, bool allowFunc2,
        string id3, string title3, string tooltip3, Action func3, bool allowFunc3,
        string id4, string title4, string tooltip4, Action func4, bool allowFunc4,
        string id5, string title5, string tooltip5, Action func5, bool allowFunc5,
        string id6, string title6, string tooltip6, Action func6, bool allowFunc6,
        string id7, string title7, string tooltip7, Action func7, bool allowFunc7,
        string id8, string title8, string tooltip8, Action func8, bool allowFunc8)
    {
        var tblFlags = ImGuiTableFlags.SizingFixedFit;

        if (ImGui.BeginTable($"{id}", 1, tblFlags))
        {
            ImGui.TableSetupColumn("Title", ImGuiTableColumnFlags.WidthFixed);

            ButtonInputEntry(id1, title1, tooltip1, func1, allowFunc1);
            ButtonInputEntry(id2, title2, tooltip2, func2, allowFunc2);
            ButtonInputEntry(id3, title3, tooltip3, func3, allowFunc3);
            ButtonInputEntry(id4, title4, tooltip4, func4, allowFunc4);
            ButtonInputEntry(id5, title5, tooltip5, func5, allowFunc5);
            ButtonInputEntry(id6, title6, tooltip6, func6, allowFunc6);
            ButtonInputEntry(id7, title7, tooltip7, func7, allowFunc7);
            ButtonInputEntry(id8, title8, tooltip8, func8, allowFunc8);

            ImGui.EndTable();
        }
    }

    public static void DisplayToggleButton(string key, string icon, ref bool cfgVar, string offLoc, string onLoc, string tooltipLoc)
    {
        ImGui.SameLine();

        if (ImGui.Button($"{icon}##{key}", DPI.IconButtonSize))
        {
            cfgVar = !cfgVar;
        }

        var toggleMode = LOC.Get(offLoc);
        if (cfgVar)
            toggleMode = LOC.Get(onLoc);

        GUI.Tooltip(LOC.Get(tooltipLoc, toggleMode));
    }

    public static void DisplayHeader(string imguiKey)
    {
        ImGui.BeginChild($"{imguiKey}", EditorFilters.GetHeaderSize(), ImGuiChildFlags.Borders);
    }

    public static void EndHeader()
    {
        ImGui.EndChild();
    }
}

public class InputTextHandler
{
    private byte[] _buffer;

    public InputTextHandler(string initialValue, int size = 512)
    {
        _buffer = new byte[size];
        Update(initialValue);
    }

    public void Update(string value)
    {
        value ??= "";

        // Grow the buffer for long values (a long Japanese row name is over 512 bytes in UTF-8), keeping room to
        // type. Writing a value larger than the buffer used to throw.
        var needed = Encoding.UTF8.GetByteCount(value) + 1;

        if (needed > _buffer.Length)
        {
            _buffer = new byte[needed + 256];
        }

        Array.Clear(_buffer, 0, _buffer.Length);
        Encoding.UTF8.GetBytes(value, 0, value.Length, _buffer, 0);
    }

    public bool Draw(string label, out string result)
    {
        bool changed = false;
        unsafe
        {
            fixed (byte* bufPtr = _buffer)
            {
                if (ImGui.InputText(label, bufPtr, (uint)_buffer.Length))
                {
                    int len = Array.IndexOf(_buffer, (byte)0);
                    result = Encoding.UTF8.GetString(_buffer, 0, len >= 0 ? len : _buffer.Length);
                    changed = true;
                }
                else
                {
                    result = null;
                }
            }
        }
        return changed;
    }

}

/// <summary>
/// Version that only applies change after deactivation of edit
/// </summary>
public class DelayedInputTextHandler
{
    private byte[] _buffer;

    public DelayedInputTextHandler(string initialValue, int size = 512)
    {
        _buffer = new byte[size];
        Update(initialValue);
    }

    public void Update(string value)
    {
        value ??= "";

        // Grow the buffer for long values (a long Japanese row name is over 512 bytes in UTF-8), keeping room to
        // type. Writing a value larger than the buffer used to throw.
        var needed = Encoding.UTF8.GetByteCount(value) + 1;

        if (needed > _buffer.Length)
        {
            _buffer = new byte[needed + 256];
        }

        Array.Clear(_buffer, 0, _buffer.Length);
        Encoding.UTF8.GetBytes(value, 0, value.Length, _buffer, 0);
    }

    public bool Draw(string label, out string result)
    {
        bool changed = false;
        unsafe
        {
            fixed (byte* bufPtr = _buffer)
            {
                if (ImGui.InputText(label, bufPtr, (uint)_buffer.Length))
                {
                    int len = Array.IndexOf(_buffer, (byte)0);
                    result = Encoding.UTF8.GetString(_buffer, 0, len >= 0 ? len : _buffer.Length);
                }
                else
                {
                    result = null;
                }

                if(ImGui.IsItemDeactivatedAfterEdit())
                {
                    changed = true;
                }
            }
        }
        return changed;
    }

}