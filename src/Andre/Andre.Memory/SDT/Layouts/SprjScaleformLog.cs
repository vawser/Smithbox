using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformLog. Its size isn't known: the struct ends at the last field found.</summary>
[GameClass("NS_SPRJ::SprjScaleformLog", Vtable = 0x2B9FC50)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x10)]
public unsafe struct SprjScaleformLog
{
    [FieldOffset(0x0)]
    public Log Base;
}
