using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::WorldRes. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::WorldRes", Vtable = 0x29DD190)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x148)]
public unsafe struct WorldRes
{
    [FieldOffset(0x0)]
    public WorldInfo Base;
}
