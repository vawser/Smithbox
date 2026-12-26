using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>What NS_SPRJ::SprjScaleformSystem points to at 0xCD8. It has no vtable, so the game doesn't tell its name. Keyboard or mouse message for the menus</summary>
[GameClass("NS_SPRJ::SprjScaleformSystem+CD8", Size = 0x10)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct InputEvent
{
    /// <summary>Number of the window message</summary>
    [FieldOffset(0x4)]
    [Source("10EA810 takes only 100h to 105h (keys) and 200h to 202h (mouse) of it")]
    public uint Message;

    /// <summary>First value of the message, such as the key</summary>
    [FieldOffset(0x8)]
    [Source("10EA810 stores the argument that follows the message number")]
    public int WParam;

    /// <summary>Second value of the message, such as the mouse position</summary>
    [FieldOffset(0xC)]
    [Source("10EA810 stores the last argument")]
    public int LParam;
}
