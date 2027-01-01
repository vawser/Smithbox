using StudioCore.Editors.LuaEditor;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages in AI scripts (Lua): the SpEffects and animations a script uses (LuaReferences: the calls it knows, with a
/// literal or a local set once to one), and goal / logic IDs in aicommon's goal and logic lists (NAME = id). An
/// animation is looked for in the scripts of its character's battle goals (430000_battle → c4300). Scripts are read on
/// one worker thread, as the decompiler is only known to be safe from one at a time (as the global search); bytecode is
/// decompiled on first use, so the first search over every script is slow. Typing not yet applied to a script isn't
/// seen; applied edits are.
/// </summary>
public sealed class LuaUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_SCR_Source_Lua");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        if (project.Handler.LuaData?.PrimaryBank == null)
            return false;

        return t.Kind == RefKind.ParamRow && t.Sub == "SpEffectParam"
            || t.Kind == RefKind.Animation && !string.IsNullOrEmpty(t.Sub)
            || t.Kind == RefKind.LuaGoal;
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var containers = project.Handler.LuaData.PrimaryBank.Containers.ToList();

        // Only the binders that can hold what is looked for: a character's battle goals, aicommon's lists
        containers = t.Kind switch
        {
            RefKind.Animation => containers.Where(c => c.Kind == LuaBinderKind.Map || c.CharacterId == t.Sub).ToList(),
            RefKind.LuaGoal => containers.Where(c => c.Kind == LuaBinderKind.Common).ToList(),
            _ => containers,
        };

        var source = Name;

        return (token, found) =>
        {
            foreach (var container in containers)
            {
                token.ThrowIfCancellationRequested();
                if (!container.EnsureLoaded())
                    continue;

                foreach (var script in container.Scripts.ToList())
                {
                    token.ThrowIfCancellationRequested();

                    if (t.Kind == RefKind.Animation && script.CharacterId != t.Sub)
                        continue;
                    if (t.Kind == RefKind.LuaGoal && !LuaScriptView.IsListScript(script))
                        continue;

                    var parse = script.Text != null ? script.Parse : null;
                    if (parse?.Tree == null)
                        continue;

                    foreach (var (line, detail) in Uses(parse, t))
                    {
                        var binder = container.Name;
                        var entry = script.EntryName;
                        found(new RefUsage(source, LOC.Get("REF_SCR_Usage_Lua_Location", binder, entry, line), detail,
                            () => RefNav.Send("lua", "select", binder, entry, RefNav.N(line))));
                    }
                }
            }
        };
    }

    /// <summary>The lines (1-based) a script uses the reference on, with the call that uses it</summary>
    private static IEnumerable<(int Line, string Detail)> Uses(LuaParseResult parse, RefTarget t)
    {
        if (t.Kind == RefKind.LuaGoal)
        {
            foreach (var c in LuaScriptStructure.ListConstants(parse))
                if (c.Value == t.Id)
                    yield return (c.FirstLine, c.Name);
            yield break;
        }

        var refs = LuaReferences.Read(parse);
        var list = t.Kind == RefKind.Animation ? refs.Animations : refs.SpEffects;
        foreach (var r in list)
        {
            if (r.Id != t.Id)
                continue;
            foreach (var use in r.Uses)
                yield return (use.Line, use.Call);
        }
    }
}
