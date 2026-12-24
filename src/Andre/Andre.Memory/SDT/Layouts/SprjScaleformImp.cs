using System.Runtime.InteropServices;

namespace Andre.Memory.SDT;

/// <summary>NS_SPRJ::SprjScaleformImp</summary>
[GameClass("NS_SPRJ::SprjScaleformImp", Vtable = 0x2B9F770, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjScaleformImp
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public SprjScaleformSystem* ScaleformSystem;

    [FieldOffset(0x10)]
    public ulong Unk_10;

    [FieldOffset(0x18)]
    public byte Unk_18;

    [FieldOffset(0x19)]
    public byte Unk_19;
}
