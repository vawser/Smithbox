using Hexa.NET.ImGui;

namespace StudioCore.Application;

/// <summary>
/// Builds an editor's default dock layout in code, the first time its dockspace is shown. Once the dockspace node
/// exists (built here, or as the user rearranged it and imgui.ini kept it) it is left alone.
///
/// Call <see cref="TryBegin"/> right before ImGui.DockSpace; when it returns true, split the root with
/// <see cref="Split"/>, place the windows with <see cref="Dock"/>, then call <see cref="Finish"/>.
/// Window names must be the full names passed to ImGui.Begin (label and ## / ### suffix).
/// </summary>
public static class DockLayout
{
    // The frame on which the shown editor's dockspaces are built again (Reset Layout), and the last frame any
    // dockspace went through TryBegin (an editor with a default layout is shown)
    private static int _resetFrame = -1;
    private static int _lastLayoutFrame = -100;

    /// <summary>Whether the editor shown has a default layout to go back to</summary>
    public static bool CanResetShown => ImGui.GetFrameCount() - _lastLayoutFrame <= 2;

    /// <summary>
    /// Puts the shown editor's windows back where they start: on the next frame, each of its dockspaces is removed
    /// and built again from its default layout. Windows the user closed stay closed.
    /// </summary>
    public static void RequestResetShown()
    {
        _resetFrame = ImGui.GetFrameCount() + 1;
    }

    /// <summary>"Reset Layout", for the top of an editor's View menu</summary>
    public static void ResetLayoutMenuItem()
    {
        if (ImGui.MenuItem($"{LOC.Get("EDITOR_View_Reset_Layout")}##resetLayout", "", false, CanResetShown))
            RequestResetShown();
        GUI.Tooltip(CanResetShown ? LOC.Get("EDITOR_View_Reset_Layout_TT") : LOC.Get("EDITOR_View_Reset_Layout_None_TT"));

        ImGui.Separator();
    }

    /// <summary>
    /// True when the dockspace has no node yet, after creating its root node at the size of the space left in
    /// the current window.
    /// </summary>
    public static unsafe bool TryBegin(uint dockspaceId)
    {
        var frame = ImGui.GetFrameCount();
        _lastLayoutFrame = frame;

        // Reset Layout: every dockspace the shown editor builds is built again from its default (only one editor
        // is drawn at a time, so these are all its own)
        if (frame == _resetFrame)
            Reset(dockspaceId);

        if (ImGuiP.DockBuilderGetNode(dockspaceId).Handle != null)
            return false;

        ImGuiP.DockBuilderAddNode(dockspaceId, (ImGuiDockNodeFlags)ImGuiDockNodeFlagsPrivate.Space);
        ImGuiP.DockBuilderSetNodeSize(dockspaceId, ImGui.GetContentRegionAvail());

        return true;
    }

    /// <summary>
    /// Splits a node: <paramref name="split"/> takes <paramref name="ratio"/> of it on the <paramref name="dir"/> side,
    /// and <paramref name="rest"/> the remainder (it keeps the central node, if the split node held it).
    /// </summary>
    public static unsafe void Split(uint nodeId, ImGuiDir dir, float ratio, out uint split, out uint rest)
    {
        uint a;
        uint b;
        ImGuiP.DockBuilderSplitNode(nodeId, dir, ratio, &a, &b);

        split = a;
        rest = b;
    }

    public static void Dock(string windowName, uint nodeId)
    {
        ImGuiP.DockBuilderDockWindow(windowName, nodeId);
    }

    /// <summary>
    /// Makes a window docked with <see cref="Dock"/> the selected tab of its node, as imgui.ini's Selected= does.
    /// </summary>
    public static unsafe void Select(string windowName, uint nodeId)
    {
        var node = ImGuiP.DockBuilderGetNode(nodeId);
        if (node.Handle == null)
            return;

        // A dock node selects by tab ID, which ImGui derives from the window ID: ImHashStr("#TAB", seed: window ID)
        var windowId = ImGuiP.ImHashStr(windowName, 0, 0);
        node.Handle->SelectedTabId = ImGuiP.ImHashStr("#TAB", 0, windowId);
    }

    /// <summary>
    /// Removes the dockspace's layout (its windows are undocked), so the next <see cref="TryBegin"/> builds it again.
    /// Call before ImGui.DockSpace.
    /// </summary>
    public static void Reset(uint dockspaceId)
    {
        ImGuiP.DockBuilderRemoveNode(dockspaceId);
    }

    public static void Finish(uint dockspaceId)
    {
        ImGuiP.DockBuilderFinish(dockspaceId);
    }

    // Don't read ImGuiWindow's fields through Hexa's ImGuiWindowPtr: its struct layout doesn't match the native
    // cimgui build past the first fields (DockId and DockNode read as garbage). ImGuiDockNode's layout does match.
    // For a window's dock node, call ImGui.GetWindowDockID() while the window is current.

    /// <summary>True when the dock node exists</summary>
    public static unsafe bool NodeExists(uint nodeId)
    {
        return nodeId != 0 && ImGuiP.DockBuilderGetNode(nodeId).Handle != null;
    }

    /// <summary>A leaf node of the dockspace to dock into: its central node, or the dockspace itself</summary>
    public static unsafe uint LeafNode(uint dockspaceId)
    {
        var central = ImGuiP.DockBuilderGetCentralNode(dockspaceId);
        return central.Handle != null ? central.Handle->ID : dockspaceId;
    }
}

/// <summary>
/// Docks an editor's view windows into the editor's dockspace: all of them the first time the dockspace is shown,
/// and a view added later as a tab beside the view that was active when it was added. Views whose place imgui.ini
/// already holds are left where the user put them.
/// </summary>
public sealed class ViewDocking
{
    private readonly Func<string> _windowId;

    // Added views not yet docked: view index -> the view to dock beside
    private readonly Dictionary<int, int> _added = new();

    // The dock node each view's window was in when last shown (0: floating)
    private readonly Dictionary<int, uint> _dockIds = new();

    /// <param name="windowId">The part of the view window's name after ###, before ##&lt;view index&gt;</param>
    public ViewDocking(string windowId) : this(() => windowId)
    {
    }

    public ViewDocking(Func<string> windowId)
    {
        _windowId = windowId;
    }

    /// <summary>
    /// The view window's name for docking. ImGui hashes a name from its ###, so this has the same ID as the
    /// "&lt;title&gt;###&lt;id&gt;##&lt;index&gt;" passed to ImGui.Begin, whatever the title.
    /// </summary>
    public string WindowName(int viewIndex) => $"###{_windowId()}##{viewIndex}";

    /// <summary>
    /// Call when a view is added, before it becomes the active view. Without a view to put it beside (the editor's
    /// first view), it is left to the layout.
    /// </summary>
    public void ViewAdded(int viewIndex, int? besideViewIndex)
    {
        if (besideViewIndex is { } beside && beside != viewIndex)
            _added[viewIndex] = beside;
    }

    /// <summary>
    /// Call right before ImGui.DockSpace for the editor's dockspace, with the open views. The first time the
    /// dockspace is shown, docks them all into it.
    /// </summary>
    public void Apply(uint editorDockspaceId, IEnumerable<int> viewIndices)
    {
        if (!DockLayout.TryBegin(editorDockspaceId))
            return;

        foreach (var viewIndex in viewIndices)
            DockLayout.Dock(WindowName(viewIndex), editorDockspaceId);

        DockLayout.Finish(editorDockspaceId);
    }

    /// <summary>
    /// Call right before ImGui.Begin of a view's window, in place of ImGui.SetNextWindowDockID. A view just added
    /// docks into the node of the view it was added beside (or the dockspace, if that one floats); any other view
    /// docks into the dockspace only the first time its window is ever shown.
    /// </summary>
    public void SetNextWindowDock(uint editorDockspaceId, int viewIndex)
    {
        if (!_added.Remove(viewIndex, out var beside))
        {
            ImGui.SetNextWindowDockID(editorDockspaceId, ImGuiCond.FirstUseEver);
            return;
        }

        // The node the view beside was in last frame, if it is still there
        var besideDockId = _dockIds.GetValueOrDefault(beside);
        var target = DockLayout.NodeExists(besideDockId) ? besideDockId : DockLayout.LeafNode(editorDockspaceId);

        // Always: the window may exist from an earlier view with this index, or have a floating place in imgui.ini
        ImGui.SetNextWindowDockID(target, ImGuiCond.Always);
    }

    /// <summary>
    /// Call between ImGui.Begin and ImGui.End of a view's window (whatever Begin returned): records the node it is
    /// docked in, for views added beside it.
    /// </summary>
    public void ViewShown(int viewIndex)
    {
        _dockIds[viewIndex] = ImGui.GetWindowDockID();
    }
}
