using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjDebugCam</summary>
[GameClass("NS_SPRJ::SprjDebugCam", Vtable = 0x2B47E98, Size = 0x60)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x60)]
public unsafe struct SprjDebugCam
{
    [FieldOffset(0x0)]
    public SprjPersCam Base;
}
