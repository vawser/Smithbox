namespace StudioCore.Editors.Common;

/// <summary>
/// What kind of data a value refers to. Every editor describes its references with these, so one set of actions
/// (<see cref="RefActions"/>), one look (<see cref="RefUi"/>) and one usage search (<see cref="RefUsages"/>) serve
/// them all. Claude/Documentation/Contextual Actions and UI Flexibility Analysis.md §4.
/// </summary>
public enum RefKind
{
    None,
    /// A param row. Sub: the param name.
    ParamRow,
    /// An event flag.
    EventFlag,
    /// An MSB entity ID. Sub: the map it is in, when known (null for common event files).
    Entity,
    /// An FMG entry. Sub: the FMG name (as param metadata and the script layouts name it).
    Text,
    /// A map. Sub: the map ID (m10_00_00_00).
    Map,
    /// An FX (SFX / particle) ID.
    Fx,
    /// A sound ID. Sub: the sound type prefix when known (a, c, s...), else null.
    Sound,
    /// An animation. Sub: the character or source (c0000). Id: the full animation ID.
    Animation,
    /// A model. Sub: the model or container filename. Extra: the model type (Character, Asset, Part, MapPiece) or null.
    Model,
    /// A material. Sub: the material path or short name.
    Material,
    /// A texture. Sub: the container filename. Extra: the texture name (may be empty).
    Texture,
    /// A cutscene. Id: the cutscene ID. Sub: the cutscene file name when known.
    Cutscene,
    /// A graphics param file. Sub: the gparam filename.
    Gparam,
    /// An AI goal (Lua). Id: the goal ID.
    LuaGoal,
    /// An EMEVD event. Sub: the event file (map name or common). Id: the event ID.
    EmevdEvent,
    /// An ESD talk script. Id: the talk ID.
    EsdTalk,
}

/// <summary>
/// One reference: its kind, the value, and what it needs besides the value (a param name, a map, an FMG name...).
/// </summary>
public readonly record struct RefTarget(RefKind Kind, long Id, string Sub = null, string Extra = null)
{
    public bool IsNone => Kind == RefKind.None;

    public static RefTarget Row(string param, long id) => new(RefKind.ParamRow, id, param);
    public static RefTarget SpEffect(long id) => new(RefKind.ParamRow, id, "SpEffectParam");
    public static RefTarget Flag(long id) => new(RefKind.EventFlag, id);
    public static RefTarget Entity(long id, string map = null) => new(RefKind.Entity, id, map);
    public static RefTarget Text(string fmg, long id) => new(RefKind.Text, id, fmg);
    public static RefTarget Map(string map) => new(RefKind.Map, 0, map);
    public static RefTarget Fx(long id) => new(RefKind.Fx, id);
    public static RefTarget Sound(long id, string type = null) => new(RefKind.Sound, id, type);
    public static RefTarget Animation(string source, long fullId) => new(RefKind.Animation, fullId, source);
    public static RefTarget Model(string name, string type = null) => new(RefKind.Model, 0, name, type);
    public static RefTarget Material(string name) => new(RefKind.Material, 0, name);
    public static RefTarget Texture(string container, string name) => new(RefKind.Texture, 0, container, name);
    public static RefTarget Cutscene(long id, string file = null) => new(RefKind.Cutscene, id, file);
    public static RefTarget Gparam(string file) => new(RefKind.Gparam, 0, file);
    public static RefTarget LuaGoal(long id) => new(RefKind.LuaGoal, id);
    public static RefTarget EmevdEvent(string file, long id) => new(RefKind.EmevdEvent, id, file);
    public static RefTarget EsdTalk(long id) => new(RefKind.EsdTalk, id);

    /// <summary>Whether the value means "nothing" for its kind (0 / -1 IDs, a missing name)</summary>
    public bool IsEmptyValue => Kind switch
    {
        RefKind.None => true,
        RefKind.Map or RefKind.Model or RefKind.Material or RefKind.Texture or RefKind.Gparam => string.IsNullOrEmpty(Sub),
        RefKind.ParamRow => Id < 0 || string.IsNullOrEmpty(Sub),
        RefKind.Text => Id < 0 || string.IsNullOrEmpty(Sub),
        _ => Id is 0 or -1,
    };

    /// <summary>A short label: "SpEffectParam 1234", "Event flag 1234", "Entity 1234 (m10_00_00_00)"</summary>
    public string Label => Kind switch
    {
        RefKind.ParamRow => LOC.Get("REF_Label_ParamRow", Sub, Id),
        RefKind.EventFlag => LOC.Get("REF_Label_EventFlag", Id),
        RefKind.Entity => Sub != null ? LOC.Get("REF_Label_Entity_Map", Id, Sub) : LOC.Get("REF_Label_Entity", Id),
        RefKind.Text => LOC.Get("REF_Label_Text", Sub, Id),
        RefKind.Map => LOC.Get("REF_Label_Map", Sub),
        RefKind.Fx => LOC.Get("REF_Label_Fx", Id),
        RefKind.Sound => Sub != null ? LOC.Get("REF_Label_Sound_Type", Sub, Id) : LOC.Get("REF_Label_Sound", Id),
        RefKind.Animation => LOC.Get("REF_Label_Animation", Sub, Id),
        RefKind.Model => LOC.Get("REF_Label_Model", Sub),
        RefKind.Material => LOC.Get("REF_Label_Material", Sub),
        RefKind.Texture => LOC.Get("REF_Label_Texture", string.IsNullOrEmpty(Extra) ? Sub : Extra),
        RefKind.Cutscene => LOC.Get("REF_Label_Cutscene", Id),
        RefKind.Gparam => LOC.Get("REF_Label_Gparam", Sub),
        RefKind.LuaGoal => LOC.Get("REF_Label_LuaGoal", Id),
        RefKind.EmevdEvent => LOC.Get("REF_Label_EmevdEvent", Id, Sub),
        RefKind.EsdTalk => LOC.Get("REF_Label_EsdTalk", Id),
        _ => "",
    };
}

/// <summary>
/// Something a reference can be used for: open its target, open it in a new view, search for it, find its usages.
/// The first action in a list is the default (Ctrl+click). Disabled actions are listed with the reason as tooltip.
/// </summary>
public sealed record RefAction(string Label, string Tooltip, Action Run, bool Enabled = true);
