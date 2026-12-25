using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::MenuSubject&lt;void&gt;. A MenuSender that also counts how often it has sent</summary>
[GameClass("CS::MenuSubject<void>", Vtable = 0x2C38778, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct MenuSubject_void
{
    [FieldOffset(0x0)]
    public MenuSender_void Base;

    /// <summary>How often the sender has called its listeners</summary>
    [FieldOffset(0x58)]
    [Source("78D800 and 78FA80 count it up after every call; 78D800 sends FirstOpened only at 0")]
    public int SendCount;
}
