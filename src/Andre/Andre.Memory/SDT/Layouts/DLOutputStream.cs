using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>DLIO::DLOutputStream. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("DLIO::DLOutputStream", Vtable = 0x29957E8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct DLOutputStream
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
