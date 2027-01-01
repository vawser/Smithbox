using StudioCore.Editors.CutsceneEditor;
using StudioCore.Editors.TextEditor;

namespace StudioCore.Editors.Common;

/// <summary>
/// The actions a reference offers, in one place for every editor: open the target in the editor that owns it, open
/// it in a new view, search for it, find its usages. The first action is the default (Ctrl+click). An action whose
/// editor isn't ready is listed disabled, with why.
/// </summary>
public static class RefActions
{
    /// <summary>The actions for a reference (empty for none, or a value meaning "nothing")</summary>
    public static List<RefAction> For(ProjectEntry project, RefTarget t)
    {
        var list = new List<RefAction>();
        if (project?.Handler == null || t.IsEmptyValue)
            return list;

        switch (t.Kind)
        {
            case RefKind.ParamRow:
                ParamRow(project, t, list);
                break;
            case RefKind.EventFlag:
                Add(list, project, "emevd", LOC.Get("REF_Action_Search_Emevd"), LOC.Get("REF_Action_Search_Emevd_TT", t.Id),
                    () => RefNav.Send("emevd", "search", RefNav.N(t.Id)));
                Add(list, project, "esd", LOC.Get("REF_Action_Search_Esd"), LOC.Get("REF_Action_Search_Esd_Flag_TT", t.Id),
                    () => RefNav.Send("esd", "search", RefNav.N(t.Id)));
                break;
            case RefKind.Entity:
                Entity(project, t, list);
                break;
            case RefKind.Text:
                Text(project, t, list);
                break;
            case RefKind.Map:
                Add(list, project, "map", LOC.Get("REF_Action_Load_Map"), LOC.Get("REF_Action_Load_Map_TT", t.Sub),
                    () => RefNav.Send("map", "load", t.Sub));
                break;
            case RefKind.Fx:
                Add(list, project, "fx", LOC.Get("REF_Action_Open_Fx"), LOC.Get("REF_Action_Open_Fx_TT", t.Id),
                    () => RefNav.Send("fx", "select", RefNav.N(t.Id)));
                break;
            case RefKind.Sound:
                Add(list, project, "sound", LOC.Get("REF_Action_Find_Sound"), LOC.Get("REF_Action_Find_Sound_TT", t.Id),
                    () => RefNav.Send("sound", "find", RefNav.N(t.Id)));
                break;
            case RefKind.Animation:
                if (!string.IsNullOrEmpty(t.Sub))
                {
                    Add(list, project, "tae", LOC.Get("REF_Action_Open_TimeAct"), LOC.Get("REF_Action_Open_TimeAct_TT", t.Sub, t.Id),
                        () => RefNav.Send("tae", "select", t.Sub, RefNav.N(t.Id)));
                    Add(list, project, "animation", LOC.Get("REF_Action_Open_Animation"), LOC.Get("REF_Action_Open_Animation_TT", t.Sub, t.Id),
                        () => RefNav.Send("animation", "open", t.Sub, RefNav.N(t.Id)));
                }
                break;
            case RefKind.Model:
                Add(list, project, "model", LOC.Get("REF_Action_Open_Model"), LOC.Get("REF_Action_Open_Model_TT", t.Sub),
                    () =>
                    {
                        if (string.IsNullOrEmpty(t.Extra))
                            RefNav.Send("model", "load", t.Sub);
                        else
                            RefNav.Send("model", "load", t.Sub, t.Extra);
                    });
                break;
            case RefKind.Material:
                Add(list, project, "material", LOC.Get("REF_Action_Open_Material"), LOC.Get("REF_Action_Open_Material_TT", t.Sub),
                    () => RefNav.Send("material", "select", t.Sub));
                break;
            case RefKind.Texture:
                Add(list, project, "texture", LOC.Get("REF_Action_Open_Texture"), LOC.Get("REF_Action_Open_Texture_TT", t.Extra ?? "", t.Sub),
                    () => RefNav.Send("texture", "view", t.Sub, t.Extra ?? ""));
                break;
            case RefKind.Cutscene:
                if (CutsceneFileName(project, t) is { } cutFile)
                    Add(list, project, "cutscene", LOC.Get("REF_Action_Open_Cutscene"), LOC.Get("REF_Action_Open_Cutscene_TT", cutFile),
                        () => RefNav.Send("cutscene", "select", cutFile));
                break;
            case RefKind.Gparam:
                Add(list, project, "gparam", LOC.Get("REF_Action_Open_Gparam"), LOC.Get("REF_Action_Open_Gparam_TT", t.Sub),
                    () => RefNav.Send("gparam", "view", t.Sub));
                break;
            case RefKind.LuaGoal:
                LuaGoal(project, t.Id, list);
                break;
            case RefKind.EmevdEvent:
                Add(list, project, "emevd", LOC.Get("REF_Action_Open_Event"), LOC.Get("REF_Action_Open_Event_TT", t.Id, t.Sub),
                    () => RefNav.Send("emevd", "select", t.Sub, RefNav.N(t.Id)));
                break;
            case RefKind.EsdTalk:
            {
                var target = EsdReferenceHelper.Resolve(project, EsdReferenceHelper.TalkRef, t.Id, null);
                if (target is { Exists: true })
                    Add(list, project, "esd", LOC.Get("REF_Action_Open_Talk"), LOC.Get("REF_Action_Open_Talk_TT", target.Display),
                        () => EsdReferenceHelper.JumpTo(target));
                break;
            }
        }

        if (RefUsages.CanFind(project, t))
            list.Add(new RefAction(LOC.Get("REF_Action_Find_Usages"), LOC.Get("REF_Action_Find_Usages_TT", t.Label),
                () => RefUsages.Find(project, t)));

        return list;
    }

    /// <summary>Runs a reference's default action (the first enabled one). False when it has none.</summary>
    public static bool RunDefault(ProjectEntry project, RefTarget t)
    {
        var action = For(project, t).FirstOrDefault(a => a.Enabled);
        if (action == null)
            return false;

        action.Run();
        return true;
    }

    // An action for an editor, disabled while that editor isn't ready
    private static void Add(List<RefAction> list, ProjectEntry project, string endpoint, string label, string tooltip, Action run)
    {
        var ready = RefNav.Ready(project, endpoint);
        list.Add(new RefAction(label, ready ? tooltip : LOC.Get("REF_Action_Editor_Not_Ready"), run, ready));
    }

    private static void ParamRow(ProjectEntry project, RefTarget t, List<RefAction> list)
    {
        var id = RefNav.N(t.Id);
        Add(list, project, "param", LOC.Get("REF_Action_Go_To_Row"), LOC.Get("REF_Action_Go_To_Row_TT", t.Sub, t.Id),
            () => RefNav.Send("param", "select", "-1", t.Sub, id));
        Add(list, project, "param", LOC.Get("REF_Action_Go_To_Row_New_View"), LOC.Get("REF_Action_Go_To_Row_New_View_TT", t.Sub, t.Id),
            () => RefNav.Send("param", "select", "new", t.Sub, id));

        // An AI's think row: the Lua scripts of the goals it names
        if (t.Sub == "NpcThinkParam" && RefNames.FindRow(project, t.Sub, t.Id) is { } row)
        {
            foreach (var field in new[] { "logicId", "battleGoalID" })
            {
                if (row[field] is not { } cell)
                    continue;

                long goal;
                try
                {
                    goal = Convert.ToInt64(cell.Value);
                }
                catch
                {
                    continue;
                }

                if (goal > 0)
                    LuaGoal(project, goal, list);
            }
        }
    }

    private static void Entity(ProjectEntry project, RefTarget t, List<RefAction> list)
    {
        if (t.Sub != null)
        {
            var kind = string.IsNullOrEmpty(t.Extra) ? "any" : t.Extra;
            Add(list, project, "map", LOC.Get("REF_Action_View_In_Map"), LOC.Get("REF_Action_View_In_Map_TT", t.Id, t.Sub),
                () =>
                {
                    RefNav.Send("map", "load", t.Sub);
                    RefNav.Send("map", "idselect", kind, t.Sub, RefNav.N(t.Id));
                });
        }

        Add(list, project, "emevd", LOC.Get("REF_Action_Search_Emevd"), LOC.Get("REF_Action_Search_Emevd_TT", t.Id),
            () => RefNav.Send("emevd", "search", RefNav.N(t.Id)));
    }

    private static void Text(ProjectEntry project, RefTarget t, List<RefAction> list)
    {
        var text = RefNames.FindText(project, t.Sub, t.Id);
        if (text?.ContainerWrapper == null)
        {
            list.Add(new RefAction(LOC.Get("REF_Action_Go_To_Text"), LOC.Get("REF_Action_Text_Not_Found", t.Sub, t.Id), () => { }, false));
            return;
        }

        Add(list, project, "text", LOC.Get("REF_Action_Go_To_Text"), LOC.Get("REF_Action_Go_To_Text_TT", t.Sub, t.Id),
            () => RefNav.Send("text", "select", text.ContainerWrapper.ContainerDisplayCategory.ToString(),
                text.ContainerWrapper.FileEntry.Filename, text.FmgName, RefNav.N(text.Entry.ID)));
    }

    /// <summary>The Lua binder (and script, for a binder holding many goals) of a goal ID</summary>
    private static void LuaGoal(ProjectEntry project, long goal, List<RefAction> list)
    {
        var bank = project.Handler.LuaData?.PrimaryBank;
        if (bank?.Containers == null)
            return;

        foreach (var container in bank.Containers.ToList())
        {
            if (container.GoalId == goal)
            {
                Add(list, project, "lua", LOC.Get("REF_Action_Open_Lua", goal), LOC.Get("REF_Action_Open_Lua_TT", container.Name),
                    () => RefNav.Send("lua", "select", container.Name));
                return;
            }

            if (!container.HoldsManyGoals)
                continue;

            var script = container.Scripts.ToList().FirstOrDefault(s => s.GoalId == goal);
            if (script != null)
            {
                Add(list, project, "lua", LOC.Get("REF_Action_Open_Lua", goal), LOC.Get("REF_Action_Open_Lua_TT", $"{container.Name}/{script.EntryName}"),
                    () => RefNav.Send("lua", "select", container.Name, script.EntryName));
                return;
            }
        }
    }

    /// <summary>
    /// The cutscene file a cutscene ID is in: the file given with the reference, else the one whose name holds the
    /// same digits (s10_00_0000 for 10000000 in ER; the naming is the game's). Null when there is none.
    /// </summary>
    private static string CutsceneFileName(ProjectEntry project, RefTarget t)
    {
        if (!string.IsNullOrEmpty(t.Sub))
            return t.Sub;

        var files = project.Handler.CutsceneData?.Files;
        if (files == null)
            return null;

        var digits = RefNav.N(t.Id);
        foreach (var file in files.ToList())
        {
            var name = file?.Name;
            if (name == null)
                continue;

            var fileDigits = new string(name.Where(char.IsDigit).ToArray());
            if (fileDigits == digits || fileDigits.TrimStart('0') == digits.TrimStart('0') && fileDigits.Length > 0)
                return name;
        }

        return null;
    }
}
