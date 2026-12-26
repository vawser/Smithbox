using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::FallDieCam</summary>
[GameClass("NS_SPRJ::FallDieCam", Vtable = 0x29A92F0, Size = 0xB0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xB0)]
public unsafe struct FallDieCam
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;
}
