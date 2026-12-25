using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuWindowJob. Menu job that opens a menu window and waits for it to close</summary>
[GameClass("CS::MenuWindowJob", Vtable = 0x2C3E118, Size = 0x138)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct MenuWindowJob
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    /// <summary>Scaleform movie of the menu file; null while there is none</summary>
    [FieldOffset(0x10)]
    [Source("810A60 stores the Scaleform movie of Player here and hands it to CreateFromScene")]
    public nint Movie;

    /// <summary>List of child windows and parts that the new window is added to</summary>
    [FieldOffset(0x50)]
    [Source("810A60 adds the new window to it (7780F0), 8115E0 takes it off again (777F80)")]
    public nint Owner;

    /// <summary>Name of the menu file, UTF-16</summary>
    [FieldOffset(0x60)]
    [Source("810A60 passes the pair at 58 to EB7F50, which finds the player by this name")]
    public nint MenuFileName;

    /// <summary>Player of the menu file the window is made from; null while there is none</summary>
    [FieldOffset(0x68)]
    [Source("810A60 stores what EB7F50 returns for the name, 8115E0 gives it back (EB81D0)")]
    public CSScaleformSwfPlayer* Player;

    /// <summary>Function that makes the window from its loaded menu file; null for none</summary>
    [FieldOffset(0xA8)]
    [Source("810A60 calls it with the loaded scene to make Window; std::function at 70")]
    public nint CreateFromScene;

    /// <summary>Function that makes the window without a menu file; null for none</summary>
    [FieldOffset(0xE8)]
    [Source("810A60 calls it to make Window when CreateFromScene can't be used; std::function at B0")]
    public nint CreateWithoutScene;

    /// <summary>Function asked in every update what to do with the window; null for none</summary>
    [FieldOffset(0x128)]
    [Source("std::function at F0 of CS::MenuWindowJob::MenuCtrlType; 810A60 cancels the window at 1, shows it at 2 and hides it at 3")]
    public nint GetControl;

    /// <summary>Window this job shows; null until it is made</summary>
    [FieldOffset(0x130)]
    [Source("8115E0 uses its menu id and does nothing while it is null")]
    public MenuWindow* Window;
}
