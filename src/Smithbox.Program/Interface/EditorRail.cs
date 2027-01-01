using Hexa.NET.ImGui;
using StudioCore.Editors.Common;
using StudioCore.Keybinds;
using StudioCore.Renderer;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace StudioCore.Application;

/// <summary>
/// The fixed area right of the editor rail that the active top-level editor fills.
/// </summary>
/// <remarks>
/// Top-level editors used to be windows docked into the main dockspace, which made them a tab bar. They are now
/// drawn one at a time into this area, and the editor rail picks which one. The window names are unchanged, so
/// each editor's own dockspace (and the layout saved for it) carries over.
/// </remarks>
public static class EditorHost
{
    private const ImGuiWindowFlags HostFlags =
        ImGuiWindowFlags.NoDocking |
        ImGuiWindowFlags.NoTitleBar |
        ImGuiWindowFlags.NoMove |
        ImGuiWindowFlags.NoResize |
        ImGuiWindowFlags.NoCollapse |
        ImGuiWindowFlags.NoBringToFrontOnFocus;

    /// <summary>Width of the editor rail, which the host area starts after</summary>
    public static float RailWidth => CFG.Current.Interface.Interface_Editor_Rail_Text_Labels
        ? EditorRail.TextRailWidth()
        : MathF.Round(ImGui.GetFrameHeight() * 2.0f * EditorRail.IconScale);

    /// <summary>
    /// Begins a top-level editor's window over the host area. Pair with <see cref="ImGui.End"/> as for
    /// <see cref="ImGui.Begin(string, ImGuiWindowFlags)"/>.
    /// </summary>
    public static bool Begin(string name, ImGuiWindowFlags flags)
    {
        var viewport = ImGui.GetMainViewport();
        var railWidth = RailWidth;

        ImGui.SetNextWindowPos(viewport.WorkPos + new Vector2(railWidth, 0));
        ImGui.SetNextWindowSize(Vector2.Max(viewport.WorkSize - new Vector2(railWidth, 0), Vector2.One));
        ImGui.SetNextWindowViewport(viewport.ID);

        var shown = ImGui.Begin(name, flags | HostFlags);

        if (shown)
        {
            OnHostShown(name);

            // Read by the orchestrator next frame, to tell which editor the keyboard belongs to
            if (IsHostWindowFocused())
                _mainFocusedFrame = ImGui.GetFrameCount();
        }

        return shown;
    }

    /// <summary>
    /// Begins a popped-out editor's window: floating, movable and resizable, with a title bar and a close button
    /// (which clears <paramref name="open"/>). Pair with <see cref="ImGui.End"/>. The name is the one the editor has
    /// in the main host, so its own dockspace and layout come with it.
    /// </summary>
    /// <remarks>
    /// The window always gets its own platform window (NoAutoMerge), so with the multi-viewport backend it is a
    /// separate OS window that can go to another monitor. It can't be docked, so it never lands in another window.
    /// </remarks>
    public static bool BeginPopOut(string name, ref bool open, ImGuiWindowFlags flags)
    {
        var frame = ImGui.GetFrameCount();

        // The window was in the main host (or hidden) last frame, where its rect is fixed to the host area, so
        // its pop-out rect is set outright: where it was last popped out (kept between sessions), or centred on the main window
        if (!_hosts.TryGetValue(name, out var state) || state.PopOutFrame != frame - 1)
        {
            if (!_popOutRects.TryGetValue(RectKey(name), out var rect) || !IsOnAMonitor(rect))
            {
                var viewport = ImGui.GetMainViewport();
                var size = viewport.WorkSize * 0.7f;
                rect = (viewport.WorkPos + (viewport.WorkSize - size) * 0.5f, size);
            }

            ImGui.SetNextWindowPos(rect.Pos, ImGuiCond.Always);
            ImGui.SetNextWindowSize(Vector2.Max(rect.Size, new Vector2(200, 150)), ImGuiCond.Always);
        }

        var windowClass = new ImGuiWindowClass();
        windowClass.ParentViewportId = unchecked((uint)-1);
        windowClass.DockingAllowUnclassed = 1;
        windowClass.ViewportFlagsOverrideSet = ImGuiViewportFlags.NoAutoMerge;

        // With its own OS window (the multi-viewport backend), the window gets the Windows title bar and frame
        // instead of ImGui's: moved, resized, snapped (Win+Arrow) and closed by Windows. Its close button asks
        // ImGui to close the viewport's window, which clears open. Without the backend it floats inside the main
        // window with ImGui's title bar.
        // NoMove with the OS frame: dragging inside it (a gizmo over the see-through 3D viewport) must not move the
        // window, as in the main host. The Windows title bar moves it, and ImGui follows an OS move regardless.
        var osDecorated = PlatformViewports.IsBackendRunning;
        if (osDecorated)
            windowClass.ViewportFlagsOverrideClear = ImGuiViewportFlags.NoDecoration | ImGuiViewportFlags.NoTaskBarIcon;

        ImGui.SetNextWindowClass(ref windowClass);

        var shown = ImGui.Begin(name, ref open, flags | PopOutFlags | (osDecorated ? ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoMove : 0));

        if (shown)
        {
            OnHostShown(name);

            _hosts[name].PopOutFrame = frame;
            _popOutRects[RectKey(name)] = (ImGui.GetWindowPos(), ImGui.GetWindowSize());
        }

        return shown;
    }

    private const ImGuiWindowFlags PopOutFlags =
        ImGuiWindowFlags.NoDocking |
        ImGuiWindowFlags.NoCollapse;

    /// <summary>
    /// Whether the host window just begun, or anything in it (docked windows, its popups), has the keyboard focus.
    /// Call right after <see cref="Begin"/> or <see cref="BeginPopOut"/>.
    /// </summary>
    public static bool IsHostWindowFocused()
        => ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows | ImGuiFocusedFlags.DockHierarchy);

    /// <summary>Whether the main host's window had the keyboard focus on the previous frame</summary>
    public static bool MainHostFocusedLastFrame => _mainFocusedFrame == ImGui.GetFrameCount() - 1;

    private static int _mainFocusedFrame = -1;

    private sealed class HostState
    {
        public int ShownFrame = -1;
        public int ReappearFrame = -1;
        public int PopOutFrame = -1;
    }

    // Per window name, as a popped-out editor is drawn beside the main host's: when each was last shown and last
    // shown again after being hidden
    private static readonly Dictionary<string, HostState> _hosts = new();

    // Where each popped-out editor's window was, by its window id (the part of its name after ###), so popping
    // it out again puts it back there. Saved with the pop-out arrangement (ProjectOrchestrator, settings).
    private static readonly Dictionary<string, (Vector2 Pos, Vector2 Size)> _popOutRects = new();

    private static string RectKey(string name)
    {
        var i = name.IndexOf("###", StringComparison.Ordinal);
        return i >= 0 ? name[(i + 3)..] : name;
    }

    /// <summary>Where the editor with this window id was last shown popped out (desktop coordinates)</summary>
    public static bool TryGetPopOutRect(string windowId, out Vector2 pos, out Vector2 size)
    {
        var found = _popOutRects.TryGetValue(windowId, out var rect);
        (pos, size) = rect;
        return found;
    }

    /// <summary>Sets where the editor with this window id is shown when next popped out (a saved arrangement)</summary>
    public static void SetPopOutRect(string windowId, Vector2 pos, Vector2 size)
        => _popOutRects[windowId] = (pos, size);

    // A saved rect whose title bar is on no monitor now (a monitor unplugged since) would put the window where it
    // can't be reached; without monitor data (no multi-viewport backend) the rect is kept
    private static bool IsOnAMonitor((Vector2 Pos, Vector2 Size) rect)
    {
        var monitors = ImGui.GetPlatformIO().Monitors;
        if (monitors.Size == 0)
            return true;

        var titleMin = rect.Pos;
        var titleMax = rect.Pos + new Vector2(rect.Size.X, 32);

        for (var i = 0; i < monitors.Size; i++)
        {
            var min = monitors[i].WorkPos;
            var max = min + monitors[i].WorkSize;
            if (titleMax.X > min.X + 32 && titleMin.X < max.X - 32 && titleMax.Y > min.Y && titleMin.Y < max.Y)
                return true;
        }

        return false;
    }

    // The host window begun last: what IsReappearing answers for, as it is read while that host's editor draws
    private static HostState _current;

    private static void OnHostShown(string name)
    {
        var frame = ImGui.GetFrameCount();

        if (!_hosts.TryGetValue(name, out var state))
        {
            state = new HostState();
            _hosts[name] = state;
        }

        if (state.ShownFrame != frame - 1)
            state.ReappearFrame = frame;

        state.ShownFrame = frame;
        _current = state;
    }

    /// <summary>
    /// True on the frame an editor is switched to. Its windows were hidden while another editor was shown, so they
    /// all "appear" again this frame; ImGui focuses an appearing window, which would select the last-drawn window's
    /// tab in each dock (Tools over Properties, say) instead of the tab the user left selected. Answers for the
    /// host window being drawn.
    /// </summary>
    public static bool IsReappearing => _current != null && _current.ReappearFrame == ImGui.GetFrameCount();

    /// <summary>
    /// Flags for an editor's dockable windows: on the frame the editor is switched to, they don't take focus by
    /// appearing, so each dock keeps the tab the user left selected. An explicit SetNextWindowFocus still applies.
    /// </summary>
    public static ImGuiWindowFlags AppearingFlags => IsReappearing ? ImGuiWindowFlags.NoFocusOnAppearing : ImGuiWindowFlags.None;
}

/// <summary>
/// The vertical bar left of the editors with one button per top-level editor, grouped by category.
/// </summary>
public static class EditorRail
{
    // How often the unsaved markers are refreshed, as listing unsaved files can walk an editor's data
    private const double UnsavedRefreshSeconds = 1.0;

    private static readonly Dictionary<string, int> _unsavedCounts = new();
    private static double _nextUnsavedRefresh = 0;

    private static readonly Vector4 UnsavedColor = new(0.95f, 0.70f, 0.20f, 1.0f);

    // The editor id being ctrl+dragged, or null when no drag is under way
    private static string _dragId;

    // The dragged button's rect this frame, and the shown editor ids in rail order, for the move after the loop
    private static Vector2 _dragMin;
    private static Vector2 _dragMax;
    private static readonly List<string> _shownIds = new();

    /// <summary>The editors the rail showed last frame, top to bottom (Ctrl+1..9 picks from these)</summary>
    public static IReadOnlyList<string> ShownEditorIds => _shownIds;

    /// <summary>True when the user has a custom rail order, which drops the category separators</summary>
    public static bool HasCustomOrder => CFG.Current.Interface.Interface_Editor_Rail_Order is { Count: > 0 };

    /// <summary>The icon button scale, clamped in case the config was edited by hand</summary>
    public static float IconScale => Math.Clamp(CFG.Current.Interface.Interface_Editor_Rail_Icon_Scale,
        CFG.MinRailIconScale, CFG.MaxRailIconScale);

    /// <summary>Every editor with a rail button, as its id and name key, in the default rail order</summary>
    public static IEnumerable<(string Id, string LabelKey)> AllEditors()
    {
        yield return (EditorRegistry.ProjectEditorId, "PROJECT_Editor_Title");

        foreach (var entry in EditorRegistry.Entries)
            yield return (entry.Id, entry.LabelKey);

        yield return (EditorRegistry.SettingsEditorId, "SETTINGS_Editor_Title");
    }

    /// <summary>The user's color for an editor's rail button, if one is set</summary>
    public static bool TryGetColor(string id, out Vector4 color)
    {
        if (CFG.Current.Interface.Interface_Editor_Rail_Colors?.TryGetValue(id, out var rgb) == true)
        {
            color = new Vector4(rgb, 1.0f);
            return true;
        }

        color = default;
        return false;
    }

    /// <summary>Restores the registry's order, grouped by category</summary>
    public static void ResetOrder()
    {
        CFG.Current.Interface.Interface_Editor_Rail_Order = new List<string>();
        _dragId = null;
    }

    /// <summary>
    /// Every registered editor in rail order. Editors missing from the saved order (added since it was saved)
    /// go at the end, in registry order.
    /// </summary>
    private static List<EditorEntry> OrderedEntries()
    {
        var result = new List<EditorEntry>(EditorRegistry.Entries);

        if (!HasCustomOrder)
            return result;

        var order = CFG.Current.Interface.Interface_Editor_Rail_Order;

        int Rank(EditorEntry entry)
        {
            var index = order.IndexOf(entry.Id);
            return index < 0 ? int.MaxValue : index;
        }

        // A stable sort, so unknown editors keep their registry order among themselves
        var registryIndex = new Dictionary<EditorEntry, int>();
        for (var i = 0; i < result.Count; i++)
            registryIndex[result[i]] = i;

        result.Sort((a, b) =>
        {
            var c = Rank(a).CompareTo(Rank(b));
            return c != 0 ? c : registryIndex[a].CompareTo(registryIndex[b]);
        });

        return result;
    }

    /// <summary>
    /// Moves the dragged editor one shown slot up or down when the mouse leaves its button past that edge. The
    /// order covers every registered editor, so editors hidden for this project keep their places for others.
    /// </summary>
    private static void ApplyDragMove()
    {
        if (_dragId == null)
            return;

        var shownIndex = _shownIds.IndexOf(_dragId);

        if (shownIndex < 0)
            return;

        var mouseY = ImGui.GetMousePos().Y;
        string neighbour = null;
        var after = false;

        if (mouseY < _dragMin.Y && shownIndex > 0)
        {
            neighbour = _shownIds[shownIndex - 1];
        }
        else if (mouseY > _dragMax.Y && shownIndex < _shownIds.Count - 1)
        {
            neighbour = _shownIds[shownIndex + 1];
            after = true;
        }

        if (neighbour == null)
            return;

        var order = new List<string>();
        foreach (var entry in OrderedEntries())
            order.Add(entry.Id);

        order.Remove(_dragId);

        var target = order.IndexOf(neighbour) + (after ? 1 : 0);
        order.Insert(target, _dragId);

        CFG.Current.Interface.Interface_Editor_Rail_Order = order;
    }

    /// <summary>
    /// Width of the rail when it shows editor names, fitting the longest name. Every registered editor is
    /// measured, not just the ones the project has, so the rail keeps its width between projects.
    /// </summary>
    public static float TextRailWidth()
    {
        var scale = DPI.UIScale();
        var padding = MathF.Round(4.0f * scale);
        var style = ImGui.GetStyle();

        var widest = MathF.Max(ImGui.CalcTextSize(LOC.Get("PROJECT_Editor_Title")).X,
            ImGui.CalcTextSize(LOC.Get("SETTINGS_Editor_Title")).X);

        foreach (var entry in EditorRegistry.Entries)
            widest = MathF.Max(widest, ImGui.CalcTextSize(LOC.Get(entry.LabelKey)).X);

        // Text, its frame padding, the accent bar on its left and room for the unsaved marker on its right
        var button = widest + style.FramePadding.X * 2 + AccentWidth(scale) + MarkerRadius(scale) * 4;

        return MathF.Round(button + padding * 2);
    }

    private static float AccentWidth(float scale) => MathF.Max(2.0f, 3.0f * scale);

    private static float MarkerRadius(float scale) => MathF.Max(2.0f, 3.0f * scale);

    public static unsafe void Display(ProjectOrchestrator orchestrator, EditorEntry activeEntry)
    {
        var viewport = ImGui.GetMainViewport();
        var railWidth = EditorHost.RailWidth;
        var scale = DPI.UIScale();
        var padding = MathF.Round(4.0f * scale);

        ImGui.SetNextWindowPos(viewport.WorkPos);
        ImGui.SetNextWindowSize(new Vector2(railWidth, Math.Max(viewport.WorkSize.Y, 1)));
        ImGui.SetNextWindowViewport(viewport.ID);

        ImGui.PushStyleVar(ImGuiStyleVar.WindowPadding, new Vector2(padding, padding));
        ImGui.PushStyleVar(ImGuiStyleVar.ItemSpacing, new Vector2(0, padding));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 0.0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0.0f);

        // GUI.ApplyBaseStyle sets a 100px minimum window size, which would widen the rail over the host area
        ImGui.PushStyleVar(ImGuiStyleVar.WindowMinSize, Vector2.One);

        var flags =
            ImGuiWindowFlags.NoDecoration |
            ImGuiWindowFlags.NoMove |
            ImGuiWindowFlags.NoDocking |
            ImGuiWindowFlags.NoSavedSettings |
            ImGuiWindowFlags.NoBringToFrontOnFocus |
            ImGuiWindowFlags.NoFocusOnAppearing |
            ImGuiWindowFlags.NoNav;

        if (ImGui.Begin("##editorRail", flags))
        {
            // The icons are font glyphs, so they grow with the buttons by scaling this window's font. Names
            // keep the normal size, as the text rail is sized to fit them.
            ImGui.SetWindowFontScale(CFG.Current.Interface.Interface_Editor_Rail_Text_Labels ? 1.0f : IconScale);

            var buttonSize = railWidth - padding * 2;

            // Project Editor, always present
            var settingsShown = orchestrator.ActiveEditorId == EditorRegistry.SettingsEditorId;

            if (RailButton(EditorRegistry.ProjectEditorId, Icons.Home,
                    LOC.Get("PROJECT_Editor_Title"), activeEntry == null && !settingsShown, false, 0,
                    buttonSize, scale))
            {
                orchestrator.ActivateEditor(EditorRegistry.ProjectEditorId);
            }

            var project = orchestrator.SelectedProject;

            if (project is { Initialized: true, Handler: not null })
                NavigationButtons(orchestrator, buttonSize);

            if (project is { Initialized: true, Handler: not null })
            {
                RefreshUnsavedCounts(project);

                // A custom order mixes categories, so separators between them would no longer mean anything
                var customOrder = HasCustomOrder;
                var lastCategory = EditorCategory.Project;
                var firstShown = true;

                _shownIds.Clear();

                foreach (var entry in OrderedEntries())
                {
                    if (!entry.IsAvailable(project))
                        continue;

                    if (customOrder ? firstShown : entry.Category != lastCategory)
                        ImGui.Separator();

                    lastCategory = entry.Category;
                    firstShown = false;

                    var loading = entry.Screen(project.Handler) == null;
                    _unsavedCounts.TryGetValue(entry.Id, out var unsaved);

                    var poppedOut = orchestrator.IsPoppedOut(entry.Id);

                    var clicked = RailButton(entry.Id, entry.Icon, LOC.Get(entry.LabelKey),
                        activeEntry == entry, loading, unsaved, buttonSize, scale, poppedOut);

                    _shownIds.Add(entry.Id);

                    PopOutMenu(orchestrator, entry, poppedOut);

                    // Ctrl+left click starts a drag rather than opening the editor
                    if (_dragId == null && ImGui.IsItemClicked(ImGuiMouseButton.Left) && ImGui.GetIO().KeyCtrl)
                        _dragId = entry.Id;

                    if (_dragId == entry.Id)
                    {
                        _dragMin = ImGui.GetItemRectMin();
                        _dragMax = ImGui.GetItemRectMax();

                        ImGui.GetWindowDrawList().AddRect(_dragMin, _dragMax,
                            ImGui.GetColorU32(ImGuiCol.CheckMark), 0, ImDrawFlags.None,
                            MathF.Max(1.0f, MathF.Round(scale)));
                    }
                    else if (clicked && _dragId == null)
                    {
                        orchestrator.ActivateEditor(entry.Id);
                    }
                }

                if (_dragId != null)
                {
                    if (ImGui.IsMouseDown(ImGuiMouseButton.Left))
                    {
                        ImGui.SetMouseCursor(ImGuiMouseCursor.ResizeNs);
                        ApplyDragMove();
                    }
                    else
                    {
                        _dragId = null;

                        if (HasCustomOrder)
                            CFG.TrySave();
                    }
                }
            }
            else
            {
                _dragId = null;
            }

            // Save All, enabled while any editor has unsaved files
            if (project is { Initialized: true, Handler: not null })
            {
                ImGui.Separator();
                SaveAllButton(orchestrator, buttonSize);
            }

            // Settings Editor, always present and always last
            ImGui.Separator();

            if (RailButton(EditorRegistry.SettingsEditorId, Icons.Cog, LOC.Get("SETTINGS_Editor_Title"),
                    settingsShown, false, 0, buttonSize, scale))
            {
                orchestrator.ActivateEditor(EditorRegistry.SettingsEditorId);
            }

            DrawRightBorder(scale);
        }

        ImGui.End();

        ImGui.PopStyleVar(5);
    }

    /// <summary>
    /// Back and Forward (NavigationHistory), side by side under the Project Editor button. Disabled when there is
    /// nowhere to go; the tooltip says where each goes and the shortcut.
    /// </summary>
    private static void NavigationButtons(ProjectOrchestrator orchestrator, float buttonSize)
    {
        var spacing = MathF.Round(2.0f * DPI.UIScale());
        var width = MathF.Floor((buttonSize - spacing) * 0.5f);
        var height = CFG.Current.Interface.Interface_Editor_Rail_Text_Labels
            ? ImGui.GetFrameHeight()
            : MathF.Round(buttonSize * 0.6f);

        ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);

        NavigationButton(Icons.ArrowLeft, "editorRail_back", NavigationHistory.PeekBack, KeybindID.Navigate_Back,
            "INTERFACE_Rail_Back", new Vector2(width, height), orchestrator.NavigateBack);

        ImGui.SameLine(0, spacing);

        NavigationButton(Icons.ArrowRight, "editorRail_forward", NavigationHistory.PeekForward, KeybindID.Navigate_Forward,
            "INTERFACE_Rail_Forward", new Vector2(width, height), orchestrator.NavigateForward);

        ImGui.PopStyleColor();
    }

    /// <summary>Saves every editor with unsaved files (ProjectOrchestrator.SaveAllEditors); the tooltip lists them</summary>
    private static void SaveAllButton(ProjectOrchestrator orchestrator, float buttonSize)
    {
        var any = _unsavedCounts.Count > 0;
        var textLabels = CFG.Current.Interface.Interface_Editor_Rail_Text_Labels;
        var label = textLabels ? $"{Icons.FloppyO} {LOC.Get("INTERFACE_Rail_Save_All")}" : Icons.FloppyO;
        var height = textLabels ? ImGui.GetFrameHeight() : MathF.Round(buttonSize * 0.75f);

        ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
        if (any)
            ImGui.PushStyleColor(ImGuiCol.Text, UnsavedColor);

        ImGui.BeginDisabled(!any);
        if (ImGui.Button($"{label}##editorRail_saveAll", new Vector2(buttonSize, height)))
            orchestrator.SaveAllEditors();
        ImGui.EndDisabled();

        ImGui.PopStyleColor(any ? 2 : 1);

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.BeginTooltip();
            ImGui.TextUnformatted($"{LOC.Get("INTERFACE_Rail_Save_All")} ({InputManager.GetHint(KeybindID.Save_All)})");

            if (!any)
                ImGui.TextDisabled(LOC.Get("INTERFACE_Rail_Save_All_Nothing"));

            foreach (var (id, count) in _unsavedCounts.OrderBy(e => e.Key))
            {
                var entry = EditorRegistry.FindById(id);
                var name = entry != null ? LOC.Get(entry.LabelKey) : id;
                ImGui.TextColored(UnsavedColor, $"{name}: {LOC.Get("INTERFACE_Rail_Unsaved_Files", count)}");
            }

            ImGui.EndTooltip();
        }
    }

    private static void NavigationButton(string icon, string id, NavLocation target, KeybindID key, string labelKey,
        Vector2 size, Action go)
    {
        ImGui.BeginDisabled(target == null);
        if (ImGui.Button($"{icon}##{id}", size))
            go();
        ImGui.EndDisabled();

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            ImGui.BeginTooltip();
            ImGui.TextUnformatted($"{LOC.Get(labelKey)} ({InputManager.GetHint(key)})");
            ImGui.TextDisabled(target != null ? target.Label : LOC.Get("INTERFACE_Rail_Nowhere"));
            ImGui.EndTooltip();
        }
    }

    /// <summary>
    /// A line down the rail's right edge, separating it from the editor. Drawn rather than using the window
    /// border, which would go round all four sides.
    /// </summary>
    private static void DrawRightBorder(float scale)
    {
        var windowPos = ImGui.GetWindowPos();
        var windowSize = ImGui.GetWindowSize();
        var thickness = MathF.Max(1.0f, MathF.Round(scale));
        var x = windowPos.X + windowSize.X - thickness;

        var drawList = ImGui.GetWindowDrawList();

        // The window's clip rect stops inside its padding, so it is widened to the whole window for the edge
        drawList.PushClipRect(windowPos, windowPos + windowSize, false);
        drawList.AddRectFilled(new Vector2(x, windowPos.Y), new Vector2(x + thickness, windowPos.Y + windowSize.Y),
            ImGui.GetColorU32(ImGuiCol.Border));
        drawList.PopClipRect();
    }

    /// <summary>
    /// The right-click menu of an editor's rail button: Pop Out into its own window, or Dock Back and Focus Window
    /// once it is popped out. Called right after the button.
    /// </summary>
    private static void PopOutMenu(ProjectOrchestrator orchestrator, EditorEntry entry, bool poppedOut)
    {
        if (!ImGui.BeginPopupContextItem($"##editorRail_popOut_{entry.Id}"))
            return;

        if (!poppedOut)
        {
            if (ImGui.MenuItem(LOC.Get("POPOUT_Menu_Pop_Out")))
                orchestrator.PopOut(entry.Id);
            GUI.Tooltip(LOC.Get("POPOUT_Menu_Pop_Out_TT"));
        }
        else
        {
            if (ImGui.MenuItem(LOC.Get("POPOUT_Menu_Focus_Window")))
                orchestrator.ActivateEditor(entry.Id);
            GUI.Tooltip(LOC.Get("POPOUT_Menu_Focus_Window_TT"));

            if (ImGui.MenuItem(LOC.Get("POPOUT_Menu_Dock_Back")))
                orchestrator.DockBack(entry.Id);
            GUI.Tooltip(LOC.Get("POPOUT_Menu_Dock_Back_TT"));
        }

        ImGui.EndPopup();
    }

    private static unsafe bool RailButton(string id, string icon, string label, bool active, bool loading,
        int unsaved, float size, float scale, bool poppedOut = false)
    {
        var pushed = 0;

        if (active)
        {
            ImGui.PushStyleColor(ImGuiCol.Button, *ImGui.GetStyleColorVec4(ImGuiCol.ButtonActive));
            pushed++;
        }
        else
        {
            ImGui.PushStyleColor(ImGuiCol.Button, Vector4.Zero);
            pushed++;
        }

        // Loading wins over the user's color, as the dimmed text is what says the editor isn't ready
        if (loading)
        {
            ImGui.PushStyleColor(ImGuiCol.Text, *ImGui.GetStyleColorVec4(ImGuiCol.TextDisabled));
            pushed++;
        }
        else if (TryGetColor(id, out var userColor))
        {
            ImGui.PushStyleColor(ImGuiCol.Text, userColor);
            pushed++;
        }

        var textLabels = CFG.Current.Interface.Interface_Editor_Rail_Text_Labels;
        bool clicked;

        if (textLabels)
        {
            // Left-aligned name, indented past the accent bar
            var framePadding = ImGui.GetStyle().FramePadding;
            ImGui.PushStyleVar(ImGuiStyleVar.ButtonTextAlign, new Vector2(0.0f, 0.5f));
            ImGui.PushStyleVar(ImGuiStyleVar.FramePadding,
                new Vector2(framePadding.X + AccentWidth(scale), framePadding.Y));

            clicked = ImGui.Button($"{label}##editorRail_{id}",
                new Vector2(size, MathF.Round(ImGui.GetFrameHeight() * 1.25f)));

            ImGui.PopStyleVar(2);
        }
        else
        {
            clicked = ImGui.Button($"{icon}##editorRail_{id}", new Vector2(size, size));
        }

        ImGui.PopStyleColor(pushed);

        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var drawList = ImGui.GetWindowDrawList();

        // Accent bar on the active editor
        if (active)
        {
            drawList.AddRectFilled(min, new Vector2(min.X + AccentWidth(scale), max.Y),
                ImGui.GetColorU32(ImGuiCol.CheckMark));
        }

        // Unsaved marker
        if (unsaved > 0)
        {
            var radius = MarkerRadius(scale);
            var markerY = textLabels ? (min.Y + max.Y) * 0.5f : min.Y + radius * 2;
            drawList.AddCircleFilled(new Vector2(max.X - radius * 2, markerY), radius,
                ImGui.GetColorU32(UnsavedColor));
        }

        // A popped-out editor: a dim outline, and a small "own window" glyph in the icon rail's corner. The accent bar
        // stays for the editor in the main host.
        if (poppedOut)
        {
            var thickness = MathF.Max(1.0f, MathF.Round(scale));
            var markColor = ImGui.GetColorU32(ImGuiCol.CheckMark, 0.5f);
            drawList.AddRect(min, max, markColor, 0, ImDrawFlags.None, thickness);

            if (!textLabels)
            {
                var glyphSize = ImGui.GetFontSize() * 0.45f;
                var inset = thickness * 2;
                drawList.AddText(ImGui.GetFont(), glyphSize,
                    new Vector2(max.X - glyphSize - inset, max.Y - glyphSize - inset),
                    ImGui.GetColorU32(ImGuiCol.CheckMark), Icons.ExternalLink);
            }
        }

        // With names shown, the tooltip only has something to add while loading, unsaved or popped out
        if (ImGui.IsItemHovered() && (!textLabels || loading || unsaved > 0 || poppedOut))
        {
            ImGui.BeginTooltip();

            if (!textLabels)
                ImGui.TextUnformatted(label);

            if (loading)
                ImGui.TextDisabled(LOC.Get("EDITOR_Editor_Is_Loading"));

            if (unsaved > 0)
                ImGui.TextColored(UnsavedColor, LOC.Get("INTERFACE_Rail_Unsaved_Files", unsaved));

            if (poppedOut)
                ImGui.TextDisabled(LOC.Get("POPOUT_Rail_Popped_Out"));

            ImGui.EndTooltip();
        }

        return clicked;
    }

    private static void RefreshUnsavedCounts(ProjectEntry project)
    {
        var now = ImGui.GetTime();

        if (now < _nextUnsavedRefresh)
            return;

        _nextUnsavedRefresh = now + UnsavedRefreshSeconds;
        _unsavedCounts.Clear();

        foreach (var entry in EditorRegistry.Entries)
        {
            if (!entry.IsAvailable(project))
                continue;

            var screen = entry.Screen(project.Handler);

            if (screen == null)
                continue;

            try
            {
                var count = screen.GetUnsavedFiles()?.Count ?? 0;

                if (count > 0)
                    _unsavedCounts[entry.Id] = count;
            }
            catch (Exception)
            {
                // A marker isn't worth failing the frame over; the unsaved changes prompt still lists the files
            }
        }
    }
}
