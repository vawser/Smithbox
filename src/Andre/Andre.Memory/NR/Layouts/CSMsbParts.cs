using System.Runtime.InteropServices;

namespace Andre.Memory.NR;

/// <summary>CS::CSMsbParts. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("CS::CSMsbParts", Vtable = 0x2CA80D8)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x138)]
public unsafe struct CSMsbParts
{
    [FieldOffset(0x0)] public DLNonCopyable Base;
}
