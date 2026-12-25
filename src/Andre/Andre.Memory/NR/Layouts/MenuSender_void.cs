using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuSender&lt;void&gt;. List of listeners that a menu object calls when something happens</summary>
[GameClass("CS::MenuSender<void>", Vtable = 0x2C38768, Size = 0x58)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x58)]
public unsafe struct MenuSender_void
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Object that sends</summary>
    [FieldOffset(0x8)]
    [Source("78A890 stores the window that holds the sender")]
    public nint Owner;

    /// <summary>Listeners that are called</summary>
    [FieldOffset(0x50)]
    [Source("78D800 and 78FA80 call this many listeners")]
    public int ListenerCount;

    /// <summary>Most listeners the sender can hold</summary>
    [FieldOffset(0x54)]
    [Source("78A890 writes 4")]
    public int ListenerCapacity;
}
