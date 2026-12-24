using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::WorldInfo", Vtable = 0x29DCAA0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct WorldInfo
{
    [FieldOffset(0x0)]
    public DLNonCopyable Base;
}
