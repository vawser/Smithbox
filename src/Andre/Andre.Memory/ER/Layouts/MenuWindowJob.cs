using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::MenuWindowJob. Menu job that opens a menu window and waits for it to close</summary>
[GameClass("CS::MenuWindowJob", Vtable = 0x2AAE958, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct MenuWindowJob
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    /// <summary>Scaleform movie of the menu file; null while there is none</summary>
    [FieldOffset(0x10)]
    [Source("7AE4F0 stores the Scaleform movie of Player here (D74C90) and hands it to CreateFromScene")]
    public nint Movie;

    [FieldOffset(0x18)]
    public CSScaleformValue ScaleformValue;

    /// <summary>List of child windows and parts that the new window is added to</summary>
    [FieldOffset(0x50)]
    [Source("7AE4F0 adds the new window to it (7351F0), 7AED70 takes it off again (735070)")]
    public nint Owner;

    /// <summary>Name of the menu file, UTF-16</summary>
    [FieldOffset(0x60)]
    [Source("7AE4F0 passes the pair at 58 to D6DD80; D7E060 compares the name with that of the players")]
    public nint MenuFileName;

    /// <summary>Player of the menu file the window is made from; null while there is none</summary>
    [FieldOffset(0x68)]
    [Source("7AE4F0 stores what D6DD80 returns for the name at 58, 7AED70 gives it back (D6DE90)")]
    public CSScaleformSwfPlayer* Player;

    /// <summary>Function that makes the window from its loaded menu file; null for none</summary>
    [FieldOffset(0xA8)]
    [Source("7AE4F0 calls it with the loaded scene to make Window; std::function at 70")]
    public nint CreateFromScene;

    /// <summary>Function that makes the window without a menu file; null for none</summary>
    [FieldOffset(0xE8)]
    [Source("7AE4F0 calls it to make Window when CreateFromScene can't be used; std::function at B0")]
    public nint CreateWithoutScene;

    /// <summary>Function asked in every update what to do with the window; null for none</summary>
    [FieldOffset(0x128)]
    [Source("std::function at F0 whose RTTI returns CS::MenuWindowJob::MenuCtrlType; 7AE4F0 cancels the window at 1, shows it at 2 and hides it at 3")]
    public nint GetControl;

    /// <summary>Window this job shows; null until it is made</summary>
    [FieldOffset(0x130)]
    [Source("made and shown by the job (7AE4F0), which then sets the menu flag and plays the opening sound of its table row")]
    public MenuWindow* Window;
}
