using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>DLKR::DLDummySyncObject. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLKR::DLDummySyncObject", Vtable = 0x39F7B40)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x280)]
public unsafe struct DLDummySyncObject
{
    [FieldOffset(0x0)]
    public DLSyncObject Base;

    [FieldOffset(0xE0)]
    public DLTaggedTextProcessor DLTaggedTextProcessor;
}
