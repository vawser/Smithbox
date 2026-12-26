using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjMsbPartsHit</summary>
[GameClass("NS_SPRJ::SprjMsbPartsHit", Vtable = 0x2B953D0, Size = 0x48)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x48)]
public unsafe struct SprjMsbPartsHit
{
    [FieldOffset(0x0)]
    public SprjMsbParts Base;
}
