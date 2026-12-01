using System.ComponentModel.DataAnnotations;

namespace StudioCore.Editors.MapEditor;

public enum MapListType
{
    [Display(Name = "Unloaded")] Unloaded = 0,
    [Display(Name = "Loaded")] Loaded = 1,
    [Display(Name = "Pinned")] Pinned = 2,
}