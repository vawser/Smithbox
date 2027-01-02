using Andre.Formats;
using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.MetadataEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.TextEditor;
using StudioCore.Editors.TextureViewer;
using System.Collections.Generic;
using System.Linq;

namespace StudioCore.Editors.Common;

/// <summary>
/// Alias presentation and display logic
/// </summary>
public static class AliasHelper
{
    public static string GetAlias(ProjectEntry project, string name, ModelListType type) => type switch
    {
        ModelListType.Character => GetCharacterAlias(project, name),
        ModelListType.Asset => GetAssetAlias(project, name),
        ModelListType.Part => GetPartAlias(project, name),
        ModelListType.MapPiece => GetMapPieceAlias(project, name),
        _ => ""
    };

    public static string GetAliasName(List<AliasEntry> aliases, string id)
    {
        var alias = aliases.FirstOrDefault(e => e.ID == id);
        return alias?.Name ?? string.Empty;
    }

    public static string GetAliasName(this ProjectEntry project, ProjectAliasType aliasType, string id)
    {
        if (!project.Handler.ProjectData.Aliases.TryGetValue(aliasType, out var aliases)) return string.Empty;
        var alias = aliases.FirstOrDefault(e => e.ID == id);
        return alias?.Name ?? string.Empty;
    }

    public static void AliasTooltip(List<string> aliases, string title)
    {
        var lines = string.Join("\n- ", aliases);
        GUI.Tooltip($"{title}\n- {lines}");
    }

    public static void DisplayTagAlias(string aliasName)
    {
        if (aliasName != "")
        {
            ImGui.SameLine();

            if (CFG.Current.Interface.Interface_Alias_Wordwrap_General)
            {
                ImGui.PushTextWrapPos();
                ImGui.TextColored(UI.Current.ImGui_Benefit_Text_Color, @$"[{aliasName}]");
                ImGui.PopTextWrapPos();
            }
            else
            {
                ImGui.TextColored(UI.Current.ImGui_Benefit_Text_Color, @$"[{aliasName}]");
            }
        }
    }

    public static string GetMapNameAlias(ProjectEntry project, string name)
    {
        project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.MapNames, out var aliases);
        return aliases?.FirstOrDefault(e => e.ID.ToLower() == name.ToLower())?.Name ?? string.Empty;
    }

    public static List<string> GetMapTags(ProjectEntry project, string name)
    {
        project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.MapNames, out var aliases);

        var alias = aliases?.FirstOrDefault(e => e.ID.ToLower() == name.ToLower());
        if (alias != null)
            return alias.Tags;

        return new List<string>();
    }

    public static string GetAnimationAlias(ProjectEntry project, string name)
    {
        return GetAnimationAlias(project, null, name);
    }

    // There is an alias for every animation of every character, so they are looked up through an index.
    // It is rebuilt when the list is replaced or grows or shrinks, as when aliases are reloaded or edited.
    private static List<AliasEntry> AnimationAliasSource;
    private static int AnimationAliasCount;
    private static Dictionary<string, AliasEntry> AnimationAliasIndex;

    static AliasHelper()
    {
        // The alias lists are replaced when the project or UI language changes
        LocalizedAssets.Changed += InvalidateCache;
    }

    /// <summary>Drops the cached animation alias index (called when aliases are reloaded or the language changes).</summary>
    public static void InvalidateCache()
    {
        AnimationAliasSource = null;
        AnimationAliasCount = 0;
        AnimationAliasIndex = null;
    }

    /// <summary>
    /// Gets the alias of an animation, such as a000_003000. The aliases of a character are stored under its name
    /// (c0000_a000_003000) and go first, then those of the characters it shares its animations with (c2041 plays
    /// those of c2040), then an alias for the animation in every character.
    /// </summary>
    public static string GetAnimationAlias(ProjectEntry project, string character, string name)
    {
        if (!project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.Animations, out var aliases) || aliases == null)
            return string.Empty;

        var index = GetAnimationAliasIndex(aliases);

        if (index.Count == 0)
            return string.Empty;

        if (!string.IsNullOrEmpty(character))
        {
            foreach (var setName in StudioCore.Renderer.AnimationPackage.GetAnimationSetNames(
                StudioCore.Renderer.AnimatedModelKind.Character, character))
            {
                if (index.TryGetValue($"{setName}_{name}", out var characterAlias))
                    return characterAlias.Name ?? string.Empty;
            }
        }

        return index.TryGetValue(name, out var alias) ? alias.Name ?? string.Empty : string.Empty;
    }

    private static Dictionary<string, AliasEntry> GetAnimationAliasIndex(List<AliasEntry> aliases)
    {
        if (AnimationAliasIndex != null && AnimationAliasSource == aliases && AnimationAliasCount == aliases.Count)
            return AnimationAliasIndex;

        var index = new Dictionary<string, AliasEntry>(aliases.Count, StringComparer.OrdinalIgnoreCase);

        foreach (var entry in aliases)
        {
            if (entry?.ID != null)
            {
                index.TryAdd(entry.ID, entry);
            }
        }

        AnimationAliasSource = aliases;
        AnimationAliasCount = aliases.Count;
        AnimationAliasIndex = index;

        return index;
    }

    public static string GetCharacterAlias(ProjectEntry project, string name)
    {
        project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.Characters, out var aliases);
        return aliases?.FirstOrDefault(e => e.ID.ToLower() == name.ToLower())?.Name ?? string.Empty;
    }
    public static string GetAssetAlias(ProjectEntry project, string name)
    {
        project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.Assets, out var aliases);
        return aliases?.FirstOrDefault(e => e.ID.ToLower() == name.ToLower())?.Name ?? string.Empty;
    }

    public static string GetPartAlias(ProjectEntry project, string name)
    {
        project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.Parts, out var aliases);
        return aliases?.FirstOrDefault(e => e.ID.ToLower() == name.ToLower())?.Name ?? string.Empty;
    }
    public static string GetMapPieceAlias(ProjectEntry project, string name)
    {
        project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.MapPieces, out var aliases);
        return aliases?.FirstOrDefault(e => e.ID.ToLower() == name.ToLower())?.Name ?? string.Empty;
    }

    public static string GetTagListString(List<string> refTagList)
    {
        var tagListStr = "";

        if (refTagList.Count > 0)
        {
            var tagStr = refTagList[0];
            foreach (var entry in refTagList.Skip(1))
            {
                tagStr = $"{tagStr},{entry}";
            }
            tagListStr = tagStr;
        }
        else
        {
            tagListStr = "";
        }

        return tagListStr;
    }

    public static List<string> GetTagList(string tags)
    {
        var list = new List<string>();

        if (tags.Contains(","))
        {
            list = tags.Split(',').ToList();
        }
        else
        {
            list.Add(tags);
        }

        return list;
    }

    // Gparam Editor
    public static string GetGparamAliasName(ProjectEntry project, string gparamName)
    {
        if (!project.Handler.ProjectData.Aliases.TryGetValue(ProjectAliasType.Gparams, out var aliases)) 
            return string.Empty;

        if(project.Descriptor.ProjectType is ProjectType.DS2 or ProjectType.DS2S)
        {
            gparamName = gparamName.Replace("filter_", "");
        }

        var mPrefix = gparamName;
        var sPrefix = gparamName;

        // Get the first 6 chars
        if (gparamName.Length >= 6)
        {
            mPrefix = gparamName.Substring(0, 6); // Map
            sPrefix = gparamName.Substring(0, 6).Replace("s", "m"); // Cutscene
        }

        foreach (var entry in aliases)
        {
            // Check for normal entries, and for mXX_XX prefix or sXX_XX prefix
            if (entry.ID == gparamName || entry.ID == mPrefix || entry.ID == sPrefix)
            {
                return entry.Name;
            }
        }

        return string.Empty;
    }

    // Texture Viewer
    public static string GetTextureContainerAliasName(ProjectEntry project, string filename, TextureViewCategory curCategory)
    {
        var rawName = filename;
        var usedName = rawName;
        var aliasName = "";

        if (!CFG.Current.TextureViewer.TextureViewer_File_List_Display_Character_Aliases)
        {
            if(curCategory == TextureViewCategory.Characters)
            {
                return aliasName;
            }
        }
        if (!CFG.Current.TextureViewer.TextureViewer_File_List_Display_Asset_Aliases)
        {
            if (curCategory == TextureViewCategory.Assets || curCategory == TextureViewCategory.Objects)
            {
                return aliasName;
            }
        }
        if (!CFG.Current.TextureViewer.TextureViewer_File_List_Display_Part_Aliases)
        {
            if (curCategory == TextureViewCategory.Parts)
            {
                return aliasName;
            }
        }

        if (curCategory == TextureViewCategory.Characters)
        {
            if (usedName.Contains("_h"))
            {
                usedName = rawName.Replace("_h", "");
            }
            if (usedName.Contains("_l"))
            {
                usedName = rawName.Replace("_l", "");
            }

            aliasName = GetCharacterAlias(project, usedName);
        }

        if (curCategory == TextureViewCategory.Assets || curCategory == TextureViewCategory.Objects)
        {
            if (usedName.Contains("_l"))
            {
                usedName = rawName.Replace("_l", "");
            }

            if (curCategory == TextureViewCategory.Assets)
            {
                // Convert aet to aeg to match alias list)
                usedName = usedName.Replace("aet", "aeg");
            }

            aliasName = GetAssetAlias(project, usedName);
        }

        if (curCategory == TextureViewCategory.Parts)
        {
            if (usedName.Contains("_l"))
            {
                usedName = rawName.Replace("_l", "");
            }

            aliasName = GetPartAlias(project, usedName);
        }

        return aliasName;

    }

    public static void UpdateEntityAliasName(ProjectEntry project, Entity e)
    {
        var aliasName = "";
        var modelName = "";

        if (EntityHelper.IsPart(e))
        {
            modelName = e.GetPropertyValue<string>("ModelName");
            if (modelName == null)
            {
                return;
            }

            modelName = modelName.ToLower();
        }

        // Only grab the alias once, then refer to the cachedName within the entity
        if (e.CachedAliasName == null)
        {
            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Character_Aliases && (EntityHelper.IsPartEnemy(e) || EntityHelper.IsPartDummyEnemy(e)))
            {
                aliasName = GetCharacterAlias(project, modelName);
                aliasName = $"{aliasName}";
            }

            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Asset_Aliases && (EntityHelper.IsPartAsset(e) || EntityHelper.IsPartDummyAsset(e)))
            {
                aliasName = GetAssetAlias(project, modelName);
                aliasName = $"{aliasName}";
            }

            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Map_Piece_Aliases && EntityHelper.IsPartMapPiece(e))
            {
                aliasName = GetMapPieceAlias(project, modelName);
                aliasName = $"{aliasName}";
            }

            // Player/System Characters: peek in param/fmg for name
            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Character_Aliases && (EntityHelper.IsPartEnemy(e) || EntityHelper.IsPartDummyEnemy(e)))
            {
                if (modelName == "c0000")
                {
                    aliasName = FindPlayerCharacterName(project, e, modelName);
                }

                if (modelName == "c0100" || modelName == "c0110" || modelName == "c0120" || modelName == "c1000")
                {
                    aliasName = FindSystemCharacterName(project, e, modelName);
                }
            }

            // Treasure: show itemlot row name
            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Treasure_Aliases && EntityHelper.IsEventTreasure(e))
            {
                aliasName = FindTreasureName(project, e);
            }

            e.CachedAliasName = aliasName;
        }
    }

    // Map Editor
    public static string GetEntityAliasName(ProjectEntry project, Entity e)
    {
        var aliasName = "";
        var modelName = "";

        // Early returns if the show X vars are disabled
        if (!CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Character_Aliases && (EntityHelper.IsPartEnemy(e) || EntityHelper.IsPartDummyEnemy(e)))
            return aliasName;

        if (!CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Asset_Aliases && (EntityHelper.IsPartAsset(e) || EntityHelper.IsPartDummyAsset(e)))
            return aliasName;

        if (!CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Map_Piece_Aliases && EntityHelper.IsPartMapPiece(e))
            return aliasName;

        if (!CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Treasure_Aliases && EntityHelper.IsEventTreasure(e))
            return aliasName;

        if (EntityHelper.IsPart(e))
        {
            modelName = e.GetPropertyValue<string>("ModelName");
            if (modelName == null)
            {
                return "";
            }

            modelName = modelName.ToLower();
        }

        // Only grab the alias once, then refer to the cachedName within the entity
        if (e.CachedAliasName == null)
        {
            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Character_Aliases && (EntityHelper.IsPartEnemy(e) || EntityHelper.IsPartDummyEnemy(e)))
            {
                aliasName = GetCharacterAlias(project, modelName);
                aliasName = $"{aliasName}";
            }

            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Asset_Aliases && (EntityHelper.IsPartAsset(e) || EntityHelper.IsPartDummyAsset(e)))
            {
                aliasName = GetAssetAlias(project, modelName);
                aliasName = $"{aliasName}";
            }

            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Map_Piece_Aliases && EntityHelper.IsPartMapPiece(e))
            {
                aliasName = GetMapPieceAlias(project, modelName);
                aliasName = $"{aliasName}";
            }

            // Player/System Characters: peek in param/fmg for name
            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Character_Aliases && (EntityHelper.IsPartEnemy(e) || EntityHelper.IsPartDummyEnemy(e)))
            {
                if (modelName == "c0000")
                {
                    aliasName = FindPlayerCharacterName(project, e, modelName);
                }

                if (modelName == "c0100" || modelName == "c0110" || modelName == "c0120" || modelName == "c1000")
                {
                    aliasName = FindSystemCharacterName(project, e, modelName);
                }
            }

            // Treasure: show itemlot row name
            if (CFG.Current.MapEditor.MapEditor_Map_Contents_Display_Treasure_Aliases && EntityHelper.IsEventTreasure(e))
            {
                aliasName = FindTreasureName(project, e);
            }

            e.CachedAliasName = aliasName;
        }
        else
        {
            aliasName = e.CachedAliasName;
        }

        return aliasName;
    }

    public static string FindPlayerCharacterName(ProjectEntry project, Entity e, string modelName)
    {
        if (project.Handler.ParamEditor == null)
            return "";

        if (project.Handler.TextEditor == null)
            return "";

        var activeView = project.Handler.TextEditor.ViewHandler.ActiveView;

        if (activeView == null)
            return "";

        var aliasName = "";

        int npcId = e.GetPropertyValue<int>("NPCParamID");
        try
        {
            var param = project.Handler.ParamData.PrimaryBank.GetParamFromName("NpcParam");
            if (param != null)
            {
                Param.Row row = param[npcId];

                if (row != null)
                {
                    bool nameSuccess = false;

                    // Try Name ID first
                    Param.Cell? cq = row["nameId"];
                    if (cq != null)
                    {
                        Param.Cell c = cq.Value;
                        var term = c.Value.ToParamEditorString();
                        var result = term;

                        var searchValue = int.Parse(term);
                        var textResult = TextFinder.GetTextResult(activeView, "Title_Characters", searchValue);

                        if (textResult != null)
                        {
                            result = textResult.Entry.Text;
                            nameSuccess = true;
                        }

                        aliasName = $"{result}";
                    }

                    // Try Row Name instead if Name ID is not used
                    if (!nameSuccess)
                    {
                        aliasName = $"{row.Name}";
                    }
                }
            }
        }
        catch
        {
            // No alias: the ID is shown without a name
        }

        return aliasName;
    }

    public static string FindSystemCharacterName(ProjectEntry project, Entity e, string modelName)
    {
        if (project.Handler.ParamEditor == null)
            return "";

        var aliasName = "";

        int npcId = e.GetPropertyValue<int>("NPCParamID");
        try
        {
            var param = project.Handler.ParamData.PrimaryBank.GetParamFromName("NpcParam");
            if (param != null)
            {
                Param.Row row = param[npcId];

                aliasName = $"{row.Name}";
            }
        }
        catch
        {
            // No alias: the ID is shown without a name
        }

        return aliasName;
    }

    public static string FindTreasureName(ProjectEntry project, Entity e)
    {
        if (project.Handler.ParamEditor == null)
            return "";

        var aliasName = "";

        int itemlotId = e.GetPropertyValue<int>("ItemLotID");

        if (project.Descriptor.ProjectType is ProjectType.DS3 or ProjectType.BB)
            itemlotId = e.GetPropertyValue<int>("ItemLot1");

        if (project.Descriptor.ProjectType is ProjectType.DES)
        {
            var treasureObject = (MSBD.Event.Treasure)e.WrappedObject;

            itemlotId = treasureObject.ItemLots[0];
        }

        if (project.Descriptor.ProjectType is ProjectType.DS1 or ProjectType.DS1R)
        {
            var treasureObject = (MSB1.Event.Treasure)e.WrappedObject;

            itemlotId = treasureObject.ItemLots[0];
        }

        try
        {
            var paramName = "ItemLotParam";

            if (project.Descriptor.ProjectType is ProjectType.ER 
                or ProjectType.NR 
                or ProjectType.DB_NT
                or ProjectType.DB)
            {
                paramName = "ItemLotParam_map";
            }

            var param = project.Handler.ParamData.PrimaryBank.GetParamFromName(paramName);
            if (param != null)
            {
                Param.Row row = param[itemlotId];

                if (row != null)
                {
                    aliasName = $"{row.Name}";
                }
            }
        }
        catch
        {
            // No alias: the ID is shown without a name
        }

        return aliasName;
    }
}
