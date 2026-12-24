using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjChrHitStopModule</summary>
[GameClass("NS_SPRJ::SprjChrHitStopModule", Vtable = 0x2A82E90, Size = 0x38)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x38)]
public unsafe struct SprjChrHitStopModule
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x1C)]
    public float Unk_1C;
}
