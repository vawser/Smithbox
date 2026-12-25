using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::MenuWindowJob. Menu job that opens a menu window and waits for it to close</summary>
[GameClass("CS::MenuWindowJob", Vtable = 0x390E498, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct MenuWindowJob
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Scaleform movie of the menu file; null while there is none</summary>
    [FieldOffset(0x10)]
    [Source("D61AF0 stores the Scaleform movie of Player here (15FB460) and hands it to CreateFromScene")]
    public nint Movie;

    /// <summary>List of child windows and parts that the new window is added to</summary>
    [FieldOffset(0x50)]
    [Source("D61AF0 adds the new window to it (C6C060), D623B0 takes it off again (C6BEC0)")]
    public nint Owner;

    /// <summary>Player of the menu file the window is made from; null while there is none</summary>
    [FieldOffset(0x68)]
    [Source("constructor D60FC0 sets null; D61AF0 stores the player that 15F3030 of CSScaleformImp returns and takes Movie from it (15FB460)")]
    public CSScaleformSwfPlayer* Player;

    /// <summary>Function that makes the window from its loaded menu file; null for none</summary>
    [FieldOffset(0xA8)]
    [Source("D61AF0 calls it with the loaded scene to make Window; std::function at 70")]
    public nint CreateFromScene;

    /// <summary>Function that makes the window without a menu file; null for none</summary>
    [FieldOffset(0xE8)]
    [Source("D61AF0 calls it to make Window when CreateFromScene can't be used; std::function at B0")]
    public nint CreateWithoutScene;

    /// <summary>Function asked in every update what to do with the window; null for none</summary>
    [FieldOffset(0x128)]
    [Source("std::function at F0 whose RTTI returns CS::MenuWindowJob::MenuCtrlType; D61AF0 cancels the window at 1, shows it at 2 and hides it at 3")]
    public nint GetControl;

    /// <summary>Window this job shows; null until it is made</summary>
    [FieldOffset(0x130)]
    [Source("made and shown by the job (D61AF0), which then sets the menu flag and plays the opening sound of its table row")]
    public MenuWindow* Window;
}
