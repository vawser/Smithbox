using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjMsbPartsEne. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjMsbPartsEne", Vtable = 0x2B95208)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x40)]
public unsafe struct SprjMsbPartsEne
{
    [FieldOffset(0x0)]
    public SprjMsbParts Base;
}
