using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjPersCam</summary>
[GameClass("NS_SPRJ::SprjPersCam", Vtable = 0x29DF2A8, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjPersCam
{
    [FieldOffset(0x0)] public SprjCam Base;
}
