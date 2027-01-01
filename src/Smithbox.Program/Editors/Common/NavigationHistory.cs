namespace StudioCore.Editors.Common;

/// <summary>
/// A place in the editors that Back / Forward can return to: the editor shown, and the command that puts it back where
/// it was (<see cref="EditorScreen.CurrentLocation"/>), or null when the editor can't say (it is then just shown again,
/// as it kept its own state while hidden).
/// </summary>
public sealed record NavLocation(string EditorId, string[] Command, string Label)
{
    public bool SameAs(NavLocation other) =>
        other != null && EditorId == other.EditorId
        && (Command == null ? other.Command == null : other.Command != null && Command.SequenceEqual(other.Command));
}

/// <summary>
/// Back / Forward across the editors (UI Flexibility Plan.md §1, item 1). Each link jump (an editor command that
/// navigates: select, view, load, open, search...) records the place it left; Back returns there and Forward undoes
/// the Back. Jumps inside one editor are recorded too. ProjectOrchestrator records and replays; editors only
/// describe where they are.
/// </summary>
public static class NavigationHistory
{
    /// <summary>The most places kept each way</summary>
    private const int MaxEntries = 100;

    /// <summary>Verbs that move the user somewhere; others (menu, register, retime, addevent...) act in place</summary>
    private static readonly HashSet<string> NavigationVerbs = new(StringComparer.OrdinalIgnoreCase)
    {
        "select", "view", "idselect", "load", "open", "search", "find", "event",
    };

    private static readonly List<NavLocation> BackList = new();
    private static readonly List<NavLocation> ForwardList = new();

    // The frame of the last command seen; a command on the next frames is part of the same jump (map/load then
    // map/idselect), so only the first of a burst records the place left
    private static int LastCommandFrame = -100;

    // Commands a Back / Forward queued itself are replayed, not recorded
    private static int ReplayUntilFrame = -1;

    public static bool CanGoBack => BackList.Count > 0;
    public static bool CanGoForward => ForwardList.Count > 0;

    public static NavLocation PeekBack => BackList.Count > 0 ? BackList[^1] : null;
    public static NavLocation PeekForward => ForwardList.Count > 0 ? ForwardList[^1] : null;

    /// <summary>Whether an editor command moves the user somewhere (its verb is a navigation one)</summary>
    public static bool IsNavigation(string[] command) =>
        command is { Length: > 1 } && NavigationVerbs.Contains(command[1]);

    /// <summary>
    /// Called by the orchestrator for each command it takes from the queue, before the command switches editor:
    /// records <paramref name="current"/>, the place being left, for a navigating command that starts a jump.
    /// </summary>
    public static void OnCommand(string[] command, int frame, Func<NavLocation> current)
    {
        var burst = frame - LastCommandFrame <= 2;
        LastCommandFrame = frame;

        if (frame <= ReplayUntilFrame || burst || !IsNavigation(command))
            return;

        var here = current();
        if (here == null)
            return;

        if (BackList.Count == 0 || !BackList[^1].SameAs(here))
            Push(BackList, here);

        ForwardList.Clear();
    }

    /// <summary>Returns to the last place left. <paramref name="current"/> goes on the Forward list.</summary>
    public static NavLocation Back(NavLocation current, int frame) => Step(BackList, ForwardList, current, frame);

    /// <summary>Undoes the last Back. <paramref name="current"/> goes on the Back list.</summary>
    public static NavLocation Forward(NavLocation current, int frame) => Step(ForwardList, BackList, current, frame);

    /// <summary>Forgets every place (a project was unloaded or another one loaded)</summary>
    public static void Clear()
    {
        BackList.Clear();
        ForwardList.Clear();
    }

    private static NavLocation Step(List<NavLocation> from, List<NavLocation> to, NavLocation current, int frame)
    {
        if (from.Count == 0)
            return null;

        var target = from[^1];
        from.RemoveAt(from.Count - 1);

        // Back from a place the history already ends with (no jump since) doesn't keep a copy of it
        if (current != null && !current.SameAs(target))
            Push(to, current);

        // The replay is one command, or a load and a select on the frames after it
        ReplayUntilFrame = frame + 4;
        return target;
    }

    private static void Push(List<NavLocation> list, NavLocation location)
    {
        list.Add(location);
        if (list.Count > MaxEntries)
            list.RemoveAt(0);
    }
}
