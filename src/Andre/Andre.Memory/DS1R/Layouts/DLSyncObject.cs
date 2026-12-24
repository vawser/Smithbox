using System.Runtime.InteropServices;

namespace Andre.Memory.DS1R;

/// <summary>DLKR::DLSyncObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLSyncObject", Vtable = 0x14A57D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct DLSyncObject
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;
}
