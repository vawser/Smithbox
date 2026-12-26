using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::MenuWindow</summary>
[GameClass("AppMenu::MenuWindow", Vtable = 0x2AA6308, Size = 0xAB8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xAB8)]
public unsafe struct MenuWindow
{
    [FieldOffset(0x0)]
    public SceneObjModifier Base;

    /// <summary>Job the window runs now, such as its closing animation</summary>
    [FieldOffset(0x10)]
    [Source("C624A0 calls the window idle when it and QueuedJobCount are 0; C62D50 starts the next queued job here")]
    public nint CurrentJob;

    /// <summary>Jobs waiting for CurrentJob to end</summary>
    [FieldOffset(0x40)]
    [Source("C624A0 calls the window idle when it and CurrentJob are 0; C62D50 starts the next job while it isn't 0")]
    public long QueuedJobCount;

    /// <summary>Not named yet. Seen: is an index into a table; compared with 1; compared with 2.</summary>
    [FieldOffset(0xD0)]
    public ulong Unk_D0;

    /// <summary>Function called when the window begins to close; null for none</summary>
    [FieldOffset(0x150)]
    [Source("called first in C63750, before the FadeOut animation; function object at 118")]
    public nint CloseCallback;

    /// <summary>Scaleform object of the window</summary>
    [FieldOffset(0x158)]
    [Source("constructor C5FD00 copies the object the window was made from; C98650 shows or hides it")]
    public SceneObjProxy Scene;

    [FieldOffset(0x1B8)]
    public SceneObjProxy SceneObjProxy;

    /// <summary>How the window ended: 0 not yet, 2 confirmed, 3 cancelled</summary>
    [FieldOffset(0x218)]
    [Source("set to 3 when the player cancels (C97EF0); the window takes input only while it is 1 or less (C629D0)")]
    public int Result;

    /// <summary>First of the key commands of the window</summary>
    [FieldOffset(0x228)]
    [Source("filled by C61A90; C629D0 runs the first entry of 0x100 bytes whose input (at 38) and condition (at F8) are true")]
    public nint InputCommands;

    /// <summary>End of the key commands</summary>
    [FieldOffset(0x230)]
    [Source("same vector, C629D0 stops there")]
    public nint InputCommandsEnd;

    /// <summary>First of the functions called in every update</summary>
    [FieldOffset(0x248)]
    [Source("vector; C629D0 calls the function at 98 of every entry of 0xA0 bytes in each update")]
    public nint UpdateCallbacks;

    /// <summary>End of the update functions</summary>
    [FieldOffset(0x250)]
    [Source("same vector, C629D0 stops there")]
    public nint UpdateCallbacksEnd;

    [FieldOffset(0x280)]
    public SprjScaleformValue ScaleformValue;

    /// <summary>True once the window was told to close</summary>
    [FieldOffset(0x438)]
    [Source("tested and set by the close function C63A90, after which the window takes no input (C629D0)")]
    public bool IsClosing;

    /// <summary>Scaleform object whose images are replaced by textures made at run time</summary>
    [FieldOffset(0x440)]
    [Source("C624C0 notes an image and its texture here and asks the Scaleform system for it (10EA3F0)")]
    public SceneObjProxy ReplacedImageScene;
}
