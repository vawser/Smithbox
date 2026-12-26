using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>AppMenu::MenuWindowJob. Menu job that opens a menu window and waits for it to close</summary>
[GameClass("AppMenu::MenuWindowJob", Vtable = 0x2B0C4D0, Size = 0x108)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x108)]
public unsafe struct MenuWindowJob
{
    [FieldOffset(0x0)]
    public MenuJob Base;

    /// <summary>Movie of the menu</summary>
    [FieldOffset(0x10)]
    [Source("DE1DC0 stores what the player returns (10F1880) and hands it to CreateFromMovie")]
    public nint Movie;

    /// <summary>Not named yet. Seen: address passed as rcx to 10E9950; address passed as rcx to 10E96F0; passed as rcx to 20998B0.</summary>
    [FieldOffset(0x18)]
    public ulong Unk_18;

    /// <summary>Not named yet. Seen: passed as rcx to C55030; passed as rcx to C551D0; set through DE0BE0 to argument rdx, by DE2250.</summary>
    [FieldOffset(0x20)]
    public ulong Unk_20;

    /// <summary>Name of the menu file, such as 03_001_Shop; its length follows</summary>
    [FieldOffset(0x28)]
    [Source("DE1DC0 hands the 16 bytes from here to 10EA190, which loads the menu file of that name")]
    public nint MenuName;

    /// <summary>Plays the menu file while the window is open</summary>
    [FieldOffset(0x38)]
    [Source("DE1DC0 stores the player made for MenuName (10EA190); DE2600 gives it back (10EA2B0)")]
    public SprjScaleformSwfPlayer* Player;

    /// <summary>Function that makes the window once the menu file plays; null for none</summary>
    [FieldOffset(0x78)]
    [Source("DE1DC0 calls it with Movie and stores the window it returns")]
    public nint CreateFromMovie;

    /// <summary>Function that makes a window without a menu file; null for none</summary>
    [FieldOffset(0xB8)]
    [Source("DE1DC0 calls it when CreateFromMovie isn't set or has no file")]
    public nint CreateWithoutMovie;

    /// <summary>Not named yet. Seen: compared with 0; points to an object: reads its +0 (UInt64); points to an object: calls its virtual 20.</summary>
    [FieldOffset(0xF8)]
    public ulong Unk_F8;

    /// <summary>Window the job shows; null before it is made</summary>
    [FieldOffset(0x100)]
    [Source("DE1DC0 stores the window it made and updates it, DE2600 releases it")]
    public MenuWindow* Window;
}
