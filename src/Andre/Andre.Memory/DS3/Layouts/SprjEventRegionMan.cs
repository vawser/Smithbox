using System.Runtime.InteropServices;

namespace Andre.Memory.DS3;

/// <summary>NS_SPRJ::SprjEventRegionManImplement</summary>
[GameClass("NS_SPRJ::SprjEventRegionManImplement", Vtable = 0x278CE08, Size = 0x20)]
[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 0x20)]
public unsafe struct SprjEventRegionMan
{
    [FieldOffset(0x0)]
    public nint Vtable;

    [FieldOffset(0x8)]
    public ulong Unk_8;

    [FieldOffset(0x18)]
    public ulong Unk_18;
}
