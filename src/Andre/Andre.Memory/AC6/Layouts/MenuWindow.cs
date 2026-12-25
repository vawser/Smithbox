using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MenuWindow. Its size isn't known: the struct ends at the last field found. Base of every menu window</summary>
[GameClass("CS::MenuWindow", Vtable = 0x38E49F8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x4E8)]
public unsafe struct MenuWindow
{
    [FieldOffset(0x0)]
    public SceneObjModifier Base;

    /// <summary>Function called when the window opens; null for none</summary>
    [FieldOffset(0xD8)]
    [Source("called by C84BF0 right after the FadeIn animation starts; std::function at A0")]
    public nint OpenCallback;

    /// <summary>Function called when the window begins to close; null for none</summary>
    [FieldOffset(0x118)]
    [Source("called first in C87860, before the FadeOut animation; std::function at E0")]
    public nint CloseCallback;

    /// <summary>Scaleform object of the window</summary>
    [FieldOffset(0x120)]
    [Source("constructor C81C70 copies the scene it is given")]
    public SceneObjProxy Scene;

    /// <summary>Menu id of this window; 0xFFFF to use the one of its row in the menu window table</summary>
    [FieldOffset(0x180)]
    [Source("index into CSMenuManImp.MenuStates (C85EB0, C81C70); at 0xFFFF the id comes from the table row the window class names")]
    public ushort MenuId;

    /// <summary>Scaleform object that plays the fade animations</summary>
    [FieldOffset(0x188)]
    [Source("constructor C81C70; C88920 returns it for the FadeIn and FadeOut animations")]
    public SceneObjProxy AnimationScene;

    /// <summary>How the window ended: 0 or 1 not yet, 2 confirmed, 3 cancelled, 5 closed by the job that showed it</summary>
    [FieldOffset(0x1E8)]
    [Source("constructor C81C70 sets 0; closing the window stores the result here after the fade (virtual 40, C6C750); D5B280 takes it as over above 1, D5B290 tests 2; A64AC0 and A64B30 make 2 or 3 from a yes or no answer, D61410 cancels with 3, D61AF0 gives 5 to windows of another kind")]
    public int Result;

    /// <summary>First of the key commands of the window</summary>
    [FieldOffset(0x1F8)]
    [Source("C85EB0 runs the first entry of 0x140 bytes whose input and condition are true")]
    public nint InputCommands;

    /// <summary>End of the key commands</summary>
    [FieldOffset(0x200)]
    [Source("same vector, C85EB0 stops there")]
    public nint InputCommandsEnd;

    /// <summary>End of the memory made for key commands</summary>
    [FieldOffset(0x208)]
    [Source("third pointer of the vector, cleared in C81C70")]
    public nint InputCommandsCapacity;

    /// <summary>Bar at the bottom of the window with the help line and the key guide</summary>
    [FieldOffset(0x238)]
    [Source("C81C70 stores the part that C705B0 looks up by the name StatusBar; 16 bytes")]
    public nint StatusBar;

    /// <summary>True once the window was told to close</summary>
    [FieldOffset(0x258)]
    [Source("C85EB0 takes no input once it is set")]
    public bool IsClosing;

    /// <summary>Scaleform object whose images are replaced by textures made at run time</summary>
    [FieldOffset(0x260)]
    [Source("inferred: constructor C81C70 builds the SceneObjProxy; each update C865B0 hands it with the list of 32-byte entries behind it (2C0) to CSScaleformImp (160CDE0), which looks their textures up in ScaleformTexRepositoryImp")]
    public SceneObjProxy ReplacedImageScene;

    /// <summary>Job of the small menu with the window's commands, null when it isn't open</summary>
    [FieldOffset(0x4E0)]
    [Source("C88310 makes it with the dialog 02_ContextMenu (C86C30) when it is empty")]
    public MenuJob* CommandListJob;
}
