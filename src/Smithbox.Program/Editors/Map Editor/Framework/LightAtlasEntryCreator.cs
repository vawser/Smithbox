using Hexa.NET.ImGui;
using SoulsFormats;
using StudioCore.Application;
using StudioCore.Editors.Common;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System.Numerics;
using System.Text.RegularExpressions;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// The part properties' Add Light Atlas Entry button (DS3, BB): adds a BTAB entry for the part, pointing at one of the
/// atlases its model has in the map's lightmaps, with its region copied from another entry of that atlas or the whole
/// texture. Only atlases that exist are offered, as an entry can't light a part without one: Smithbox can't bake them.
/// See Claude/Documentation/Lighting.md §8.
/// </summary>
public static class LightAtlasEntryCreator
{
    private const string PopupId = "##lightAtlasAddEntry";

    private static readonly Regex PartSuffixRegex = new(@"_\d+$");
    private static readonly Regex BakeRegex = new(@"_(\d{4})$");

    // The popup's choices, reset when it opens
    private static int FileIndex;
    private static int AtlasId = -1;

    // Index of the entry in the file whose region is copied, -1 for the whole texture
    private static int SourceIndex = -1;

    public static bool CanUse(MapEditorView view, Entity ent)
    {
        return ent?.Container is MapContainer { LightAtlasParents.Count: > 0 } &&
               view.LightAtlasBank.CanUse() &&
               GparamProfile.For(view.Project.Descriptor.ProjectType).HasDolLightmaps &&
               (EntityHelper.IsPartMapPiece(ent) || EntityHelper.IsPartAsset(ent));
    }

    public static void Draw(MapEditorView view, Entity ent, float windowWidth)
    {
        if (!CanUse(view, ent))
            return;

        var map = (MapContainer)ent.Container;

        if (ImGui.Button($"{LOC.Get("MAP_LightAtlas_Add_Entry")}##lightAtlasAdd", DPI.WholeWidthButton(windowWidth, 24)))
        {
            FileIndex = DefaultFileIndex(map);
            AtlasId = -1;
            SourceIndex = -1;

            ImGui.OpenPopup(PopupId);
        }
        GUI.Tooltip(LOC.Get("MAP_LightAtlas_Add_Entry_TT"));

        // A fixed width, so the notes wrap
        ImGui.SetNextWindowSize(new Vector2(ImGui.GetFontSize() * 28, 0));

        if (ImGui.BeginPopup(PopupId))
        {
            DrawPopup(view, ent, map);
            ImGui.EndPopup();
        }
    }

    private static void DrawPopup(MapEditorView view, Entity ent, MapContainer map)
    {
        var model = ent.GetPropertyValue<string>("ModelName");
        var files = map.LightAtlasParents;

        if (FileIndex >= files.Count)
            FileIndex = 0;

        // Atlas file, one per bake
        if (files.Count > 1)
        {
            if (ImGui.BeginCombo($"{LOC.Get("MAP_LightAtlas_Add_Entry_File")}##lightAtlasAddFile", FileName(files[FileIndex])))
            {
                for (var i = 0; i < files.Count; i++)
                {
                    if (ImGui.Selectable($"{FileName(files[i])}##lightAtlasAddFile{i}", i == FileIndex))
                    {
                        FileIndex = i;
                        AtlasId = -1;
                        SourceIndex = -1;
                    }
                }

                ImGui.EndCombo();
            }
        }

        var file = files[FileIndex];
        var bake = GetBake(file);
        var atlasIds = view.Project.Handler.MapData.DolLightmapBank?.GetAtlasIds(map.Name, model, bake);

        if (atlasIds == null)
        {
            ImGui.TextUnformatted(LOC.Get("MAP_LightAtlas_Add_Entry_Reading"));
            return;
        }

        if (atlasIds.Count == 0)
        {
            GUI.WrappedText(LOC.Get("MAP_LightAtlas_Add_Entry_None", model, map.Name, bake));

            if (ImGui.Button($"{LOC.Get("MAP_LightAtlas_Add_Entry_Close")}##lightAtlasAddClose"))
                ImGui.CloseCurrentPopup();

            return;
        }

        if (!atlasIds.Contains(AtlasId))
        {
            AtlasId = atlasIds[0];
            SourceIndex = DefaultSourceIndex(file, model, AtlasId);
        }

        // Atlas texture
        if (ImGui.BeginCombo($"{LOC.Get("MAP_LightAtlas_Add_Entry_Atlas")}##lightAtlasAddAtlas", $"{AtlasId:D3}"))
        {
            foreach (var id in atlasIds)
            {
                if (ImGui.Selectable($"{id:D3}##lightAtlasAddAtlas{id}", id == AtlasId))
                {
                    AtlasId = id;
                    SourceIndex = DefaultSourceIndex(file, model, id);
                }
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("MAP_LightAtlas_Add_Entry_Atlas_TT"));

        // Region: another entry's place in the atlas, or the whole texture
        var sources = GetSources(file, model, AtlasId);
        var wholeLabel = LOC.Get("MAP_LightAtlas_Add_Entry_Whole");
        var preview = SourceIndex >= 0 ? SourceLabel(file, SourceIndex) : wholeLabel;

        if (ImGui.BeginCombo($"{LOC.Get("MAP_LightAtlas_Add_Entry_Region")}##lightAtlasAddRegion", preview))
        {
            if (ImGui.Selectable($"{wholeLabel}##lightAtlasAddWhole", SourceIndex < 0))
                SourceIndex = -1;

            foreach (var index in sources)
            {
                if (ImGui.Selectable($"{SourceLabel(file, index)}##lightAtlasAddRegion{index}", index == SourceIndex))
                    SourceIndex = index;
            }

            ImGui.EndCombo();
        }
        GUI.Tooltip(LOC.Get("MAP_LightAtlas_Add_Entry_Region_TT"));

        // The game reads one entry per part
        if (file.Children.Any(e => e.WrappedObject is BTAB.Entry entry && entry.PartName == ent.Name))
        {
            GUI.WrappedTextColored(UI.Current.ImGui_Warning_Text_Color, LOC.Get("MAP_LightAtlas_Add_Entry_Existing", FileName(file)));
        }

        if (ImGui.Button($"{LOC.Get("MAP_LightAtlas_Add_Entry_Apply")}##lightAtlasAddApply"))
        {
            Add(view, ent, map, file, model);
            ImGui.CloseCurrentPopup();
        }

        ImGui.SameLine();

        if (ImGui.Button($"{LOC.Get("MAP_LightAtlas_Add_Entry_Cancel")}##lightAtlasAddCancel"))
            ImGui.CloseCurrentPopup();
    }

    private static void Add(MapEditorView view, Entity ent, MapContainer map, Entity file, string model)
    {
        var source = SourceIndex >= 0 && SourceIndex < file.Children.Count
            ? file.Children[SourceIndex].WrappedObject as BTAB.Entry
            : null;

        // The material of any entry of the model, as the game doesn't read it by material
        var sameModel = source ?? file.Children
            .Select(e => e.WrappedObject)
            .OfType<BTAB.Entry>()
            .LastOrDefault(e => GetModelName(e.PartName) == model);

        var entry = new BTAB.Entry
        {
            PartName = ent.Name,
            MaterialName = sameModel?.MaterialName ?? "",
            AtlasID = AtlasId,
            UVScale = source?.UVScale ?? Vector2.One,
            UVOffset = source?.UVOffset ?? Vector2.Zero
        };

        var lastIndex = file.Children.ToList().FindLastIndex(e =>
            e.WrappedObject is BTAB.Entry other && GetModelName(other.PartName) == model);

        var index = lastIndex >= 0 ? lastIndex + 1 : file.Children.Count;

        var action = new LightAtlasEntryAddAction(view, map, file, entry, index);
        view.ViewportActionManager.ExecuteAction(action);

        view.MapContentView.GotoEntity(action.Entity);
    }

    // The _0000 file, which the game and the viewport use, else the first
    private static int DefaultFileIndex(MapContainer map)
    {
        var index = map.LightAtlasParents.FindIndex(p => GetBake(p) == "0000");

        return index >= 0 ? index : 0;
    }

    // The last entry of the model in the atlas, so the region is one it already has
    private static int DefaultSourceIndex(Entity file, string model, int atlasId)
    {
        var sources = GetSources(file, model, atlasId);

        return sources.Count > 0 ? sources[^1] : -1;
    }

    // Indices of the file's entries of the model in the atlas
    private static List<int> GetSources(Entity file, string model, int atlasId)
    {
        var sources = new List<int>();

        for (var i = 0; i < file.Children.Count; i++)
        {
            if (file.Children[i].WrappedObject is BTAB.Entry entry &&
                entry.AtlasID == atlasId &&
                GetModelName(entry.PartName) == model)
            {
                sources.Add(i);
            }
        }

        return sources;
    }

    private static string SourceLabel(Entity file, int index)
    {
        if (index < 0 || index >= file.Children.Count || file.Children[index].WrappedObject is not BTAB.Entry entry)
            return "";

        return LOC.Get("MAP_LightAtlas_Add_Entry_Region_Of", entry.PartName,
            $"{entry.UVOffset.X:0.###}, {entry.UVOffset.Y:0.###}", $"{entry.UVScale.X:0.###}, {entry.UVScale.Y:0.###}");
    }

    private static string FileName(Entity file) => $"{file.WrappedObject}";

    // The bake of an atlas file, m30_00_00_00_0000 is 0000
    private static string GetBake(Entity file)
    {
        var match = BakeRegex.Match(FileName(file));

        return match.Success ? match.Groups[1].Value : "0000";
    }

    // The model name is the part name without the trailing ID, e.g. m000518_1000 is m000518
    private static string GetModelName(string partName)
    {
        if (string.IsNullOrEmpty(partName) || !PartSuffixRegex.IsMatch(partName))
            return null;

        return PartSuffixRegex.Replace(partName, "");
    }
}
