using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>DLUP::DLUserPreferenceNotifyListener. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLUP::DLUserPreferenceNotifyListener", Vtable = 0x326B4B0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x28)]
public unsafe struct DLUserPreferenceNotifyListener
{
    [FieldOffset(0x0)]
    public nint Vtable;

    /// <summary>vtable of an embedded DLUT::DLNonCopyable, whose own fields aren't traced</summary>
    [FieldOffset(0x20)]
    public nint DLNonCopyable;
}
