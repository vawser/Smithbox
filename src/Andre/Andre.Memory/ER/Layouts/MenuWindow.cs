using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuWindow. Base of every menu window</summary>
[GameClass("CS::MenuWindow", Vtable = 0x2A98BD0, Size = 0xA38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xA38)]
public unsafe struct MenuWindow
{
    [FieldOffset(0x0)]
    public SceneObjModifier Base;

    /// <summary>Job the window runs now, such as its closing animation</summary>
    [FieldOffset(0x10)]
    [Source("7AA560 calls the window idle when it and QueuedJobCount are 0; 7AA6A0 starts the next queued job here")]
    public MenuJob* CurrentJob;

    /// <summary>Jobs that wait for CurrentJob to end</summary>
    [FieldOffset(0x40)]
    [Source("7AA6A0 takes the next job from the queue at 18 while it isn't 0")]
    public long QueuedJobCount;

    /// <summary>Function called when the window opens; null for none</summary>
    [FieldOffset(0xD8)]
    [Source("called by 7460D0 right after the FadeIn animation starts; std::function at A0")]
    public nint OpenCallback;

    /// <summary>Function called when the window begins to close; null for none</summary>
    [FieldOffset(0x118)]
    [Source("called first in 747D00, before the FadeOut animation; std::function at E0")]
    public nint CloseCallback;

    /// <summary>Scaleform object of the window</summary>
    [FieldOffset(0x120)]
    [Source("constructor 742C60 copies the scene it is given")]
    public SceneObjProxy Scene;

    /// <summary>Menu id of this window; 0xFFFF to use the one of its row in the menu window table</summary>
    [FieldOffset(0x180)]
    [Source("index into CSMenuManImp.MenuStates (746870, 742C60); at 0xFFFF the id comes from the table row the window class names")]
    public ushort MenuId;

    /// <summary>Scaleform object that plays the fade animations</summary>
    [FieldOffset(0x188)]
    [Source("constructor 742C60; 748C80 returns it for the FadeIn and FadeOut animations")]
    public SceneObjProxy AnimationScene;

    /// <summary>How the window ended: 0 not yet, 2 confirmed, 3 cancelled</summary>
    [FieldOffset(0x1E8)]
    [Source("set to 3 when the player cancels (8A09D0); the window takes input only while it is 1 or less (746870)")]
    public int Result;

    /// <summary>First of the key commands of the window</summary>
    [FieldOffset(0x1F8)]
    [Source("vector filled by 745840 and 745450; 746870 runs the first entry of 0x140 bytes whose input and condition are true")]
    public nint InputCommands;

    /// <summary>End of the key commands</summary>
    [FieldOffset(0x200)]
    [Source("same vector, 746870 stops there")]
    public nint InputCommandsEnd;

    /// <summary>End of the memory made for key commands</summary>
    [FieldOffset(0x208)]
    [Source("third pointer of the vector, cleared in 742C60")]
    public nint InputCommandsCapacity;

    /// <summary>First of the functions called in every update</summary>
    [FieldOffset(0x218)]
    [Source("vector; 746870 calls the function at 98 of every entry of 0xA0 bytes in each update")]
    public nint UpdateCallbacks;

    /// <summary>End of the update functions</summary>
    [FieldOffset(0x220)]
    [Source("same vector, 746870 stops there")]
    public nint UpdateCallbacksEnd;

    /// <summary>End of the memory made for update functions</summary>
    [FieldOffset(0x228)]
    [Source("third pointer of the vector, cleared in 742C60")]
    public nint UpdateCallbacksCapacity;

    /// <summary>Scaleform object of the title text</summary>
    [FieldOffset(0x230)]
    [Source("constructor 742C60 finds it as MenuTitle/Text_0")]
    public SceneObjProxy TitleText;

    /// <summary>Bar at the bottom of the window with the help line and the key guide</summary>
    [FieldOffset(0x290)]
    [Source("7465C0 finds it as StatusBar")]
    public SceneObjProxy StatusBar;

    /// <summary>Text of the help line</summary>
    [FieldOffset(0x2F0)]
    [Source("7465C0 finds it as LineHelp")]
    public SceneObjProxy LineHelp;

    /// <summary>Text of the key guide</summary>
    [FieldOffset(0x350)]
    [Source("7465C0 finds it as KeyGuide")]
    public SceneObjProxy KeyGuide;

    /// <summary>True once the window was told to close</summary>
    [FieldOffset(0x3B0)]
    [Source("tested and set by the close function (748180), after which the window takes no input (746870)")]
    public bool IsClosing;

    /// <summary>Scaleform object whose images are replaced by textures made at run time</summary>
    [FieldOffset(0x3B8)]
    [Source("constructor; 7464C0 and 746BC0 replace images of it (D6DFF0, D6E690)")]
    public SceneObjProxy ReplacedImageScene;

    /// <summary>Images replaced by a run-time texture, such as MENU_DummyStatus_Face by the face of the player</summary>
    [FieldOffset(0xA20)]
    [Source("746BC0 goes through this many entries of 0x60 bytes from 418 on; 7464C0 adds one")]
    public long ReplacedImageCount;

    /// <summary>Job of the list with the window's commands, null when it isn't open</summary>
    [FieldOffset(0xA28)]
    [Source("748750 starts the dialog 01_070_CommandList and gives no more input while it runs")]
    public MenuJob* CommandListJob;

    /// <summary>Tutorials with this trigger type belong to the window; 0 for none</summary>
    [FieldOffset(0xA30)]
    [Source("9CA730 compares it with TutorialParam.triggerType; 744F10 passes it to 7F9530, which goes through the same param")]
    public byte TutorialTriggerType;
}
