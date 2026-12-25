using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuWindow. Base of every menu window</summary>
[GameClass("CS::MenuWindow", Vtable = 0x2C387B8, Size = 0xDE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xDE8)]
public unsafe struct MenuWindow
{
    [FieldOffset(0x0)]
    public SceneObjModifier Base;

    /// <summary>Job the window runs now, such as its closing animation</summary>
    [FieldOffset(0x10)]
    [Source("78E250 passes 10 to 80D250, which calls the window idle when it and QueuedJobCount are 0; 78FA80 adds the closing animation")]
    public MenuJob* CurrentJob;

    /// <summary>Jobs that wait for CurrentJob to end</summary>
    [FieldOffset(0x40)]
    [Source("80D310 empties the queue at 18 until it is 0")]
    public long QueuedJobCount;

    /// <summary>Not named yet. Seen: compared with 1; compared with 2; is an index into a table.</summary>
    [FieldOffset(0x98)]
    public ulong Unk_98;

    /// <summary>Function called when the window opens; null for none</summary>
    [FieldOffset(0xD8)]
    [Source("called by 78D800 after the FadeIn animation starts, not when it opens silently; std::function at A0")]
    public nint OpenCallback;

    /// <summary>Function called when the window begins to close; null for none</summary>
    [FieldOffset(0x118)]
    [Source("called by 78FA80 before the closing animation; std::function at E0")]
    public nint CloseCallback;

    /// <summary>Scaleform object of the window</summary>
    [FieldOffset(0x120)]
    [Source("constructor 78A890 copies the scene it is given")]
    public SceneObjProxy Scene;

    /// <summary>Menu id of this window; 0 for none</summary>
    [FieldOffset(0x180)]
    [Source("index into CSMenuManImp.MenuStates; 0 is skipped (78E250)")]
    public ushort MenuId;

    /// <summary>MenuWindowParam row of the window; -1 for none</summary>
    [FieldOffset(0x188)]
    [Source("constructor 78A890 sets it to -1 beside WindowParam")]
    public int WindowParamId;

    /// <summary>MenuWindowParam row data: sounds, opening animation, title and icon; null for none</summary>
    [FieldOffset(0x190)]
    [Source("78A890, E7C2E0 and E7C380 read soundClose and soundCloseAlt at C and 8, E7C6B0 textId, E7C630 iconId")]
    public nint WindowParam;

    /// <summary>Scaleform object that plays the opening and closing animations</summary>
    [FieldOffset(0x198)]
    [Source("constructor 78A890; 78D800 and 78FA80 play the opening and closing animations on it")]
    public SceneObjProxy AnimationScene;

    /// <summary>How the window ended: 0 not yet, 2 confirmed, 3 cancelled</summary>
    [FieldOffset(0x1F8)]
    [Source("810A60 ends the job of the window once it is above 1; 810F42 closes a window with 3, 80D240 tests 2 for the confirm sound (78FEE0)")]
    public int Result;

    /// <summary>First of the key commands of the window, 0x100 bytes each</summary>
    [FieldOffset(0x208)]
    [Source("vector filled by 78CB90; 78E250 runs the first entry whose input and condition are true")]
    public nint InputCommands;

    /// <summary>End of the key commands</summary>
    [FieldOffset(0x210)]
    [Source("78CB90 adds 0x100 when it appends a command")]
    public nint InputCommandsEnd;

    /// <summary>End of the memory made for key commands</summary>
    [FieldOffset(0x218)]
    [Source("78CB90 makes more room when InputCommandsEnd reaches it")]
    public nint InputCommandsCapacity;

    /// <summary>First of the functions called in every update</summary>
    [FieldOffset(0x228)]
    [Source("vector; 78E250 calls the function at 98 of every entry of 0xA0 bytes in each update")]
    public nint UpdateCallbacks;

    /// <summary>End of the update functions</summary>
    [FieldOffset(0x230)]
    [Source("same vector, 78E250 stops there")]
    public nint UpdateCallbacksEnd;

    /// <summary>End of the memory made for update functions</summary>
    [FieldOffset(0x238)]
    [Source("third pointer of the vector, cleared in 78A890")]
    public nint UpdateCallbacksCapacity;

    /// <summary>Bar at the bottom of the window with the help line and the key guide</summary>
    [FieldOffset(0x480)]
    [Source("78DFE0 finds it as StatusBar")]
    public SceneObjProxy StatusBar;

    /// <summary>Text of the help line</summary>
    [FieldOffset(0x4E0)]
    [Source("78DFE0 finds it as LineHelp")]
    public SceneObjProxy LineHelp;

    /// <summary>Text of the key guide</summary>
    [FieldOffset(0x540)]
    [Source("78DFE0 finds it as KeyGuide")]
    public SceneObjProxy KeyGuide;

    /// <summary>True once the window was told to close</summary>
    [FieldOffset(0x5A0)]
    [Source("tested and set by the close function (78FEE0), after which the window takes no input (78E250)")]
    public bool IsClosing;

    /// <summary>Scaleform object whose images are replaced by textures made at run time</summary>
    [FieldOffset(0x5A8)]
    [Source("constructor 78A890; 78E250 replaces images of it (EB8970)")]
    public SceneObjProxy ReplacedImageScene;

    /// <summary>Images replaced by a run-time texture</summary>
    [FieldOffset(0xC10)]
    [Source("78E250 goes through this many entries of 0x60 bytes from 608 on")]
    public long ReplacedImageCount;

    /// <summary>Job of the list with the window's commands, null when it isn't open</summary>
    [FieldOffset(0xC18)]
    [Source("790180 starts it and gives no more input while it runs")]
    public MenuJob* CommandListJob;

    /// <summary>Job that asks for the tutorials of the window; null for none</summary>
    [FieldOffset(0xC20)]
    [Source("78A890 stores what 7F6800 returns: a CSTutorialRequestJob for the TutorialParam rows of TutorialTriggerType")]
    public MenuJob* TutorialJob;

    /// <summary>Tutorials with this trigger type belong to the window; 0 for none</summary>
    [FieldOffset(0xC28)]
    [Source("7F6800 and 9E7E20 compare it with TutorialParam.triggerType")]
    public byte TutorialTriggerType;

    /// <summary>True when the window took input in its last update</summary>
    [FieldOffset(0xC29)]
    [Source("the update stores here whether the window may take input this frame (78E672)")]
    public bool HasInput;

    /// <summary>True when the key guide was last built for keyboard and mouse, false for a pad</summary>
    [FieldOffset(0xC2A)]
    [Source("78E250 compares it with 1EAE60 of CSPcKeyConfigImp; when that returns 0 it compares the pad type instead")]
    public bool WasKeyboardInput;

    /// <summary>Kind of button pictures the key guide was last built for: 1, 3 or 4</summary>
    [FieldOffset(0xC2B)]
    [Source("78E250 compares it with 1EAE30 of CSPcKeyConfigImp and builds the key guide again on a change")]
    public byte LastPadType;

    /// <summary>Tells its listeners that the window opened for the first time</summary>
    [FieldOffset(0xC30)]
    [Source("78D800 calls its listeners only while it was never sent")]
    public MenuSubject_void FirstOpened;

    /// <summary>Tells its listeners each time the window opens</summary>
    [FieldOffset(0xC90)]
    [Source("78D800 calls its listeners unless the window opens silently")]
    public MenuSubject_void Opened;

    /// <summary>Tells its listeners that the window begins to close</summary>
    [FieldOffset(0xCF0)]
    [Source("78FA80 calls its listeners before the closing animation")]
    public MenuSubject_void Closing;

    /// <summary>Tells its listeners that the closing animation was started</summary>
    [FieldOffset(0xD50)]
    [Source("78FEE0 calls its listeners after the closing animation was started")]
    public MenuSubject_void CloseStarted;

    /// <summary>Not named yet. Seen: set to 0.</summary>
    [FieldOffset(0xDB0)]
    public ulong Unk_DB0;

    [FieldOffset(0xDB8)]
    public DLAllocatedStr_1_DLCodedStr_1 DLAllocatedStr_1_DLCodedStr_1;
}
