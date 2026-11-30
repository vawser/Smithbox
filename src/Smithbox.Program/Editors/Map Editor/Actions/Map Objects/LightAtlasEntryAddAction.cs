using SoulsFormats;
using StudioCore.Editors.Common;
using System.Collections.Generic;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// Adds a light atlas (BTAB) entry for a part to one of its map's atlas files, after the file's last entry of the same
/// model, or at the end. Made by the part's Add Light Atlas Entry button (LightAtlasEntryCreator).
/// </summary>
public class LightAtlasEntryAddAction : ViewportAction, IMapHistoryItem
{
    private readonly MapEditorView View;
    private readonly MapContainer Map;
    private readonly Entity AtlasParent;
    private readonly MsbEntity Added;
    private readonly int Index;

    public string Describe()
    {
        return LOC.Get("MAP_History_Add", MapHistory.NameObjects(new List<MsbEntity> { Added }));
    }

    /// <summary>The entry the action adds</summary>
    public MsbEntity Entity => Added;

    public LightAtlasEntryAddAction(MapEditorView view, MapContainer map, Entity atlasParent, BTAB.Entry entry, int index)
    {
        View = view;
        Map = map;
        AtlasParent = atlasParent;
        Index = index;

        Added = new MsbEntity(view.Universe, map, entry, MsbEntityType.LightAtlas);
        Added.SupportsName = false;
    }

    public override ActionEvent Execute(bool isRedo = false)
    {
        Map.Objects.Add(Added);
        AtlasParent.AddChild(Added, System.Math.Min(Index, AtlasParent.Children.Count));

        MapContainer.MarkEntityDirty(Map, Added);

        View.ViewportSelection.ClearSelection();
        View.ViewportSelection.AddSelection(Added);

        return ActionEvent.ObjectAddedRemoved;
    }

    public override ActionEvent Undo()
    {
        MapContainer.MarkEntityDirty(Map, Added);
        EntityPlacement.Detach(Map, Added);

        View.ViewportSelection.ClearSelection();

        return ActionEvent.ObjectAddedRemoved;
    }
}
