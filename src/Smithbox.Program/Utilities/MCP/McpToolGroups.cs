using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using StudioCore.Application;
using StudioCore.Utilities.MCP.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace StudioCore.Utilities.MCP;

/// <summary>
/// The tools offered to clients, by group. Each editor's tools are a group, set to Auto (offered when the open project
/// has that editor, or while no project is ready), On or Off in Settings > System > MCP Server. The project tools are
/// always offered. Fewer tools mean less for the model to read on each request and fewer wrong choices.
/// <para>
/// The server reads its tools from <see cref="Collection"/>, which <see cref="Update"/> keeps in step with the groups
/// once the settings or the project change; the SDK then tells connected clients the tool list changed.
/// </para>
/// </summary>
public static class McpToolGroups
{
    public enum Mode { Auto, On, Off }

    public sealed record Group(string Key, string LocKey, Type[] Types);

    /// <summary>
    /// The editor groups, in the order the settings show them. Keys are the editor names undo and save take.
    /// </summary>
    public static readonly Group[] Groups =
    {
        new("params", "PREF_Mcp_Group_Params", new[] { typeof(McpParamTools), typeof(McpParamStructureTools), typeof(McpParamReferenceTools), typeof(McpIconTools) }),
        new("text", "PREF_Mcp_Group_Text", new[] { typeof(McpTextTools), typeof(McpTextStructureTools) }),
        new("maps", "PREF_Mcp_Group_Maps", new[] { typeof(McpMapTools), typeof(McpMapStructureTools), typeof(McpMapQueryTools), typeof(McpMapRenderTools) }),
        new("gparams", "PREF_Mcp_Group_Gparams", new[] { typeof(McpGparamTools), typeof(McpGparamStructureTools), typeof(McpGparamRenderTools) }),
        new("timeacts", "PREF_Mcp_Group_TimeActs", new[] { typeof(McpTimeActTools), typeof(McpTimeActStructureTools), typeof(McpTimeActRenderTools) }),
        new("emevd", "PREF_Mcp_Group_Emevd", new[] { typeof(McpEmevdTools) }),
        new("esd", "PREF_Mcp_Group_Esd", new[] { typeof(McpEsdTools), typeof(McpEsdStructureTools) }),
        new("lua", "PREF_Mcp_Group_Lua", new[] { typeof(McpLuaTools), typeof(McpLuaRenderTools) }),
        new("materials", "PREF_Mcp_Group_Materials", new[] { typeof(McpMaterialTools), typeof(McpMaterialStructureTools) }),
        new("behaviors", "PREF_Mcp_Group_Behaviors", new[] { typeof(McpBehaviorTools), typeof(McpBehaviorEditTools), typeof(McpBehaviorRenderTools) }),
        new("textures", "PREF_Mcp_Group_Textures", new[] { typeof(McpTextureTools), typeof(McpTextureAssetTools) }),
        new("models", "PREF_Mcp_Group_Models", new[] { typeof(McpModelRenderTools), typeof(McpModelViewportTools), typeof(McpModelTools) }),
        new("views", "PREF_Mcp_Group_Views", new[] { typeof(McpEditorViewTools) }),
        new("cutscenes", "PREF_Mcp_Group_Cutscenes", new[] { typeof(McpCutsceneTools) }),
        new("fx", "PREF_Mcp_Group_Fx", new[] { typeof(McpFxTools) }),
        new("projectiles", "PREF_Mcp_Group_Projectiles", new[] { typeof(McpProjectileTools) }),
        new("havok", "PREF_Mcp_Group_Havok", new[] { typeof(McpHavokTools) }),
        new("sounds", "PREF_Mcp_Group_Sounds", new[] { typeof(McpSoundTools) }),
        new("animations", "PREF_Mcp_Group_Animations", new[] { typeof(McpAnimationTools) }),
        new("faces", "PREF_Mcp_Group_Faces", new[] { typeof(McpFaceGenTools) }),
        new("bhv", "PREF_Mcp_Group_Bhv", new[] { typeof(McpBhvTools) })
    };

    /// <summary>
    /// Tool types that are always offered
    /// </summary>
    private static readonly Type[] CoreTypes = { typeof(McpProjectTools), typeof(McpLogTools), typeof(McpCheckTools), typeof(McpVanillaTools), typeof(McpCompareTools), typeof(McpFileTools) };

    /// <summary>
    /// The tools the server offers now. Shared by every session (the server options point at it).
    /// </summary>
    public static readonly McpServerPrimitiveCollection<McpServerTool> Collection = new(StringComparer.Ordinal);

    private static readonly object BuildLock = new();

    // Every tool, by name, with its group key (null for the core tools)
    private static Dictionary<string, (McpServerTool Tool, string Group)> _all;

    // The enabled groups last applied, as a string so a change is cheap to see
    private static string _applied;
    private static int _frame;

    // The groups set to Off, as of the last Update: read by the call filter on the server's threads, so it never
    // reads the settings dictionary while the UI thread changes it
    private static volatile HashSet<string> _offGroups = new(StringComparer.Ordinal);

    /// <summary>
    /// Every tool type, core first, for checks that list them all
    /// </summary>
    public static IEnumerable<Type> AllTypes => CoreTypes.Concat(Groups.SelectMany(g => g.Types));

    /// <summary>The reference resources (F5, P8 of MCP Analysis.md §11): always offered, as the core tools are</summary>
    public static McpServerResourceCollection Resources()
    {
        var collection = new McpServerResourceCollection();

        foreach (var method in typeof(McpReferenceResources).GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            if (method.GetCustomAttribute<McpServerResourceAttribute>() != null)
                collection.Add(McpServerResource.Create(method, (object)null, new McpServerResourceCreateOptions()));
        }

        return collection;
    }

    /// <summary>The task prompts (P8): always offered</summary>
    public static McpServerPrimitiveCollection<McpServerPrompt> Prompts()
    {
        var collection = new McpServerPrimitiveCollection<McpServerPrompt>();

        foreach (var method in typeof(McpPrompts).GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            if (method.GetCustomAttribute<McpServerPromptAttribute>() != null)
                collection.Add(McpServerPrompt.Create(method, (object)null, new McpServerPromptCreateOptions()));
        }

        return collection;
    }

    public static Mode GetMode(string key)
    {
        var modes = CFG.Current.Program.Mcp_Tool_Groups;

        if (modes != null && modes.TryGetValue(key, out var text) && Enum.TryParse<Mode>(text, true, out var mode))
            return mode;

        return Mode.Auto;
    }

    public static void SetMode(string key, Mode mode)
    {
        CFG.Current.Program.Mcp_Tool_Groups ??= new Dictionary<string, string>();

        // Auto is the default, so it isn't stored
        if (mode == Mode.Auto)
            CFG.Current.Program.Mcp_Tool_Groups.Remove(key);
        else
            CFG.Current.Program.Mcp_Tool_Groups[key] = mode.ToString();

        // Applied on the next frame
        _frame = 0;
        _applied = null;
    }

    /// <summary>
    /// Whether a group's tools are offered now. Must run on the UI thread (it reads the project).
    /// </summary>
    public static bool IsEnabled(string key)
    {
        switch (GetMode(key))
        {
            case Mode.On:
                return true;
            case Mode.Off:
                return false;
        }

        var project = Smithbox.Orchestrator?.SelectedProject;

        // Nothing to go by yet: offer everything rather than nothing, so a client that connects before the
        // project is ready still sees the tools
        if (project == null || project.IsInitializing || project.IsLoadingData || project.IsCreatingEditors ||
            !project.Initialized)
            return true;

        return McpProjectTools.HasEditor(project, key);
    }

    /// <summary>
    /// The groups whose tools are offered now, by key
    /// </summary>
    public static List<string> EnabledGroups() => Groups.Where(g => IsEnabled(g.Key)).Select(g => g.Key).ToList();

    /// <summary>
    /// Fills <see cref="Collection"/> before the server starts. Safe to call more than once.
    /// </summary>
    public static void Initialize()
    {
        EnsureBuilt();
        _applied = null;
        _frame = 0;
    }

    /// <summary>
    /// Called every frame (McpMainThread.Drain): every half second or so, brings the offered tools in step with the
    /// settings and the project.
    /// </summary>
    public static void Update()
    {
        if (_all == null || (_frame++ % 30 != 0 && _applied != null))
            return;

        _offGroups = new HashSet<string>(Groups.Where(g => GetMode(g.Key) == Mode.Off).Select(g => g.Key),
            StringComparer.Ordinal);

        var enabled = EnabledGroups();
        var key = string.Join(",", enabled);

        if (key == _applied)
            return;

        _applied = key;
        Apply(enabled);
    }

    /// <summary>
    /// The message for a call to a tool that isn't offered, or null when the tool is unknown
    /// (the SDK's own "unknown tool" answer is then the right one)
    /// </summary>
    public static string DisabledMessage(string toolName)
    {
        if (_all == null || !_all.TryGetValue(toolName, out var entry) || entry.Group == null)
            return null;

        if (Collection.TryGetPrimitive(toolName, out _))
            return null;

        var group = entry.Group;

        if (_offGroups.Contains(group))
        {
            return $"The '{group}' tools are turned off in Smithbox (Settings > System > MCP Server > Tool Groups). " +
                   "Ask the user to set them to Auto or On.";
        }

        return $"The open project has no editor for the '{group}' tools. Call get_status to see which editors it has.";
    }

    private static void EnsureBuilt()
    {
        lock (BuildLock)
        {
            if (_all != null)
                return;

            var all = new Dictionary<string, (McpServerTool, string)>(StringComparer.Ordinal);

            foreach (var type in CoreTypes)
                AddTools(all, type, null);

            // shutdown, in the headless capture mode only
            if (McpCaptureMode.Active)
                AddTools(all, typeof(McpCaptureModeTools), null);

            foreach (var group in Groups)
            {
                foreach (var type in group.Types)
                    AddTools(all, type, group.Key);
            }

            _all = all;

            // Everything to start with; Update narrows it on the UI thread
            foreach (var (tool, _) in all.Values)
                Collection.TryAdd(tool);
        }
    }

    private static void AddTools(Dictionary<string, (McpServerTool, string)> all, Type type, string group)
    {
        foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            if (method.GetCustomAttribute<McpServerToolAttribute>() == null)
                continue;

            var tool = McpServerTool.Create(method, (object)null, new McpServerToolCreateOptions());
            all[tool.ProtocolTool.Name] = (tool, group);
        }
    }

    private static void Apply(List<string> enabledGroups)
    {
        var enabled = new HashSet<string>(enabledGroups, StringComparer.Ordinal);

        // One change notification for the whole update
        using (Collection.DeferChangedEvents())
        {
            foreach (var (tool, group) in _all.Values)
            {
                var want = group == null || enabled.Contains(group);
                var has = Collection.Contains(tool);

                if (want && !has)
                    Collection.TryAdd(tool);
                else if (!want && has)
                    Collection.Remove(tool);
            }
        }
    }

    /// <summary>
    /// A tool error result with a message, for the call filter
    /// </summary>
    public static CallToolResult ErrorResult(string message) => new()
    {
        IsError = true,
        Content = new List<ContentBlock> { new TextContentBlock { Text = message } }
    };
}
