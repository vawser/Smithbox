using StudioCore.Application;
using StudioCore.Editors.Common;
using System.Collections.Generic;

namespace StudioCore.Editors.EmevdEditor;

/// <summary>
/// The section headers of the EMEVD Editor's Properties window, drawn as the Param Editor's Fields window and the Map
/// Editor's Properties window draw theirs (<see cref="ToolSections.CategoryHeader"/>): a separator with the title in
/// it. Double-clicking a title hides or shows its section. The hidden sections are kept for the session and shared by
/// every line, so a section stays hidden while the selection changes.
/// </summary>
public static class EmevdPropertySections
{
    public const string DetailsKey = "details";
    public const string ArgumentsKey = "arguments";
    public const string ParametersKey = "parameters";
    public const string RawKey = "raw";

    private static readonly HashSet<string> Collapsed = new();

    /// <summary>
    /// Draws a section title. Returns true when the section's contents should be drawn.
    /// </summary>
    /// <param name="key">Identifies the section, one of the keys above</param>
    /// <param name="title">The displayed title</param>
    /// <param name="description">What the section shows, put above the double-click hint in the tooltip</param>
    /// <param name="count">How many entries the section has, shown while it is hidden. Null shows no count.</param>
    public static bool Header(string key, string title, string description = null, int? count = null)
    {
        var hint = LOC.Get("EMEVD_Properties_Section_TT");
        var tooltip = string.IsNullOrEmpty(description) ? hint : $"{description}\n\n{hint}";

        return ToolSections.CategoryHeader(key, title, count, Collapsed, tooltip);
    }
}
