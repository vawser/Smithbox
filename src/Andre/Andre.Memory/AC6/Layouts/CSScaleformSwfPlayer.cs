using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>CS::CSScaleformSwfPlayer. Plays one menu file</summary>
[GameClass("CS::CSScaleformSwfPlayer", Vtable = 0x3B09930, Size = 0xE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xE8)]
public unsafe struct CSScaleformSwfPlayer
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Loaded menu file the movie is made from</summary>
    [FieldOffset(0x10)]
    [Source("15F9470 releases it after the movie")]
    public nint MovieDefinition;

    /// <summary>Running Scaleform movie of the menu</summary>
    [FieldOffset(0x18)]
    [Source("15FB460 returns it, 15FB620 moves it forward")]
    public nint Movie;

    /// <summary>Not named yet. Seen: address passed as rcx to 1A7CDD0; passed as rcx to 799355; tested for 0.</summary>
    [FieldOffset(0x30)]
    public ulong Unk_30;

    [FieldOffset(0x38)]
    public DLPlainLightMutex DLPlainLightMutex;

    /// <summary>Not named yet. Seen: points to an object: reads its +0 (UInt64); points to an object: calls its virtual 40; tested for 0.</summary>
    [FieldOffset(0x70)]
    public ulong Unk_70;

    /// <summary>True once the menu's root object was set up</summary>
    [FieldOffset(0x78)]
    [Source("15FB660 sets it after it has set up the movie's object _level0, and does it only once")]
    public bool IsSceneSetUp;

    /// <summary>Not named yet. Seen: passed as rcx to 2921E60; passed as rcx to 2C33246; tested for 0.</summary>
    [FieldOffset(0xD8)]
    public ulong Unk_D8;
}
