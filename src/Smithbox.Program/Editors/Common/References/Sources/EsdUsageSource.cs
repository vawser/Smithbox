using SoulsFormats;
using StudioCore.Editors.EsdEditor;
using System.Threading;

namespace StudioCore.Editors.Common;

/// <summary>
/// Usages in talk and character scripts (ESD): every literal arg of a command or function whose role (EsdRoles) makes
/// it this reference: an event flag, a param row (the first of the role's params the project has; an item's param
/// from its call's item type), a text entry or an entity. Found with the ESD Editor's value search (EsdSearch), over
/// every file of the project. An entity of a map is looked for in that map's talk binder and in binders of no map.
/// Files not read yet are read by the scan (EsdContainer.EnsureLoaded is locked); edits not saved are seen.
/// </summary>
public sealed class EsdUsageSource : IRefUsageSource
{
    public string Name => LOC.Get("REF_SCR_Source_Esd");

    public bool Handles(ProjectEntry project, RefTarget t)
    {
        if (project.Handler.EsdData?.PrimaryBank == null)
            return false;

        return t.Kind is RefKind.EventFlag or RefKind.ParamRow or RefKind.Text or RefKind.Entity;
    }

    public Action<CancellationToken, Action<RefUsage>> Prepare(ProjectEntry project, RefTarget t, Action<RefUsage> report)
    {
        var data = project.Handler.EsdData;
        var catalog = data.Catalog;
        var game = project.Descriptor.ProjectType.ToString();

        var containers = data.PrimaryBank.Containers.ToList();
        if (t.Kind == RefKind.Entity && t.Sub != null)
            containers = containers.Where(c => EsdRoleLinks.MapOfContainer(c.Name) is not { } map || map == t.Sub).ToList();

        // The params the project has (a role's param is the first of its candidates the project has)
        var paramNames = project.Handler.ParamData?.PrimaryBank?.Params?.Keys.ToHashSet();

        var source = Name;

        return (token, found) =>
        {
            foreach (var container in containers)
            {
                token.ThrowIfCancellationRequested();
                if (!container.EnsureLoaded())
                    continue;

                foreach (var file in container.Files.ToList())
                {
                    token.ThrowIfCancellationRequested();
                    if (file.Esd == null)
                        continue;

                    var cat = catalog?.For(file.Kind);
                    foreach (var hit in EsdSearch.Find(file.Esd, t.Id, game, cat, t.Kind == RefKind.EventFlag))
                    {
                        if (hit.CallArg < 0)
                            continue;

                        var def = hit.CallBank < 0 ? cat?.Function(hit.CallId) : cat?.Command(hit.CallBank, (int)hit.CallId);
                        var role = EsdRoles.Of(game, def, hit.CallArg);
                        if (!Matches(t, role, def, hit, cat, paramNames))
                            continue;

                        var containerName = container.Name;
                        var fileName = file.Name;
                        var machine = hit.Machine;
                        var call = def?.Name ?? (hit.CallBank < 0 ? $"f{hit.CallId}" : $"{hit.CallBank}:{hit.CallId}");
                        var arg = def != null && hit.CallArg < def.Args.Count ? def.Args[hit.CallArg].Name : $"arg{hit.CallArg}";
                        found(new RefUsage(source,
                            LOC.Get("REF_SCR_Usage_Esd_Location", containerName, fileName, EsdLayout.MachineLabel(machine), hit.State),
                            LOC.Get("REF_SCR_Usage_Esd_Detail", call, arg),
                            () => RefNav.Send("esd", "select", containerName, fileName, RefNav.N(machine))));
                    }
                }
            }
        };
    }

    private static bool Matches(RefTarget t, EsdRole role, EsdCallDef def, EsdSearchHit hit, EsdKindCatalog cat, HashSet<string> paramNames)
    {
        switch (t.Kind)
        {
            case RefKind.EventFlag:
                return role.Kind == EsdRoleKind.EventFlag;

            case RefKind.Text:
                return role.Kind == EsdRoleKind.Text && string.Equals(role.Fmg, t.Sub, StringComparison.OrdinalIgnoreCase);

            case RefKind.Entity:
                return role.Kind == EsdRoleKind.Entity && t.Id != 10000;

            case RefKind.ParamRow when role.Kind == EsdRoleKind.Param:
            {
                var param = role.Params.FirstOrDefault(p => paramNames == null || paramNames.Contains(p));
                return param == t.Sub;
            }

            case RefKind.ParamRow when role.Kind == EsdRoleKind.Item && def != null && role.Selector >= 0 && role.Selector < def.Args.Count:
            {
                if (ItemType(hit, role, t.Id) is not long type)
                    return false;
                var param = EsdRoles.ItemParam(cat?.FindEnum(def.Args[role.Selector].Enum)?.ValueName(type));
                return param != null && param == t.Sub;
            }
        }

        return false;
    }

    /// <summary>The item type an item ID's call passes (a literal), or null</summary>
    private static long? ItemType(EsdSearchHit hit, EsdRole role, long value)
    {
        // A command's own arg
        if (hit.CallBank >= 0 && hit.Command != null && hit.Arg == hit.CallArg)
            return role.Selector < hit.Command.Arguments.Count ? EsdExpr.Constant(EsdExpr.Decode(hit.Command.Arguments[role.Selector])) : null;

        // A function's arg, in a test or a command arg
        var code = hit.Condition != null ? hit.Condition.Evaluator
            : hit.Command != null && hit.Arg >= 0 && hit.Arg < hit.Command.Arguments.Count ? hit.Command.Arguments[hit.Arg] : null;
        var root = code != null ? EsdExpr.Decode(code) : null;
        if (root == null)
            return null;

        foreach (var call in EsdExpr.Calls(root))
        {
            if (call.FunctionId != hit.CallId || call.CallArgCount <= hit.CallArg || EsdExpr.Constant(call.Children[hit.CallArg + 1]) != value)
                continue;
            if (role.Selector + 1 < call.Children.Count)
                return EsdExpr.Constant(call.Children[role.Selector + 1]);
        }
        return null;
    }
}
