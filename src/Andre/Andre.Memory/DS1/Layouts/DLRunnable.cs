using System.Runtime.InteropServices;

namespace Andre.Memory.DS1;

/// <summary>DLKR::DLRunnable. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLRunnable", Vtable = 0xCE0220)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xC)]
public unsafe struct DLRunnable
{
    [FieldOffset(0x0)]
    public uint Vtable;

    /// <summary>vtable of an embedded DLNW::DLSocketEventListener, whose own fields aren't traced</summary>
    [FieldOffset(0x4)]
    public uint DLSocketEventListener;

    [FieldOffset(0x8)]
    public uint Unk_8;
}
