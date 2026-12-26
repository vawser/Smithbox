using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::BallistaAimCam</summary>
[GameClass("NS_SPRJ::BallistaAimCam", Vtable = 0x29A57C8, Size = 0xD0)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0xD0)]
public unsafe struct BallistaAimCam
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;
}
