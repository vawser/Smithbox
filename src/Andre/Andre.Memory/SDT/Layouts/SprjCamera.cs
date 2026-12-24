using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjCameraImp</summary>
[GameClass("NS_SPRJ::SprjCameraImp", Vtable = 0x2A70D60, Size = 0x30)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x30)]
public unsafe struct SprjCamera
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjPersCam* PersCam;

    [FieldOffset(0x10)]
    public SprjPersCam* PersCam_10;

    [FieldOffset(0x18)]
    public SprjPersCam* PersCam_18;

    [FieldOffset(0x20)]
    public SprjPersCam* PersCam_20;

    [FieldOffset(0x28)]
    public uint Unk_28;
}
