using System.Collections.Generic;

namespace StudioCore.Editors.MapEditor;

/// <summary>
/// The maps pinned in the Map List, per project (.smithbox/MSB/Pinned Maps.json).
/// </summary>
public class PinnedMapList
{
    public List<string> Maps { get; set; } = new();
}
