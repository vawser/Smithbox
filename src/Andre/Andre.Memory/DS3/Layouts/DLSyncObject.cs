using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLSyncObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLSyncObject", Vtable = 0x29B4748)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x18)]
public unsafe struct DLSyncObject
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;
}
