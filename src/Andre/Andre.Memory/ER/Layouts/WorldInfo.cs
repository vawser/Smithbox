using System.Runtime.InteropServices;

namespace Andre.Memory.ER;

/// <summary>CS::WorldInfo. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::WorldInfo", Vtable = 0x2A82BE8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct WorldInfo
{
    [FieldOffset(0x0)] public DLNonCopyable Base;
}
