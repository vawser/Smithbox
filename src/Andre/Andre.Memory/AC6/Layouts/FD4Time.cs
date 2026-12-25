using System.Runtime.InteropServices;

namespace Andre.Memory.AC6;

/// <summary>FD4::FD4Time. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("FD4::FD4Time", Vtable = 0x42344C0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct FD4Time
{
    [FieldOffset(0x0)]
    public FD4TimeTemplate_float Base;
}
