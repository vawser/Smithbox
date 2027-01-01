namespace StudioCore.Editors.Common;

/// <summary>
/// Sending jumps to other editors for the reference layer: whether an editor can take one now, and the command itself.
/// Commands go through <see cref="EditorCommandQueue"/> as parts (the array form), so values holding "/" survive.
/// </summary>
public static class RefNav
{
    /// <summary>
    /// Whether the editor with this command endpoint exists for the project and has finished being made. A command
    /// sent to an editor that is still loading is dropped (EditorStub draws only the "loading" text), so links to it
    /// are shown disabled until then.
    /// </summary>
    public static bool Ready(ProjectEntry project, string endpoint)
    {
        if (project?.Handler == null)
            return false;

        var entry = EditorRegistry.FindById(endpoint);
        if (entry == null)
            return false;

        try
        {
            return entry.IsAvailable(project) && entry.Screen(project.Handler) != null;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Queues one command, given as its parts (endpoint first)</summary>
    public static void Send(params string[] parts)
    {
        EditorCommandQueue.AddCommand(parts);
    }

    /// <summary>Queues a command written as one string (endpoint/verb/args), for values that never hold "/"</summary>
    public static void SendPath(string command)
    {
        EditorCommandQueue.AddCommand(command);
    }

    /// <summary>Integer text for a command, culture-independent</summary>
    public static string N(long value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}
