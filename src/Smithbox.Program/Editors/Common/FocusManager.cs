using Hexa.NET.ImGui;
using StudioCore.Editors.MapEditor;
using StudioCore.Editors.MaterialEditor;
using StudioCore.Editors.ModelEditor;

namespace StudioCore.Editors.Common;

public static class FocusManager
{
    public static EditorFocusContext Focus = EditorFocusContext.None;

    /// <summary>
    /// The editor instance that set the focus last, where one editor's windows are drawn by more than one instance
    /// (the Havok Editor's windows, in the Havok Editor and the Behavior Editor)
    /// </summary>
    public static object FocusOwner;

    public static void SetFocus(EditorFocusContext focus)
    {
        if (ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows))
        {
            Focus = focus;
            FocusOwner = null;
        }
    }

    /// <summary>Set the focus, recording which editor instance it belongs to</summary>
    public static void SetFocus(EditorFocusContext focus, object owner)
    {
        if (ImGui.IsWindowFocused(ImGuiFocusedFlags.RootAndChildWindows))
        {
            Focus = focus;
            FocusOwner = owner;
        }
    }

    public static bool IsFocus(EditorFocusContext focus)
    {
        return Focus == focus;
    }

    // Convenience functions

    public static bool IsInFileBrowser()
    {
        if (Focus is EditorFocusContext.FileBrowser_None
            or EditorFocusContext.FileBrowser_FileList
            or EditorFocusContext.FileBrowser_Item
            or EditorFocusContext.FileBrowser_Tools)
            return true;

        return false;
    }

    public static bool IsInMapEditor()
    {
        if (Focus is EditorFocusContext.MapEditor_None
            or EditorFocusContext.MapEditor_FileList
            or EditorFocusContext.MapEditor_ContentTree
            or EditorFocusContext.MapEditor_MapGroups
            or EditorFocusContext.MapEditor_Properties
            or EditorFocusContext.MapEditor_Tools
            or EditorFocusContext.MapEditor_Viewport
            or EditorFocusContext.MapEditor_MapData)
            return true;

        return false;
    }

    public static bool IsInModelEditor()
    {
        if (Focus is EditorFocusContext.ModelEditor_None
            or EditorFocusContext.ModelEditor_FileList
            or EditorFocusContext.ModelEditor_Properties
            or EditorFocusContext.ModelEditor_Tools
            or EditorFocusContext.ModelEditor_Viewport)
            return true;

        return false;
    }

    public static bool IsInParamEditor()
    {
        if (Focus is EditorFocusContext.ParamEditor_None
            or EditorFocusContext.ParamEditor_ParamList
            or EditorFocusContext.ParamEditor_TableList
            or EditorFocusContext.ParamEditor_RowList
            or EditorFocusContext.ParamEditor_FieldList
            or EditorFocusContext.ParamEditor_StayParamFieldList
            or EditorFocusContext.ParamEditor_Tools)
            return true;

        return false;
    }

    public static bool IsInTextEditor()
    {
        if (Focus is EditorFocusContext.TextEditor_None
            or EditorFocusContext.TextEditor_FileList
            or EditorFocusContext.TextEditor_EntryList
            or EditorFocusContext.TextEditor_EntryContents
            or EditorFocusContext.TextEditor_Tools)
            return true;

        return false;
    }

    public static bool IsInGparamEditor()
    {
        if (Focus is EditorFocusContext.GparamEditor_None
            or EditorFocusContext.GparamEditor_FileList
            or EditorFocusContext.GparamEditor_GroupList
            or EditorFocusContext.GparamEditor_FieldList
            or EditorFocusContext.GparamEditor_Properties
            or EditorFocusContext.GparamEditor_Tools
            or EditorFocusContext.GparamEditor_Viewport)
            return true;

        return false;
    }


    public static bool IsInMaterialEditor()
    {
        if (Focus is EditorFocusContext.MaterialEditor_None
            or EditorFocusContext.MaterialEditor_FileList
            or EditorFocusContext.MaterialEditor_Properties
            or EditorFocusContext.MaterialEditor_Tools)
            return true;

        return false;
    }

    public static bool IsInTextureViewer()
    {
        if (Focus is EditorFocusContext.TextureViewer_None
            or EditorFocusContext.TextureViewer_FileList
            or EditorFocusContext.TextureViewer_Viewer
            or EditorFocusContext.TextureViewer_Properties
            or EditorFocusContext.TextureViewer_Tools)
            return true;

        return false;
    }

    public static bool IsInProjectEditor()
    {
        if (Focus is EditorFocusContext.Project_None
            or EditorFocusContext.Project_AliasEditor
            or EditorFocusContext.Project_EnumEditor)
            return true;

        return false;
    }
    public static bool IsInCutsceneEditor()
    {
        return Focus is EditorFocusContext.CutsceneEditor_None
            or EditorFocusContext.CutsceneEditor_List
            or EditorFocusContext.CutsceneEditor_Timeline
            or EditorFocusContext.CutsceneEditor_Properties
            or EditorFocusContext.CutsceneEditor_Viewport
            or EditorFocusContext.CutsceneEditor_Tools;
    }

    public static bool IsInAnimationEditor()
    {
        return Focus is EditorFocusContext.AnimationEditor_None
            or EditorFocusContext.AnimationEditor_Characters
            or EditorFocusContext.AnimationEditor_Clips
            or EditorFocusContext.AnimationEditor_Tools
            or EditorFocusContext.AnimationEditor_Timeline
            or EditorFocusContext.AnimationEditor_Viewport;
    }

    public static bool IsInProjectileEditor()
    {
        return Focus is EditorFocusContext.ProjectileEditor_None
            or EditorFocusContext.ProjectileEditor_List
            or EditorFocusContext.ProjectileEditor_Properties
            or EditorFocusContext.ProjectileEditor_Tools
            or EditorFocusContext.ProjectileEditor_Viewport;
    }

    public static bool IsInFaceGenEditor()
    {
        return Focus is EditorFocusContext.FaceGenEditor_None
            or EditorFocusContext.FaceGenEditor_List
            or EditorFocusContext.FaceGenEditor_Properties
            or EditorFocusContext.FaceGenEditor_References
            or EditorFocusContext.FaceGenEditor_Tools
            or EditorFocusContext.FaceGenEditor_Viewport;
    }

    public static bool IsInFxEditor()
    {
        return Focus is EditorFocusContext.FxEditor_None
            or EditorFocusContext.FxEditor_EffectList
            or EditorFocusContext.FxEditor_EffectTree
            or EditorFocusContext.FxEditor_Inspector
            or EditorFocusContext.FxEditor_Viewport
            or EditorFocusContext.FxEditor_Tools;
    }

    public static bool IsInBehaviorEditor()
    {
        return Focus is EditorFocusContext.BehaviorEditor_None
            or EditorFocusContext.BehaviorEditor_FileList
            or EditorFocusContext.BehaviorEditor_States
            or EditorFocusContext.BehaviorEditor_Properties
            or EditorFocusContext.BehaviorEditor_Viewport
            or EditorFocusContext.BehaviorEditor_Tools;
    }

    public static bool IsInEmevdEditor()
    {
        return Focus is EditorFocusContext.EmevdEditor_None
            or EditorFocusContext.EmevdEditor_FileList
            or EditorFocusContext.EmevdEditor_EventList
            or EditorFocusContext.EmevdEditor_Script
            or EditorFocusContext.EmevdEditor_Properties
            or EditorFocusContext.EmevdEditor_Tools
            or EditorFocusContext.EmevdEditor_Code;
    }

    public static bool IsInSoundEditor()
    {
        return Focus is EditorFocusContext.SoundEditor_None
            or EditorFocusContext.SoundEditor_Banks
            or EditorFocusContext.SoundEditor_Sounds
            or EditorFocusContext.SoundEditor_Properties
            or EditorFocusContext.SoundEditor_ToolWindow;
    }

    public static bool IsInEsdEditor()
    {
        return Focus is EditorFocusContext.EsdEditor_None
            or EditorFocusContext.EsdEditor_FileList
            or EditorFocusContext.EsdEditor_MachineList
            or EditorFocusContext.EsdEditor_States
            or EditorFocusContext.EsdEditor_Properties
            or EditorFocusContext.EsdEditor_Tools
            or EditorFocusContext.EsdEditor_Code;
    }

    public static bool IsInLuaEditor()
    {
        return Focus is EditorFocusContext.LuaEditor_None
            or EditorFocusContext.LuaEditor_FileList
            or EditorFocusContext.LuaEditor_Script
            or EditorFocusContext.LuaEditor_Battle
            or EditorFocusContext.LuaEditor_Viewport
            or EditorFocusContext.LuaEditor_Tools;
    }

    public static bool IsInHavokEditor()
    {
        if (Focus is EditorFocusContext.HavokEditor_None
            or EditorFocusContext.HavokEditor_CategoryList
            or EditorFocusContext.HavokEditor_BinderList
            or EditorFocusContext.HavokEditor_FileList
            or EditorFocusContext.HavokEditor_BehaviorCategories
            or EditorFocusContext.HavokEditor_Contents
            or EditorFocusContext.HavokEditor_Graph
            or EditorFocusContext.HavokEditor_Properties
            or EditorFocusContext.HavokEditor_Tools)
            return true;

        return false;
    }
    public static bool IsInTimeActEditor()
    {
        if (Focus is EditorFocusContext.TimeActEditor_None
            or EditorFocusContext.TimeActEditor_SourceWindow
            or EditorFocusContext.TimeActEditor_SelectionWindow
            or EditorFocusContext.TimeActEditor_AnimationSelectionWindow
            or EditorFocusContext.TimeActEditor_Viewport
            or EditorFocusContext.TimeActEditor_GraphWindow
            or EditorFocusContext.TimeActEditor_PropertiesWindow
            or EditorFocusContext.TimeActEditor_ToolWindow)
            return true;

        return false;
    }
}

public enum EditorFocusContext
{
    None,

    Project_None,
    Project_AliasEditor,
    Project_EnumEditor,

    FileBrowser_None,
    FileBrowser_FileList,
    FileBrowser_Item,
    FileBrowser_Tools,

    MapEditor_None,
    MapEditor_FileList,
    MapEditor_ContentTree,
    MapEditor_MapGroups,
    MapEditor_Properties,
    MapEditor_Tools,
    MapEditor_Viewport,
    MapEditor_WorldMap,
    MapEditor_MapData,

    ModelEditor_None,
    ModelEditor_FileList,
    ModelEditor_Properties,
    ModelEditor_Tools,
    ModelEditor_Viewport,

    ParamEditor_None,
    ParamEditor_ParamList,
    ParamEditor_TableList,
    ParamEditor_RowList,
    ParamEditor_FieldList,
    ParamEditor_StayParamFieldList,
    ParamEditor_Tools,

    TextEditor_None,
    TextEditor_FileList,
    TextEditor_EntryList,
    TextEditor_EntryContents,
    TextEditor_Tools,

    GparamEditor_None,
    GparamEditor_FileList,
    GparamEditor_GroupList,
    GparamEditor_FieldList,
    GparamEditor_Properties,
    GparamEditor_Tools,
    GparamEditor_Viewport,

    MaterialEditor_None,
    MaterialEditor_FileList,
    MaterialEditor_Properties,
    MaterialEditor_Tools,

    TextureViewer_None,
    TextureViewer_FileList,
    TextureViewer_Viewer,
    TextureViewer_Properties,
    TextureViewer_Tools,

    FxEditor_None,
    FxEditor_EffectList,
    FxEditor_EffectTree,
    FxEditor_Inspector,
    FxEditor_Viewport,
    FxEditor_Tools,

    CutsceneEditor_None,
    CutsceneEditor_List,
    CutsceneEditor_Timeline,
    CutsceneEditor_Properties,
    CutsceneEditor_Viewport,
    CutsceneEditor_Tools,

    ProjectileEditor_None,
    ProjectileEditor_List,
    ProjectileEditor_Properties,
    ProjectileEditor_Tools,
    ProjectileEditor_Viewport,

    SoundEditor_None,
    SoundEditor_Banks,
    SoundEditor_Sounds,
    SoundEditor_Properties,
    SoundEditor_ToolWindow,

    BehaviorEditor_None,
    BehaviorEditor_FileList,
    BehaviorEditor_States,
    BehaviorEditor_Properties,
    BehaviorEditor_Viewport,
    BehaviorEditor_Tools,

    EmevdEditor_None,
    EmevdEditor_FileList,
    EmevdEditor_EventList,
    EmevdEditor_Script,
    EmevdEditor_Properties,
    EmevdEditor_Tools,
    EmevdEditor_Code,

    EsdEditor_None,
    EsdEditor_FileList,
    EsdEditor_MachineList,
    EsdEditor_States,
    EsdEditor_Properties,
    EsdEditor_Tools,
    EsdEditor_Code,

    LuaEditor_None,
    LuaEditor_FileList,
    LuaEditor_Script,
    LuaEditor_Battle,
    LuaEditor_Viewport,
    LuaEditor_Tools,

    HavokEditor_None,
    HavokEditor_CategoryList,
    HavokEditor_BinderList,
    HavokEditor_FileList,
    HavokEditor_BehaviorCategories,
    HavokEditor_Contents,
    HavokEditor_Graph,
    HavokEditor_Properties,
    HavokEditor_Tools,

    TimeActEditor_None,
    TimeActEditor_SourceWindow,
    TimeActEditor_SelectionWindow,
    TimeActEditor_AnimationSelectionWindow,
    TimeActEditor_GraphWindow,
    TimeActEditor_Viewport,
    TimeActEditor_PropertiesWindow,
    TimeActEditor_ToolWindow,

    FaceGenEditor_None,
    FaceGenEditor_List,
    FaceGenEditor_Properties,
    FaceGenEditor_References,
    FaceGenEditor_Tools,
    FaceGenEditor_Viewport,

    AnimationEditor_None,
    AnimationEditor_Characters,
    AnimationEditor_Clips,
    AnimationEditor_Tools,
    AnimationEditor_Timeline,
    AnimationEditor_Viewport
}
