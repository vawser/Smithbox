using ModelContextProtocol.Server;
using System.ComponentModel;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// Prompts for common tasks (P8 of Claude/Documentation/MCP Analysis.md §11). A client that supports them offers
/// them as commands (Claude Code: /mcp__smithbox__&lt;name&gt;). Each is a short plan in terms of the tools, so the
/// assistant checks before it edits and shows the result after; none edits by itself.
/// </summary>
[McpServerPromptType]
public static class McpPrompts
{
    [McpServerPrompt(Name = "edit_params", Title = "Change param values")]
    [Description("Plan and make a param change (e.g. 'make every dagger 20% lighter'), checking the fields first and " +
                 "the result after.")]
    public static string EditParams(
        [Description("What to change, in your words.")] string goal)
    {
        return $"""
            In Smithbox, make this param change: {goal}

            1. Call get_status to see the project and its game.
            2. Find the param and the fields with list_params and describe_param (read the field descriptions and enums;
               don't guess what a field does). Find the rows with find_rows or list_rows.
            3. Tell me which rows and fields you will change and to what, before changing them.
            4. Make the change with set_fields, or run_mass_edit for many rows (get_mass_edit_help has the syntax).
            5. Show what changed with compare_vanilla (editor 'params') and run run_checks for params.
            6. Don't save: tell me it is ready, and I will save or ask you to.
            """;
    }

    [McpServerPrompt(Name = "review_changes", Title = "Review the unsaved changes")]
    [Description("Summarise every unsaved change in the project and check it for problems.")]
    public static string ReviewChanges()
    {
        return """
            Review the unsaved changes in the Smithbox project:

            1. Call get_status: its 'unsaved' list names each editor's unsaved files.
            2. For each editor with changes, show what differs from the game's files with compare_vanilla.
            3. Run run_checks for those editors and report any errors or warnings.
            4. Summarise the changes by editor in a short list, and list anything that looks wrong or unfinished.
            Don't edit, undo or save anything.
            """;
    }

    [McpServerPrompt(Name = "place_enemy", Title = "Place an enemy in a map")]
    [Description("Add an enemy to a map by copying a similar one, then show it in the map.")]
    public static string PlaceEnemy(
        [Description("Map ID, e.g. m10_00_00_00.")] string map,
        [Description("What to place and where, e.g. 'a c3000 soldier near the first bonfire'.")] string what)
    {
        return $"""
            In Smithbox, add to map {map}: {what}

            1. load_map {map}, then find a similar enemy to copy with list_map_entities or query_maps (same character
               if the map has one), and read it with get_map_entity.
            2. Tell me which enemy you will copy and where the new one will go, before making it.
            3. duplicate_map_entity it, then set its position, rotation, NPC and think params and entity ID with
               set_map_entity_fields (use an unused entity ID). describe_param NpcParam / NpcThinkParam if needed.
            4. select_map_entity the new enemy and render_map around it, so we can both see it in place.
            5. Run run_checks for maps. Don't save: tell me it is ready.
            """;
    }

    [McpServerPrompt(Name = "check_project", Title = "Check the project for problems")]
    [Description("Run every editor's checks and report the problems, most serious first.")]
    public static string CheckProject()
    {
        return """
            Check the Smithbox project for problems:

            1. Call get_status to see which editors the project has.
            2. Run run_checks for each editor that has checks, check_faces if the project has faces, and check_model for
               any model the unsaved changes touch.
            3. Report the problems grouped by editor, errors first, with the file and object each is in.
            Don't change anything.
            """;
    }
}
