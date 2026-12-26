using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>MenuHandle</summary>
[GameClass("MenuHandle", Vtable = 0x2971A00, Size = 0x18)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct MenuHandle
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>Not named yet. Seen: compared with AppMenu::NewMenuSystem+108 MessageBoxJob; passed as rcx to E198C0; copied to another object.</summary>
    [FieldOffset(0x8)]
    public ulong Unk_8;

    /// <summary>Not named yet. Seen: set to AppMenu::NewMenuSystem+1D0 MenuSerial; passed as rdx to E198C0; copied to another object.</summary>
    [FieldOffset(0x10)]
    public ulong Unk_10;
}
