#nullable enable
using StudioCore.Editors.Common;
using StudioCore.Editors.GparamEditor;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.ModelEditor;
using StudioCore.Editors.ParamEditor;
using StudioCore.Editors.ProjectileEditor;
using StudioCore.Editors.TextEditor;
using StudioCore.Editors.TextureViewer;
using StudioCore.Editors.TimeActEditor;
using StudioCore.Editors.Viewport;
using StudioCore.Renderer;
using StudioCore.Utilities;
using System.Drawing;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using static StudioCore.Editors.MapEditor.DuplicateAction;

namespace StudioCore.Application;

/// <summary>
///     The ESD Editor's settings (<c>CFG.Current.EsdEditor</c>). Saved in Configuration.json under the same EsdEditor_ keys as
///     before they moved here.
/// </summary>
public sealed class EsdEditorSettings : ICfgSection
{
    ///------------------------------------------------------------
    /// ESD Editor (EzState scripts)
    ///------------------------------------------------------------
    public bool EsdEditor_Code_View = true;
    public bool EsdEditor_Show_Comments = true;
    public bool EsdEditor_States_Display_Id_Names = true;
    public bool EsdEditor_File_List_Display_Counts = true;
    public bool EsdEditor_Machine_List_Display_State_Count = true;
    public bool EsdEditor_Machine_List_Display_Call_Count = true;
    public bool EsdEditor_File_List_Display_Aliases = true;
    public bool EsdEditor_Machine_List_Display_Aliases = true;
    public bool EsdEditor_File_List_Truncate_Aliases = false;
    public bool EsdEditor_Machine_List_Truncate_Aliases = false;
    public bool EsdEditor_Properties_Display_Bytecode = true;

    // ESD Merge (Tools window > Data): the source kind (EsdMergeSourceType), how conflicts start
    // (EsdMergeConflictMode), whether removals start ticked, merging inside states, and where the last mod folder or
    // file was picked from (Claude/Documentation/ESD Merge Plan.md §8)
    public int EsdEditor_Merge_Source_Type = 0;
    public int EsdEditor_Merge_Conflict_Mode = 0;
    public bool EsdEditor_Merge_Include_Removals = false;
    public bool EsdEditor_Merge_Lists = true;
    public string EsdEditor_Merge_Last_Folder = "";
}
