using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjMsbPartsObj</summary>
[GameClass("NS_SPRJ::SprjMsbPartsObj", Vtable = 0x2B95508, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct SprjMsbPartsObj
{
    [FieldOffset(0x0)]
    public SprjMsbParts Base;
}
