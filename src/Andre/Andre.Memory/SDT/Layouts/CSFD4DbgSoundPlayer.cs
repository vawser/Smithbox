using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::CSFD4DbgSoundPlayer. Debug menu Sound Test that plays any sound by type and ID</summary>
[GameClass("NS_SPRJ::CSFD4DbgSoundPlayer", Vtable = 0x2BA75D8, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct CSFD4DbgSoundPlayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Type of the sound: 0 a ambient, 1 c character motion, 2 f front end, 3 o object, 4 p cutscene, 5 s effect, 6 m music, 7 v voice, 8 x by floor material, 9 b by armor material, 10 g ghost, 11 y multichannel stream, 12 z material, 13 e foot effect</summary>
    [FieldOffset(0x8)]
    [Source("the list 2BA7630 of the menu in 1115CA0")]
    public int SoundType;

    /// <summary>ID of the sound</summary>
    [FieldOffset(0xC)]
    [Source("the menu in 1115CA0 allows 0 to 999999999")]
    public int SoundId;

    /// <summary>How to play it: 0 flat (2D), 1 at a place in the world (3D)</summary>
    [FieldOffset(0x10)]
    [Source("the menu in 1115CA0 lists 2D and 3D")]
    public int PlayMode;

    /// <summary>X of the place for a 3D sound</summary>
    [FieldOffset(0x14)]
    [Source("set in 1115CA0 beside PlayMode")]
    public float PositionX;

    /// <summary>Y of the place for a 3D sound</summary>
    [FieldOffset(0x18)]
    [Source("set in 1115CA0 beside PlayMode")]
    public float PositionY;

    /// <summary>Z of the place for a 3D sound</summary>
    [FieldOffset(0x1C)]
    [Source("set in 1115CA0 beside PlayMode")]
    public float PositionZ;

    /// <summary>Sound that is playing</summary>
    [FieldOffset(0x20)]
    [Source("counted reference to the sound the player started; released before the next one")]
    public nint Sound;

    /// <summary>Menu of the player</summary>
    [FieldOffset(0x28)]
    [Source("1115CA0 creates the menu Sound Test")]
    public nint DebugMenu;
}
